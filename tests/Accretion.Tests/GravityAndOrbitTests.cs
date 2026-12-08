using Accretion.Core.Game;
using Accretion.Core.Mathematics;
using Accretion.Core.Orbs;
using Accretion.Core.Physics;
using Accretion.Core.Stages;

namespace Accretion.Tests;

/// <summary>[SPEC-R9] [SPEC-R14] Gravity and circular orbits.</summary>
public class GravityAndOrbitTests
{
    [Fact]
    public void GravityPointsTowardsTheSunAndFollowsInverseSquareLaw()
    {
        var sun = new SunOrb(Vec2.Zero, 70);
        var field = new SunGravityField(sun, TestWorlds.Gm);
        var near = new EnemyOrb(new Vec2(200, 0), Vec2.Zero, 5);
        var far = new EnemyOrb(new Vec2(400, 0), Vec2.Zero, 5);

        Vec2 aNear = field.AccelerationOn(near);
        Vec2 aFar = field.AccelerationOn(far);

        Assert.True(aNear.X < 0, "acceleration must point towards the sun");
        Assert.Equal(0, aNear.Y, 9);
        Assert.Equal(4, aNear.Length / aFar.Length, 6);
    }

    [Fact]
    public void AccelerationDoesNotDependOnOrbMass()
    {
        var sun = new SunOrb(Vec2.Zero, 70);
        var field = new SunGravityField(sun, TestWorlds.Gm);

        Vec2 small = field.AccelerationOn(new EnemyOrb(new Vec2(300, 0), Vec2.Zero, 3));
        Vec2 large = field.AccelerationOn(new EnemyOrb(new Vec2(300, 0), Vec2.Zero, 40));

        Assert.Equal(small, large);
    }

    [Fact]
    public void OnlyTheSunAttracts_OrbsDoNotAttractEachOther()
    {
        var world = TestWorlds.Empty(); // no sun => no force fields
        var a = new EnemyOrb(new Vec2(-100, 0), Vec2.Zero, 30);
        var b = new EnemyOrb(new Vec2(100, 0), Vec2.Zero, 30);
        world.Add(a);
        world.Add(b);

        for (int i = 0; i < 240; i++)
        {
            world.Step(GameSession.FixedTimeStep);
        }

        Assert.Equal(new Vec2(-100, 0), a.Position);
        Assert.Equal(new Vec2(100, 0), b.Position);
    }

    [Theory]
    [InlineData(150)]
    [InlineData(420)]
    [InlineData(900)]
    public void CircularOrbitKeepsConstantDistanceForOneFullPeriod(double orbitRadius)
    {
        var (world, sun) = TestWorlds.WithSun();
        var factory = new OrbFactory(sun, TestWorlds.Gm);
        EnemyOrb orb = factory.CreateEnemy(orbitRadius, angle: 1.0, radius: 5);
        world.Add(orb);

        double period = OrbitalMechanics.CircularPeriod(TestWorlds.Gm, orbitRadius);
        int steps = (int)(period / GameSession.FixedTimeStep);
        double minDistance = double.MaxValue;
        double maxDistance = double.MinValue;

        for (int i = 0; i < steps; i++)
        {
            world.Step(GameSession.FixedTimeStep);
            double distance = Vec2.Distance(orb.Position, sun.Position);
            minDistance = Math.Min(minDistance, distance);
            maxDistance = Math.Max(maxDistance, distance);
        }

        Assert.True(orb.IsAlive);
        Assert.InRange(minDistance, orbitRadius * 0.995, orbitRadius * 1.005);
        Assert.InRange(maxDistance, orbitRadius * 0.995, orbitRadius * 1.005);
    }

    [Fact]
    public void CircularOrbitVelocityIsPerpendicularToRadius()
    {
        var (position, velocity) = OrbitalMechanics.CircularOrbitState(Vec2.Zero, TestWorlds.Gm, 300, 0.7, clockwise: true);

        Assert.Equal(0, Vec2.Dot(position, velocity), 6);
        Assert.Equal(Math.Sqrt(TestWorlds.Gm / 300), velocity.Length, 6);
    }
}
