using System.Collections.Generic;

public sealed class ClientMediator : IGameMediator
{
    private readonly LocalServer _localServer;

    public ClientMediator(LocalServer localServer)
    {
        _localServer = localServer;
    }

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

    public Result<bool, string> ShowHUD()
    {
        Result<bool, string> result = Result<bool, string>.Ok(GameWindow.hudRoot.IsVisible);
        GameWindow.hudRoot.IsVisible = true;
        return result;
    }

    public Result<bool, string> HideHUD()
    {
        Result<bool, string> result = Result<bool, string>.Ok(GameWindow.hudRoot.IsVisible);
        GameWindow.hudRoot.IsVisible = false;
        return result;
    }
}
