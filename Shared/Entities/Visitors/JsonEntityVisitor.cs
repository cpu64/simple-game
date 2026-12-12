using System;
using System.IO;
using System.Numerics;
using System.Text;
using System.Text.Json;

public sealed class JsonEntityVisitor : IEntityVisitor
{
    private readonly MemoryStream _stream = new MemoryStream();
    private readonly Utf8JsonWriter _writer;

    private bool _firstEntity = true;

    public JsonEntityVisitor()
    {
        _writer = new Utf8JsonWriter(_stream, new JsonWriterOptions { Indented = true });

        _writer.WriteStartArray();
    }

    private void StartEntity(string type, Entity entity)
    {
        if (!_firstEntity)
            _writer.Flush();

        _firstEntity = false;

        _writer.WriteStartObject();

        _writer.WriteString("Type", type);
        _writer.WriteNumber("Id", entity.Id.Value);

        WriteVector2("Position", entity.Position);
    }

    private void WriteVector2(string name, Vector2 value)
    {
        _writer.WriteStartObject(name);
        _writer.WriteNumber("X", value.X);
        _writer.WriteNumber("Y", value.Y);
        _writer.WriteEndObject();
    }

    private void WriteHealth(IHealth entity)
    {
        _writer.WriteNumber("Health", entity.Health);
        _writer.WriteNumber("MaxHealth", entity.MaxHealth);
        WriteVector2("HitBox", entity.HitBox);
        _writer.WriteNumber("InvincibleUntil", entity.InvincibleUntil);
    }

    private void WriteMovement(IMoving entity)
    {
        WriteVector2("Velocity", entity.Velocity);
    }

    private void WriteCollision(ICollidable entity)
    {
        WriteVector2("CollisionSize", entity.CollisionSize);
    }

    private void WriteDamage(IDamaging entity)
    {
        _writer.WriteNumber("Damage", entity.Damage);
        WriteVector2("DamageBox", entity.DamageBox);
        _writer.WriteNumber("KnockBackMultiplier", entity.KnockBackMultiplier);
    }

    private void WriteGravity(IGravityAffected entity)
    {
        _writer.WriteNumber("GravitationalAcceleration", entity.GravitationalAcceleration);
    }

    private void WriteLifespan(ILifespan entity)
    {
        _writer.WriteNumber("TicksLeft", entity.TicksLeft);
    }

    private void WriteFacing(IFacing entity)
    {
        _writer.WriteNumber("Rotation", entity.Rotation);
    }

    private void EndEntity()
    {
        _writer.WriteEndObject();
    }

    public void Visit(Player player)
    {
        StartEntity("Player", player);

        _writer.WriteString("UserId", player.UserId);
        _writer.WriteNumber("LastCommand", player.LastCommand);

        WriteCollision(player);
        WriteDamage(player);
        WriteFacing(player);
        WriteGravity(player);
        WriteHealth(player);
        WriteMovement(player);

        EndEntity();
    }

    public void Visit(HeavyBullet bullet)
    {
        StartEntity("HeavyBullet", bullet);

        _writer.WriteNumber("FiredBy", bullet.FiredBy.Value);
        WriteDamage(bullet);
        WriteMovement(bullet);
        WriteCollision(bullet);
        WriteGravity(bullet);
        WriteLifespan(bullet);

        EndEntity();
    }

    public void Visit(PiercingBullet bullet)
    {
        StartEntity("PiercingBullet", bullet);

        _writer.WriteNumber("FiredBy", bullet.FiredBy.Value);
        WriteDamage(bullet);
        WriteMovement(bullet);
        WriteLifespan(bullet);

        EndEntity();
    }

    public void Visit(SimpleBullet bullet)
    {
        StartEntity("SimpleBullet", bullet);

        _writer.WriteNumber("FiredBy", bullet.FiredBy.Value);
        WriteDamage(bullet);
        WriteMovement(bullet);
        WriteCollision(bullet);
        WriteLifespan(bullet);

        EndEntity();
    }

    public void Visit(Bat bat)
    {
        StartEntity("Bat", bat);

        WriteFacing(bat);
        WriteHealth(bat);
        WriteMovement(bat);
        WriteCollision(bat);

        EndEntity();
    }

    public void Visit(Cow cow)
    {
        StartEntity("Cow", cow);

        WriteFacing(cow);
        WriteHealth(cow);
        WriteMovement(cow);
        WriteCollision(cow);
        WriteGravity(cow);

        EndEntity();
    }

    public void Visit(Eagle eagle)
    {
        StartEntity("Eagle", eagle);

        WriteFacing(eagle);
        WriteHealth(eagle);
        WriteMovement(eagle);
        WriteCollision(eagle);

        EndEntity();
    }

    public void Visit(Harpy harpy)
    {
        StartEntity("Harpy", harpy);

        WriteFacing(harpy);
        WriteHealth(harpy);
        WriteMovement(harpy);
        WriteCollision(harpy);
        WriteDamage(harpy);

        EndEntity();
    }

    public void Visit(Slime slime)
    {
        StartEntity("Slime", slime);

        WriteFacing(slime);
        WriteHealth(slime);
        WriteMovement(slime);

        _writer.WriteNumber("JumpTimer", slime.JumpTimer);

        WriteCollision(slime);
        WriteDamage(slime);
        WriteGravity(slime);

        EndEntity();
    }

    public void Visit(Spider spider)
    {
        StartEntity("Spider", spider);

        WriteFacing(spider);
        WriteHealth(spider);
        WriteMovement(spider);
        WriteCollision(spider);
        WriteDamage(spider);
        WriteGravity(spider);

        EndEntity();
    }

    public string GetResult()
    {
        _writer.WriteEndArray();
        _writer.Flush();

        return Encoding.UTF8.GetString(_stream.ToArray());
    }
}
