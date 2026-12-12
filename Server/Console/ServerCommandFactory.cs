using System;

public sealed class ServerCommandFactory : CommandFactory
{
    public ServerCommandFactory(Action requestStop)
        : base(CreateHandlers(requestStop)) { }

    private static CommandHandler CreateHandlers(Action requestStop)
    {
        CommandHandler server = new StopServerCommandHandler(requestStop);

        server.SetNext(CreateSharedHandlers());

        return server;
    }
}
