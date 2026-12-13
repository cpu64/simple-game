using System.Numerics;

public class PiercingBulletBuilder : BulletBuilder
{
    private static readonly Vector2 _size = new Vector2(0.4f, 0.4f);

    public PiercingBulletBuilder()
    {
        Damage = 10;
        DamageBox = _size;
        KnockBackMultiplier = 1.0f;
        Speed = 10.0f;
        TicksLeft = 300;
    }

    public override PiercingBullet Build()
    {
        return new PiercingBullet(Id, Position, FiredBy, Damage, DamageBox, KnockBackMultiplier, Direction * Speed, TicksLeft);
    }
}
