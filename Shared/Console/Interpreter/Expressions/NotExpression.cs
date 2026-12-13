public sealed class NotExpression : Expression
{
    private readonly Expression _expression;

    public NotExpression(Expression expression)
    {
        _expression = expression;
    }

    public override EntityFilter Interpret()
    {
        return !_expression.Interpret();
    }

    public override string ToString()
    {
        return $"!({_expression})";
    }

    public override IEnumerable<Expression> GetChildren()
    {
        yield return _expression;
    }
}
