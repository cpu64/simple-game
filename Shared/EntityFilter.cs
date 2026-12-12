using System;

public sealed class EntityFilter
{
    private readonly Func<Entity, bool> _predicate;

    public EntityFilter(Func<Entity, bool> predicate)
    {
        _predicate = predicate ?? throw new ArgumentNullException(nameof(predicate));
    }

    public bool Matches(Entity entity)
    {
        return _predicate(entity);
    }

    public static EntityFilter ById(EntityId id)
    {
        return new EntityFilter(entity => entity.Id == id);
    }

    public static EntityFilter ByType(Type type)
    {
        if (!typeof(Entity).IsAssignableFrom(type))
            throw new ArgumentException("Type must derive from Entity.");

        return new EntityFilter(entity => type.IsInstanceOfType(entity));
    }

    public static EntityFilter ByType<T>()
        where T : Entity
    {
        return new EntityFilter(entity => entity is T);
    }

    public static EntityFilter operator &(EntityFilter left, EntityFilter right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        return new EntityFilter(entity => left.Matches(entity) && right.Matches(entity));
    }

    public static EntityFilter operator |(EntityFilter left, EntityFilter right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        return new EntityFilter(entity => left.Matches(entity) || right.Matches(entity));
    }

    public static EntityFilter operator !(EntityFilter filter)
    {
        ArgumentNullException.ThrowIfNull(filter);

        return new EntityFilter(entity => !filter.Matches(entity));
    }
}
