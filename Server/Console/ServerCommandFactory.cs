using System;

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
