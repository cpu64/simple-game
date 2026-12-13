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
