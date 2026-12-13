# Part 2 Design Patterns — UML Reference Diagrams

# Part 2 UML Reference Diagrams — Patterns 1–6

## 1. Template Method

### Elements from `model.uml`
- `IRenderer` *(interface — Service Contract)*
- `RendererBase` *(abstract class — AbstractClass)*
- `PrimitiveRenderer` *(sealed class — ConcreteClass)*
- `SpriteRenderer` *(sealed class — ConcreteClass)*
- `VisualKey` *(class/struct — Parameter Value Object)*
- `ClipAxis` *(enumeration — Parameter Type)*
- `TextAlign` *(enumeration — Parameter Type)*
- `TextSize` *(enumeration — Parameter Type)*

### Before
Before introducing `RendererBase`, both `PrimitiveRenderer` and `SpriteRenderer` implement `IRenderer` directly, duplicating bounds checks, clipped-rectangle calculations, and text-alignment math.

```mermaid
classDiagram
    class IRenderer {
        <<interface>>
        +DrawSurface(bounds: Rectangle, key: VisualKey) void
        +DrawClippedSurface(bounds: Rectangle, key: VisualKey, ratio: float, axis: ClipAxis) void
        +DrawText(bounds: Rectangle, text: string, align: TextAlign, size: TextSize) void
    }

    class PrimitiveRenderer {
        <<sealed>>
        +DrawSurface(bounds: Rectangle, key: VisualKey) void
        +DrawClippedSurface(bounds: Rectangle, key: VisualKey, ratio: float, axis: ClipAxis) void
        +DrawText(bounds: Rectangle, text: string, align: TextAlign, size: TextSize) void
    }

    class SpriteRenderer {
        <<sealed>>
        +DrawSurface(bounds: Rectangle, key: VisualKey) void
        +DrawClippedSurface(bounds: Rectangle, key: VisualKey, ratio: float, axis: ClipAxis) void
        +DrawText(bounds: Rectangle, text: string, align: TextAlign, size: TextSize) void
    }

    IRenderer <|.. PrimitiveRenderer
    IRenderer <|.. SpriteRenderer
```

### After
```mermaid
classDiagram
    class IRenderer {
        <<interface>>
        +DrawSurface(bounds: Rectangle, key: VisualKey) void
        +DrawClippedSurface(bounds: Rectangle, key: VisualKey, ratio: float, axis: ClipAxis) void
        +DrawText(bounds: Rectangle, text: string, align: TextAlign, size: TextSize) void
    }

    class RendererBase {
        <<abstract>>
        #TextHorizontalPadding: float
        #MeasureTextWidth(text: string, fontSize: int) int
        +DrawSurface(bounds: Rectangle, key: VisualKey) void
        +DrawClippedSurface(bounds: Rectangle, key: VisualKey, ratio: float, axis: ClipAxis) void
        +DrawText(bounds: Rectangle, text: string, align: TextAlign, size: TextSize) void
        #TryRenderAsset(bounds: Rectangle, key: VisualKey) bool
        #RenderSurfaceFallback(bounds: Rectangle, key: VisualKey)* void
        #TryRenderClippedAsset(bounds: Rectangle, clipped: Rectangle, key: VisualKey) bool
        #RenderClippedFill(clipped: Rectangle, key: VisualKey)* void
        #RenderClipEdgeAccent(clipped: Rectangle, key: VisualKey, axis: ClipAxis) void
        #RenderTextShadow(text: string, x: int, y: int, fontSize: int) void
        #RenderTextForeground(text: string, x: int, y: int, fontSize: int)* void
    }

    class PrimitiveRenderer {
        <<sealed>>
        #RenderSurfaceFallback(bounds: Rectangle, key: VisualKey) void
        #RenderClippedFill(clipped: Rectangle, key: VisualKey) void
        #RenderTextForeground(text: string, x: int, y: int, fontSize: int) void
    }

    class SpriteRenderer {
        <<sealed>>
        -_textures: Dictionary~string, Texture2D~
        -_missingAssets: HashSet~string~
        #TextHorizontalPadding: float
        #TryRenderAsset(bounds: Rectangle, key: VisualKey) bool
        #RenderSurfaceFallback(bounds: Rectangle, key: VisualKey) void
        #TryRenderClippedAsset(bounds: Rectangle, clipped: Rectangle, key: VisualKey) bool
        #RenderClippedFill(clipped: Rectangle, key: VisualKey) void
        #RenderClipEdgeAccent(clipped: Rectangle, key: VisualKey, axis: ClipAxis) void
        #RenderTextShadow(text: string, x: int, y: int, fontSize: int) void
        #RenderTextForeground(text: string, x: int, y: int, fontSize: int) void
        +Dispose() void
    }

    IRenderer <|.. RendererBase
    RendererBase <|-- PrimitiveRenderer
    RendererBase <|-- SpriteRenderer
```

---

## 2. Iterator

### Elements from `model.uml`
- `IEnumerator<Entity>` *(interface — Iterator)*
- `IEnumerator<CommandHandler>` *(interface — Iterator)*
- `IEnumerator<Expression>` *(interface — Iterator)*
- `IEnumerable<CommandHandler>` *(interface — Aggregate)*
- `IEnumerable<Expression>` *(interface — Aggregate)*
- `EntityIterator` *(class — ConcreteIterator)*
- `CommandHandlerIterator` *(class — ConcreteIterator)*
- `ExpressionIterator` *(sealed class — ConcreteIterator)*
- `World` *(class — ConcreteAggregate)*
- `CommandHandler` *(abstract class — ConcreteAggregate)*
- `Expression` *(abstract class — ConcreteAggregate)*
- `LocalServer` *(class — Client)*
- `CommandFactory` *(abstract class — Client)*
- `EntityFilterInterpreter` *(static class — Client)*
- `EntityFilter` *(sealed class — Filter Predicate)*

### Before
Without dedicated iterators, callers directly traverse each aggregate's internal representation (`World.Entities` list, linked `CommandHandler.Next` nodes, and recursive `Expression` AST children).

```mermaid
classDiagram
    class LocalServer {
        +GetEntities(filter: EntityFilter) List~Entity~
    }

    class World {
        +Entities: List~Entity~
    }

    class CommandFactory {
        <<abstract>>
        -_firstHandler: CommandHandler
        +GetHelp() string
    }

    class CommandHandler {
        <<abstract>>
        #Next: CommandHandler?
        +CommandName: string
        +Description: string
    }

    class EntityFilterInterpreter {
        <<static>>
        +Parse(input: string)$ EntityFilter
    }

    class Expression {
        <<abstract>>
        +GetChildren()* IEnumerable~Expression~
    }

    LocalServer --> World : manually filters List~Entity~
    CommandFactory --> CommandHandler : walks Next pointer
    CommandHandler --> CommandHandler : Next
    EntityFilterInterpreter --> Expression : manual DFS recursion
```

