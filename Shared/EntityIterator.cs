using System;
using System.Collections;
using System.Collections.Generic;

public class EntityIterator : IEnumerator<Entity>
{
    private readonly List<Entity> entities;
    private readonly EntityFilter filter;

    private int position = -1;
    private Entity? current;

    public EntityIterator(List<Entity> entities, EntityFilter filter)
    {
        this.entities = entities;
        this.filter = filter ?? throw new ArgumentNullException(nameof(filter));
    }

    public Entity Current
    {
        get
        {
            if (current == null)
                throw new InvalidOperationException("Iterator is not positioned on an entity.");

            return current;
        }
    }

    object IEnumerator.Current => Current;

    public bool MoveNext()
    {
        while (++position < entities.Count)
        {
            Entity entity = entities[position];

            if (filter.Matches(entity))
            {
                current = entity;
                return true;
            }
        }

        current = null;
        return false;
    }

    public void Reset()
    {
        position = -1;
        current = null;
    }

    public void Dispose() { }
}
