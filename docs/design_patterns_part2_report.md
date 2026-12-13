# Template Method

Abiejuose HUD piešimo režimuose reikia vienodai tikrinti ribas, skaičiuoti apkarpytas sritis ir lygiuoti tekstą, o skirtis turi tik konkretūs piešimo veiksmai. Abstrakti klasė `RendererBase` fiksuoja bendrą algoritmą metoduose `DrawSurface`, `DrawClippedSurface` ir `DrawText`, o `PrimitiveRenderer` ir `SpriteRenderer` įgyvendina jos abstrakčius žingsnius (`SpriteRenderer` taip pat perrašo virtualius metodus `TryRenderAsset`, `TryRenderClippedAsset`, `RenderClipEdgeAccent`, `RenderTextShadow` ir savybę `TextHorizontalPadding`).

Failas: Client/UI/Rendering/RendererBase.cs
```csharp
public abstract class RendererBase : IRenderer
{
    protected virtual float TextHorizontalPadding => 2.0f;

    protected virtual int MeasureTextWidth(string text, int fontSize) => Raylib.MeasureText(text, fontSize);

    public void DrawSurface(Rectangle bounds, VisualKey key)
    {
        if (!(bounds.Width > 0 && bounds.Height > 0))
        {
            return;
        }

        if (TryRenderAsset(bounds, key))
        {
            return;
        }

        RenderSurfaceFallback(bounds, key);
    }

    public void DrawClippedSurface(Rectangle bounds, VisualKey key, float ratio, ClipAxis axis)
    {
        if (!(bounds.Width > 0 && bounds.Height > 0))
        {
            return;
        }

        float clampedRatio = Math.Clamp(ratio, 0.0f, 1.0f);
        if (!(clampedRatio > 0.0f))
        {
            return;
        }

        Rectangle clipped = axis switch
        {
            ClipAxis.Horizontal => new Rectangle(bounds.X, bounds.Y, bounds.Width * clampedRatio, bounds.Height),
            ClipAxis.Vertical => key.Role == VisualRole.OverlayShade
                ? new Rectangle(bounds.X, bounds.Y, bounds.Width, bounds.Height * clampedRatio)
                : new Rectangle(bounds.X, bounds.Y + bounds.Height * (1.0f - clampedRatio), bounds.Width, bounds.Height * clampedRatio),
            _ => bounds,
        };

        if (!(clipped.Width > 0 && clipped.Height > 0))
        {
            return;
        }

        if (TryRenderClippedAsset(bounds, clipped, key))
        {
            return;
        }

        RenderClippedFill(clipped, key);
        RenderClipEdgeAccent(clipped, key, axis);
    }

    public void DrawText(Rectangle bounds, string text, TextAlign align, TextSize size)
    {
        if (string.IsNullOrEmpty(text) || !(bounds.Width > 0 && bounds.Height > 0))
        {
            return;
        }

        int fontSize = (int)size;
        int textWidth = MeasureTextWidth(text, fontSize);
        float padding = TextHorizontalPadding;

        float x = align switch
        {
            TextAlign.Left => bounds.X + padding,
            TextAlign.Center => bounds.X + (bounds.Width - textWidth) * 0.5f,
            TextAlign.Right => bounds.X + bounds.Width - textWidth - padding,
            _ => bounds.X,
        };
        float y = bounds.Y + (bounds.Height - fontSize) * 0.5f;

        int ix = (int)Math.Round(x);
        int iy = (int)Math.Round(y);
        RenderTextShadow(text, ix, iy, fontSize);
        RenderTextForeground(text, ix, iy, fontSize);
    }

    protected virtual bool TryRenderAsset(Rectangle bounds, VisualKey key) => false;

    protected abstract void RenderSurfaceFallback(Rectangle bounds, VisualKey key);

    protected virtual bool TryRenderClippedAsset(Rectangle bounds, Rectangle clipped, VisualKey key) => false;

    protected abstract void RenderClippedFill(Rectangle clipped, VisualKey key);

    protected virtual void RenderClipEdgeAccent(Rectangle clipped, VisualKey key, ClipAxis axis) { }

    protected virtual void RenderTextShadow(string text, int x, int y, int fontSize) { }

    protected abstract void RenderTextForeground(string text, int x, int y, int fontSize);
}
```

Failas: Client/UI/Rendering/PrimitiveRenderer.cs
```csharp
public sealed class PrimitiveRenderer : RendererBase
{
    private static readonly Color SurfaceFillColor = new(35, 35, 40, 255);
    private static readonly Color SurfaceWireColor = new(160, 160, 170, 255);
    private static readonly Color DefaultTextColor = Color.White;
    // ...

    protected override void RenderSurfaceFallback(Rectangle bounds, VisualKey key)
    {
        switch (key.Role)
        {
            case VisualRole.Surface:
                Raylib.DrawRectangleRec(bounds, SurfaceFillColor);
                Raylib.DrawRectangleLinesEx(bounds, 1.0f, SurfaceWireColor);
                break;

            case VisualRole.SurfaceHighlight:
                Raylib.DrawRectangleRec(bounds, HighlightFillColor);
                Raylib.DrawRectangleLinesEx(bounds, 2.0f, HighlightWireColor);
                break;

            // ...

            case VisualRole.Graphic:
                Raylib.DrawRectangleRec(bounds, GraphicFillColor);
                Raylib.DrawRectangleLinesEx(bounds, 1.0f, GraphicWireColor);
                // ...
                break;
        }
    }

    protected override void RenderClippedFill(Rectangle clipped, VisualKey key) => RenderSurfaceFallback(clipped, key);

    protected override void RenderTextForeground(string text, int x, int y, int fontSize) => Raylib.DrawText(text, x, y, fontSize, DefaultTextColor);
}
```

Failas: Client/UI/Rendering/SpriteRenderer.cs
```csharp
public sealed class SpriteRenderer : RendererBase, IDisposable
{
    private readonly Dictionary<string, Texture2D> _textures = new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<string> _missingAssets = new(StringComparer.OrdinalIgnoreCase);

    protected override float TextHorizontalPadding => 4.0f;

    protected override bool TryRenderAsset(Rectangle bounds, VisualKey key)
    {
        if (!TryGetTexture(key.AssetId, out Texture2D texture))
        {
            return false;
        }

        DrawLoadedTexture(texture, bounds);
        return true;
    }

    protected override void RenderSurfaceFallback(Rectangle bounds, VisualKey key)
    {
        switch (key.Role)
        {
            case VisualRole.Surface:
                DrawSurfaceStyled(bounds);
                break;

            case VisualRole.SurfaceHighlight:
                DrawSurfaceHighlightStyled(bounds);
                break;

            // ...

            case VisualRole.Graphic:
                DrawGraphicStyled(bounds, key.AssetId);
                break;
        }
    }

    protected override bool TryRenderClippedAsset(Rectangle bounds, Rectangle clipped, VisualKey key)
    {
        if (!TryGetTexture(key.AssetId, out Texture2D texture))
        {
            return false;
        }

        DrawClippedTexture(texture, bounds, clipped);
        return true;
    }

    protected override void RenderClippedFill(Rectangle clipped, VisualKey key)
    {
        switch (key.Role)
        {
            case VisualRole.FillDanger:
                // ...
                break;

            // ...

            default:
                RenderSurfaceFallback(clipped, key);
                break;
        }
    }

    protected override void RenderClipEdgeAccent(Rectangle clipped, VisualKey key, ClipAxis axis)
    {
        switch (key.Role)
        {
            case VisualRole.FillDanger:
                if (axis == ClipAxis.Horizontal && clipped.Width >= 2)
                {
                    int edgeX = (int)(clipped.X + clipped.Width - 1);
                    Raylib.DrawLine(edgeX, (int)clipped.Y, edgeX, (int)(clipped.Y + clipped.Height), new Color(255, 210, 225, 230));
                }
                break;

            // ...
        }
    }

    protected override void RenderTextShadow(string text, int x, int y, int fontSize) =>
        Raylib.DrawText(text, x + 1, y + 1, fontSize, new Color(15, 15, 20, 230));

    protected override void RenderTextForeground(string text, int x, int y, int fontSize) =>
        Raylib.DrawText(text, x, y, fontSize, new Color(245, 245, 250, 255));

    // ...
}
```

# Iterator

Žaidime tenka nuosekliai apeiti tris skirtingas duomenų struktūras neatskleidžiant jų vidinės sandaros: filtruojamą pasaulio objektų sąrašą `List<Entity>`, vienkryptę komandų apdorotojų grandinę `CommandHandler` ir filtravimo išraiškų medį `Expression`. Kiekvienai struktūrai rankiniu būdu įgyvendinta `IEnumerator<T>` sąsaja (`EntityIterator`, `CommandHandlerIterator`, `ExpressionIterator`), kurią klientai naudoja metoduose `LocalServer.GetEntities`, `CommandFactory.GetHelp` ir `EntityFilterInterpreter.Parse` per `MoveNext()` ir `Current`, LINQ arba `foreach`.

Failas: Shared/EntityIterator.cs
```csharp
public class EntityIterator : IEnumerator<Entity>
{
    private readonly List<Entity> entities;
    private readonly EntityFilter filter;

    private int position = -1;
    private Entity? current;

    public EntityIterator(List<Entity> entities, EntityFilter filter)
    {
        this.entities = entities;
        this.filter = filter ?? throw new ArgumentNullException(nameof(filter));
    }

    public Entity Current
    {
        get
        {
            if (current == null)
                throw new InvalidOperationException("Iterator is not positioned on an entity.");

            return current;
        }
    }

    object IEnumerator.Current => Current;

    public bool MoveNext()
    {
        while (++position < entities.Count)
        {
            Entity entity = entities[position];

            if (filter.Matches(entity))
            {
                current = entity;
                return true;
            }
        }

        current = null;
        return false;
    }

    public void Reset()
    {
        position = -1;
        current = null;
    }

    public void Dispose() { }
}
```

