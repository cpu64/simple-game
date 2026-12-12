public sealed class TypeExpression : IExpression
{
    private readonly Type _type;

    public TypeExpression(Type type)
    {
        _type = type;
    }

    public EntityFilter Interpret()
    {
        return EntityFilter.ByType(_type);
    }
}
