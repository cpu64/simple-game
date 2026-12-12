public sealed class OrExpression : IExpression
{
    private readonly IExpression _left;
    private readonly IExpression _right;

    public OrExpression(IExpression left, IExpression right)
    {
        _left = left;
        _right = right;
    }

    public EntityFilter Interpret()
    {
        return _left.Interpret() | _right.Interpret();
    }
}