Failas: Shared/World.cs
```csharp
public class World : IBinarySerializable
{
    public List<Entity> Entities { get; }
    // ...

    public IEnumerator<Entity> GetIterator(EntityFilter filter)
    {
        if (filter == null)
            throw new ArgumentNullException(nameof(filter));

        return new EntityIterator(Entities, filter);
    }

    // ...
}
```

Failas: Client/LocalServer.cs
```csharp
public class LocalServer
{
    // ...

    public List<Entity> GetEntities(EntityFilter filter)
    {
        if (filter == null)
            throw new ArgumentNullException(nameof(filter));

        lock (worldLock)
        {
            List<Entity> entities = new List<Entity>();

            using (IEnumerator<Entity> iterator = world.GetIterator(filter))
            {
                while (iterator.MoveNext())
                {
                    entities.Add(iterator.Current.Copy());
                }
            }

            return entities;
        }
    }

    // ...
}
```

Failas: Shared/Console/Commands/CommandHandlerIterator.cs
```csharp
public class CommandHandlerIterator : IEnumerator<CommandHandler>
{
    private readonly CommandHandler first;
    private CommandHandler? current;
    private CommandHandler? next;

    public CommandHandlerIterator(CommandHandler first)
    {
        this.first = first ?? throw new ArgumentNullException(nameof(first));
        next = this.first;
    }

    public CommandHandler Current
    {
        get
        {
            if (current == null)
                throw new InvalidOperationException("Iterator is not positioned on a handler.");

            return current;
        }
    }

    object IEnumerator.Current => Current;

    public bool MoveNext()
    {
        if (next == null)
        {
            current = null;
            return false;
        }

        current = next;
        next = next.NextHandler;

        return true;
    }

    public void Reset()
    {
        current = null;
        next = first;
    }

    public void Dispose() { }
}
```

Failas: Shared/Console/Commands/CommandHandler.cs
```csharp
public abstract class CommandHandler : IEnumerable<CommandHandler>
{
    protected CommandHandler? Next;

    internal CommandHandler? NextHandler => Next;

    public abstract string CommandName { get; }
    public abstract string Description { get; }

    public CommandHandler SetNext(CommandHandler next)
    {
        Next = next;
        return Next;
    }

    // ...

    public IEnumerator<CommandHandler> GetEnumerator()
    {
        return new CommandHandlerIterator(this);
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
```

Failas: Shared/Console/CommandFactory.cs
```csharp
public abstract class CommandFactory
{
    private readonly CommandHandler _firstHandler;
    // ...

    public string GetHelp()
    {
        return string.Join(Environment.NewLine, _firstHandler.Select(handler => $"  {handler.CommandName, -16} - {handler.Description}"));
    }
}
```

Failas: Shared/Console/Interpreter/ExpressionIterator.cs
```csharp
public sealed class ExpressionIterator : IEnumerator<Expression>
{
    private readonly Stack<Expression> _stack = new Stack<Expression>();

    private readonly Expression _root;

    private Expression? _current;

    public Expression Current
    {
        get
        {
            if (_current == null)
                throw new InvalidOperationException("Iterator is not positioned on an expression.");

            return _current;
        }
    }

    object IEnumerator.Current => Current;

    public ExpressionIterator(Expression root)
    {
        _root = root ?? throw new ArgumentNullException(nameof(root));

        _stack.Push(_root);
    }

    public bool MoveNext()
    {
        if (_stack.Count == 0)
        {
            _current = null;
            return false;
        }

        _current = _stack.Pop();

        List<Expression> children = new List<Expression>(_current.GetChildren());

        for (int i = children.Count - 1; i >= 0; i--)
        {
            _stack.Push(children[i]);
        }

        return true;
    }

    public void Reset()
    {
        _stack.Clear();
        _stack.Push(_root);
        _current = null;
    }

    public void Dispose() { }
}
```

Failas: Shared/Console/Interpreter/Expressions/Expression.cs
```csharp
public abstract class Expression : IEnumerable<Expression>
{
    public abstract EntityFilter Interpret();

    public abstract IEnumerable<Expression> GetChildren();

    public IEnumerator<Expression> GetEnumerator()
    {
        return new ExpressionIterator(this);
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
```

Failas: Shared/Console/Interpreter/EntityFilterInterpreter.cs
```csharp
public static class EntityFilterInterpreter
{
    public static EntityFilter Parse(string input)
    {
        // ...
        Expression expression = parser.Parse();

        Logger.Instance.Trace($"Parsed expression: {expression}").Write();

        Logger.Instance.Trace("Expression tree traversal:").Write();

        foreach (Expression node in expression)
        {
            Logger.Instance.Trace(node.GetType().Name + ": " + node).Write();
        }

        return expression.Interpret();
    }
}
```

# Flyweight

Pasaulyje vienu metu piešiama daug to paties tipo blokų, žaidėjų ir mobų, todėl kiekvienam objektui laikyti atskirą GPU tekstūrą būtų neefektyvu atminties požiūriu. Klasė `SpriteFlyweight` žodyne `textures` talpina bendrai naudojamus `ITexture` objektus pagal `AssetId`, o piešimo metu `RenderSprite.Render` ir `GameWindow.RenderBlocks` gauna bendrą tekstūrą ir pritaiko kiekvienam objektui unikalias koordinates (o veikėjams – ir kryptį `FacingDirection`).

Failas: Client/Render/SpriteFlyweight.cs
```csharp
public class SpriteFlyweight : IDisposable
{
    private readonly Dictionary<AssetId, ITexture> textures = new();

    private readonly TextureLoader loader;
    private readonly Texture2D placeholder;

    private bool disposed;

    public SpriteFlyweight()
    {
        loader = new TextureLoader();
        placeholder = Raylib.LoadTexture("Assets/placeholder.png");
        // ...
    }

    public ITexture Get(AssetId asset)
    {
        ObjectDisposedException.ThrowIf(disposed, this);

        if (textures.TryGetValue(asset, out ITexture? proxy))
            return proxy;

        proxy = new TextureProxy(loader, asset, placeholder);

        textures.Add(asset, proxy);

        return proxy;
    }

    public void Dispose()
    {
        if (disposed)
            return;

        loader.Dispose();

        foreach (ITexture proxy in textures.Values)
        {
            proxy.Dispose();
        }

        textures.Clear();
        Raylib.UnloadTexture(placeholder);
        disposed = true;
    }
}
```

Failas: Client/Render/AssetRegistry.cs
```csharp
public enum AssetId
{
    Player,
    Bat,
    // ...
    Slime,
    Grass,
    Stone,
}

public static class AssetRegistry
{
    public static string GetPath(AssetId asset)
    {
        return asset switch
        {
            AssetId.Player => "Assets/player.png",
            AssetId.Slime => "Assets/slime.png",
            AssetId.Grass => "Assets/grass.png",
            AssetId.Stone => "Assets/stone.png",
            // ...
            _ => throw new ArgumentOutOfRangeException(nameof(asset)),
        };
    }

    public static AssetId GetAssetId(Entity entity)
    {
        return entity switch
        {
            Player => AssetId.Player,
            Slime => AssetId.Slime,
            // ...
            _ => throw new ArgumentOutOfRangeException(nameof(entity)),
        };
    }
}
```

Failas: Client/Render/Entities/RenderSprite.cs
```csharp
public class RenderSprite : RenderEntity
{
    private readonly AssetId AssetId;
    private readonly Vector2 size;

    // 1 = right, -1 = left.
    public int FacingDirection { get; set; } = 1;

    public RenderSprite(Vector2 previousPosition, Vector2 currentPosition, Vector2 size, AssetId assetId)
        : base(previousPosition, currentPosition)
    {
        this.size = size;
        this.AssetId = assetId;
    }

    public override void Render(float alpha, SpriteFlyweight sprites)
    {
        Vector2 position = Vector2.Lerp(PreviousPosition, CurrentPosition, alpha);

        Texture2D texture = sprites.Get(AssetId).GetTexture();

        // Flip horizontally when facing left.
        float sourceWidth = texture.Width * FacingDirection;

        Raylib.DrawTexturePro(
            texture,
            new Rectangle(FacingDirection == 1 ? 0 : texture.Width, 0, sourceWidth, texture.Height),
            new Rectangle(position.X * GameConstants.PixelsPerUnit, position.Y * GameConstants.PixelsPerUnit, texture.Width, texture.Height),
            new Vector2(texture.Width / 2f, texture.Height / 2f),
            0,
            Color.White
        );
    }
}
```

Failas: Client/GameWindow.cs
```csharp
public static class GameWindow
{
    // ...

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
}
```

# Composite

Žaidimo sąsaja sudaryta iš trijų lygių medžio (`hudRoot` -> `statusPanel` ir `hotbar` -> lapų valdikliai `PlayerHealthBar`, `ProgressBar`, `ItemSlot`), kurį reikia vienodai piešti, slėpti (`F2`, `Tab`) ir keisti jo atvaizdavimo režimą paspaudus `F1`. Bendra abstrakti klasė `Widget` apibrėžia operacijas `Draw`, `SetRenderer` ir `IsVisible`, o vaikų valdymo metodai `Add` bei `Remove` yra tik klasėje `WidgetContainer`, todėl `GameWindow` vienu kvietimu `hudRoot.Draw()` arba `hudRoot.SetRenderer(currentRenderer)` apdoroja visą HUD medį.

