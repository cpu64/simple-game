using System;

public sealed class HideHUDCommandHandler : CommandHandler
{
    public override string CommandName => "hide-hud";

    public override string Description => "Hides the HUD.";

    private readonly IGameMediator _mediator;

    public HideHUDCommandHandler(IGameMediator mediator)
    {
        _mediator = mediator;
    }

    protected override CommandHandlerResult TryHandle(string input)
    {
        if (input.Trim().Equals(CommandName, StringComparison.OrdinalIgnoreCase))
        {
            return CommandHandlerResult.Success(new HideHUDCommand(_mediator));
        }

        return CommandHandlerResult.NotHandled();
    }
}
