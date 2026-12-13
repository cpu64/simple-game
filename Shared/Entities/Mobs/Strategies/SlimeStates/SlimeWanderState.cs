using System;
using System.Numerics;

public class SlimeWanderState : ISlimeState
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
            return this;

        Vector2 offset = target.Position - slime.Position;

        float direction = offset.X >= 0.0f ? 1.0f : -1.0f;
        float horizontalDistance = MathF.Abs(offset.X);

        bool obstacleAhead = AiSystem.IsObstacleAhead(slime.Position, slime.CollisionSize, direction, world.Blocks);

        if (!obstacleAhead && horizontalDistance < 3.5f && offset.Y >= -0.5f)
            return new SlimeWeakJumpState();

        return new SlimeNormalJumpState();
    }

    public void OnEnter(Slime slime, Player? target)
    {
        float facingDirection = slime.Rotation >= 0.0f && slime.Rotation < MathF.PI ? 1.0f : -1.0f;
        slime.Velocity = new Vector2(facingDirection * 2.0f, -4.5f);
        slime.JumpTimer = Slime.JumpIntervalTicks;
    }

    public void Update(Slime slime, World world, Player? target) { }

    public void Serialize(BinaryStreamHandler writer) { }

    public static IBinarySerializable Deserialize(BinaryStreamHandler reader)
    {
        return new SlimeWanderState();
    }
}