Failas: Client/UI/Widgets/Widget.cs
```csharp
public abstract class Widget : IHudTarget
{
    private volatile bool _isVisible = true;

    public Rectangle Bounds { get; set; }
    public IRenderer Renderer { get; private set; }
    public bool IsVisible
    {
        get => _isVisible;
        set => _isVisible = value;
    }

    protected Widget(Rectangle bounds, IRenderer renderer)
    {
        ArgumentNullException.ThrowIfNull(renderer);
        Bounds = bounds;
        Renderer = renderer;
    }

    public virtual void SetRenderer(IRenderer newRenderer)
    {
        ArgumentNullException.ThrowIfNull(newRenderer);
        Renderer = newRenderer;
    }

    public void Draw()
    {
        if (!IsVisible)
        {
            return;
        }

        Render();
    }

    protected abstract void Render();
}
```

Failas: Client/UI/Widgets/WidgetContainer.cs
```csharp
public class WidgetContainer : Widget
{
    private readonly List<Widget> _children = new();

    public IReadOnlyList<Widget> Children => _children;

    public WidgetContainer(Rectangle bounds, IRenderer renderer)
        : base(bounds, renderer) { }

    public virtual void Add(Widget child)
    {
        ArgumentNullException.ThrowIfNull(child);
        // ...

        if (!ReferenceEquals(child.Renderer, Renderer))
        {
            child.SetRenderer(Renderer);
        }

        _children.Add(child);
    }

    public virtual bool Remove(Widget child)
    {
        if (child is null)
        {
            return false;
        }

        return _children.Remove(child);
    }

    public override void SetRenderer(IRenderer newRenderer)
    {
        base.SetRenderer(newRenderer);
        foreach (Widget child in _children)
        {
            child.SetRenderer(newRenderer);
        }
    }

    protected override void Render()
    {
        foreach (Widget child in _children)
        {
            child.Draw();
        }
    }
}
```

Failas: Client/UI/Widgets/Hotbar.cs
```csharp
public class Hotbar : WidgetContainer
{
    private int _nextSlotIndex = 1;

    public float SlotSize { get; }
    public float SlotGap { get; }
    public IReadOnlyList<ItemSlot> Slots => Children.OfType<ItemSlot>().ToList();
    public int SelectedIndex { get; private set; } = -1;

    public Hotbar(Rectangle bounds, IRenderer renderer, float slotSize = 48.0f, float slotGap = 8.0f)
        : base(bounds, renderer)
    {
        // ...
        SlotSize = slotSize;
        SlotGap = slotGap;
    }

    public ItemSlot AddSlot(string itemName, string assetId)
    {
        var slot = new ItemSlot(new Rectangle(Bounds.X, Bounds.Y, SlotSize, SlotSize), Renderer, _nextSlotIndex++, itemName, assetId);
        Add(slot);
        return slot;
    }

    public override void Add(Widget child)
    {
        ArgumentNullException.ThrowIfNull(child);
        if (child is not ItemSlot slot)
        {
            throw new ArgumentException("Hotbar only accepts ItemSlot children.", nameof(child));
        }

        int countBefore = Children.Count;
        base.Add(child);
        if (Children.Count == countBefore)
        {
            return;
        }

        Relayout();
        // ...
    }

    public override bool Remove(Widget child)
    {
        if (!base.Remove(child))
        {
            return false;
        }

        Relayout();
        // ...
        return true;
    }

    // ...
}
```

Failas: Client/UI/Widgets/ItemSlot.cs
```csharp
public class ItemSlot : Widget
{
    public int SlotIndex { get; }
    public string ItemName { get; set; }
    public string AssetId { get; set; }
    public bool IsSelected { get; set; }

    // ...

    protected override void Render()
    {
        if (Bounds.Width <= 0 || Bounds.Height <= 0)
        {
            return;
        }

        VisualRole frameRole = IsSelected ? VisualRole.SurfaceHighlight : VisualRole.Surface;
        Renderer.DrawSurface(Bounds, new VisualKey(frameRole));
        // ...
    }
}
```

Failas: Client/UI/Widgets/ProgressBar.cs
```csharp
public class ProgressBar : Widget
{
    public float Value { get; set; }
    public float MaxValue { get; set; }
    public VisualKey BackgroundKey { get; set; }
    public VisualKey FillKey { get; set; }
    public ClipAxis Axis { get; set; }

    public float FillRatio => (MaxValue > 0.0f && !float.IsNaN(Value) && !float.IsInfinity(Value)) ? Math.Clamp(Value / MaxValue, 0.0f, 1.0f) : 0.0f;

    // ...

    protected void RenderBar(Rectangle barBounds)
    {
        if (barBounds.Width <= 0 || barBounds.Height <= 0)
        {
            return;
        }

        Renderer.DrawSurface(barBounds, BackgroundKey);
        float ratio = FillRatio;
        if (ratio > 0.0f)
        {
            Renderer.DrawClippedSurface(barBounds, FillKey, ratio, Axis);
        }
    }

    protected override void Render()
    {
        RenderBar(Bounds);
    }
}
```

Failas: Client/UI/Widgets/PlayerHealthBar.cs
```csharp
public class PlayerHealthBar : ProgressBar
{
    public Func<Player?> PlayerSupplier { get; }
    public float WarningThresholdRatio { get; set; } = 0.25f;

    // ...

    protected override void Render()
    {
        Player? player = null;
        try
        {
            player = PlayerSupplier?.Invoke();
        }
        catch
        {
            player = null;
        }

        // ...
        Renderer.DrawSurface(iconBounds, new VisualKey(VisualRole.Graphic, "Heart"));

        if (barBounds.Width > 0)
        {
            Renderer.DrawSurface(barBounds, BackgroundKey);
            if (ratio > 0.0f)
            {
                Renderer.DrawClippedSurface(barBounds, FillKey, ratio, Axis);
            }

            // ...
            Rectangle textBounds = barBounds;
            string text = $"HP: {(int)Value}/{(int)MaxValue}";
            Renderer.DrawText(textBounds, text, TextAlign.Center, TextSize.Small);
        }
    }
}
```

Failas: Client/GameWindow.cs
```csharp
public static class GameWindow
{
    public static void Run(IGameMediator mediator, SharedInputState input, RenderWorldUpdater renderWorldUpdater)
    {
        // ...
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

        var hudRoot = new WidgetContainer(new Rectangle(0, 0, 1280, 960), currentRenderer);
        hudRoot.Add(statusPanel);
        hudRoot.Add(hotbar);
        mediator.RegisterHud(hudRoot);

        // ...
        while (!Raylib.WindowShouldClose())
        {
            // ...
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

            // ...
            hudRoot.Draw();
        }
    }
}
```

# State

Priešo `Slime` elgesys priklauso nuo to, ar jis laukia šuolio laikmačio, klajoja be taikinio, ar atlieka silpną arba įprastą šuolį link žaidėjo, todėl visų sąlygų laikymas viename metode apsunkintų kodo priežiūrą. Būsenų perėjimai ir veiksmai iškelti į penkias `ISlimeState` realizacijas (`SlimeIdleState`, `SlimeWaitingState`, `SlimeWanderState`, `SlimeWeakJumpState`, `SlimeNormalJumpState`), o `SlimeJumpStrategy.UpdateMovement` kiekvienu simuliacijos žingsniu per `GetNextState`, `OnEnter` ir `Update` atnaujina `Slime.CurrentState`.

Failas: Shared/Entities/Mobs/Strategies/SlimeStates/ISlimeState.cs
```csharp
public interface ISlimeState : IBinarySerializable
{
    ISlimeState GetNextState(Slime slime, World world);
    void OnEnter(Slime slime, Player? target);
    void Update(Slime slime, World world, Player? target);
}
```

Failas: Shared/Entities/Mobs/Strategies/SlimeStates/SlimeIdleState.cs
```csharp
public class SlimeIdleState : ISlimeState
{
    public ISlimeState GetNextState(Slime slime, World world)
    {
        if (slime.JumpTimer > 0)
            return new SlimeWaitingState();

        bool isGrounded = CollisionService.IsGrounded(slime.Position, slime.CollisionSize, world.Blocks);

        if (!isGrounded)
            return this;

        Player? target = AiSystem.FindNearestPlayer(world, slime.Position, Slime.DetectionRange);

        if (target == null)
            return new SlimeWanderState();

        Vector2 offset = target.Position - slime.Position;

        float direction = offset.X >= 0.0f ? 1.0f : -1.0f;
        float horizontalDistance = MathF.Abs(offset.X);

        bool obstacleAhead = AiSystem.IsObstacleAhead(slime.Position, slime.CollisionSize, direction, world.Blocks);

        if (!obstacleAhead && horizontalDistance < 3.5f && offset.Y >= -0.5f)
            return new SlimeWeakJumpState();

        return new SlimeNormalJumpState();
    }

    public void OnEnter(Slime slime, Player? target) { }

    public void Update(Slime slime, World world, Player? target) { }

    // ...
}
```

Failas: Shared/Entities/Mobs/Strategies/SlimeStates/SlimeWaitingState.cs
```csharp
public class SlimeWaitingState : ISlimeState
{
    public ISlimeState GetNextState(Slime slime, World world)
    {
        if (slime.JumpTimer <= 0)
            return new SlimeIdleState();

        return this;
    }

    public void OnEnter(Slime slime, Player? target) { }

    public void Update(Slime slime, World world, Player? target)
    {
        if (slime.JumpTimer > 0)
            slime.JumpTimer--;
    }

    // ...
}
```

