using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Client.UI.Rendering;
using Client.UI.Widgets;
using Raylib_cs;

public static class GameWindow
{
    public static void Run(IGameMediator mediator, SharedInputState input, RenderWorldUpdater renderWorldUpdater)
    {
        Raylib.SetTraceLogLevel(TraceLogLevel.Warning);
        Raylib.InitWindow(1280, 960, "Terraria Prototype");

        var sprites = new SpriteFlyweight();

        Raylib.SetTargetFPS(GameConstants.TargetFrameRate);

        var spriteRenderer = new SpriteRenderer();
        var primitiveRenderer = new PrimitiveRenderer();
        IRenderer currentRenderer = primitiveRenderer;

        var healthBar = new PlayerHealthBar(new Rectangle(16, 16, 220, 26), currentRenderer, () => mediator.GetLocalPlayer());

        var manaBar = new ProgressBar(
            new Rectangle(16, 48, 220, 14),
            currentRenderer,
            75f,
            100f,
            new VisualKey(VisualRole.Surface),
            new VisualKey(VisualRole.FillAccent)
        );
        var statusPanel = new WidgetContainer(new Rectangle(16, 16, 220, 46), currentRenderer);
        statusPanel.Add(healthBar);
        statusPanel.Add(manaBar);

        var hotbar = new Hotbar(new Rectangle(504, 900, 0, 48), currentRenderer);
        hotbar.AddSlot("Pickaxe", "Pickaxe");
        hotbar.AddSlot("Sword", "Sword");
        hotbar.AddSlot("Platforms", "Platforms");
        hotbar.AddSlot("Ropes", "Ropes");
        hotbar.AddSlot("Gem", "Gem");

        var hudRoot = new WidgetContainer(new Rectangle(0, 0, 1280, 960), currentRenderer); // Client
        hudRoot.Add(statusPanel);
        hudRoot.Add(hotbar);
        mediator.RegisterHud(hudRoot);

        try
        {
            RenderWorld world = new RenderWorld();

            while (!Raylib.WindowShouldClose())
            {
                using (Logger.Instance.Info("Drawing", LogCategory.Rendering).Every("render", GameConstants.TargetFrameRate).Time())
                {
                    UpdateInput(input);

                    if (Raylib.IsKeyPressed(KeyboardKey.F1))
                    {
                        currentRenderer = (currentRenderer == primitiveRenderer) ? spriteRenderer : primitiveRenderer;
                        hudRoot.SetRenderer(currentRenderer);
                        mediator.NotifyRendererChanged(currentRenderer.GetType().Name);
                    }

                    if (Raylib.IsKeyPressed(KeyboardKey.F2))
                    {
                        statusPanel.IsVisible = !statusPanel.IsVisible;
                        mediator.NotifyHudElementToggled("Status panel", statusPanel.IsVisible);
                    }

                    if (Raylib.IsKeyPressed(KeyboardKey.Tab))
                    {
                        hotbar.IsVisible = !hotbar.IsVisible;
                        mediator.NotifyHudElementToggled("Hotbar", hotbar.IsVisible);
                    }

                    if (Raylib.IsKeyPressed(KeyboardKey.One))
                        hotbar.SelectSlot(0);
                    else if (Raylib.IsKeyPressed(KeyboardKey.Two))
                        hotbar.SelectSlot(1);
                    else if (Raylib.IsKeyPressed(KeyboardKey.Three))
                        hotbar.SelectSlot(2);
                    else if (Raylib.IsKeyPressed(KeyboardKey.Four))
                        hotbar.SelectSlot(3);
                    else if (Raylib.IsKeyPressed(KeyboardKey.Five))
                        hotbar.SelectSlot(4);

                    world = renderWorldUpdater.UpdateRenderWorld(world);

                    Raylib.BeginDrawing();

                    bool isDay = (world.Tick % GameConstants.FullDayNightCycleTicks) < GameConstants.DayNightDurationTicks;
                    Raylib.ClearBackground(isDay ? new Color(45, 55, 70, 255) : new Color(15, 15, 25, 255));

                    long memory = GC.GetTotalMemory(false);
                    Logger.Instance.Warning($"Memory1 usage: {memory / 1024.0 / 1024.0:F2} MB", LogCategory.Rendering).Write();
                    using (Logger.Instance.Warning("Sprite Drawing", LogCategory.Rendering).Time())
                    {
                        RenderBlocks(world, sprites);
                        memory = GC.GetTotalMemory(false);
                        Logger.Instance.Warning($"Memory2 usage: {memory / 1024.0 / 1024.0:F2} MB", LogCategory.Rendering).Write();
                        RenderEntities(world, sprites);
                    }

                    memory = GC.GetTotalMemory(false);
                    Logger.Instance.Warning($"Memory3 usage: {memory / 1024.0 / 1024.0:F2} MB", LogCategory.Rendering).Write();

                    float alphaStep = 1.0f / (GameConstants.TargetFrameRate / GameConstants.SimulationTickRate);
                    world.Alpha += alphaStep;

                    hudRoot.Draw();
                }

                Raylib.EndDrawing();
            }
        }
        finally
        {
            sprites.Dispose();
            spriteRenderer.Dispose();
            mediator.Stop();
            Raylib.CloseWindow();
        }
    }

    private static void RenderEntities(RenderWorld world, SpriteFlyweight sprites)
    {
        foreach (RenderEntity entity in world.Entities.Values)
        {
            entity.Render(world.Alpha, sprites);
        }
    }

    private static void RenderBlocks(RenderWorld world, SpriteFlyweight sprites)
    {
        foreach (Block block in world.Blocks)
        {
            Texture2D texture;

            if (block.Type == BlockType.Grass)
            {
                texture = sprites.Get(AssetId.Grass).GetTexture();
            }
            else
            {
                texture = sprites.Get(AssetId.Stone).GetTexture();
            }

            Raylib.DrawTexturePro(
                texture,
                new Rectangle(0, 0, texture.Width, texture.Height),
                new Rectangle(block.Position.X * GameConstants.PixelsPerUnit, block.Position.Y * GameConstants.PixelsPerUnit, texture.Width, texture.Height),
                Vector2.Zero,
                0,
                Color.White
            );
        }
    }

    private static void UpdateInput(SharedInputState input)
    {
        KeyState keys = KeyState.None;

        if (Raylib.IsKeyDown(KeyboardKey.Left))
            keys |= KeyState.Left;

        if (Raylib.IsKeyDown(KeyboardKey.Right))
            keys |= KeyState.Right;

        if (Raylib.IsKeyDown(KeyboardKey.Up))
            keys |= KeyState.Up;

        if (Raylib.IsMouseButtonDown(MouseButton.Left))
            keys |= KeyState.MouseLeft;

        Vector2 mouseScreen = Raylib.GetMousePosition();
        Vector2 pointer = mouseScreen / GameConstants.PixelsPerUnit;

        input.Write(keys, pointer);
    }
}
