using System;

public static class EntityFilterInterpreter
{
    public static EntityFilter Parse(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            throw new ArgumentException(
                "Filter expression cannot be empty.",
                nameof(input)
            );

        Lexer lexer = new Lexer(input);

        var tokens = lexer.Tokenize();

        Parser parser = new Parser(tokens);

        IExpression expression = parser.Parse();

        return expression.Interpret();
    }
}
