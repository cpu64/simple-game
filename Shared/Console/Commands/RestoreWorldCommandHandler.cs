using System;

public sealed class RestoreWorldCommandHandler : CommandHandler
{
    private readonly IGameMediator _mediator;

    public override string CommandName => "restore-world";

    public override string Description => "Restores the last saved world state snapshot.";

    public RestoreWorldCommandHandler(IGameMediator mediator)
    {
        _mediator = mediator;
    }

    protected override CommandHandlerResult TryHandle(string input)
    {
        if (input.Trim().Equals(CommandName, StringComparison.OrdinalIgnoreCase))
        {
            return CommandHandlerResult.Success(new RestoreWorldCommand(_mediator));
        }

        return CommandHandlerResult.NotHandled();
    }
}
