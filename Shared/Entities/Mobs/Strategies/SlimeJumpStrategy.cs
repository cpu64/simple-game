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

        if (previousState.GetType() != nextState.GetType())
            nextState.OnEnter(slime, target);

        nextState.Update(slime, world, target);
    }
}
