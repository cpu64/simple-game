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
}
