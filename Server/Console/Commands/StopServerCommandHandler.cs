using System;

public sealed class StopServerCommandHandler : CommandHandler
{
    private readonly Action _requestStop;

    public override string CommandName => "stop";

    public override string Description => "Stops the server.";

    public StopServerCommandHandler(Action requestStop)
    {
        _requestStop = requestStop;
    }

    protected override CommandHandlerResult TryHandle(string input)
    {
        if (input.Trim().Equals(CommandName, StringComparison.OrdinalIgnoreCase))
        {
            return CommandHandlerResult.Success(new StopServerCommand(_requestStop));
        }

        return CommandHandlerResult.NotHandled();
    }
}
