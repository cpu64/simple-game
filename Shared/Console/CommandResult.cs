public sealed class CommandResult
{
    public bool Success { get; }
    public string Message { get; }

    private CommandResult(bool success, string message)
    {
        Success = success;
        Message = message;
    }

    public static CommandResult Ok(string message = "Command executed successfully.")
    {
        return new CommandResult(true, message);
    }

    public static CommandResult Fail(string message)
    {
        return new CommandResult(false, message);
    }
}
