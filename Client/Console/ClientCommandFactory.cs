public sealed class ClientCommandFactory : CommandFactory
{
    public ClientCommandFactory()
        : base(CreateHandlers()) { }

    private static CommandHandler CreateHandlers()
    {
        return CreateSharedHandlers();
    }
}
