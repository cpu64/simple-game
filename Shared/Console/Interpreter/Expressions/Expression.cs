using System.Collections;
using System.Collections.Generic;

public abstract class Expression : IEnumerable<Expression>
{
    public abstract EntityFilter Interpret();

    public abstract IEnumerable<Expression> GetChildren();

    public IEnumerator<Expression> GetEnumerator()
    {
        return new ExpressionIterator(this);
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
