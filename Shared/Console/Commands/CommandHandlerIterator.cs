using System;
using System.Collections;
using System.Collections.Generic;

public class CommandHandlerIterator : IEnumerator<CommandHandler>
{
    private readonly CommandHandler first;
    private CommandHandler? current;
    private CommandHandler? next;

    public CommandHandlerIterator(CommandHandler first)
    {
        this.first = first ?? throw new ArgumentNullException(nameof(first));
        next = this.first;
    }

    public CommandHandler Current
    {
        get
        {
            if (current == null)
                throw new InvalidOperationException("Iterator is not positioned on a handler.");

            return current;
        }
    }

    object IEnumerator.Current => Current;

    public bool MoveNext()
    {
        if (next == null)
        {
            current = null;
            return false;
        }

        current = next;
        next = next.NextHandler;

        return true;
    }

    public void Reset()
    {
        current = null;
        next = first;
    }

    public void Dispose() { }
}
