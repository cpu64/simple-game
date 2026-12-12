using System;

public sealed class ShowHUDCommandHandler : CommandHandler
{
    public override string CommandName => "show-hud";

    public override string Description => "Shows the HUD.";

    private readonly IGameMediator _mediator;

    public ShowHUDCommandHandler(IGameMediator mediator)
    {
        _mediator = mediator;
    }

    protected override CommandHandlerResult TryHandle(string input)
    {
        if (input.Trim().Equals(CommandName, StringComparison.OrdinalIgnoreCase))
        {
            return CommandHandlerResult.Success(new ShowHUDCommand(_mediator));
        }

        return CommandHandlerResult.NotHandled();
    }
}
