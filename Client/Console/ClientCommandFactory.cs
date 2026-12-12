public sealed class ClientCommandFactory : CommandFactory
{
    public ClientCommandFactory(IGameMediator mediator)
        : base(CreateHandlers(mediator)) { }

    private static CommandHandler CreateHandlers(IGameMediator mediator)
    {
        return CreateSharedHandlers(mediator);
    }
}
