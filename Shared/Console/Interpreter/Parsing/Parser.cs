using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

public sealed class Parser
{
    private readonly List<Token> _tokens;
    private int _position;

    public Parser(List<Token> tokens)
    {
        _tokens = tokens ?? throw new ArgumentNullException(nameof(tokens));
        _position = 0;
    }

    public IExpression Parse()
    {
        IExpression expression = ParseOr();

        Expect(TokenType.EndOfInput);

        return expression;
    }

    private IExpression ParseOr()
    {
        IExpression left = ParseAnd();

        while (Match(TokenType.Or))
        {
            IExpression right = ParseAnd();
            left = new OrExpression(left, right);
        }

        return left;
    }

    private IExpression ParseAnd()
    {
        IExpression left = ParseUnary();

        while (Match(TokenType.And))
        {
            IExpression right = ParseUnary();
            left = new AndExpression(left, right);
        }

        return left;
    }

    private IExpression ParseUnary()
    {
        if (Match(TokenType.Not))
        {
            return new NotExpression(ParseUnary());
        }

        return ParsePrimary();
    }

    private IExpression ParsePrimary()
    {
        if (Match(TokenType.LeftParenthesis))
        {
            IExpression expression = ParseOr();

            Expect(TokenType.RightParenthesis);

            return expression;
        }

        return ParseCondition();
    }

    private IExpression ParseCondition()
    {
        Token property = Expect(TokenType.Identifier);
        Expect(TokenType.Equals);
        Token value = Expect(TokenType.Identifier);

        switch (property.Value.ToLowerInvariant())
        {
            case "type":
                return new TypeExpression(ResolveEntityType(value));

            case "id":
                if (!uint.TryParse(
                    value.Value,
                    NumberStyles.None,
                    CultureInfo.InvariantCulture,
                    out uint id))
                {
                    throw Error(value, $"'{value.Value}' is not a valid entity ID.");
                }

                return new IdExpression(new EntityId(id));

            default:
                throw Error(property, $"Unknown entity property '{property.Value}'.");
        }
    }

    private Type ResolveEntityType(Token token)
    {
        Type[] matches = typeof(Entity)
        .Assembly
        .GetTypes()
        .Where(type =>
        type != typeof(Entity) &&
        typeof(Entity).IsAssignableFrom(type) &&
        (type.Name.Equals(token.Value, StringComparison.OrdinalIgnoreCase) ||
        (type.FullName != null &&
        type.FullName.Equals(token.Value, StringComparison.OrdinalIgnoreCase))))
        .ToArray();

        if (matches.Length == 0)
        {
            throw Error(token, $"Unknown entity type '{token.Value}'.");
        }

        if (matches.Length > 1)
        {
            throw Error(token, $"Entity type '{token.Value}' is ambiguous.");
        }

        return matches[0];
    }

    private bool Match(TokenType type)
    {
        if (Current.Type != type)
            return false;

        _position++;
        return true;
    }

    private Token Expect(TokenType type)
    {
        if (Current.Type != type)
        {
            throw Error(
                Current,
                $"Expected {type}, but found {Current.Type}."
            );
        }

        return _tokens[_position++];
    }

    private Token Current => _tokens[_position];

    private static FormatException Error(Token token, string message)
    {
        return new FormatException(
            $"{message} Position: {token.Position}."
        );
    }
}
