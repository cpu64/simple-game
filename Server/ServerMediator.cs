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
}
