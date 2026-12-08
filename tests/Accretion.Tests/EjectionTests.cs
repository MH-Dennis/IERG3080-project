using Accretion.Core.Mathematics;
using Accretion.Core.Orbs;
using Accretion.Core.Physics;

namespace Accretion.Tests;

/// <summary>[SPEC-R12] [SPEC-R13] Propulsion by ejecting mass.</summary>
public class EjectionTests
{
    private readonly EjectionSystem _ejector = new(massFraction: 0.025, ejectSpeed: 220, minimumPlayerRadius: 4);

    [Fact]
    public void EjectaIsAnEnemyFiredTowardsTheCursor()
    {
        var world = TestWorlds.Empty();
        var player = new PlayerOrb(Vec2.Zero, Vec2.Zero, 20);
        world.Add(player);

        EnemyOrb? ejecta = _ejector.Eject(world, player, target: new Vec2(0, -100));

        Assert.NotNull(ejecta);
        Assert.True(ejecta!.IsEjecta);
        Assert.Contains(ejecta, world.Orbs);
        Assert.True(ejecta.Velocity.Y < 0, "ejecta should travel towards the cursor");
        Assert.True(ejecta.Position.Y < 0);
        Assert.False(ejecta.Overlaps(player), "ejecta must not be re-absorbed immediately");
    }

    [Fact]
    public void PlayerRecoilsAwayFromTheCursor()
    {
        var world = TestWorlds.Empty();
        var player = new PlayerOrb(Vec2.Zero, Vec2.Zero, 20);
        world.Add(player);

        _ejector.Eject(world, player, target: new Vec2(100, 0));

        Assert.True(player.Velocity.X < 0);
        Assert.Equal(0, player.Velocity.Y, 9);
    }

    [Fact]
    public void MassAndMomentumAreConserved()
    {
        var world = TestWorlds.Empty();
        var player = new PlayerOrb(new Vec2(10, 10), new Vec2(30, -12), 20);
        world.Add(player);
        double massBefore = player.Mass;
        Vec2 momentumBefore = player.Momentum;

        EnemyOrb ejecta = _ejector.Eject(world, player, target: new Vec2(-50, 80))!;

        Assert.Equal(massBefore, player.Mass + ejecta.Mass, 6);
        Vec2 momentumAfter = player.Momentum + ejecta.Momentum;
        Assert.Equal(momentumBefore.X, momentumAfter.X, 6);
        Assert.Equal(momentumBefore.Y, momentumAfter.Y, 6);
    }

    [Fact]
    public void CannotEjectWhenTooSmall()
    {
        var world = TestWorlds.Empty();
        var player = new PlayerOrb(Vec2.Zero, Vec2.Zero, 4.01);
        world.Add(player);

        Assert.Null(_ejector.Eject(world, player, new Vec2(1, 0)));
        Assert.Equal(4.01, player.Radius);
    }

    [Fact]
    public void ClickingOnThePlayerCentreDoesNothing()
    {
        var world = TestWorlds.Empty();
        var player = new PlayerOrb(new Vec2(5, 5), Vec2.Zero, 20);
        world.Add(player);

        Assert.Null(_ejector.Eject(world, player, new Vec2(5, 5)));
    }
}
