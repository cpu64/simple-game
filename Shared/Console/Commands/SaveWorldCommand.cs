public sealed class SaveWorldCommand : Command
{
    private readonly IGameMediator _mediator;

    public SaveWorldCommand(IGameMediator mediator)
    {
        _mediator = mediator;
    }

    public override CommandResult Execute()
    {
        return _mediator.SaveWorldState();
    }

    public override CommandResult Undo()
    {
        return CommandResult.Fail("Save world command cannot be undone.");
    }
}
