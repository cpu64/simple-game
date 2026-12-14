using System.Numerics;

public static class SpawnSystem
{
    public static void Process(World world)
    {
        long cycleTick = world.Tick % GameConstants.FullDayNightCycleTicks;

        if (world.Tick == 10)
            SpawnBenchmarkEntities(world);
    }

    private static void SpawnBenchmarkEntities(World world)
    {
        const int totalEntities = 1000;

        IMobFactory passiveFactory = new PassiveMobFactory();
        IMobFactory hostileFactory = new HostileMobFactory();

        for (int i = 0; i < totalEntities; i++)
        {
            Vector2 position = new Vector2(10 + (i % 40) * 2, 10 + (i / 40) * 2);

            Mob mob = (i % 3) switch
            {
                0 => passiveFactory.CreateGroundMob(world.NextEntityId++, position),
                1 => passiveFactory.CreateUndergroundMob(world.NextEntityId++, position),
                _ => hostileFactory.CreateSkyMob(world.NextEntityId++, position),
            };

            world.Entities.Add(mob);
        }
    }
}