### After
```mermaid
classDiagram
    class IEnumerator~T~ {
        <<interface>>
        +Current: T
        +MoveNext() bool
        +Reset() void
        +Dispose() void
    }

    class EntityIterator {
        -entities: List~Entity~
        -filter: EntityFilter
        -position: int
        -current: Entity?
        +Current: Entity
        +MoveNext() bool
        +Reset() void
        +Dispose() void
    }

    class CommandHandlerIterator {
        -first: CommandHandler
        -current: CommandHandler?
        -next: CommandHandler?
        +Current: CommandHandler
        +MoveNext() bool
        +Reset() void
        +Dispose() void
    }

    class ExpressionIterator {
        <<sealed>>
        -_stack: Stack~Expression~
        -_root: Expression
        -_current: Expression?
        +Current: Expression
        +MoveNext() bool
        +Reset() void
        +Dispose() void
    }

    class World {
        +Entities: List~Entity~
        +GetIterator(filter: EntityFilter) IEnumerator~Entity~
    }

    class CommandHandler {
        <<abstract>>
        #Next: CommandHandler?
        +CommandName: string
        +Description: string
        +GetEnumerator() IEnumerator~CommandHandler~
    }

    class Expression {
        <<abstract>>
        +Interpret()* EntityFilter
        +GetChildren()* IEnumerable~Expression~
        +GetEnumerator() IEnumerator~Expression~
    }

    class LocalServer {
        -world: World
        +GetEntities(filter: EntityFilter) List~Entity~
    }

    class CommandFactory {
        <<abstract>>
        -_firstHandler: CommandHandler
        +GetHelp() string
    }

    class EntityFilterInterpreter {
        <<static>>
        +Parse(input: string)$ EntityFilter
    }

    IEnumerator <|.. EntityIterator : T = Entity
    IEnumerator <|.. CommandHandlerIterator : T = CommandHandler
    IEnumerator <|.. ExpressionIterator : T = Expression

    World ..> EntityIterator : creates
    CommandHandler ..> CommandHandlerIterator : creates
    CommandHandler --> "0..1" CommandHandler : Next
    Expression ..> ExpressionIterator : creates

    LocalServer --> World
    LocalServer ..> IEnumerator
    CommandFactory --> CommandHandler
    CommandFactory ..> IEnumerator
    EntityFilterInterpreter ..> Expression
    EntityFilterInterpreter ..> IEnumerator
```

---

## 3. Flyweight

### Elements from `model.uml`
- `SpriteFlyweight` *(class — FlyweightFactory)*
- `ITexture` *(interface — Flyweight)*
- `RealTexture` *(sealed class — ConcreteFlyweight)*
- `TextureProxy` *(sealed class — ConcreteFlyweight / Proxy)*
- `AssetId` *(enumeration — Intrinsic Key)*
- `AssetRegistry` *(static class — Asset Path Mapping)*
- `RenderEntity` *(abstract class — Client Base)*
- `RenderSprite` *(class — Client / Extrinsic State Holder)*
- `GameWindow` *(static class — Client)*
- `Block` *(class/struct — Extrinsic State Holder)*

### Before
Without flyweight sharing, every `RenderSprite` and `Block` instance loads and stores its own duplicate `Texture2D` in GPU memory for identical entity and tile types.

```mermaid
classDiagram
    class GameWindow {
        <<static>>
        -RenderBlocks(world: RenderWorld)$ void
        -RenderEntities(world: RenderWorld)$ void
    }

    class RenderSprite {
        -texture: Texture2D
        +PreviousPosition: Vector2
        +CurrentPosition: Vector2
        +FacingDirection: int
        +Render(alpha: float) void
    }

    class Block {
        +Type: BlockType
        +Position: Vector2
        +Texture: Texture2D
    }

    GameWindow ..> RenderSprite : renders each
    GameWindow ..> Block : renders each
```

### After
```mermaid
classDiagram
    class SpriteFlyweight {
        -textures: Dictionary~AssetId, ITexture~
        -loader: TextureLoader
        -placeholder: Texture2D
        -disposed: bool
        +Get(asset: AssetId) ITexture
        +Dispose() void
    }

    class ITexture {
        <<interface>>
        +AssetId: AssetId
        +IsLoadedSuccessfully: bool
        +GetTexture() Texture2D
        +Dispose() void
    }

    class RealTexture {
        <<sealed>>
        -texture: Texture2D
        +AssetId: AssetId
        +IsLoadedSuccessfully: bool
        +GetTexture() Texture2D
        +Dispose() void
    }

    class TextureProxy {
        <<sealed>>
        -placeholder: Texture2D
        -realTexture: RealTexture?
        +AssetId: AssetId
        +IsLoadedSuccessfully: bool
        +State: TextureLoadState
        +GetTexture() Texture2D
        +Dispose() void
    }

    class AssetId {
        <<enumeration>>
        Player
        Bat
        Cow
        Eagle
        Harpy
        Slime
        Spider
        Grass
        Stone
    }

    class AssetRegistry {
        <<static>>
        +GetPath(asset: AssetId)$ string
        +GetAssetId(entity: Entity)$ AssetId
    }

    class RenderEntity {
        <<abstract>>
        +PreviousPosition: Vector2
        +CurrentPosition: Vector2
        +Render(alpha: float, sprites: SpriteFlyweight)* void
    }

    class RenderSprite {
        -AssetId: AssetId
        -size: Vector2
        +FacingDirection: int
        +Render(alpha: float, sprites: SpriteFlyweight) void
    }

    class GameWindow {
        <<static>>
        +Run(mediator: IGameMediator, input: SharedInputState, renderWorldUpdater: RenderWorldUpdater)$ void
        -RenderBlocks(world: RenderWorld, sprites: SpriteFlyweight)$ void
        -RenderEntities(world: RenderWorld, sprites: SpriteFlyweight)$ void
    }

    SpriteFlyweight "1" o-- "*" ITexture : caches by AssetId
    SpriteFlyweight ..> AssetId : key
    ITexture <|.. RealTexture
    ITexture <|.. TextureProxy
    TextureProxy "1" o-- "0..1" RealTexture : wraps
    TextureProxy ..> AssetRegistry : GetPath
    RenderEntity <|-- RenderSprite
    RenderSprite ..> SpriteFlyweight : Get(AssetId)
    RenderSprite ..> ITexture : GetTexture()
    GameWindow --> SpriteFlyweight : owns
    GameWindow ..> RenderEntity : passes SpriteFlyweight
    GameWindow ..> ITexture : GetTexture() for Blocks
```

---

## 4. Composite

