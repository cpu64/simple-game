using System.Numerics;

public abstract class Entity
{
    public EntityId Id { get; set; }
    public Vector2 Position { get; set; }

    protected Entity(EntityId id, Vector2 position)
    {
        Id = id;
        Position = position;
    }

    public abstract void Accept(IEntityVisitor visitor);

    public virtual Entity Copy()
    {
        return (Entity)MemberwiseClone();
    }

    public override string ToString()
    {
        return $"{GetType().Name}: Id={Id}, Position={Position}";
    }
}
