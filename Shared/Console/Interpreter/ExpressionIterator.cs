using System;
using System.Collections;
using System.Collections.Generic;

public sealed class ExpressionIterator : IEnumerator<Expression>
{
    private readonly Stack<Expression> _stack = new Stack<Expression>();

    private readonly Expression _root;

    private Expression? _current;

    public Expression Current
    {
        get
        {
            if (_current == null)
                throw new InvalidOperationException("Iterator is not positioned on an expression.");

            return _current;
        }
    }

    object IEnumerator.Current => Current;

    public ExpressionIterator(Expression root)
    {
        _root = root ?? throw new ArgumentNullException(nameof(root));

        _stack.Push(_root);
    }

    public bool MoveNext()
    {
        if (_stack.Count == 0)
        {
            _current = null;
            return false;
        }

        _current = _stack.Pop();

        List<Expression> children = new List<Expression>(_current.GetChildren());

        for (int i = children.Count - 1; i >= 0; i--)
        {
            _stack.Push(children[i]);
        }

        return true;
    }

    public void Reset()
    {
        _stack.Clear();
        _stack.Push(_root);
        _current = null;
    }

    public void Dispose() { }
}