### Elements from `model.uml`
- `Widget` *(abstract class — Component)*
- `WidgetContainer` *(class — Composite)*
- `Hotbar` *(class — Composite)*
- `ItemSlot` *(class — Leaf)*
- `ProgressBar` *(class — Leaf)*
- `PlayerHealthBar` *(class — Leaf)*
- `GameWindow` *(static class — Client)*
- `IHudTarget` *(interface — HUD Target Contract)*
- `IRenderer` *(interface — Widget Renderer)*

### Before
Without a Composite HUD hierarchy, `GameWindow` stores separate references to `PlayerHealthBar`, `ProgressBar`, and `List~ItemSlot~`, manually repeating `SetRenderer`, visibility checks, and `Draw` calls for each element.

```mermaid
classDiagram
    class GameWindow {
        <<static>>
        -healthBar: PlayerHealthBar
        -manaBar: ProgressBar
        -slots: List~ItemSlot~
        +Run(...)$ void
    }

    class PlayerHealthBar {
        +IsVisible: bool
        +SetRenderer(r: IRenderer) void
        +Draw() void
    }

    class ProgressBar {
        +IsVisible: bool
        +SetRenderer(r: IRenderer) void
        +Draw() void
    }

    class ItemSlot {
        +IsVisible: bool
        +SetRenderer(r: IRenderer) void
        +Draw() void
    }

    GameWindow --> PlayerHealthBar
    GameWindow --> ProgressBar
    GameWindow --> "*" ItemSlot
```

### After
```mermaid
classDiagram
    class GameWindow {
        <<static>>
        +Run(mediator: IGameMediator, input: SharedInputState, renderWorldUpdater: RenderWorldUpdater)$ void
    }

    class Widget {
        <<abstract>>
        -_isVisible: bool
        +Bounds: Rectangle
        +Renderer: IRenderer
        +IsVisible: bool
        +SetRenderer(newRenderer: IRenderer) void
        +Draw() void
        #Render()* void
    }

    class WidgetContainer {
        -_children: List~Widget~
        +Children: IReadOnlyList~Widget~
        +Add(child: Widget) void
        +Remove(child: Widget) bool
        +SetRenderer(newRenderer: IRenderer) void
        #Render() void
    }

    class Hotbar {
        -_nextSlotIndex: int
        +SlotSize: float
        +SlotGap: float
        +Slots: IReadOnlyList~ItemSlot~
        +SelectedIndex: int
        +AddSlot(itemName: string, assetId: string) ItemSlot
        +Add(child: Widget) void
        +Remove(child: Widget) bool
        +SelectSlot(index: int) void
        -Relayout() void
    }

    class ItemSlot {
        -_cooldownRatio: float
        +SlotIndex: int
        +ItemName: string
        +AssetId: string
        +IsSelected: bool
        +CooldownRatio: float
        #Render() void
    }

    class ProgressBar {
        +Value: float
        +MaxValue: float
        +BackgroundKey: VisualKey
        +FillKey: VisualKey
        +Axis: ClipAxis
        +FillRatio: float
        #RenderBar(barBounds: Rectangle) void
        #Render() void
    }

    class PlayerHealthBar {
        +PlayerSupplier: Func~Player?~
        +WarningThresholdRatio: float
        #Render() void
    }

    GameWindow --> Widget : hudRoot (Draw / SetRenderer)
    Widget <|-- WidgetContainer
    WidgetContainer "1" o-- "*" Widget : _children
    WidgetContainer <|-- Hotbar
    Hotbar ..> ItemSlot : creates / constrains
    Widget <|-- ItemSlot
    Widget <|-- ProgressBar
    ProgressBar <|-- PlayerHealthBar
```

> **Defense Note (Safety -> Transparency Switch):** The current implementation uses the **Safety** variant, defining `Add`, `Remove`, and `Children` only on `WidgetContainer` so leaf widgets cannot accept child operations at compile time. To switch live to **Transparency**, declare `public virtual IReadOnlyList<Widget> Children => Array.Empty<Widget>()`, `public virtual void Add(Widget child) => throw new NotSupportedException()`, and `public virtual bool Remove(Widget child) => throw new NotSupportedException()` on `Widget`, and mark `WidgetContainer`'s members `override`.

---

## 5. State

### Elements from `model.uml`
- `ISlimeState` *(interface — State)*
- `SlimeIdleState` *(class — ConcreteState)*
- `SlimeWaitingState` *(class — ConcreteState)*
- `SlimeWanderState` *(class — ConcreteState)*
- `SlimeWeakJumpState` *(class — ConcreteState)*
- `SlimeNormalJumpState` *(class — ConcreteState)*
- `Slime` *(class — Context)*
- `SlimeJumpStrategy` *(class — Context Driver / ConcreteStrategy)*
- `IMobMovementStrategy` *(interface — Movement Strategy)*

### Before
Before extracting state classes, `Slime` tracks behavior with a `SlimeStateEnum` field and `SlimeJumpStrategy.UpdateMovement` handles every state's transitions, jump velocities, and cooldown decrements inside one monolithic `switch` statement.

```mermaid
classDiagram
    class Slime {
        +State: SlimeStateEnum
        +JumpTimer: long
        +Velocity: Vector2
    }

    class SlimeStateEnum {
        <<enumeration>>
        Idle
        Waiting
        Wander
        WeakJump
        NormalJump
    }

    class SlimeJumpStrategy {
        +UpdateMovement(mob: Mob, world: World) void
    }

    Slime --> SlimeStateEnum : State
    SlimeJumpStrategy ..> Slime : switch on State
```

### After
```mermaid
classDiagram
    class Slime {
        +DetectionRange: float$
        +JumpVelocity: Vector2$
        +WeakJumpVelocity: Vector2$
        +JumpIntervalTicks: long$
        +JumpTimer: long
        +CurrentState: ISlimeState
    }

    class IMobMovementStrategy {
        <<interface>>
        +UpdateMovement(mob: Mob, world: World) void
    }

    class SlimeJumpStrategy {
        +UpdateMovement(mob: Mob, world: World) void
    }

    class ISlimeState {
        <<interface>>
        +GetNextState(slime: Slime, world: World) ISlimeState
        +OnEnter(slime: Slime, target: Player?) void
        +Update(slime: Slime, world: World, target: Player?) void
    }

    class SlimeIdleState {
        +GetNextState(slime: Slime, world: World) ISlimeState
        +OnEnter(slime: Slime, target: Player?) void
        +Update(slime: Slime, world: World, target: Player?) void
    }

    class SlimeWaitingState {
        +GetNextState(slime: Slime, world: World) ISlimeState
        +OnEnter(slime: Slime, target: Player?) void
        +Update(slime: Slime, world: World, target: Player?) void
    }

    class SlimeWanderState {
        +GetNextState(slime: Slime, world: World) ISlimeState
        +OnEnter(slime: Slime, target: Player?) void
        +Update(slime: Slime, world: World, target: Player?) void
    }

    class SlimeWeakJumpState {
        +GetNextState(slime: Slime, world: World) ISlimeState
        +OnEnter(slime: Slime, target: Player?) void
        +Update(slime: Slime, world: World, target: Player?) void
    }

    class SlimeNormalJumpState {
        +GetNextState(slime: Slime, world: World) ISlimeState
        +OnEnter(slime: Slime, target: Player?) void
        +Update(slime: Slime, world: World, target: Player?) void
    }

    IMobMovementStrategy <|.. SlimeJumpStrategy
    Slime --> SlimeJumpStrategy : MovementStrategy
    Slime "1" o-- "1" ISlimeState : CurrentState
    SlimeJumpStrategy ..> Slime : drives
    SlimeJumpStrategy ..> ISlimeState : GetNextState / OnEnter / Update

    ISlimeState <|.. SlimeIdleState
    ISlimeState <|.. SlimeWaitingState
    ISlimeState <|.. SlimeWanderState
    ISlimeState <|.. SlimeWeakJumpState
    ISlimeState <|.. SlimeNormalJumpState
```

