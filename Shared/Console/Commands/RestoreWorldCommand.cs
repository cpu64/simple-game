public sealed class RestoreWorldCommand : Command
{
    private readonly IGameMediator _mediator;

    public RestoreWorldCommand(IGameMediator mediator)
    {
        _mediator = mediator;
    }

    public override CommandResult Execute()
    {
        return _mediator.RestoreWorldState();
    }

    public override CommandResult Undo()
    {
        return CommandResult.Fail("Restore world command cannot be undone.");
    }
}
