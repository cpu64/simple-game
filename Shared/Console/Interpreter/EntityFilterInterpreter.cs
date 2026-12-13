using System;

public static class EntityFilterInterpreter
{
    public static EntityFilter Parse(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            throw new ArgumentException("Filter expression cannot be empty.", nameof(input));

        Lexer lexer = new Lexer(input);

        var tokens = lexer.Tokenize();

        Parser parser = new Parser(tokens);

        Expression expression = parser.Parse();

        Logger.Instance.Trace($"Parsed expression: {expression}").Write();

        Logger.Instance.Trace("Expression tree traversal:").Write();

        foreach (Expression node in expression)
        {
            Logger.Instance.Trace(node.GetType().Name + ": " + node).Write();
        }

        return expression.Interpret();
    }
}
