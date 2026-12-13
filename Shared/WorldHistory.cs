using System;
using System.Collections.Generic;

public sealed class WorldHistory
{
    private readonly Stack<IWorldMemento> _mementos = new();

    public int Count => _mementos.Count;

    public void Save(IWorldMemento memento)
    {
        if (memento == null)
            throw new ArgumentNullException(nameof(memento));

        _mementos.Push(memento);
    }

    public IWorldMemento Pop()
    {
        if (_mementos.Count == 0)
            throw new InvalidOperationException("No saved world state to restore.");

        return _mementos.Pop();
    }

    public bool TryPop(out IWorldMemento? memento)
    {
        return _mementos.TryPop(out memento);
    }
}
