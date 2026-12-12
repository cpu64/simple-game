using System;
using System.Collections.Generic;

public sealed class Lexer
{
    private readonly string _input;
    private int _position;

    public Lexer(string input)
    {
        _input = input ?? throw new ArgumentNullException(nameof(input));
    }

    public List<Token> Tokenize()
    {
        List<Token> tokens = new List<Token>();

        while (_position < _input.Length)
        {
            char current = _input[_position];

            if (char.IsWhiteSpace(current))
            {
                _position++;
                continue;
            }

            int start = _position;

            switch (current)
            {
                case '=':
                    tokens.Add(new Token(TokenType.Equals, "=", start));
                    _position++;
                    break;

                case '&':
                    tokens.Add(new Token(TokenType.And, "&", start));
                    _position++;
                    break;

                case '|':
                    tokens.Add(new Token(TokenType.Or, "|", start));
                    _position++;
                    break;

                case '!':
                    tokens.Add(new Token(TokenType.Not, "!", start));
                    _position++;
                    break;

                case '(':
                    tokens.Add(new Token(TokenType.LeftParenthesis, "(", start));
                    _position++;
                    break;

                case ')':
                    tokens.Add(new Token(TokenType.RightParenthesis, ")", start));
                    _position++;
                    break;

                default:
                    tokens.Add(ReadIdentifier());
                    break;
            }
        }

        tokens.Add(new Token(TokenType.EndOfInput, string.Empty, _position));

        return tokens;
    }

    private Token ReadIdentifier()
    {
        int start = _position;

        while (_position < _input.Length)
        {
            char current = _input[_position];

            if (char.IsWhiteSpace(current) ||
                current == '=' ||
                current == '&' ||
                current == '|' ||
                current == '!' ||
                current == '(' ||
                current == ')')
            {
                break;
            }

            _position++;
        }

        if (start == _position)
        {
            throw new FormatException(
                $"Unexpected character '{_input[_position]}' at position {_position}."
            );
        }

        string value = _input.Substring(start, _position - start);

        return new Token(TokenType.Identifier, value, start);
    }
}
