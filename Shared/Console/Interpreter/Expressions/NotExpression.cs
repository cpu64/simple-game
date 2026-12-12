public sealed class NotExpression : IExpression
{
    private readonly IExpression _expression;

    public NotExpression(IExpression expression)
    {
        _expression = expression;
    }

    public EntityFilter Interpret()
    {
        return !_expression.Interpret();
    }
}
