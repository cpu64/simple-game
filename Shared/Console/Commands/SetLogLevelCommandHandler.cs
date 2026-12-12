using System;

public sealed class SetLogLevelCommandHandler : CommandHandler
{
    public override string CommandName => "setloglevel";

    public override string Description => $"Changes minimum log level. Values: {string.Join(", ", Enum.GetNames<LogLevel>())}.";

    protected override CommandHandlerResult TryHandle(string input)
    {
        string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length == 0 || !parts[0].Equals(CommandName, StringComparison.OrdinalIgnoreCase))
        {
            return CommandHandlerResult.NotHandled();
        }

        if (parts.Length != 2)
        {
            return CommandHandlerResult.Fail("Usage: setloglevel <level>");
        }

        if (!Enum.TryParse(parts[1], true, out LogLevel level) || !Enum.IsDefined(typeof(LogLevel), level))
        {
            return CommandHandlerResult.Fail($"Invalid log level '{parts[1]}'. Valid values: {string.Join(", ", Enum.GetNames<LogLevel>())}.");
        }

        return CommandHandlerResult.Success(new SetLogLevelCommand(level));
    }
}
