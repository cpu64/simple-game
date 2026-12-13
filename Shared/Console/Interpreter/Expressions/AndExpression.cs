public sealed class AndExpression : Expression
{
    private readonly Expression _left;
    private readonly Expression _right;

    public AndExpression(Expression left, Expression right)
    {
        _left = left;
        _right = right;
    }

    public override EntityFilter Interpret()
    {
        return _left.Interpret() & _right.Interpret();
    }

    public override string ToString()
    {
        return $"({_left} & {_right})";
    }

    public override IEnumerable<Expression> GetChildren()
    {
        yield return _left;
        yield return _right;
    }
}
