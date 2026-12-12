using System;

public sealed class StopServerCommand : Command
{
    private readonly Action _requestStop;

    public StopServerCommand(Action requestStop)
    {
        _requestStop = requestStop;
    }

    public override CommandResult Execute()
    {
        _requestStop();
        return CommandResult.Ok("Server stopping.");
    }

    public override CommandResult Undo()
    {
        return CommandResult.Fail("Stopping a server cannot be undone.");
    }
}
