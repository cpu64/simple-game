using System;
using System.Collections.Generic;
using System.IO;
using System.Numerics;
using System.Text.Json;

public class World : IBinarySerializable
{
    private sealed class WorldMemento : IWorldMemento
    {
        public List<Block> Blocks { get; }
        public List<Entity> Entities { get; }
        public EntityId NextEntityId { get; }

        public WorldMemento(List<Block> blocks, List<Entity> entities, EntityId nextEntityId)
        {
            Blocks = blocks;
            Entities = entities;
            NextEntityId = nextEntityId;
        }
    }

    public long Tick { get; set; }
    public List<Block> Blocks { get; set; }
    public List<Entity> Entities { get; }
    public EntityId NextEntityId { get; set; }

    public IWorldMemento CreateMemento()
    {
        World snapshot = Copy();
        return new WorldMemento(snapshot.Blocks, snapshot.Entities, snapshot.NextEntityId);
    }

    public void Restore(IWorldMemento memento)
    {
        if (memento is not WorldMemento snapshot)
            throw new ArgumentException("Invalid world memento.", nameof(memento));

        Blocks = new List<Block>(snapshot.Blocks);
        Entities.Clear();

        foreach (Entity entity in snapshot.Entities)
        {
            Entities.Add(entity.Copy());
        }

        NextEntityId = snapshot.NextEntityId;
    }

    public IEnumerable<T> Get<T>()
        where T : Entity => Entities.OfType<T>();

    public IEnumerator<Entity> GetIterator(EntityFilter filter)
    {
        if (filter == null)
            throw new ArgumentNullException(nameof(filter));

        return new EntityIterator(Entities, filter);
    }

    public int RemoveEntities(EntityFilter filter) => Entities.RemoveAll(filter.Matches);

    public World()
    {
        Tick = 0;
        Blocks = new List<Block>();
        Entities = new List<Entity>();
        NextEntityId = new EntityId(0);
    }

    public World(long tick, List<Block> blocks, List<Entity> entities, EntityId nextEntityId)
    {
        Tick = tick;
        Blocks = blocks;
        Entities = entities;
        NextEntityId = nextEntityId;
    }

    public World(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            throw new ArgumentException("Path cannot be empty.", nameof(path));

        string json = File.ReadAllText(path);

        JsonSerializerOptions options = new JsonSerializerOptions { IncludeFields = true };

        World? loaded = JsonSerializer.Deserialize<World>(json, options);

        if (loaded == null)
            throw new InvalidOperationException("Failed to load world from JSON.");

        Tick = loaded.Tick;
        Blocks = loaded.Blocks ?? new List<Block>();
        Entities = loaded.Entities ?? new List<Entity>();
        NextEntityId = loaded.NextEntityId;
    }

    public World Copy()
    {
        List<Block> blocks = new List<Block>(Blocks.Count);

        foreach (Block block in Blocks)
        {
            blocks.Add(block);
        }

        List<Entity> entities = new List<Entity>(Entities.Count);

        foreach (Entity entity in Entities)
        {
            entities.Add(entity.Copy());
        }

        return new World(Tick, blocks, entities, NextEntityId);
    }

    public void Save(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            throw new ArgumentException("Path cannot be empty.", nameof(path));

        JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true, IncludeFields = true };

        File.WriteAllText(path, JsonSerializer.Serialize(this, options));
    }

    public override string ToString()
    {
        string str = $"World: Tick={Tick}, NextEntityId={NextEntityId}";

        str += $"Blocks ({Blocks.Count}): ";

        foreach (Block block in Blocks)
        {
            str += $"{block}, ";
        }

        str += $"Entities ({Entities.Count}): ";

        foreach (Entity entity in Entities)
        {
            str += $"{entity}, ";
        }
        return str;
    }

    public void Serialize(BinaryStreamHandler writer)
    {
        writer.Write(Tick);
        writer.Write(Blocks.Count);
        foreach (Block block in Blocks)
        {
            writer.Write(block);
        }
        writer.Write(Entities.Count);
        foreach (Entity entity in Entities)
        {
            writer.WriteTagged((IBinarySerializable)entity);
        }
        writer.Write(NextEntityId);
    }

    public static IBinarySerializable Deserialize(BinaryStreamHandler reader)
    {
        var tick = reader.Read<long>();
        var count = reader.Read<int>();
        var blocks = new List<Block>();
        for (int i = 0; i < count; i++)
        {
            blocks.Add(reader.Read<Block>());
        }
        count = reader.Read<int>();
        var entities = new List<Entity>();
        for (int i = 0; i < count; i++)
        {
            entities.Add((Entity)reader.ReadTagged());
        }
        var nextEntityId = reader.Read<EntityId>();

        return new World(tick, blocks, entities, nextEntityId);
    }
}
