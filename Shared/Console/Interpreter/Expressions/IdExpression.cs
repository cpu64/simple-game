public sealed class IdExpression : IExpression
{
    private readonly EntityId _id;

    public IdExpression(EntityId id)
    {
        _id = id;
    }

    public EntityFilter Interpret()
    {
        return EntityFilter.ById(_id);
    }
}
