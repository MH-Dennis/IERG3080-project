using Accretion.Core.Mathematics;
using Accretion.Core.Orbs;
using Accretion.Core.Physics;

namespace Accretion.Tests;

/// <summary>[SPEC-R3] [SPEC-R4] [SPEC-R5] Collisions and absorption.</summary>
public class AbsorptionTests
{
    private readonly AreaConservingAbsorption _resolver = new();

    [Fact]
    public void LargerOrbGrowsAndSmallerShrinks()
    {
        var big = new EnemyOrb(new Vec2(0, 0), Vec2.Zero, 20);
        var small = new EnemyOrb(new Vec2(25, 0), Vec2.Zero, 10);

        Assert.True(_resolver.Resolve(small, big));

        Assert.True(big.Radius > 20);
        Assert.True(small.Radius < 10);
        Assert.Equal(25, big.Radius + small.Radius, 6); // they just touch afterwards
    }

    [Fact]
    public void TotalMassIsConserved()
    {
        var big = new EnemyOrb(new Vec2(0, 0), Vec2.Zero, 20);
        var small = new EnemyOrb(new Vec2(22, 0), Vec2.Zero, 10);
        double before = big.Mass + small.Mass;

        _resolver.Resolve(big, small);

        Assert.Equal(before, big.Mass + small.Mass, 6);
    }

    [Fact]
    public void DeepOverlapAbsorbsSmallerOrbCompletely()
    {
        var big = new EnemyOrb(new Vec2(0, 0), Vec2.Zero, 20);
        var small = new EnemyOrb(new Vec2(5, 0), Vec2.Zero, 10);

        _resolver.Resolve(big, small);

        Assert.False(small.IsAlive);
        Assert.Equal(Math.Sqrt(20 * 20 + 10 * 10), big.Radius, 6);
    }

    [Fact]
    public void MomentumIsConservedAndAbsorberSlowsDown()
    {
        var big = new EnemyOrb(new Vec2(0, 0), new Vec2(50, 0), 20);
        var small = new EnemyOrb(new Vec2(5, 0), Vec2.Zero, 10);
        Vec2 momentumBefore = big.Momentum + small.Momentum;

        _resolver.Resolve(big, small);

        Assert.Equal(momentumBefore.X, big.Momentum.X, 6);
        Assert.Equal(momentumBefore.Y, big.Momentum.Y, 6);
        Assert.True(big.Velocity.Length < 50, "the orb should move slower after absorbing a resting orb");
    }

    [Fact]
    public void SeparatedOrbsDoNotInteract()
    {
        var a = new EnemyOrb(new Vec2(0, 0), Vec2.Zero, 10);
        var b = new EnemyOrb(new Vec2(30, 0), Vec2.Zero, 10);

        Assert.False(_resolver.Resolve(a, b));
        Assert.Equal(10, a.Radius);
        Assert.Equal(10, b.Radius);
    }

    [Fact]
    public void SunGrowsButNeverMoves()
    {
        var sun = new SunOrb(Vec2.Zero, 70);
        var enemy = new EnemyOrb(new Vec2(60, 0), new Vec2(-300, 120), 15);

        _resolver.Resolve(sun, enemy);

        Assert.True(sun.Radius > 70);
        Assert.Equal(Vec2.Zero, sun.Position);
        Assert.Equal(Vec2.Zero, sun.Velocity);
    }

    [Fact]
    public void PlayerCanBeAbsorbedByLargerEnemy()
    {
        var player = new PlayerOrb(new Vec2(0, 0), Vec2.Zero, 10);
        var enemy = new EnemyOrb(new Vec2(4, 0), Vec2.Zero, 30);

        _resolver.Resolve(player, enemy);

        Assert.False(player.IsAlive);
    }
}