### State Diagram (5 States)
```mermaid
stateDiagram-v2
    [*] --> SlimeIdleState

    SlimeWaitingState : do / if JumpTimer > 0 then JumpTimer--
    SlimeWanderState : entry / Velocity = (facing * 2.0, -4.5), JumpTimer = 72
    SlimeWeakJumpState : entry / Velocity = WeakJumpVelocity, JumpTimer = 72
    SlimeNormalJumpState : entry / Velocity = JumpVelocity, JumpTimer = 72

    SlimeIdleState --> SlimeWaitingState : JumpTimer > 0
    SlimeIdleState --> SlimeIdleState : JumpTimer <= 0 && !isGrounded
    SlimeIdleState --> SlimeWanderState : JumpTimer <= 0 && isGrounded && target == null
    SlimeIdleState --> SlimeWeakJumpState : JumpTimer <= 0 && isGrounded && target != null && !obstacleAhead && |dx| < 3.5 && dy >= -0.5
    SlimeIdleState --> SlimeNormalJumpState : JumpTimer <= 0 && isGrounded && target != null && (obstacleAhead || |dx| >= 3.5 || dy < -0.5)

    SlimeWaitingState --> SlimeWaitingState : JumpTimer > 0
    SlimeWaitingState --> SlimeIdleState : JumpTimer <= 0

    SlimeWanderState --> SlimeWaitingState : JumpTimer > 0
    SlimeWanderState --> SlimeWanderState : JumpTimer <= 0 && (!isGrounded || target == null)
    SlimeWanderState --> SlimeWeakJumpState : JumpTimer <= 0 && isGrounded && target != null && !obstacleAhead && |dx| < 3.5 && dy >= -0.5
    SlimeWanderState --> SlimeNormalJumpState : JumpTimer <= 0 && isGrounded && target != null && (obstacleAhead || |dx| >= 3.5 || dy < -0.5)

    SlimeWeakJumpState --> SlimeIdleState : next tick (unconditional)
    SlimeNormalJumpState --> SlimeIdleState : next tick (unconditional)
```

---

## 6. Proxy

### Elements from `model.uml`
- `ITexture` *(interface — Subject)*
- `RealTexture` *(sealed class — RealSubject)*
- `TextureProxy` *(sealed class — Virtual Proxy)*
- `TextureLoadState` *(enumeration — Proxy Load State)*
- `TextureLoader` *(class — Background Loader)*
- `SpriteFlyweight` *(class — Client / Factory)*
- `AssetRegistry` *(static class — Path Resolver)*
- `AssetId` *(enumeration — Asset Key)*

### Before
Without `TextureProxy`, `SpriteFlyweight.Get` instantiates `RealTexture` eagerly on the main render thread via `Raylib.LoadTexture`, blocking frame rendering while textures load from disk.

```mermaid
classDiagram
    class SpriteFlyweight {
        -textures: Dictionary~AssetId, RealTexture~
        +Get(asset: AssetId) RealTexture
    }

    class RealTexture {
        <<sealed>>
        -texture: Texture2D
        +AssetId: AssetId
        +GetTexture() Texture2D
    }

    class AssetRegistry {
        <<static>>
        +GetPath(asset: AssetId)$ string
    }

    SpriteFlyweight "1" o-- "*" RealTexture : eagerly loads on main thread
    SpriteFlyweight ..> AssetRegistry : GetPath
```

### After
```mermaid
classDiagram
    class ITexture {
        <<interface>>
        +AssetId: AssetId
        +IsLoadedSuccessfully: bool
        +GetTexture() Texture2D
        +Dispose() void
    }

    class RealTexture {
        <<sealed>>
        -texture: Texture2D
        -disposed: bool
        +AssetId: AssetId
        +IsLoadedSuccessfully: bool
        +RealTexture(assetId: AssetId, image: Image)
        +RealTexture(assetId: AssetId, path: string)
        +GetTexture() Texture2D
        +Dispose() void
    }

    class TextureProxy {
        <<sealed>>
        -placeholder: Texture2D
        -realTexture: RealTexture?
        -image: Image
        -imageLoaded: int
        -disposed: bool
        +AssetId: AssetId
        +IsLoadedSuccessfully: bool
        +State: TextureLoadState
        +TextureProxy(loader: TextureLoader, assetId: AssetId, placeholder: Texture2D)
        +GetTexture() Texture2D
        +SetImage(image: Image) void
        +SetFailed() void
        +Dispose() void
    }

    class TextureLoadState {
        <<enumeration>>
        Loading
        ReadyForUpload
        Loaded
        Failed
    }

    class TextureLoader {
        -requests: BlockingCollection~ValueTuple~
        -worker: Thread
        -disposed: bool
        +Load(proxy: TextureProxy, path: string) void
        -LoadLoop() void
        +Dispose() void
    }

    class SpriteFlyweight {
        -textures: Dictionary~AssetId, ITexture~
        -loader: TextureLoader
        -placeholder: Texture2D
        +Get(asset: AssetId) ITexture
        +Dispose() void
    }

    ITexture <|.. RealTexture
    ITexture <|.. TextureProxy
    TextureProxy "1" o-- "0..1" RealTexture : realTexture
    TextureProxy --> TextureLoadState : State
    TextureProxy <--> TextureLoader : Load / SetImage / SetFailed
    SpriteFlyweight "1" *-- "1" TextureLoader : loader
    SpriteFlyweight "1" o-- "*" ITexture : textures
    SpriteFlyweight ..> TextureProxy : creates
```

