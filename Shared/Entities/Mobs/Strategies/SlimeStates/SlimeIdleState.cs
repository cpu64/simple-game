using System.Numerics;

public class SlimeIdleState : ISlimeState
{
    public ISlimeState GetNextState(Slime slime, World world)
    {
        if (slime.JumpTimer > 0)
            return new SlimeWaitingState();

        bool isGrounded = CollisionService.IsGrounded(slime.Position, slime.CollisionSize, world.Blocks);

        if (!isGrounded)
            return this;

        Player? target = AiSystem.FindNearestPlayer(world, slime.Position, Slime.DetectionRange);

        if (target == null)
            return new SlimeWanderState();

        Vector2 offset = target.Position - slime.Position;

        float direction = offset.X >= 0.0f ? 1.0f : -1.0f;
        float horizontalDistance = MathF.Abs(offset.X);

        bool obstacleAhead = AiSystem.IsObstacleAhead(slime.Position, slime.CollisionSize, direction, world.Blocks);

        if (!obstacleAhead && horizontalDistance < 3.5f && offset.Y >= -0.5f)
            return new SlimeWeakJumpState();

        return new SlimeNormalJumpState();
    }

    public void OnEnter(Slime slime, Player? target) { }

    public void Update(Slime slime, World world, Player? target) { }

    public void Serialize(BinaryStreamHandler writer) { }

    public static IBinarySerializable Deserialize(BinaryStreamHandler reader)
    {
        return new SlimeIdleState();
    }
}