Failas: Shared/Entities/Mobs/Strategies/SlimeStates/SlimeWanderState.cs
```csharp
public class SlimeWanderState : ISlimeState
{
    public ISlimeState GetNextState(Slime slime, World world)
    {
        if (slime.JumpTimer > 0)
            return new SlimeWaitingState();

        bool isGrounded = CollisionService.IsGrounded(slime.Position, slime.CollisionSize, world.Blocks);

        if (!isGrounded)
            return this;

        Player? target = AiSystem.FindNearestPlayer(world, slime.Position, Slime.DetectionRange);

        if (target == null)
            return this;

        Vector2 offset = target.Position - slime.Position;

        float direction = offset.X >= 0.0f ? 1.0f : -1.0f;
        float horizontalDistance = MathF.Abs(offset.X);

        bool obstacleAhead = AiSystem.IsObstacleAhead(slime.Position, slime.CollisionSize, direction, world.Blocks);

        if (!obstacleAhead && horizontalDistance < 3.5f && offset.Y >= -0.5f)
            return new SlimeWeakJumpState();

        return new SlimeNormalJumpState();
    }

    public void OnEnter(Slime slime, Player? target)
    {
        float facingDirection = slime.Rotation >= 0.0f && slime.Rotation < MathF.PI ? 1.0f : -1.0f;
        slime.Velocity = new Vector2(facingDirection * 2.0f, -4.5f);
        slime.JumpTimer = Slime.JumpIntervalTicks;
    }

    public void Update(Slime slime, World world, Player? target) { }

    // ...
}
```

Failas: Shared/Entities/Mobs/Strategies/SlimeStates/SlimeWeakJumpState.cs
```csharp
public class SlimeWeakJumpState : ISlimeState
{
    public ISlimeState GetNextState(Slime slime, World world)
    {
        return new SlimeIdleState();
    }

    public void OnEnter(Slime slime, Player? target)
    {
        float direction = target != null && target.Position.X >= slime.Position.X ? 1.0f : -1.0f;
        slime.Velocity = new Vector2(Slime.WeakJumpVelocity.X * direction, Slime.WeakJumpVelocity.Y);
        slime.JumpTimer = Slime.JumpIntervalTicks;
    }

    public void Update(Slime slime, World world, Player? target) { }

    // ...
}
```

Failas: Shared/Entities/Mobs/Strategies/SlimeStates/SlimeNormalJumpState.cs
```csharp
public class SlimeNormalJumpState : ISlimeState
{
    public ISlimeState GetNextState(Slime slime, World world)
    {
        return new SlimeIdleState();
    }

    public void OnEnter(Slime slime, Player? target)
    {
        float direction = target != null && target.Position.X >= slime.Position.X ? 1.0f : -1.0f;
        slime.Velocity = new Vector2(Slime.JumpVelocity.X * direction, Slime.JumpVelocity.Y);
        slime.JumpTimer = Slime.JumpIntervalTicks;
    }

    public void Update(Slime slime, World world, Player? target) { }

    // ...
}
```

Failas: Shared/Entities/Mobs/Slime.cs
```csharp
public class Slime : Mob, IBinarySerializable, ICollidable, IDamaging, IGravityAffected
{
    public long JumpTimer { get; set; }
    public ISlimeState CurrentState { get; set; }
    // ...

    public Slime(
        EntityId id,
        Vector2 position,
        long jumpTimer = 0,
        // ...
        ISlimeState? currentState = null
    )
        : base(id, position, rotation, maxHealth, health, hitBox, invincibleUntil, velocity)
    {
        JumpTimer = jumpTimer;
        CurrentState = currentState ?? new SlimeIdleState();
        // ...
        MovementStrategy = new SlimeJumpStrategy();
    }

    // ...
}
```

Failas: Shared/Entities/Mobs/Strategies/SlimeJumpStrategy.cs
```csharp
public class SlimeJumpStrategy : IMobMovementStrategy
{
    public void UpdateMovement(Mob mob, World world)
    {
        if (mob is not Slime slime)
            return;

        Player? target = AiSystem.FindNearestPlayer(world, slime.Position, Slime.DetectionRange);

        // Update facing direction.
        if (target != null)
        {
            Vector2 offset = target.Position - slime.Position;

            if (offset.X != 0.0f)
                slime.Rotation = offset.X >= 0.0f ? 0.0f : MathF.PI;
        }

        // Get next state.
        ISlimeState previousState = slime.CurrentState;
        ISlimeState nextState = previousState.GetNextState(slime, world);

        slime.CurrentState = nextState;

        if (previousState.GetType() != nextState.GetType())
            nextState.OnEnter(slime, target);

        nextState.Update(slime, world, target);
    }
}
```

# Proxy

Tekstūrų nuskaitymas iš disko tiesiogiai pagrindinėje piešimo gijoje stabdytų žaidimo kadrus, todėl reikalingas atidėtas ir asinchroninis jų įkėlimas. Klasė `TextureProxy` įgyvendina tą pačią `ITexture` sąsają kaip `RealTexture`, fone užsako paveikslėlio krovimą per `TextureLoader` ir metode `GetTexture()` grąžina pakaitinę tekstūrą (`placeholder`), kol vaizdas paruošiamas įkelti į GPU sukuriant `RealTexture`.

Failas: Client/Render/Textures/ITexture.cs
```csharp
public interface ITexture : IDisposable
{
    AssetId AssetId { get; }

    bool IsLoadedSuccessfully { get; }

    Texture2D GetTexture();
}
```

Failas: Client/Render/Textures/RealTexture.cs
```csharp
public sealed class RealTexture : ITexture
{
    public AssetId AssetId { get; }

    public bool IsLoadedSuccessfully => !disposed && Raylib.IsTextureValid(texture);

    private Texture2D texture;
    private bool disposed;

    public RealTexture(AssetId assetId, Image image)
    {
        AssetId = assetId;
        texture = Raylib.LoadTextureFromImage(image);
        if (!Raylib.IsTextureValid(texture))
            throw new InvalidOperationException("Failed to load GPU texture.");
    }

    // ...

    public Texture2D GetTexture()
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        return texture;
    }

    public void Dispose()
    {
        if (disposed)
            return;

        Raylib.UnloadTexture(texture);
        disposed = true;
    }
}
```

Failas: Client/Render/Textures/TextureProxy.cs
```csharp
public enum TextureLoadState
{
    Loading,
    ReadyForUpload,
    Loaded,
    Failed,
}

public sealed class TextureProxy : ITexture
{
    private const int LoadingFlag = 0;
    private const int ReadyFlag = 1;
    private const int FailedFlag = 2;

    public AssetId AssetId { get; }
    public bool IsLoadedSuccessfully => !disposed && State == TextureLoadState.Loaded;
    public TextureLoadState State { get; private set; }

    private readonly Texture2D placeholder;

    private RealTexture? realTexture;
    private Image image;

    private int imageLoaded = LoadingFlag;
    private bool disposed;

    public TextureProxy(TextureLoader loader, AssetId assetId, Texture2D placeholder)
    {
        AssetId = assetId;
        this.placeholder = placeholder;

        State = TextureLoadState.Loading;

        loader.Load(this, AssetRegistry.GetPath(assetId));
    }

    public Texture2D GetTexture()
    {
        ObjectDisposedException.ThrowIf(disposed, this);

        if (realTexture != null)
            return realTexture.GetTexture();

        int status = Volatile.Read(ref imageLoaded);

        if (status == FailedFlag)
        {
            State = TextureLoadState.Failed;
            return placeholder;
        }

        if (status != ReadyFlag)
            return placeholder;

        State = TextureLoadState.ReadyForUpload;

        try
        {
            realTexture = new RealTexture(AssetId, image);
            State = TextureLoadState.Loaded;
        }
        catch
        {
            State = TextureLoadState.Failed;
        }
        finally
        {
            Raylib.UnloadImage(image);
            Volatile.Write(ref imageLoaded, LoadingFlag);
        }

        return realTexture?.GetTexture() ?? placeholder;
    }

    public void SetImage(Image image)
    {
        this.image = image;

        Volatile.Write(ref imageLoaded, ReadyFlag);
    }

    public void SetFailed()
    {
        Volatile.Write(ref imageLoaded, FailedFlag);
    }

    public void Dispose()
    {
        // ...
        realTexture?.Dispose();
        disposed = true;
    }
}
```

Failas: Client/Render/Textures/TextureLoader.cs
```csharp
public class TextureLoader : IDisposable
{
    private readonly BlockingCollection<(TextureProxy Proxy, string Path)> requests = new();
    private readonly Thread worker;
    private bool disposed;

    public TextureLoader()
    {
        worker = new Thread(LoadLoop) { IsBackground = true, Name = "TextureLoader" };
        worker.Start();
    }

    public void Load(TextureProxy proxy, string path)
    {
        // ...
        requests.Add((proxy, path));
    }

    private void LoadLoop()
    {
        foreach (var request in requests.GetConsumingEnumerable())
        {
            try
            {
                Image image = Raylib.LoadImage(request.Path);

                if (!Raylib.IsImageValid(image))
                {
                    request.Proxy.SetFailed();
                    continue;
                }

                request.Proxy.SetImage(image);
            }
            catch
            {
                request.Proxy.SetFailed();
            }
        }
    }

    // ...
}
```

