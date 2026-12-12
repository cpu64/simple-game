using System;

public sealed class DumpEntitiesCommandHandler : CommandHandler
{
    private readonly IGameMediator _mediator;

    public DumpEntitiesCommandHandler(IGameMediator mediator)
    {
        _mediator = mediator;
    }

    public override string CommandName => "dump-entities";

    public override string Description => "Exports matching entities in XML, JSON or TXT format.";

    protected override CommandHandlerResult TryHandle(string input)
    {
        string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length == 0 || !parts[0].Equals(CommandName, StringComparison.OrdinalIgnoreCase))
        {
            return CommandHandlerResult.NotHandled();
        }

        if (parts.Length < 2)
        {
            return CommandHandlerResult.Fail($"Usage: {CommandName} [xml|json|txt] [filter]");
        }

        EntityFormat format = parts[1].ToLowerInvariant() switch
        {
            "xml" => EntityFormat.Xml,
            "json" => EntityFormat.Json,
            "txt" => EntityFormat.Txt,
            _ => (EntityFormat)(-1),
        };

        if (!Enum.IsDefined(format))
        {
            return CommandHandlerResult.Fail("Invalid format. Expected xml, json or txt.");
        }

        string filterExpression = string.Join(" ", parts.Skip(2));

        EntityFilter filter;

        try
        {
            filter = EntityFilterInterpreter.Parse(filterExpression);
        }
        catch (Exception exception)
        {
            return CommandHandlerResult.Fail($"Invalid entity filter: {exception.Message}");
        }

        return CommandHandlerResult.Success(new DumpEntitiesCommand(_mediator, filter, format));
    }
}
