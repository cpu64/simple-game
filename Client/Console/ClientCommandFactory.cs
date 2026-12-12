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
