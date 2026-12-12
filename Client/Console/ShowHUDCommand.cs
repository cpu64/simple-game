using System;

public sealed class ShowHUDCommand : Command
{
    private bool _previous;

    private readonly IGameMediator _mediator;

    public ShowHUDCommand(IGameMediator mediator)
    {
        _mediator = mediator;
    }

    private static string GetStateDescription(bool shown) => shown ? "shown" : "hidden";

    public override CommandResult Execute()
    {
        Result<bool, string> result = _mediator.ShowHUD();

        if (result.IsSuccess)
        {
            _previous = result.Value;
            return CommandResult.Ok($"The HUD is now {GetStateDescription(result.Value)}.");
        }

        return CommandResult.Fail(result.Error);
    }

    public override CommandResult Undo()
    {
        Result<bool, string> result = _previous ? _mediator.ShowHUD() : _mediator.HideHUD();

        if (result.IsSuccess)
        {
            return CommandResult.Ok($"The HUD is now {GetStateDescription(_previous)}.");
        }

        return CommandResult.Fail(result.Error);
    }
}
