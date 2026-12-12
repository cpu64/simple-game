public abstract class Command
{
    public abstract CommandResult Execute();

    public abstract CommandResult Undo();
}
