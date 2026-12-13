public sealed class TypeExpression : Expression
{
    private readonly Type _type;

    public TypeExpression(Type type)
    {
        _type = type;
    }

    public override EntityFilter Interpret()
    {
        return EntityFilter.ByType(_type);
    }

    public override string ToString()
    {
        return $"type = {_type.Name}";
    }

    public override IEnumerable<Expression> GetChildren()
    {
        yield break;
    }
}