Failas: Client/Render/SpriteFlyweight.cs
```csharp
public class SpriteFlyweight : IDisposable
{
    // ...

    public ITexture Get(AssetId asset)
    {
        ObjectDisposedException.ThrowIf(disposed, this);

        if (textures.TryGetValue(asset, out ITexture? proxy))
            return proxy;

        proxy = new TextureProxy(loader, asset, placeholder);
        // proxy = new RealTexture(asset, AssetRegistry.GetPath(asset));

        textures.Add(asset, proxy);

        return proxy;
    }

    // ...
}
```

# Chain of Responsibility

Konsolės komandų apdorojimą reikia išskaidyti taip, kad kiekvienos komandos atpažinimas būtų atskiroje klasėje, o naujas komandas būtų galima pridėti nekeičiant bendro sąlygų bloko. Kiekvienas `CommandHandler` per `Handle()` ir `TryHandle()` patikrina įvestą eilutę ir, jei komanda jam nepriklauso, perduoda užklausą kitam grandinės nariui `Next`. Kliento pusėje `ClientCommandFactory` sujungia 8, o serverio pusėje `ServerCommandFactory` sujungia 7 apdorotojus į vieną grandinę.

Failas: Shared/Console/Commands/CommandHandler.cs
```csharp
public abstract class CommandHandler : IEnumerable<CommandHandler>
{
    protected CommandHandler? Next;

    internal CommandHandler? NextHandler => Next;

    public abstract string CommandName { get; }
    public abstract string Description { get; }

    public CommandHandler SetNext(CommandHandler next)
    {
        Next = next;
        return Next;
    }

    public CommandHandlerResult Handle(string input)
    {
        CommandHandlerResult result = TryHandle(input);

        if (result.Handled)
            return result;

        return Next?.Handle(input) ?? CommandHandlerResult.NotHandled();
    }

    protected abstract CommandHandlerResult TryHandle(string input);

    // ...
}
```

Failas: Shared/Console/CommandHandlerResult.cs
```csharp
public sealed class CommandHandlerResult
{
    public Command? Command { get; }
    public string? Error { get; }

    public bool Handled => Command != null || Error != null;

    private CommandHandlerResult(Command? command, string? error)
    {
        Command = command;
        Error = error;
    }

    public static CommandHandlerResult Success(Command command) => new(command, null);

    public static CommandHandlerResult Fail(string error) => new(null, error);

    public static CommandHandlerResult NotHandled() => new(null, null);
}
```

Failas: Shared/Console/CommandFactory.cs
```csharp
public abstract class CommandFactory
{
    private readonly CommandHandler _firstHandler;

    protected CommandFactory(CommandHandler firstHandler)
    {
        _firstHandler = firstHandler;
    }

    protected static CommandHandler CreateSharedHandlers(IGameMediator mediator)
    {
        CommandHandler shared = new SetLogLevelCommandHandler();

        shared
            .SetNext(new SetLogCategoryCommandHandler())
            .SetNext(new RemoveCommandHandler(mediator))
            .SetNext(new DumpEntitiesCommandHandler(mediator))
            .SetNext(new SaveWorldCommandHandler(mediator))
            .SetNext(new RestoreWorldCommandHandler(mediator));

        return shared;
    }

    public CommandHandlerResult Create(string input)
    {
        return _firstHandler.Handle(input);
    }

    // ...
}
```

Failas: Client/Console/ClientCommandFactory.cs
```csharp
public sealed class ClientCommandFactory : CommandFactory
{
    public ClientCommandFactory(IGameMediator mediator)
        : base(CreateHandlers(mediator)) { }

    private static CommandHandler CreateHandlers(IGameMediator mediator)
    {
        CommandHandler client = new ShowHUDCommandHandler(mediator);

        client.SetNext(new HideHUDCommandHandler(mediator)).SetNext(CreateSharedHandlers(mediator));

        return client;
    }
}
```

Failas: Server/Console/ServerCommandFactory.cs
```csharp
public sealed class ServerCommandFactory : CommandFactory
{
    public ServerCommandFactory(IGameMediator mediator, Action requestStop)
        : base(CreateHandlers(mediator, requestStop)) { }

    private static CommandHandler CreateHandlers(IGameMediator mediator, Action requestStop)
    {
        CommandHandler server = new StopServerCommandHandler(requestStop);

        server.SetNext(CreateSharedHandlers(mediator));

        return server;
    }
}
```

Failas: Shared/Console/Commands/SetLogLevelCommandHandler.cs
```csharp
public sealed class SetLogLevelCommandHandler : CommandHandler
{
    public override string CommandName => "set-log-level";

    // ...

    protected override CommandHandlerResult TryHandle(string input)
    {
        string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length == 0 || !parts[0].Equals(CommandName, StringComparison.OrdinalIgnoreCase))
        {
            return CommandHandlerResult.NotHandled();
        }

        // ...

        return CommandHandlerResult.Success(new SetLogLevelCommand(level));
    }
}
```

Failas: Shared/Console/Commands/SetLogCategoryCommandHandler.cs
```csharp
public sealed class SetLogCategoryCommandHandler : CommandHandler
{
    public override string CommandName => "set-log-category";

    // ...

    protected override CommandHandlerResult TryHandle(string input)
    {
        string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length == 0 || !parts[0].Equals(CommandName, StringComparison.OrdinalIgnoreCase))
        {
            return CommandHandlerResult.NotHandled();
        }

        // ...

        return CommandHandlerResult.Success(new SetLogCategoryCommand(category));
    }
}
```

Failas: Shared/Console/Commands/RemoveCommandHandler.cs
```csharp
public sealed class RemoveCommandHandler : CommandHandler
{
    private readonly IGameMediator _mediator;

    public override string CommandName => "remove";

    // ...

    protected override CommandHandlerResult TryHandle(string input)
    {
        string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length == 0 || !parts[0].Equals(CommandName, StringComparison.OrdinalIgnoreCase))
        {
            return CommandHandlerResult.NotHandled();
        }

        // ...
        EntityFilter filter = EntityFilterInterpreter.Parse(expression);
        return CommandHandlerResult.Success(new RemoveCommand(_mediator, filter));
    }
}
```

Failas: Shared/Console/Commands/DumpEntitiesCommandHandler.cs
```csharp
public sealed class DumpEntitiesCommandHandler : CommandHandler
{
    private readonly IGameMediator _mediator;

    public override string CommandName => "dump-entities";

    // ...

    protected override CommandHandlerResult TryHandle(string input)
    {
        string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length == 0 || !parts[0].Equals(CommandName, StringComparison.OrdinalIgnoreCase))
        {
            return CommandHandlerResult.NotHandled();
        }

        // ...
        return CommandHandlerResult.Success(new DumpEntitiesCommand(_mediator, filter, format));
    }
}
```

Failas: Shared/Console/Commands/SaveWorldCommandHandler.cs
```csharp
public sealed class SaveWorldCommandHandler : CommandHandler
{
    private readonly IGameMediator _mediator;

    public override string CommandName => "save-world";

    // ...

    protected override CommandHandlerResult TryHandle(string input)
    {
        if (input.Trim().Equals(CommandName, StringComparison.OrdinalIgnoreCase))
        {
            return CommandHandlerResult.Success(new SaveWorldCommand(_mediator));
        }

        return CommandHandlerResult.NotHandled();
    }
}
```

Failas: Shared/Console/Commands/RestoreWorldCommandHandler.cs
```csharp
public sealed class RestoreWorldCommandHandler : CommandHandler
{
    private readonly IGameMediator _mediator;

    public override string CommandName => "restore-world";

    // ...

    protected override CommandHandlerResult TryHandle(string input)
    {
        if (input.Trim().Equals(CommandName, StringComparison.OrdinalIgnoreCase))
        {
            return CommandHandlerResult.Success(new RestoreWorldCommand(_mediator));
        }

        return CommandHandlerResult.NotHandled();
    }
}
```

Failas: Client/Console/ShowHUDCommandHandler.cs
```csharp
public sealed class ShowHUDCommandHandler : CommandHandler
{
    public override string CommandName => "show-hud";

    // ...

    protected override CommandHandlerResult TryHandle(string input)
    {
        if (input.Trim().Equals(CommandName, StringComparison.OrdinalIgnoreCase))
        {
            return CommandHandlerResult.Success(new ShowHUDCommand(_mediator));
        }

        return CommandHandlerResult.NotHandled();
    }
}
```

Failas: Client/Console/HideHUDCommandHandler.cs
```csharp
public sealed class HideHUDCommandHandler : CommandHandler
{
    public override string CommandName => "hide-hud";

    // ...

    protected override CommandHandlerResult TryHandle(string input)
    {
        if (input.Trim().Equals(CommandName, StringComparison.OrdinalIgnoreCase))
        {
            return CommandHandlerResult.Success(new HideHUDCommand(_mediator));
        }

        return CommandHandlerResult.NotHandled();
    }
}
```

Failas: Server/Console/Commands/StopServerCommandHandler.cs
```csharp
public sealed class StopServerCommandHandler : CommandHandler
{
    private readonly Action _requestStop;

    public override string CommandName => "stop";

    // ...

    protected override CommandHandlerResult TryHandle(string input)
    {
        if (input.Trim().Equals(CommandName, StringComparison.OrdinalIgnoreCase))
        {
            return CommandHandlerResult.Success(new StopServerCommand(_requestStop));
        }

        return CommandHandlerResult.NotHandled();
    }
}
```

# Visitor

