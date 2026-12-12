using System.Globalization;
using System.Numerics;
using System.Text;

public sealed class TxtEntityVisitor : IEntityVisitor
{
    private readonly StringBuilder _builder = new();

    private void WriteEntity(Entity entity)
    {
        _builder.AppendLine($"[{entity.GetType().Name}]");
        WriteValue("Id", entity.Id);
        WriteVector2("Position", entity.Position);

        switch (entity)
        {
            case Player player:
                WriteValue("UserId", player.UserId);
                WriteValue("LastCommand", player.LastCommand);
                WriteVector2("CollisionSize", player.CollisionSize);
                WriteValue("Damage", player.Damage);
                WriteVector2("DamageBox", player.DamageBox);
                WriteValue("KnockBackMultiplier", player.KnockBackMultiplier);
                WriteValue("Rotation", player.Rotation);
                WriteValue("GravitationalAcceleration", player.GravitationalAcceleration);
                WriteValue("MaxHealth", player.MaxHealth);
                WriteValue("Health", player.Health);
                WriteVector2("HitBox", player.HitBox);
                WriteValue("InvincibleUntil", player.InvincibleUntil);
                WriteVector2("Velocity", player.Velocity);
                break;

            case HeavyBullet bullet:
                WriteBullet(bullet);
                WriteVector2("CollisionSize", bullet.CollisionSize);
                WriteValue("GravitationalAcceleration", bullet.GravitationalAcceleration);
                WriteValue("TicksLeft", bullet.TicksLeft);
                break;

            case PiercingBullet bullet:
                WriteBullet(bullet);
                WriteValue("TicksLeft", bullet.TicksLeft);
                break;

            case SimpleBullet bullet:
                WriteBullet(bullet);
                WriteVector2("CollisionSize", bullet.CollisionSize);
                WriteValue("TicksLeft", bullet.TicksLeft);
                break;

            case Bat bat:
                WriteMob(bat);
                WriteVector2("CollisionSize", bat.CollisionSize);
                break;

            case Cow cow:
                WriteMob(cow);
                WriteVector2("CollisionSize", cow.CollisionSize);
                WriteValue("GravitationalAcceleration", cow.GravitationalAcceleration);
                break;

            case Eagle eagle:
                WriteMob(eagle);
                WriteVector2("CollisionSize", eagle.CollisionSize);
                break;

            case Harpy harpy:
                WriteMob(harpy);
                WriteVector2("CollisionSize", harpy.CollisionSize);
                WriteValue("Damage", harpy.Damage);
                WriteVector2("DamageBox", harpy.DamageBox);
                WriteValue("KnockBackMultiplier", harpy.KnockBackMultiplier);
                break;

            case Slime slime:
                WriteMob(slime);
                WriteValue("JumpTimer", slime.JumpTimer);
                WriteVector2("CollisionSize", slime.CollisionSize);
                WriteValue("Damage", slime.Damage);
                WriteVector2("DamageBox", slime.DamageBox);
                WriteValue("KnockBackMultiplier", slime.KnockBackMultiplier);
                WriteValue("GravitationalAcceleration", slime.GravitationalAcceleration);
                break;

            case Spider spider:
                WriteMob(spider);
                WriteVector2("CollisionSize", spider.CollisionSize);
                WriteValue("Damage", spider.Damage);
                WriteVector2("DamageBox", spider.DamageBox);
                WriteValue("KnockBackMultiplier", spider.KnockBackMultiplier);
                WriteValue("GravitationalAcceleration", spider.GravitationalAcceleration);
                break;
        }

        _builder.AppendLine();
    }

    private void WriteBullet(Bullet bullet)
    {
        WriteValue("FiredBy", bullet.FiredBy);
        WriteValue("Damage", bullet.Damage);
        WriteVector2("DamageBox", bullet.DamageBox);
        WriteValue("KnockBackMultiplier", bullet.KnockBackMultiplier);
        WriteVector2("Velocity", bullet.Velocity);
    }

    private void WriteMob(Mob mob)
    {
        WriteValue("Rotation", mob.Rotation);
        WriteValue("MaxHealth", mob.MaxHealth);
        WriteValue("Health", mob.Health);
        WriteVector2("HitBox", mob.HitBox);
        WriteValue("InvincibleUntil", mob.InvincibleUntil);
        WriteVector2("Velocity", mob.Velocity);
    }

    private void WriteVector2(string name, Vector2 value)
    {
        WriteValue(name, $"({Format(value.X)}, {Format(value.Y)})");
    }

    private void WriteValue(string name, object value)
    {
        _builder.AppendLine($"  {name}: {Convert.ToString(value, CultureInfo.InvariantCulture)}");
    }

    private static string Format(float value)
    {
        return value.ToString(CultureInfo.InvariantCulture);
    }

    public void Visit(Player player) => WriteEntity(player);

    public void Visit(HeavyBullet bullet) => WriteEntity(bullet);

    public void Visit(PiercingBullet bullet) => WriteEntity(bullet);

    public void Visit(SimpleBullet bullet) => WriteEntity(bullet);

    public void Visit(Bat bat) => WriteEntity(bat);

    public void Visit(Cow cow) => WriteEntity(cow);

    public void Visit(Eagle eagle) => WriteEntity(eagle);

    public void Visit(Harpy harpy) => WriteEntity(harpy);

    public void Visit(Slime slime) => WriteEntity(slime);

    public void Visit(Spider spider) => WriteEntity(spider);

    public string GetResult()
    {
        return _builder.ToString();
    }
}
