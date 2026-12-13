using System.Numerics;

public class SlimeWeakJumpState : ISlimeState
{
    public ISlimeState GetNextState(Slime slime, World world)
    {
        return new SlimeIdleState();
    }

    public void OnEnter(Slime slime, Player? target)
    {
        float direction = target != null && target.Position.X >= slime.Position.X ? 1.0f : -1.0f;
        slime.Velocity = new Vector2(Slime.WeakJumpVelocity.X * direction, Slime.WeakJumpVelocity.Y);
        slime.JumpTimer = Slime.JumpIntervalTicks;
    }

    public void Update(Slime slime, World world, Player? target) { }

    public void Serialize(BinaryStreamHandler writer) { }

    public static IBinarySerializable Deserialize(BinaryStreamHandler reader)
    {
        return new SlimeWeakJumpState();
    }
}
