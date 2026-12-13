using System;
using System.Linq;

public abstract class CommandFactory
{
    private readonly CommandHandler _firstHandler;

    protected CommandFactory(CommandHandler firstHandler)
    {
        _firstHandler = firstHandler;
    }

    protected static CommandHandler CreateSharedHandlers(IGameMediator mediator)
    {
        CommandHandler shared = new SetLogLevelCommandHandler();

        shared
            .SetNext(new SetLogCategoryCommandHandler())
            .SetNext(new RemoveCommandHandler(mediator))
            .SetNext(new DumpEntitiesCommandHandler(mediator))
            .SetNext(new SaveWorldCommandHandler(mediator))
            .SetNext(new RestoreWorldCommandHandler(mediator));

        return shared;
    }

    public CommandHandlerResult Create(string input)
    {
        return _firstHandler.Handle(input);
    }

    public string GetHelp()
    {
        return string.Join(Environment.NewLine, _firstHandler.Select(handler => $"  {handler.CommandName, -16} - {handler.Description}"));
    }
}