Žaidimo pasaulio objektus (`Player`, mobus ir kulkas) reikia eksportuoti į kelis skirtingus formatus neapkraunant pačių `Entity` klasių formatavimo logika. Kiekvienas `Entity` poklasis įgyvendina `Accept(IEntityVisitor)` metodą ir per dvigubą iškvietimą perduoda save tinkamam `visitor.Visit(this)` metodui, o `DumpEntitiesCommand` pagal `EntityFormat` sukuria vieną iš trijų `IEntityVisitor` realizacijų – `JsonEntityVisitor`, `XmlEntityVisitor` arba `TxtEntityVisitor` – ir grąžina rezultatą per `GetResult()`.

Failas: Shared/Entities/Visitors/IEntityVisitor.cs
```csharp
public interface IEntityVisitor
{
    void Visit(Player player);

    void Visit(HeavyBullet bullet);
    void Visit(PiercingBullet bullet);
    void Visit(SimpleBullet bullet);

    void Visit(Bat bat);
    void Visit(Cow cow);
    void Visit(Eagle eagle);
    void Visit(Harpy harpy);
    void Visit(Slime slime);
    void Visit(Spider spider);

    string GetResult();
}
```

Failas: Shared/Entities/Visitors/EntityFormat.cs
```csharp
public enum EntityFormat
{
    Xml,
    Json,
    Txt,
}
```

Failas: Shared/Entities/AbstractClasses/Entity.cs
```csharp
public abstract class Entity
{
    public EntityId Id { get; set; }
    public Vector2 Position { get; set; }

    protected Entity(EntityId id, Vector2 position)
    {
        Id = id;
        Position = position;
    }

    public abstract void Accept(IEntityVisitor visitor);

    // ...
}
```

Failas: Shared/Entities/Player.cs
```csharp
public class Player : Entity, IBinarySerializable, ICollidable, IDamaging, IFacing, IGravityAffected, IHealth, IMoving
{
    // ...

    public override void Accept(IEntityVisitor visitor)
    {
        visitor.Visit(this);
    }

    // ...
}
```

Failas: Shared/Entities/Mobs/Slime.cs
```csharp
public class Slime : Mob, IBinarySerializable, ICollidable, IDamaging, IGravityAffected
{
    // ...

    public override void Accept(IEntityVisitor visitor)
    {
        visitor.Visit(this);
    }

    // ...
}
```

Failas: Shared/Entities/Bullets/SimpleBullet.cs
```csharp
public class SimpleBullet : Bullet, IBinarySerializable, ICollidable, ILifespan
{
    // ...

    public override void Accept(IEntityVisitor visitor)
    {
        visitor.Visit(this);
    }

    // ...
}
```

Failas: Shared/Entities/Visitors/JsonEntityVisitor.cs
```csharp
public sealed class JsonEntityVisitor : IEntityVisitor
{
    private readonly MemoryStream _stream = new MemoryStream();
    private readonly Utf8JsonWriter _writer;
    private bool _firstEntity = true;

    public JsonEntityVisitor()
    {
        _writer = new Utf8JsonWriter(_stream, new JsonWriterOptions { Indented = true });
        _writer.WriteStartArray();
    }

    private void StartEntity(string type, Entity entity)
    {
        if (!_firstEntity)
            _writer.Flush();

        _firstEntity = false;

        _writer.WriteStartObject();
        _writer.WriteString("Type", type);
        _writer.WriteNumber("Id", entity.Id.Value);
        WriteVector2("Position", entity.Position);
    }

    // ...

    public void Visit(Player player)
    {
        StartEntity("Player", player);

        _writer.WriteString("UserId", player.UserId);
        _writer.WriteNumber("LastCommand", player.LastCommand);

        WriteCollision(player);
        WriteDamage(player);
        WriteFacing(player);
        WriteGravity(player);
        WriteHealth(player);
        WriteMovement(player);

        EndEntity();
    }

    // ...

    public void Visit(Slime slime)
    {
        StartEntity("Slime", slime);

        WriteFacing(slime);
        WriteHealth(slime);
        WriteMovement(slime);
        _writer.WriteNumber("JumpTimer", slime.JumpTimer);
        WriteCollision(slime);
        WriteDamage(slime);
        WriteGravity(slime);

        EndEntity();
    }

    // ...

    public string GetResult()
    {
        _writer.WriteEndArray();
        _writer.Flush();

        return Encoding.UTF8.GetString(_stream.ToArray());
    }
}
```

Failas: Shared/Entities/Visitors/XmlEntityVisitor.cs
```csharp
public sealed class XmlEntityVisitor : IEntityVisitor
{
    private readonly StringWriter _stringWriter;
    private readonly XmlWriter _writer;

    public XmlEntityVisitor()
    {
        _stringWriter = new StringWriter(CultureInfo.InvariantCulture);
        _writer = XmlWriter.Create(_stringWriter, new XmlWriterSettings { Indent = true, OmitXmlDeclaration = true });
        _writer.WriteStartElement("Entities");
    }

    private void WriteEntity(Entity entity)
    {
        _writer.WriteStartElement(entity.GetType().Name);
        WriteValue("Id", entity.Id.ToString());
        WriteVector2("Position", entity.Position);

        switch (entity)
        {
            case Player player:
                WriteValue("UserId", player.UserId);
                // ...
                break;

            case Slime slime:
                WriteMob(slime);
                WriteValue("JumpTimer", slime.JumpTimer);
                // ...
                break;

            // ...
        }

        _writer.WriteEndElement();
    }

    // ...

    public void Visit(Player player) => WriteEntity(player);
    public void Visit(HeavyBullet bullet) => WriteEntity(bullet);
    public void Visit(PiercingBullet bullet) => WriteEntity(bullet);
    public void Visit(SimpleBullet bullet) => WriteEntity(bullet);
    public void Visit(Bat bat) => WriteEntity(bat);
    public void Visit(Cow cow) => WriteEntity(cow);
    public void Visit(Eagle eagle) => WriteEntity(eagle);
    public void Visit(Harpy harpy) => WriteEntity(harpy);
    public void Visit(Slime slime) => WriteEntity(slime);
    public void Visit(Spider spider) => WriteEntity(spider);

    public string GetResult()
    {
        _writer.WriteEndElement();
        _writer.Flush();

        return _stringWriter.ToString();
    }
}
```

Failas: Shared/Entities/Visitors/TxtEntityVisitor.cs
```csharp
public sealed class TxtEntityVisitor : IEntityVisitor
{
    private readonly StringBuilder _builder = new();

    private void WriteEntity(Entity entity)
    {
        _builder.AppendLine($"[{entity.GetType().Name}]");
        WriteValue("Id", entity.Id);
        WriteVector2("Position", entity.Position);

        switch (entity)
        {
            case Player player:
                WriteValue("UserId", player.UserId);
                // ...
                break;

            case Slime slime:
                WriteMob(slime);
                WriteValue("JumpTimer", slime.JumpTimer);
                // ...
                break;

            // ...
        }

        _builder.AppendLine();
    }

    // ...

    public void Visit(Player player) => WriteEntity(player);
    public void Visit(HeavyBullet bullet) => WriteEntity(bullet);
    public void Visit(PiercingBullet bullet) => WriteEntity(bullet);
    public void Visit(SimpleBullet bullet) => WriteEntity(bullet);
    public void Visit(Bat bat) => WriteEntity(bat);
    public void Visit(Cow cow) => WriteEntity(cow);
    public void Visit(Eagle eagle) => WriteEntity(eagle);
    public void Visit(Harpy harpy) => WriteEntity(harpy);
    public void Visit(Slime slime) => WriteEntity(slime);
    public void Visit(Spider spider) => WriteEntity(spider);

    public string GetResult()
    {
        return _builder.ToString();
    }
}
```

Failas: Shared/Console/Commands/DumpEntitiesCommand.cs
```csharp
public sealed class DumpEntitiesCommand : Command
{
    private readonly IGameMediator _mediator;
    private readonly EntityFilter _filter;
    private readonly EntityFormat _format;

    public DumpEntitiesCommand(IGameMediator mediator, EntityFilter filter, EntityFormat format)
    {
        _mediator = mediator;
        _filter = filter;
        _format = format;
    }

    public override CommandResult Execute()
    {
        IReadOnlyList<Entity> entities = _mediator.GetEntities(_filter);

        IEntityVisitor visitor = _format switch
        {
            EntityFormat.Xml => new XmlEntityVisitor(),
            EntityFormat.Json => new JsonEntityVisitor(),
            EntityFormat.Txt => new TxtEntityVisitor(),
            _ => throw new ArgumentOutOfRangeException(),
        };

        foreach (Entity entity in entities)
        {
            entity.Accept(visitor);
        }

        return CommandResult.Ok(visitor.GetResult());
    }

    public override CommandResult Undo()
    {
        return CommandResult.Fail("Dump command cannot be undone.");
    }
}
```

# Interpreter

Konsolės komandos `remove` ir `dump-entities` turi suprasti vartotojo įvestas filtravimo išraiškas su `id = ...`, `type = ...`, loginiais operatoriais `&`, `|`, `!` bei skliaustais `()`. `EntityFilterInterpreter.Parse()` išskaido tekstą į žymes ir per `Parser` sukuria `Expression` medį iš `IdExpression`, `TypeExpression`, `AndExpression`, `OrExpression` bei `NotExpression` objektų, o `Interpret()` paverčia šį medį į `EntityFilter`, kurį panaudoja `RemoveCommandHandler` ir `DumpEntitiesCommandHandler`.

Failas: Shared/Console/Interpreter/Expressions/Expression.cs
```csharp
public abstract class Expression : IEnumerable<Expression>
{
    public abstract EntityFilter Interpret();
    // ...
}
```

