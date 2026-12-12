public interface IGameMediator
{
    CommandResult RemoveEntities(EntityFilter filter);

    IReadOnlyList<Entity> GetEntities(EntityFilter filter);
}
