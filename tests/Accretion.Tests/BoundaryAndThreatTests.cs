using Accretion.Core.Mathematics;
using Accretion.Core.Orbs;
using Accretion.Core.Physics;

namespace Accretion.Tests;

/// <summary>[SPEC-R10] boundary, [SPEC-R6] enemy colour classification.</summary>
public class BoundaryAndThreatTests
{
    [Fact]
    public void OrbTouchingTheBoundaryIsPartlyAbsorbed()
    {
        var boundary = new AbsorbingCircularBoundary(Vec2.Zero, 1000);
        var orb = new EnemyOrb(new Vec2(990, 0), Vec2.Zero, 20);

        boundary.Constrain(orb);

        Assert.True(orb.IsAlive);
        Assert.Equal(10, orb.Radius, 9);
    }

    [Fact]
    public void OrbOutsideTheBoundaryIsCompletelyAbsorbed()
    {
        var boundary = new AbsorbingCircularBoundary(Vec2.Zero, 1000);
        var orb = new PlayerOrb(new Vec2(0, 1005), Vec2.Zero, 20);

        boundary.Constrain(orb);

        Assert.False(orb.IsAlive);
    }

    [Fact]
    public void OrbInsideTheBoundaryIsUntouched()
    {
        var boundary = new AbsorbingCircularBoundary(Vec2.Zero, 1000);
        var orb = new EnemyOrb(new Vec2(500, 0), Vec2.Zero, 20);

        boundary.Constrain(orb);

        Assert.Equal(20, orb.Radius);
    }

    [Fact]
    public void WorldRemovesAbsorbedOrbsAndRaisesEvent()
    {
        var world = TestWorlds.Empty();
        var orb = new EnemyOrb(new Vec2(0, 999.8), Vec2.Zero, 20);
        world.Add(orb);
        Orb? removed = null;
        world.OrbRemoved += (_, e) => removed = e.Orb;

        world.Step(1.0 / 240);

        Assert.Same(orb, removed);
        Assert.DoesNotContain(orb, world.Orbs);
    }

    [Theory]
    [InlineData(10, Threat.Prey)]
    [InlineData(20, Threat.Danger)]
    [InlineData(30, Threat.Danger)]
    public void EnemiesAreClassifiedRelativeToPlayer(double enemyRadius, Threat expected)
    {
        var player = new PlayerOrb(Vec2.Zero, Vec2.Zero, 20);
        var enemy = new EnemyOrb(new Vec2(100, 0), Vec2.Zero, enemyRadius);

        Assert.Equal(expected, ThreatEvaluator.Evaluate(enemy, player));
    }
}