> **Defense Note (Swapping Proxy Variants):** Because `SpriteFlyweight` and all renderers program strictly against `ITexture`, swapping or wrapping `TextureProxy` with a `ProtectionTextureProxy` or `LoggingTextureProxy` implementing `ITexture` requires changing only the single proxy construction line in `SpriteFlyweight.Get`.

---

## 7. Chain of Responsibility

### Elements from `model.uml`
- `CommandFactory` *(abstract class — Client / Chain Assembler)*
- `ClientCommandFactory` *(sealed class — Concrete Client)*
- `ServerCommandFactory` *(sealed class — Concrete Client)*
- `CommandHandler` *(abstract class — Handler)*
- `CommandHandlerResult` *(sealed class — Handling Result)*
- `Command` *(abstract class — Produced Command)*
- `SetLogLevelCommandHandler` *(sealed class — ConcreteHandler)*
- `SetLogCategoryCommandHandler` *(sealed class — ConcreteHandler)*
- `RemoveCommandHandler` *(sealed class — ConcreteHandler)*
- `DumpEntitiesCommandHandler` *(sealed class — ConcreteHandler)*
- `SaveWorldCommandHandler` *(sealed class — ConcreteHandler)*
- `RestoreWorldCommandHandler` *(sealed class — ConcreteHandler)*
- `ShowHUDCommandHandler` *(sealed class — ConcreteHandler)*
- `HideHUDCommandHandler` *(sealed class — ConcreteHandler)*
- `StopServerCommandHandler` *(sealed class — ConcreteHandler)*

### Before
A single monolithic `CommandFactory.Create(input)` method parsed every client, server, and shared command in one long `if / else if` chain, coupling all command grammars and dependencies inside one class.

```mermaid
classDiagram
    class ConsoleUI {
        -CommandFactory _commandFactory
        -ExecuteCommand(string input) void
    }

    class CommandFactory {
        +Create(string input) CommandHandlerResult
        -ParseSetLogLevel(string[] parts) CommandHandlerResult
        -ParseRemove(string[] parts) CommandHandlerResult
        -ParseDumpEntities(string[] parts) CommandHandlerResult
        -ParseShowHUD(string[] parts) CommandHandlerResult
        -ParseStop(string[] parts) CommandHandlerResult
    }

    class Command {
        <<abstract>>
        +Execute()* CommandResult
        +Undo()* CommandResult
    }

    ConsoleUI --> CommandFactory
    CommandFactory ..> Command : creates all concrete commands
```

### After
```mermaid
classDiagram
    class CommandFactory {
        <<abstract>>
        -CommandHandler _firstHandler
        #CreateSharedHandlers(IGameMediator mediator)$ CommandHandler
        +Create(string input) CommandHandlerResult
        +GetHelp() string
    }

    class ClientCommandFactory {
        <<sealed>>
        -CreateHandlers(IGameMediator mediator)$ CommandHandler
    }

    class ServerCommandFactory {
        <<sealed>>
        -CreateHandlers(IGameMediator mediator, Action requestStop)$ CommandHandler
    }

    class CommandHandler {
        <<abstract>>
        #CommandHandler? Next
        +string CommandName*
        +string Description*
        +SetNext(CommandHandler next) CommandHandler
        +Handle(string input) CommandHandlerResult
        #TryHandle(string input)* CommandHandlerResult
        +GetEnumerator() IEnumerator~CommandHandler~
    }

    class CommandHandlerResult {
        <<sealed>>
        +Command? Command
        +string? Error
        +bool Handled
        +Success(Command command)$ CommandHandlerResult
        +Fail(string error)$ CommandHandlerResult
        +NotHandled()$ CommandHandlerResult
    }

    class Command {
        <<abstract>>
        +Execute()* CommandResult
        +Undo()* CommandResult
    }

    class SetLogLevelCommandHandler {
        <<sealed>>
        +string CommandName
        +string Description
        #TryHandle(string input) CommandHandlerResult
    }

    class SetLogCategoryCommandHandler {
        <<sealed>>
        +string CommandName
        +string Description
        #TryHandle(string input) CommandHandlerResult
    }

    class RemoveCommandHandler {
        <<sealed>>
        -IGameMediator _mediator
        +string CommandName
        +string Description
        #TryHandle(string input) CommandHandlerResult
    }

    class DumpEntitiesCommandHandler {
        <<sealed>>
        -IGameMediator _mediator
        +string CommandName
        +string Description
        #TryHandle(string input) CommandHandlerResult
    }

    class SaveWorldCommandHandler {
        <<sealed>>
        -IGameMediator _mediator
        +string CommandName
        +string Description
        #TryHandle(string input) CommandHandlerResult
    }

    class RestoreWorldCommandHandler {
        <<sealed>>
        -IGameMediator _mediator
        +string CommandName
        +string Description
        #TryHandle(string input) CommandHandlerResult
    }

    class ShowHUDCommandHandler {
        <<sealed>>
        -IGameMediator _mediator
        +string CommandName
        +string Description
        #TryHandle(string input) CommandHandlerResult
    }

    class HideHUDCommandHandler {
        <<sealed>>
        -IGameMediator _mediator
        +string CommandName
        +string Description
        #TryHandle(string input) CommandHandlerResult
    }

    class StopServerCommandHandler {
        <<sealed>>
        -Action _requestStop
        +string CommandName
        +string Description
        #TryHandle(string input) CommandHandlerResult
    }

    CommandFactory <|-- ClientCommandFactory
    CommandFactory <|-- ServerCommandFactory
    CommandFactory o-- "1" CommandHandler : _firstHandler
    CommandHandler o-- "0..1" CommandHandler : Next
    CommandHandler ..> CommandHandlerResult : returns
    CommandHandlerResult o-- "0..1" Command : Command

    CommandHandler <|-- SetLogLevelCommandHandler
    CommandHandler <|-- SetLogCategoryCommandHandler
    CommandHandler <|-- RemoveCommandHandler
    CommandHandler <|-- DumpEntitiesCommandHandler
    CommandHandler <|-- SaveWorldCommandHandler
    CommandHandler <|-- RestoreWorldCommandHandler
    CommandHandler <|-- ShowHUDCommandHandler
    CommandHandler <|-- HideHUDCommandHandler
    CommandHandler <|-- StopServerCommandHandler
```

---

## 8. Visitor

