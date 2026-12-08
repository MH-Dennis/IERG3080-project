using Accretion.Core.Mathematics;
using Accretion.Core.Orbs;
using Accretion.Core.Physics;

namespace Accretion.Core.Stages;

/// <summary>
/// Pattern: Builder. Assembles a ready-to-play <see cref="GameWorld"/> from a
/// <see cref="StageDefinition"/>: universe, sun, gravity, player and enemies.
/// </summary>
public static class WorldBuilder
{
    private const int MaxPlacementAttemptsPerEnemy = 200;

    public static GameWorld Build(StageDefinition stage, Random random)
    {
        var world = new GameWorld(
            stage.UniverseRadius,
            new AreaConservingAbsorption(),
            new AbsorbingCircularBoundary(Vec2.Zero, stage.UniverseRadius));

        // The sun sits still at the centre and is the only source of gravity. [SPEC-R5] [SPEC-R9]
        var sun = new SunOrb(Vec2.Zero, stage.SunRadius);
        world.Add(sun);
        world.AddForceField(new SunGravityField(sun, stage.SunGravitationalParameter));

        var factory = new OrbFactory(sun, stage.SunGravitationalParameter);

        // Player on a circular orbit, travelling clockwise. [SPEC-R14]
        double playerAngle = random.NextDouble() * 2 * Math.PI;
        PlayerOrb player = factory.CreatePlayer(stage.PlayerOrbitRadius, playerAngle, stage.PlayerRadius);
        world.Add(player);

        PlaceEnemies(world, stage, factory, random);
        return world;
    }

    private static void PlaceEnemies(GameWorld world, StageDefinition stage, OrbFactory factory, Random random)
    {
        PlayerOrb player = world.Player!;
        int placed = 0;
        int attempts = 0;
        int maxAttempts = stage.EnemyCount * MaxPlacementAttemptsPerEnemy;

        while (placed < stage.EnemyCount && attempts++ < maxAttempts)
        {
            // Squaring the random number favours small orbs, so there is plenty of food.
            double t = random.NextDouble();
            double radius = stage.EnemyMinRadius + (stage.EnemyMaxRadius - stage.EnemyMinRadius) * t * t;

            double innerOrbit = stage.SunRadius + radius + stage.SpawnMargin * 4;
            double outerOrbit = stage.UniverseRadius - radius - stage.SpawnMargin * 4;
            if (outerOrbit <= innerOrbit)
            {
                continue;
            }

            double orbitRadius = innerOrbit + random.NextDouble() * (outerOrbit - innerOrbit);
            double angle = random.NextDouble() * 2 * Math.PI;
            bool clockwise = random.NextDouble() >= stage.RetrogradeFraction;

            if (!IsFairPlacement(stage, player, radius, orbitRadius, clockwise))
            {
                continue;
            }

            EnemyOrb candidate = factory.CreateEnemy(orbitRadius, angle, radius, clockwise);
            if (OverlapsAnything(world, candidate, stage.SpawnMargin))
            {
                continue;
            }

            world.Add(candidate);
            placed++;
        }
    }

    /// <summary>
    /// Keeps the opening fair: an enemy that is at least as large as the player may not share the
    /// player's orbital lane, and no retrograde enemy may cross it (it would hit the player head-on).
    /// </summary>
    private static bool IsFairPlacement(
        StageDefinition stage, PlayerOrb player, double radius, double orbitRadius, bool clockwise)
    {
        double laneDistance = Math.Abs(orbitRadius - stage.PlayerOrbitRadius);
        bool sharesPlayerLane = laneDistance < radius + player.Radius + stage.SpawnMargin * 3;
        if (!sharesPlayerLane)
        {
            return true;
        }

        return clockwise && radius < player.Radius;
    }

    private static bool OverlapsAnything(GameWorld world, Orb candidate, double margin)
    {
        foreach (Orb other in world.Orbs)
        {
            double minDistance = candidate.Radius + other.Radius + margin;
            if (Vec2.Distance(candidate.Position, other.Position) < minDistance)
            {
                return true;
            }
        }

        return false;
    }
}
