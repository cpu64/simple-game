using System;
using System.Numerics;

public class SlimeJumpStrategy : IMobMovementStrategy
{
    public void UpdateMovement(Mob mob, World world)
    {
        if (mob is not Slime slime)
            return;

        Player? target = AiSystem.FindNearestPlayer(world, slime.Position, Slime.DetectionRange);

        // Update facing direction.
        if (target != null)
        {
            Vector2 offset = target.Position - slime.Position;

            if (offset.X != 0.0f)
                slime.Rotation = offset.X >= 0.0f ? 0.0f : MathF.PI;
        }

        // Get next state.
        ISlimeState previousState = slime.CurrentState;
        ISlimeState nextState = previousState.GetNextState(slime, world);

        slime.CurrentState = nextState;

        // Update waiting state.
        if (slime.CurrentState is SlimeWaitingState)
        {
            if (slime.JumpTimer > 0)
                slime.JumpTimer--;

            return;
        }

        // Only execute movement when entering a new state.
        if (previousState.GetType() == nextState.GetType())
            return;

        // Determine movement direction.
        float direction = target != null && target.Position.X >= slime.Position.X ? 1.0f : -1.0f;

        // Execute movement.
        if (nextState is SlimeWeakJumpState)
        {
            slime.Velocity = new Vector2(Slime.WeakJumpVelocity.X * direction, Slime.WeakJumpVelocity.Y);
        }
        else if (nextState is SlimeNormalJumpState)
        {
            slime.Velocity = new Vector2(Slime.JumpVelocity.X * direction, Slime.JumpVelocity.Y);
        }
        else if (nextState is SlimeWanderState)
        {
            float facingDirection = slime.Rotation >= 0.0f && slime.Rotation < MathF.PI ? 1.0f : -1.0f;

            slime.Velocity = new Vector2(facingDirection * 2.0f, -4.5f);
        }
        else
        {
            return;
        }

        slime.JumpTimer = Slime.JumpIntervalTicks;
    }
}