### Elements from `model.uml`
- `IEntityVisitor` *(interface — Visitor)*
- `JsonEntityVisitor` *(sealed class — ConcreteVisitor)*
- `XmlEntityVisitor` *(sealed class — ConcreteVisitor)*
- `TxtEntityVisitor` *(sealed class — ConcreteVisitor)*
- `EntityFormat` *(enum — Export Format Selector)*
- `Entity` *(abstract class — Element)*
- `Mob` *(abstract class — Element Subclass)*
- `Bullet` *(abstract class — Element Subclass)*
- `Player` *(class — ConcreteElement)*
- `Bat` *(class — ConcreteElement)*
- `Cow` *(class — ConcreteElement)*
- `Eagle` *(class — ConcreteElement)*
- `Harpy` *(class — ConcreteElement)*
- `Slime` *(class — ConcreteElement)*
- `Spider` *(class — ConcreteElement)*
- `HeavyBullet` *(class — ConcreteElement)*
- `PiercingBullet` *(class — ConcreteElement)*
- `SimpleBullet` *(class — ConcreteElement)*
- `DumpEntitiesCommand` *(sealed class — Client)*

### Before
Every `Entity` subclass had to implement `ToJson()`, `ToXml()`, and `ToTxt()` directly, mixing export format details into domain entities and requiring edits across all entity classes for every new format.

```mermaid
classDiagram
    class DumpEntitiesCommand {
        <<sealed>>
        -EntityFormat _format
        +Execute() CommandResult
    }

    class Entity {
        <<abstract>>
        +EntityId Id
        +Vector2 Position
        +ToJson()* string
        +ToXml()* string
        +ToTxt()* string
    }

    class Player {
        +ToJson() string
        +ToXml() string
        +ToTxt() string
    }

    class Slime {
        +ToJson() string
        +ToXml() string
        +ToTxt() string
    }

    class SimpleBullet {
        +ToJson() string
        +ToXml() string
        +ToTxt() string
    }

    Entity <|-- Player
    Entity <|-- Slime
    Entity <|-- SimpleBullet
    DumpEntitiesCommand ..> Entity
```

### After
```mermaid
classDiagram
    class IEntityVisitor {
        <<interface>>
        +Visit(Player player) void
        +Visit(HeavyBullet bullet) void
        +Visit(PiercingBullet bullet) void
        +Visit(SimpleBullet bullet) void
        +Visit(Bat bat) void
        +Visit(Cow cow) void
        +Visit(Eagle eagle) void
        +Visit(Harpy harpy) void
        +Visit(Slime slime) void
        +Visit(Spider spider) void
        +GetResult() string
    }

    class JsonEntityVisitor {
        <<sealed>>
        -MemoryStream _stream
        -Utf8JsonWriter _writer
        +Visit(Player player) void
        +Visit(Slime slime) void
        +Visit(SimpleBullet bullet) void
        +GetResult() string
    }

    class XmlEntityVisitor {
        <<sealed>>
        -StringWriter _stringWriter
        -XmlWriter _writer
        +Visit(Player player) void
        +Visit(Slime slime) void
        +Visit(SimpleBullet bullet) void
        +GetResult() string
    }

    class TxtEntityVisitor {
        <<sealed>>
        -StringBuilder _builder
        +Visit(Player player) void
        +Visit(Slime slime) void
        +Visit(SimpleBullet bullet) void
        +GetResult() string
    }

    class EntityFormat {
        <<enumeration>>
        Xml
        Json
        Txt
    }

    class DumpEntitiesCommand {
        <<sealed>>
        -IGameMediator _mediator
        -EntityFilter _filter
        -EntityFormat _format
        +Execute() CommandResult
        +Undo() CommandResult
    }

    class Entity {
        <<abstract>>
        +EntityId Id
        +Vector2 Position
        +Accept(IEntityVisitor visitor)* void
    }

    class Mob {
        <<abstract>>
        +int Health
        +int MaxHealth
        +Vector2 Velocity
    }

    class Bullet {
        <<abstract>>
        +EntityId FiredBy
        +int Damage
        +Vector2 Velocity
    }

    class Player {
        +Guid UserId
        +Accept(IEntityVisitor visitor) void
    }

    class Bat {
        +Accept(IEntityVisitor visitor) void
    }

    class Cow {
        +Accept(IEntityVisitor visitor) void
    }

    class Eagle {
        +Accept(IEntityVisitor visitor) void
    }

    class Harpy {
        +Accept(IEntityVisitor visitor) void
    }

    class Slime {
        +long JumpTimer
        +Accept(IEntityVisitor visitor) void
    }

    class Spider {
        +Accept(IEntityVisitor visitor) void
    }

    class HeavyBullet {
        +Accept(IEntityVisitor visitor) void
    }

    class PiercingBullet {
        +Accept(IEntityVisitor visitor) void
    }

    class SimpleBullet {
        +Accept(IEntityVisitor visitor) void
    }

    IEntityVisitor <|.. JsonEntityVisitor
    IEntityVisitor <|.. XmlEntityVisitor
    IEntityVisitor <|.. TxtEntityVisitor

    Entity <|-- Player
    Entity <|-- Mob
    Entity <|-- Bullet

    Mob <|-- Bat
    Mob <|-- Cow
    Mob <|-- Eagle
    Mob <|-- Harpy
    Mob <|-- Slime
    Mob <|-- Spider

    Bullet <|-- HeavyBullet
    Bullet <|-- PiercingBullet
    Bullet <|-- SimpleBullet

    Entity ..> IEntityVisitor : Accept(visitor)
    DumpEntitiesCommand --> EntityFormat : _format
    DumpEntitiesCommand ..> IEntityVisitor : creates & visits
    DumpEntitiesCommand ..> Entity : iterates
```

---

## 9. Interpreter

### Elements from `model.uml`
- `Expression` *(abstract class — AbstractExpression)*
- `IdExpression` *(sealed class — TerminalExpression)*
- `TypeExpression` *(sealed class — TerminalExpression)*
- `AndExpression` *(sealed class — NonterminalExpression)*
- `OrExpression` *(sealed class — NonterminalExpression)*
- `NotExpression` *(sealed class — NonterminalExpression)*
- `EntityFilter` *(sealed class — Interpreted Predicate Result)*
- `EntityFilterInterpreter` *(static class — Interpreter Entry Point)*
- `Lexer` *(sealed class — Tokenizer)*
- `Parser` *(sealed class — Recursive-Descent AST Builder)*
- `Token` *(sealed class — Lexical Token)*
- `TokenType` *(enum — Token Kind)*
- `RemoveCommandHandler` *(sealed class — Client)*
- `DumpEntitiesCommandHandler` *(sealed class — Client)*

### Before
`RemoveCommandHandler` and `DumpEntitiesCommandHandler` could only parse fixed single flags (`remove-by-id`, `remove-by-type`), with no composable boolean grammar for combining or negating filters.

