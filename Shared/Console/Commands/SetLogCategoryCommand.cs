using System;
using System.Linq;

public sealed class SetLogCategoryCommand : Command
{
    private readonly LogCategory _newCategory;

    private LogCategory _previousCategory;
    private bool _executed;

    public SetLogCategoryCommand(LogCategory newCategory)
    {
        _newCategory = newCategory;
    }

    public override CommandResult Execute()
    {
        Logger logger = Logger.Instance;

        _previousCategory = logger.EnabledCategories;
        logger.EnabledCategories = _newCategory;

        _executed = true;

        return CommandResult.Ok($"Log categories changed to: {FormatCategories(_newCategory)}.");
    }

    public override CommandResult Undo()
    {
        if (!_executed)
            return CommandResult.Fail("Command has not been executed.");

        Logger.Instance.EnabledCategories = _previousCategory;
        _executed = false;

        return CommandResult.Ok($"Log categories restored to: {FormatCategories(_previousCategory)}.");
    }

    private static string FormatCategories(LogCategory categories)
    {
        if (categories == LogCategory.None)
            return nameof(LogCategory.None);

        return string.Join(", ", Enum.GetValues<LogCategory>().Where(category => category != LogCategory.None && categories.HasFlag(category)));
    }
}
