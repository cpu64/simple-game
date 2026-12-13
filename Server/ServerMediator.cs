using System.Collections.Generic;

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