```mermaid
classDiagram
    class RemoveCommandHandler {
        <<sealed>>
        #TryHandle(string input) CommandHandlerResult
    }

    class DumpEntitiesCommandHandler {
        <<sealed>>
        #TryHandle(string input) CommandHandlerResult
    }

    class EntityFilter {
        <<sealed>>
        -Func~Entity, bool~ _predicate
        +Matches(Entity entity) bool
        +ById(EntityId id)$ EntityFilter
        +ByType(Type type)$ EntityFilter
    }

    RemoveCommandHandler ..> EntityFilter : single flag only
    DumpEntitiesCommandHandler ..> EntityFilter : single flag only
```

### After
```mermaid
classDiagram
    class RemoveCommandHandler {
        <<sealed>>
        -IGameMediator _mediator
        #TryHandle(string input) CommandHandlerResult
    }

    class DumpEntitiesCommandHandler {
        <<sealed>>
        -IGameMediator _mediator
        #TryHandle(string input) CommandHandlerResult
    }

    class EntityFilterInterpreter {
        +Parse(string input)$ EntityFilter
    }

    class Lexer {
        <<sealed>>
        -string _input
        -int _position
        +Tokenize() List~Token~
        -ReadIdentifier() Token
    }

    class Parser {
        <<sealed>>
        -List~Token~ _tokens
        -int _position
        +Parse() Expression
        -ParseOr() Expression
        -ParseAnd() Expression
        -ParseUnary() Expression
        -ParsePrimary() Expression
        -ParseCondition() Expression
    }

    class Token {
        <<sealed>>
        +TokenType Type
        +string Value
        +int Position
    }

    class TokenType {
        <<enumeration>>
        Identifier
        Equals
        And
        Or
        Not
        LeftParenthesis
        RightParenthesis
        EndOfInput
    }

    class Expression {
        <<abstract>>
        +Interpret()* EntityFilter
        +GetChildren()* IEnumerable~Expression~
        +GetEnumerator() IEnumerator~Expression~
    }

    class IdExpression {
        <<sealed>>
        -EntityId _id
        +Interpret() EntityFilter
        +GetChildren() IEnumerable~Expression~
    }

    class TypeExpression {
        <<sealed>>
        -Type _type
        +Interpret() EntityFilter
        +GetChildren() IEnumerable~Expression~
    }

    class AndExpression {
        <<sealed>>
        -Expression _left
        -Expression _right
        +Interpret() EntityFilter
        +GetChildren() IEnumerable~Expression~
    }

    class OrExpression {
        <<sealed>>
        -Expression _left
        -Expression _right
        +Interpret() EntityFilter
        +GetChildren() IEnumerable~Expression~
    }

    class NotExpression {
        <<sealed>>
        -Expression _expression
        +Interpret() EntityFilter
        +GetChildren() IEnumerable~Expression~
    }

    class EntityFilter {
        <<sealed>>
        -Func~Entity, bool~ _predicate
        +Matches(Entity entity) bool
        +ById(EntityId id)$ EntityFilter
        +ByType(Type type)$ EntityFilter
    }

    RemoveCommandHandler ..> EntityFilterInterpreter : Parse(expr)
    DumpEntitiesCommandHandler ..> EntityFilterInterpreter : Parse(expr)

    EntityFilterInterpreter ..> Lexer : tokenizes
    EntityFilterInterpreter ..> Parser : builds AST
    EntityFilterInterpreter ..> Expression : evaluates
    EntityFilterInterpreter ..> EntityFilter : returns

    Lexer ..> Token : creates
    Token --> TokenType : Type
    Parser o-- Token : _tokens
    Parser ..> Expression : constructs

    Expression <|-- IdExpression
    Expression <|-- TypeExpression
    Expression <|-- AndExpression
    Expression <|-- OrExpression
    Expression <|-- NotExpression

    AndExpression *-- "2" Expression : _left, _right
    OrExpression *-- "2" Expression : _left, _right
    NotExpression *-- "1" Expression : _expression

    Expression ..> EntityFilter : Interpret()
```

---

## 10. Mediator

### Elements from `model.uml`
- `IGameMediator` *(interface — Mediator)*
- `ClientMediator` *(sealed class — ConcreteMediator)*
- `ServerMediator` *(sealed class — ConcreteMediator)*
- `IHudTarget` *(interface — HUD Colleague Abstraction)*
- `Widget` *(abstract class — HUD Colleague)*
- `GameWindow` *(static class — Rendering & Input Colleague)*
- `LocalServer` *(class — Client Simulation Colleague)*
- `RemoteServer` *(class — Dedicated Server Colleague)*
- `ConsoleUI` *(sealed class — Console Output & Command Colleague)*
- `ShowHUDCommand` *(sealed class — Console Command Colleague)*
- `HideHUDCommand` *(sealed class — Console Command Colleague)*
- `RemoveCommand` *(sealed class — Console Command Colleague)*
- `DumpEntitiesCommand` *(sealed class — Console Command Colleague)*

### Before
`GameWindow` called `LocalServer` directly and exposed static HUD state for console commands to mutate, creating tight peer-to-peer coupling with no way for `GameWindow` or `LocalServer` to notify `ConsoleUI` or restore the HUD.

```mermaid
classDiagram
    class GameWindow {
        +WidgetContainer hudRoot$
        +Run(LocalServer server)$ void
    }

    class LocalServer {
        +GetLocalPlayer() Player?
        +RemoveEntities(EntityFilter filter) CommandResult
        +Stop() void
    }

    class HideHUDCommand {
        <<sealed>>
        +Execute() CommandResult
    }

    class ConsoleUI {
        <<sealed>>
        +WriteLine(string message) void
    }

    GameWindow --> LocalServer : calls directly
    HideHUDCommand --> GameWindow : mutates static hudRoot
    ConsoleUI ..> HideHUDCommand : executes
```

