public sealed class AndExpression : IExpression
{
    private readonly IExpression _left;
    private readonly IExpression _right;

    public AndExpression(IExpression left, IExpression right)
    {
        _left = left;
        _right = right;
    }

    public EntityFilter Interpret()
    {
        return _left.Interpret() & _right.Interpret();
    }
}
