using System;

public sealed class RemoveCommandHandler : CommandHandler
{
    private readonly IGameMediator _mediator;

    public RemoveCommandHandler(IGameMediator mediator)
    {
        _mediator = mediator;
    }

    public override string CommandName => "remove";

    public override string Description => "Removes entities matching specified conditions.";

    protected override CommandHandlerResult TryHandle(string input)
    {
        string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length == 0 || !parts[0].Equals(CommandName, StringComparison.OrdinalIgnoreCase))
        {
            return CommandHandlerResult.NotHandled();
        }

        if (parts.Length < 2)
        {
            return CommandHandlerResult.Fail($"Usage: {CommandName} <filter>");
        }

        string expression = string.Join(" ", parts.Skip(1));

        try
        {
            EntityFilter filter = EntityFilterInterpreter.Parse(expression);

            return CommandHandlerResult.Success(new RemoveCommand(_mediator, filter));
        }
        catch (Exception exception)
        {
            return CommandHandlerResult.Fail(exception.Message);
        }
    }
}