Failas: Shared/Console/Interpreter/Expressions/IdExpression.cs
```csharp
public sealed class IdExpression : Expression
{
    private readonly EntityId _id;

    public IdExpression(EntityId id)
    {
        _id = id;
    }

    public override EntityFilter Interpret()
    {
        return EntityFilter.ById(_id);
    }

    // ...
}
```

Failas: Shared/Console/Interpreter/Expressions/TypeExpression.cs
```csharp
public sealed class TypeExpression : Expression
{
    private readonly Type _type;

    public TypeExpression(Type type)
    {
        _type = type;
    }

    public override EntityFilter Interpret()
    {
        return EntityFilter.ByType(_type);
    }

    // ...
}
```

Failas: Shared/Console/Interpreter/Expressions/AndExpression.cs
```csharp
public sealed class AndExpression : Expression
{
    private readonly Expression _left;
    private readonly Expression _right;

    public AndExpression(Expression left, Expression right)
    {
        _left = left;
        _right = right;
    }

    public override EntityFilter Interpret()
    {
        return _left.Interpret() & _right.Interpret();
    }

    // ...
}
```

Failas: Shared/Console/Interpreter/Expressions/OrExpression.cs
```csharp
public sealed class OrExpression : Expression
{
    private readonly Expression _left;
    private readonly Expression _right;

    public OrExpression(Expression left, Expression right)
    {
        _left = left;
        _right = right;
    }

    public override EntityFilter Interpret()
    {
        return _left.Interpret() | _right.Interpret();
    }

    // ...
}
```

Failas: Shared/Console/Interpreter/Expressions/NotExpression.cs
```csharp
public sealed class NotExpression : Expression
{
    private readonly Expression _expression;

    public NotExpression(Expression expression)
    {
        _expression = expression;
    }

    public override EntityFilter Interpret()
    {
        return !_expression.Interpret();
    }

    // ...
}
```

Failas: Shared/Console/Interpreter/EntityFilterInterpreter.cs
```csharp
public static class EntityFilterInterpreter
{
    public static EntityFilter Parse(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            throw new ArgumentException("Filter expression cannot be empty.", nameof(input));

        Lexer lexer = new Lexer(input);
        var tokens = lexer.Tokenize();

        Parser parser = new Parser(tokens);
        Expression expression = parser.Parse();

        // ...

        return expression.Interpret();
    }
}
```

Failas: Shared/Console/Interpreter/Parsing/Parser.cs
```csharp
public sealed class Parser
{
    private readonly List<Token> _tokens;
    private int _position;

    public Parser(List<Token> tokens)
    {
        _tokens = tokens ?? throw new ArgumentNullException(nameof(tokens));
        _position = 0;
    }

    public Expression Parse()
    {
        Expression expression = ParseOr();

        Expect(TokenType.EndOfInput);

        return expression;
    }

    private Expression ParseOr()
    {
        Expression left = ParseAnd();

        while (Match(TokenType.Or))
        {
            Expression right = ParseAnd();
            left = new OrExpression(left, right);
        }

        return left;
    }

    private Expression ParseAnd()
    {
        Expression left = ParseUnary();

        while (Match(TokenType.And))
        {
            Expression right = ParseUnary();
            left = new AndExpression(left, right);
        }

        return left;
    }

    private Expression ParseUnary()
    {
        if (Match(TokenType.Not))
        {
            return new NotExpression(ParseUnary());
        }

        return ParsePrimary();
    }

    private Expression ParsePrimary()
    {
        if (Match(TokenType.LeftParenthesis))
        {
            Expression expression = ParseOr();
            Expect(TokenType.RightParenthesis);
            return expression;
        }

        return ParseCondition();
    }

    private Expression ParseCondition()
    {
        Token property = Expect(TokenType.Identifier);
        Expect(TokenType.Equals);
        Token value = Expect(TokenType.Identifier);

        switch (property.Value.ToLowerInvariant())
        {
            case "type":
                return new TypeExpression(ResolveEntityType(value));

            case "id":
                if (!uint.TryParse(value.Value, NumberStyles.None, CultureInfo.InvariantCulture, out uint id))
                {
                    throw Error(value, $"'{value.Value}' is not a valid entity ID.");
                }

                return new IdExpression(new EntityId(id));

            default:
                throw Error(property, $"Unknown entity property '{property.Value}'.");
        }
    }

    // ...
}
```

Failas: Shared/Console/Commands/RemoveCommandHandler.cs
```csharp
public sealed class RemoveCommandHandler : CommandHandler
{
    // ...

    protected override CommandHandlerResult TryHandle(string input)
    {
        // ...
        string expression = string.Join(" ", parts.Skip(1));

        try
        {
            EntityFilter filter = EntityFilterInterpreter.Parse(expression);

            return CommandHandlerResult.Success(new RemoveCommand(_mediator, filter));
        }
        catch (Exception exception)
        {
            return CommandHandlerResult.Fail(exception.Message);
        }
    }
}
```

Failas: Shared/Console/Commands/DumpEntitiesCommandHandler.cs
```csharp
public sealed class DumpEntitiesCommandHandler : CommandHandler
{
    // ...

    protected override CommandHandlerResult TryHandle(string input)
    {
        // ...
        string filterExpression = string.Join(" ", parts.Skip(2));

        EntityFilter filter;

        try
        {
            filter = EntityFilterInterpreter.Parse(filterExpression);
        }
        catch (Exception exception)
        {
            return CommandHandlerResult.Fail($"Invalid entity filter: {exception.Message}");
        }

        return CommandHandlerResult.Success(new DumpEntitiesCommand(_mediator, filter, format));
    }
}
```

# Mediator

Kliento konsolė (`ConsoleUI`), grafinis langas su HUD (`GameWindow` per `IHudTarget`) ir simuliacijos serveris (`LocalServer`) turi keistis pranešimais bei komandomis tiesiogiai nesusiedami vieni su kitais. Abipusį bendravimą tarp šių komponentų koordinuoja `IGameMediator` sąsaja ir jos realizacijos `ClientMediator` bei `ServerMediator`: konsolės komandos per `IGameMediator` valdo HUD ir pasaulio objektus, `GameWindow` praneša apie atvaizdavimo bei HUD pakeitimus, o `LocalServer` praneša apie žaidėjo gautą žalą, kad paslėptas HUD būtų automatiškai atstatytas ir pranešimas būtų išvestas į konsolę.

Failas: Shared/IGameMediator.cs
```csharp
public interface IHudTarget
{
    bool IsVisible { get; set; }
}

public interface IGameMediator
{
    CommandResult RemoveEntities(EntityFilter filter);

    IReadOnlyList<Entity> GetEntities(EntityFilter filter);

    Result<bool, string> ShowHUD();

    Result<bool, string> HideHUD();

    Player? GetLocalPlayer();

    void RegisterHud(IHudTarget hud);

    void NotifyRendererChanged(string rendererName);

    void NotifyHudElementToggled(string elementName, bool isVisible);

    void NotifyPlayerDamaged(int health, int maxHealth);

    void Stop();

    CommandResult SaveWorldState();

    CommandResult RestoreWorldState();
}
```

Failas: Client/ClientMediator.cs
```csharp
public sealed class ClientMediator : IGameMediator
{
    private readonly LocalServer _localServer;
    private volatile IHudTarget? _hud;
    private volatile ConsoleUI? _console;

    public ClientMediator(LocalServer localServer)
    {
        _localServer = localServer;
    }

    public void RegisterConsole(ConsoleUI console) => _console = console;

    public void RegisterHud(IHudTarget hud) => _hud = hud;

    public CommandResult RemoveEntities(EntityFilter filter)
    {
        if (_localServer.RemotePlay)
        {
            return CommandResult.Fail("Removing entities is not supported when connected to a remote server.");
        }

        return _localServer.RemoveEntities(filter);
    }

    public IReadOnlyList<Entity> GetEntities(EntityFilter filter)
    {
        return _localServer.GetEntities(filter);
    }

    public Player? GetLocalPlayer() => _localServer.GetLocalPlayer();

    public Result<bool, string> ShowHUD()
    {
        IHudTarget? hud = _hud;
        if (hud == null)
            return Result<bool, string>.Fail("HUD is not initialized yet.");

        Result<bool, string> result = Result<bool, string>.Ok(hud.IsVisible);
        hud.IsVisible = true;
        return result;
    }

    public Result<bool, string> HideHUD()
    {
        IHudTarget? hud = _hud;
        if (hud == null)
            return Result<bool, string>.Fail("HUD is not initialized yet.");

        Result<bool, string> result = Result<bool, string>.Ok(hud.IsVisible);
        hud.IsVisible = false;
        return result;
    }

    public void NotifyRendererChanged(string rendererName) => _console?.WriteLine($"UI renderer switched to {rendererName}.");

    public void NotifyHudElementToggled(string elementName, bool isVisible) => _console?.WriteLine($"{elementName} {(isVisible ? "shown" : "hidden")}.");

    public void NotifyPlayerDamaged(int health, int maxHealth)
    {
        IHudTarget? hud = _hud;
        bool hudAutoShown = false;

        if (hud != null && !hud.IsVisible)
        {
            hud.IsVisible = true;
            hudAutoShown = true;
        }

        string status = health <= 0 ? $"Player died (HP: 0/{maxHealth})." : $"Player took damage (HP: {health}/{maxHealth}).";

        if (hudAutoShown)
        {
            status += " HUD restored automatically.";
        }

        _console?.WriteLine(status);
    }

    public void Stop() => _localServer.Stop();

    public CommandResult SaveWorldState()
    {
        if (_localServer.RemotePlay)
        {
            return CommandResult.Fail("Saving world state is not supported when connected to a remote server.");
        }

        return _localServer.SaveWorldState();
    }

    public CommandResult RestoreWorldState()
    {
        if (_localServer.RemotePlay)
        {
            return CommandResult.Fail("Restoring world state is not supported when connected to a remote server.");
        }

        return _localServer.RestoreWorldState();
    }
}
```

