using System;

public sealed class SetLogCategoryCommandHandler : CommandHandler
{
    public override string CommandName => "set-log-category";

    public override string Description => $"Changes enabled log categories. Values: {string.Join(", ", Enum.GetNames<LogCategory>())}. Combine using commas.";

    protected override CommandHandlerResult TryHandle(string input)
    {
        string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length == 0 || !parts[0].Equals(CommandName, StringComparison.OrdinalIgnoreCase))
        {
            return CommandHandlerResult.NotHandled();
        }

        if (parts.Length != 2)
        {
            return CommandHandlerResult.Fail($"Usage: {CommandName} <category1,category2>");
        }

        string[] categories = parts[1].Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        LogCategory category = LogCategory.None;

        foreach (string name in categories)
        {
            if (!Enum.TryParse(name, true, out LogCategory parsed) || !Enum.IsDefined(parsed))
            {
                return CommandHandlerResult.Fail($"Invalid category '{name}'. Valid values: {string.Join(", ", Enum.GetNames<LogCategory>())}.");
            }

            category |= parsed;
        }

        return CommandHandlerResult.Success(new SetLogCategoryCommand(category));
    }
}
