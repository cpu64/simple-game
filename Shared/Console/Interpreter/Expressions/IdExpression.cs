public sealed class IdExpression : Expression
{
    private readonly EntityId _id;

    public IdExpression(EntityId id)
    {
        _id = id;
    }

    public override EntityFilter Interpret()
    {
        return EntityFilter.ById(_id);
    }

    public override string ToString()
    {
        return $"id = {_id}";
    }

    public override IEnumerable<Expression> GetChildren()
    {
        yield break;
    }
}
