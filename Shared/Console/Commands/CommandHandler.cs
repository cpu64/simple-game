using System.Collections;
using System.Collections.Generic;

public abstract class CommandHandler : IEnumerable<CommandHandler>
{
    protected CommandHandler? Next;

    internal CommandHandler? NextHandler => Next;

    public abstract string CommandName { get; }
    public abstract string Description { get; }

    public CommandHandler SetNext(CommandHandler next)
    {
        Next = next;
        return Next;
    }

    public CommandHandlerResult Handle(string input)
    {
        CommandHandlerResult result = TryHandle(input);

        if (result.Handled)
            return result;

        return Next?.Handle(input) ?? CommandHandlerResult.NotHandled();
    }

    protected abstract CommandHandlerResult TryHandle(string input);

    public IEnumerator<CommandHandler> GetEnumerator()
    {
        return new CommandHandlerIterator(this);
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
