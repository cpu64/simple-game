public sealed class SetLogLevelCommand : Command
{
    private readonly LogLevel _newLevel;

    private LogLevel _previousLevel;
    private bool _executed;

    public SetLogLevelCommand(LogLevel newLevel)
    {
        _newLevel = newLevel;
    }

    public override CommandResult Execute()
    {
        Logger logger = Logger.Instance;

        _previousLevel = logger.MinimumLevel;
        logger.MinimumLevel = _newLevel;

        _executed = true;

        return CommandResult.Ok($"Log level changed to {_newLevel}.");
    }

    public override CommandResult Undo()
    {
        if (!_executed)
            return CommandResult.Fail("Command has not been executed.");

        Logger.Instance.MinimumLevel = _previousLevel;
        _executed = false;

        return CommandResult.Ok($"Log level restored to {_previousLevel}.");
    }
}
