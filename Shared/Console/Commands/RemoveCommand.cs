public sealed class RemoveCommand : Command
{
    private readonly IGameMediator _mediator;
    private readonly EntityFilter _filter;

    public RemoveCommand(IGameMediator mediator, EntityFilter filter)
    {
        _mediator = mediator;
        _filter = filter;
    }

    public override CommandResult Execute()
    {
        return _mediator.RemoveEntities(_filter);
    }

    public override CommandResult Undo()
    {
        return CommandResult.Fail("Remove command cannot be undone.");
    }
}
