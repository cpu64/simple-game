using System.Collections.Generic;

public abstract class CommandHandler
{
    protected CommandHandler? Next;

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

    public IEnumerable<CommandHandler> GetHandlers()
    {
        yield return this;

        if (Next != null)
        {
            foreach (CommandHandler handler in Next.GetHandlers())
                yield return handler;
        }
    }
}