### After
```mermaid
classDiagram
    class IGameMediator {
        <<interface>>
        +RemoveEntities(EntityFilter filter) CommandResult
        +GetEntities(EntityFilter filter) IReadOnlyList~Entity~
        +ShowHUD() Result~bool, string~
        +HideHUD() Result~bool, string~
        +GetLocalPlayer() Player?
        +RegisterHud(IHudTarget hud) void
        +NotifyRendererChanged(string rendererName) void
        +NotifyHudElementToggled(string elementName, bool isVisible) void
        +NotifyPlayerDamaged(int health, int maxHealth) void
        +Stop() void
        +SaveWorldState() CommandResult
        +RestoreWorldState() CommandResult
    }

    class ClientMediator {
        <<sealed>>
        -LocalServer _localServer
        -IHudTarget? _hud
        -ConsoleUI? _console
        +RegisterConsole(ConsoleUI console) void
        +RegisterHud(IHudTarget hud) void
        +RemoveEntities(EntityFilter filter) CommandResult
        +GetEntities(EntityFilter filter) IReadOnlyList~Entity~
        +ShowHUD() Result~bool, string~
        +HideHUD() Result~bool, string~
        +GetLocalPlayer() Player?
        +NotifyRendererChanged(string rendererName) void
        +NotifyHudElementToggled(string elementName, bool isVisible) void
        +NotifyPlayerDamaged(int health, int maxHealth) void
        +Stop() void
        +SaveWorldState() CommandResult
        +RestoreWorldState() CommandResult
    }

    class ServerMediator {
        <<sealed>>
        -RemoteServer _server
        +RemoveEntities(EntityFilter filter) CommandResult
        +GetEntities(EntityFilter filter) IReadOnlyList~Entity~
        +Stop() void
        +SaveWorldState() CommandResult
        +RestoreWorldState() CommandResult
    }

    class IHudTarget {
        <<interface>>
        +bool IsVisible
    }

    class Widget {
        <<abstract>>
        +bool IsVisible
        +Draw() void
    }

    class GameWindow {
        +Run(IGameMediator mediator, SharedInputState input, RenderWorldUpdater renderWorldUpdater)$ void
    }

    class LocalServer {
        -IGameMediator? _mediator
        +bool RemotePlay
        +SetMediator(IGameMediator mediator) void
        +GetLocalPlayer() Player?
        +RemoveEntities(EntityFilter filter) CommandResult
        +GetEntities(EntityFilter filter) List~Entity~
        +SaveWorldState() CommandResult
        +RestoreWorldState() CommandResult
        +Stop() void
    }

    class RemoteServer {
        +RemoveEntities(EntityFilter filter) CommandResult
        +GetEntities(EntityFilter filter) List~Entity~
        +SaveWorldState() CommandResult
        +RestoreWorldState() CommandResult
        +Stop() void
    }

    class ConsoleUI {
        <<sealed>>
        -CommandFactory _commandFactory
        +WriteLine(string message) void
        +Run() void
    }

    class ShowHUDCommand {
        <<sealed>>
        -IGameMediator _mediator
        +Execute() CommandResult
        +Undo() CommandResult
    }

    class HideHUDCommand {
        <<sealed>>
        -IGameMediator _mediator
        +Execute() CommandResult
        +Undo() CommandResult
    }

    class RemoveCommand {
        <<sealed>>
        -IGameMediator _mediator
        -EntityFilter _filter
        +Execute() CommandResult
        +Undo() CommandResult
    }

    class DumpEntitiesCommand {
        <<sealed>>
        -IGameMediator _mediator
        -EntityFilter _filter
        -EntityFormat _format
        +Execute() CommandResult
        +Undo() CommandResult
    }

    IGameMediator <|.. ClientMediator
    IGameMediator <|.. ServerMediator
    IHudTarget <|.. Widget

    ClientMediator --> LocalServer : _localServer
    ClientMediator o-- "0..1" IHudTarget : _hud
    ClientMediator o-- "0..1" ConsoleUI : _console
    ServerMediator --> RemoteServer : _server

    LocalServer --> IGameMediator : _mediator
    GameWindow ..> IGameMediator : registers HUD & notifies
    ShowHUDCommand --> IGameMediator : _mediator
    HideHUDCommand --> IGameMediator : _mediator
    RemoveCommand --> IGameMediator : _mediator
    DumpEntitiesCommand --> IGameMediator : _mediator
```

---

## 11. Memento

### Elements from `model.uml`
- `World` *(class — Originator)*
- `WorldMemento` *(private sealed nested class — ConcreteMemento)*
- `IWorldMemento` *(interface — Narrow Memento Interface)*
- `WorldHistory` *(sealed class — Caretaker)*
- `LocalServer` *(class — Client / Client-Side Host)*
- `RemoteServer` *(class — Client / Server-Side Host)*
- `SaveWorldCommand` *(sealed class — Command Triggering Save)*
- `RestoreWorldCommand` *(sealed class — Command Triggering Restore)*
- `IGameMediator` *(interface — Mediator Forwarding Save/Restore)*

### Before
`WorldHistory` stored raw `World` copies directly in a `Stack<World>`, exposing mutable `Blocks` and `Entities` lists to any external caller and breaking state encapsulation.

```mermaid
classDiagram
    class World {
        +long Tick
        +List~Block~ Blocks
        +List~Entity~ Entities
        +EntityId NextEntityId
        +Copy() World
    }

    class WorldHistory {
        <<sealed>>
        -Stack~World~ _snapshots
        +Save(World world) void
        +Pop() World
    }

    class LocalServer {
        -World world
        -WorldHistory _worldHistory
        +SaveWorldState() CommandResult
        +RestoreWorldState() CommandResult
    }

    WorldHistory o-- "0..*" World : exposes mutable copies
    LocalServer *-- WorldHistory
    LocalServer --> World
```

### After
```mermaid
classDiagram
    class IWorldMemento {
        <<interface>>
    }

    class World {
        +long Tick
        +List~Block~ Blocks
        +List~Entity~ Entities
        +EntityId NextEntityId
        +CreateMemento() IWorldMemento
        +Restore(IWorldMemento memento) void
        +Copy() World
    }

    class WorldMemento {
        <<sealed>>
        +List~Block~ Blocks
        +List~Entity~ Entities
        +EntityId NextEntityId
    }

    class WorldHistory {
        <<sealed>>
        -Stack~IWorldMemento~ _mementos
        +int Count
        +Save(IWorldMemento memento) void
        +Pop() IWorldMemento
        +TryPop(out IWorldMemento? memento) bool
    }

    class LocalServer {
        -World world
        -WorldHistory _worldHistory
        +SaveWorldState() CommandResult
        +RestoreWorldState() CommandResult
    }

    class RemoteServer {
        -World world
        -WorldHistory _worldHistory
        +SaveWorldState() CommandResult
        +RestoreWorldState() CommandResult
    }

    class IGameMediator {
        <<interface>>
        +SaveWorldState() CommandResult
        +RestoreWorldState() CommandResult
    }

    class SaveWorldCommand {
        <<sealed>>
        -IGameMediator _mediator
        +Execute() CommandResult
        +Undo() CommandResult
    }

    class RestoreWorldCommand {
        <<sealed>>
        -IGameMediator _mediator
        +Execute() CommandResult
        +Undo() CommandResult
    }

    IWorldMemento <|.. WorldMemento
    World *-- WorldMemento : private nested
    World ..> IWorldMemento : CreateMemento / Restore
    WorldHistory o-- "0..*" IWorldMemento : _mementos

    LocalServer *-- WorldHistory : _worldHistory
    LocalServer --> World : world
    RemoteServer *-- WorldHistory : _worldHistory
    RemoteServer --> World : world

    SaveWorldCommand --> IGameMediator : _mediator
    RestoreWorldCommand --> IGameMediator : _mediator
    IGameMediator ..> LocalServer : via ClientMediator
    IGameMediator ..> RemoteServer : via ServerMediator
```
