public sealed class DumpEntitiesCommand : Command
{
    private readonly IGameMediator _mediator;
    private readonly EntityFilter _filter;
    private readonly EntityFormat _format;

    public DumpEntitiesCommand(IGameMediator mediator, EntityFilter filter, EntityFormat format)
    {
        _mediator = mediator;
        _filter = filter;
        _format = format;
    }

    public override CommandResult Execute()
    {
        IReadOnlyList<Entity> entities = _mediator.GetEntities(_filter);

        IEntityVisitor visitor = _format switch
        {
            EntityFormat.Xml => new XmlEntityVisitor(),
            EntityFormat.Json => new JsonEntityVisitor(),
            EntityFormat.Txt => new TxtEntityVisitor(),
            _ => throw new ArgumentOutOfRangeException(),
        };

        foreach (Entity entity in entities)
        {
            entity.Accept(visitor);
        }

        return CommandResult.Ok(visitor.GetResult());
    }

    public override CommandResult Undo()
    {
        return CommandResult.Fail("Dump command cannot be undone.");
    }
}
