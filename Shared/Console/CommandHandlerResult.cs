public sealed class CommandHandlerResult
{
    public Command? Command { get; }
    public string? Error { get; }

    public bool Handled => Command != null || Error != null;

    private CommandHandlerResult(Command? command, string? error)
    {
        Command = command;
        Error = error;
    }

    public static CommandHandlerResult Success(Command command) => new(command, null);

    public static CommandHandlerResult Fail(string error) => new(null, error);

    public static CommandHandlerResult NotHandled() => new(null, null);
}
