using System;

public sealed class SaveWorldCommandHandler : CommandHandler
{
    private readonly IGameMediator _mediator;

    public override string CommandName => "save-world";

    public override string Description => "Saves a snapshot of the current world state.";

    public SaveWorldCommandHandler(IGameMediator mediator)
    {
        _mediator = mediator;
    }

    protected override CommandHandlerResult TryHandle(string input)
    {
        if (input.Trim().Equals(CommandName, StringComparison.OrdinalIgnoreCase))
        {
            return CommandHandlerResult.Success(new SaveWorldCommand(_mediator));
        }

        return CommandHandlerResult.NotHandled();
    }
}
