using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Threading;
using Raylib_cs;

public sealed class RenderWorldUpdater
{
    private RenderInput? _latest;

    // Called by the simulation thread.
    public void UpdateData(
        World oldWorld,
        World newWorld,
        IReadOnlyDictionary<Guid, Vector2> previousRemotePlayerPositions,
        IReadOnlyDictionary<Guid, Vector2> currentRemotePlayerPositions
    )
    {
        var snapshot = new RenderInput(oldWorld, newWorld, previousRemotePlayerPositions, currentRemotePlayerPositions);

        Volatile.Write(ref _latest, snapshot);
    }

    // Called by the render thread.
    public RenderWorld UpdateRenderWorld(RenderWorld renderWorld)
    {
        RenderInput? snapshot = Volatile.Read(ref _latest);

        if (snapshot == null || renderWorld.Tick >= snapshot.New.Tick)
            return renderWorld;

        World oldWorld = snapshot.Old;
        World newWorld = snapshot.New;

        renderWorld.Tick = newWorld.Tick;
        renderWorld.Alpha = 0;
        renderWorld.Blocks = newWorld.Blocks;

        var oldEntities = oldWorld.Entities.ToDictionary(entity => entity.Id);
        var activeEntityIds = new HashSet<EntityId>();

        foreach (Entity entity in newWorld.Entities)
        {
            EntityId id = entity.Id;
            activeEntityIds.Add(id);

            Vector2 currentPosition = entity.Position;

            Vector2 previousPosition = oldEntities.TryGetValue(id, out Entity? oldEntity) ? oldEntity.Position : currentPosition;

            // Handle remote player interpolation.
            if (
                entity is Player player
                && snapshot.PreviousRemotePlayerPositions.TryGetValue(player.UserId, out Vector2 previousRemotePosition)
                && snapshot.CurrentRemotePlayerPositions.TryGetValue(player.UserId, out Vector2 currentRemotePosition)
            )
            {
                previousPosition = previousRemotePosition;
                currentPosition = currentRemotePosition;
            }

            int facingDirection = GetFacingDirection(entity);

            // Bullets are represented by circles.
            if (entity is Bullet bullet)
            {
                float radius = Math.Max(bullet.DamageBox.X, bullet.DamageBox.Y) / 2f;

                if (renderWorld.Entities.TryGetValue(id, out RenderEntity? existing) && existing is RenderCircle circle)
                {
                    circle.PreviousPosition = previousPosition;
                    circle.CurrentPosition = currentPosition;
                }
                else
                {
                    renderWorld.Entities[id] = new RenderCircle(previousPosition, currentPosition, radius, Color.Orange);
                }
            }
            else
            {
                // All other entities are represented by sprites.
                AssetId assetId = AssetRegistry.GetAssetId(entity);

                Vector2 size = entity switch
                {
                    ICollidable collidable => collidable.CollisionSize * 20,
                    IHealth health => health.HitBox * 20,
                    _ => Vector2.Zero,
                };

                if (renderWorld.Entities.TryGetValue(id, out RenderEntity? existing) && existing is RenderSprite sprite)
                {
                    sprite.PreviousPosition = previousPosition;
                    sprite.CurrentPosition = currentPosition;
                    sprite.FacingDirection = facingDirection;
                }
                else
                {
                    renderWorld.Entities[id] = new RenderSprite(previousPosition, currentPosition, size, assetId) { FacingDirection = facingDirection };
                }
            }
        }

        // Remove entities that no longer exist.
        foreach (EntityId id in renderWorld.Entities.Keys.ToList())
        {
            if (!activeEntityIds.Contains(id))
                renderWorld.Entities.Remove(id);
        }

        return renderWorld;
    }

    private static int GetFacingDirection(Entity entity)
    {
        if (entity is not IFacing facing)
            return 1;

        return MathF.Cos(facing.Rotation) >= 0 ? 1 : -1;
    }
}
