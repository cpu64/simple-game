using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Client.UI.Rendering;
using Client.UI.Widgets;
using Raylib_cs;

public static class GameWindow
{
    public static WidgetContainer hudRoot = null;

    public static void Run(LocalServer server, SharedInputState input, RenderWorldUpdater renderWorldUpdater, Guid playerId)
    {
        Raylib.InitWindow(800, 600, "Terraria Prototype");

        var sprites = new SpriteFlyweight();

        Raylib.SetTargetFPS(GameConstants.TargetFrameRate);

        var spriteRenderer = new SpriteRenderer();
        var primitiveRenderer = new PrimitiveRenderer();
        IRenderer currentRenderer = primitiveRenderer;

        var healthBar = new PlayerHealthBar(new Rectangle(16, 16, 220, 26), currentRenderer, () => server.GetLocalPlayer(playerId));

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

        var hotbar = new Hotbar(new Rectangle(264, 536, 0, 48), currentRenderer);
        hotbar.AddSlot("Pickaxe", "Pickaxe");
        hotbar.AddSlot("Sword", "Sword");
        hotbar.AddSlot("Platforms", "Platforms");
        hotbar.AddSlot("Ropes", "Ropes");
        hotbar.AddSlot("Gem", "Gem");

        hudRoot = new WidgetContainer(new Rectangle(0, 0, 800, 600), currentRenderer); // Client
        hudRoot.Add(statusPanel);
        hudRoot.Add(hotbar);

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
                    }

                    if (Raylib.IsKeyPressed(KeyboardKey.F2))
                        statusPanel.IsVisible = !statusPanel.IsVisible;

                    if (Raylib.IsKeyPressed(KeyboardKey.Tab))
                        hotbar.IsVisible = !hotbar.IsVisible;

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

                    RenderBlocks(world);

                    RenderEntities(world, sprites);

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
            server.Stop();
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

    private static void RenderBlocks(RenderWorld world)
    {
        foreach (Block block in world.Blocks)
        {
            Raylib.DrawRectangle(
                (int)Math.Round(block.Position.X * GameConstants.PixelsPerUnit),
                (int)Math.Round(block.Position.Y * GameConstants.PixelsPerUnit),
                (int)Math.Round(GameConstants.PixelsPerUnit),
                (int)Math.Round(GameConstants.PixelsPerUnit),
                Color.Green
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
