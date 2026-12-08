using Accretion.Core;
using Accretion.Core.Mathematics;
using Accretion.Core.Orbs;
using Accretion.Core.Physics;

namespace Accretion.Tests;

/// <summary>Helpers that build small, hand-made worlds for tests.</summary>
internal static class TestWorlds
{
    public const double Gm = 2.8e6;

    public static GameWorld Empty(double universeRadius = 1000) =>
        new(universeRadius, new AreaConservingAbsorption(), new AbsorbingCircularBoundary(Vec2.Zero, universeRadius));

    public static (GameWorld World, SunOrb Sun) WithSun(double sunRadius = 70, double universeRadius = 1000)
    {
        GameWorld world = Empty(universeRadius);
        var sun = new SunOrb(Vec2.Zero, sunRadius);
        world.Add(sun);
        world.AddForceField(new SunGravityField(sun, Gm));
        return (world, sun);
    }

    public static double TotalMass(GameWorld world) => world.Orbs.Sum(o => o.Mass);

    public static Vec2 TotalMomentum(IEnumerable<Orb> orbs) =>
        orbs.Aggregate(Vec2.Zero, (sum, o) => sum + o.Momentum);
}
