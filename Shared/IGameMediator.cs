public interface IGameMediator
{
    CommandResult RemoveEntities(EntityFilter filter);

    IReadOnlyList<Entity> GetEntities(EntityFilter filter);

    Result<bool, string> ShowHUD();

    Result<bool, string> HideHUD();
}
