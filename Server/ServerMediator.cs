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
}