Failas: Server/ServerMediator.cs
```csharp
public sealed class ServerMediator : IGameMediator
{
    private readonly RemoteServer _server;

    public ServerMediator(RemoteServer server)
    {
        _server = server;
    }

    public CommandResult RemoveEntities(EntityFilter filter)
    {
        return _server.RemoveEntities(filter);
    }

    public IReadOnlyList<Entity> GetEntities(EntityFilter filter)
    {
        return _server.GetEntities(filter);
    }

    public Result<bool, string> ShowHUD()
    {
        return Result<bool, string>.Fail("Toggling HUD is not supported on a remote server.");
    }

    public Result<bool, string> HideHUD()
    {
        return Result<bool, string>.Fail("Toggling HUD is not supported on a remote server.");
    }

    public Player? GetLocalPlayer() => null;

    public void RegisterHud(IHudTarget hud) { }
    public void NotifyRendererChanged(string rendererName) { }
    public void NotifyHudElementToggled(string elementName, bool isVisible) { }
    public void NotifyPlayerDamaged(int health, int maxHealth) { }

    public void Stop() => _server.Stop();

    public CommandResult SaveWorldState()
    {
        return _server.SaveWorldState();
    }

    public CommandResult RestoreWorldState()
    {
        return _server.RestoreWorldState();
    }
}
```

Failas: Client/GameWindow.cs
```csharp
public static class GameWindow
{
    public static void Run(IGameMediator mediator, SharedInputState input, RenderWorldUpdater renderWorldUpdater)
    {
        // ...
        var healthBar = new PlayerHealthBar(new Rectangle(16, 16, 220, 26), currentRenderer, () => mediator.GetLocalPlayer());
        // ...
        mediator.RegisterHud(hudRoot);

        try
        {
            while (!Raylib.WindowShouldClose())
            {
                // ...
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

                // ...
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
}
```

Failas: Client/LocalServer.cs
```csharp
public class LocalServer
{
    // ...

    private IGameMediator? _mediator;
    private int? _lastKnownPlayerHealth;

    public void SetMediator(IGameMediator mediator) => _mediator = mediator;

    // ...

    private void Tick()
    {
        int? damagedHealth = null;
        int damagedMaxHealth = 0;

        lock (worldLock)
        {
            // ...

            Player? localPlayer = currentWorld.Entities.OfType<Player>().FirstOrDefault(p => p.UserId == playerId);
            if (localPlayer != null)
            {
                if (_lastKnownPlayerHealth.HasValue && localPlayer.Health < _lastKnownPlayerHealth.Value)
                {
                    damagedHealth = localPlayer.Health;
                    damagedMaxHealth = localPlayer.MaxHealth;
                }

                _lastKnownPlayerHealth = localPlayer.Health;
            }

            // ...
        }

        if (damagedHealth.HasValue)
        {
            _mediator?.NotifyPlayerDamaged(damagedHealth.Value, damagedMaxHealth);
        }
    }
}
```

Failas: Client/Client.cs
```csharp
public static class Client
{
    public static void Main(string[] args)
    {
        // ...
        var mediator = new ClientMediator(localServer);
        var console = new ConsoleUI(new ClientCommandFactory(mediator));
        mediator.RegisterConsole(console);
        localServer.SetMediator(mediator);
        Logger.Instance.Attach(new ConsoleUISinkAdapter(console));

        Thread consoleThread = new Thread(console.Run) { IsBackground = true };
        consoleThread.Start();

        // ...
        localServer.Start();

        GameWindow.Run(mediator, input, renderWorldUpdater);
    }
}
```

Failas: Client/Console/HideHUDCommand.cs
```csharp
public sealed class HideHUDCommand : Command
{
    private bool _previous;
    private readonly IGameMediator _mediator;

    public HideHUDCommand(IGameMediator mediator)
    {
        _mediator = mediator;
    }

    public override CommandResult Execute()
    {
        Result<bool, string> result = _mediator.HideHUD();

        if (result.IsSuccess)
        {
            _previous = result.Value;
            return CommandResult.Ok($"The HUD is now {GetStateDescription(false)}.");
        }

        return CommandResult.Fail(result.Error);
    }

    public override CommandResult Undo()
    {
        Result<bool, string> result = _previous ? _mediator.ShowHUD() : _mediator.HideHUD();
        // ...
    }
}
```

# Memento

Žaidimo pasaulio būseną reikia išsaugoti ir atstatyti konsolės komandomis `save-world` bei `restore-world`, neleidžiant jokioms išorinėms klasėms nuskaityti ar pakeisti išsaugotų duomenų. `World` viduje apibrėžta `private sealed` klasė `WorldMemento`, įgyvendinanti tuščią `IWorldMemento` sąsają, todėl `WorldHistory` (naudojamas `LocalServer` ir `RemoteServer` klasėse) tik saugo per `CreateMemento()` gautus objektus steke ir perduoda juos atgal į `World.Restore()`.

Failas: Shared/IWorldMemento.cs
```csharp
public interface IWorldMemento { }
```

Failas: Shared/World.cs
```csharp
public class World : IBinarySerializable
{
    private sealed class WorldMemento : IWorldMemento
    {
        public List<Block> Blocks { get; }
        public List<Entity> Entities { get; }
        public EntityId NextEntityId { get; }

        public WorldMemento(List<Block> blocks, List<Entity> entities, EntityId nextEntityId)
        {
            Blocks = blocks;
            Entities = entities;
            NextEntityId = nextEntityId;
        }
    }

    public long Tick { get; set; }
    public List<Block> Blocks { get; set; }
    public List<Entity> Entities { get; }
    public EntityId NextEntityId { get; set; }

    public IWorldMemento CreateMemento()
    {
        World snapshot = Copy();
        return new WorldMemento(snapshot.Blocks, snapshot.Entities, snapshot.NextEntityId);
    }

    public void Restore(IWorldMemento memento)
    {
        if (memento is not WorldMemento snapshot)
            throw new ArgumentException("Invalid world memento.", nameof(memento));

        Blocks = new List<Block>(snapshot.Blocks);
        Entities.Clear();

        foreach (Entity entity in snapshot.Entities)
        {
            Entities.Add(entity.Copy());
        }

        NextEntityId = snapshot.NextEntityId;
    }

    // ...
}
```

Failas: Shared/WorldHistory.cs
```csharp
public sealed class WorldHistory
{
    private readonly Stack<IWorldMemento> _mementos = new();

    public int Count => _mementos.Count;

    public void Save(IWorldMemento memento)
    {
        if (memento == null)
            throw new ArgumentNullException(nameof(memento));

        _mementos.Push(memento);
    }

    public IWorldMemento Pop()
    {
        if (_mementos.Count == 0)
            throw new InvalidOperationException("No saved world state to restore.");

        return _mementos.Pop();
    }

    public bool TryPop(out IWorldMemento? memento)
    {
        return _mementos.TryPop(out memento);
    }
}
```

Failas: Shared/Console/Commands/SaveWorldCommand.cs
```csharp
public sealed class SaveWorldCommand : Command
{
    private readonly IGameMediator _mediator;

    public SaveWorldCommand(IGameMediator mediator)
    {
        _mediator = mediator;
    }

    public override CommandResult Execute()
    {
        return _mediator.SaveWorldState();
    }

    public override CommandResult Undo()
    {
        return CommandResult.Fail("Save world command cannot be undone.");
    }
}
```

Failas: Shared/Console/Commands/RestoreWorldCommand.cs
```csharp
public sealed class RestoreWorldCommand : Command
{
    private readonly IGameMediator _mediator;

    public RestoreWorldCommand(IGameMediator mediator)
    {
        _mediator = mediator;
    }

    public override CommandResult Execute()
    {
        return _mediator.RestoreWorldState();
    }

    public override CommandResult Undo()
    {
        return CommandResult.Fail("Restore world command cannot be undone.");
    }
}
```

Failas: Client/LocalServer.cs
```csharp
public class LocalServer
{
    // ...

    private readonly object worldLock = new object();
    private readonly WorldHistory _worldHistory = new();

    // ...

    public CommandResult SaveWorldState()
    {
        if (RemotePlay)
        {
            return CommandResult.Fail("Cannot save world state of a remotely hosted world.");
        }

        lock (worldLock)
        {
            _worldHistory.Save(world.CreateMemento());
            return CommandResult.Ok($"World state saved ({_worldHistory.Count} saved).");
        }
    }

    public CommandResult RestoreWorldState()
    {
        if (RemotePlay)
        {
            return CommandResult.Fail("Cannot restore world state of a remotely hosted world.");
        }

        lock (worldLock)
        {
            if (!_worldHistory.TryPop(out IWorldMemento? memento))
                return CommandResult.Fail("No saved world state to restore.");

            world.Restore(memento!);
            currentWorld = world.Copy();
            _lastKnownPlayerHealth = currentWorld.Entities.OfType<Player>().FirstOrDefault(p => p.UserId == playerId)?.Health;
            return CommandResult.Ok($"World state restored ({_worldHistory.Count} remaining).");
        }
    }
}
```
