using Accretion.Core.Mathematics;
using Accretion.Core.Orbs;
using Accretion.Core.Physics;

namespace Accretion.Core.Stages;

/// <summary>
/// Pattern: Factory. Creates orbs that start on a stable circular orbit around the sun,
/// i.e. their distance to the sun stays constant until something disturbs them. [SPEC-R14]
/// </summary>
public sealed class OrbFactory
{
    private readonly SunOrb _sun;
    private readonly double _gravitationalParameter;

    public OrbFactory(SunOrb sun, double gravitationalParameter)
    {
        _sun = sun;
        _gravitationalParameter = gravitationalParameter;
    }

    public PlayerOrb CreatePlayer(double orbitRadius, double angle, double radius, bool clockwise = true)
    {
        var (position, velocity) = OrbitState(orbitRadius, angle, clockwise);
        return new PlayerOrb(position, velocity, radius);
    }

    public EnemyOrb CreateEnemy(double orbitRadius, double angle, double radius, bool clockwise = true)
    {
        var (position, velocity) = OrbitState(orbitRadius, angle, clockwise);
        return new EnemyOrb(position, velocity, radius);
    }

    private (Vec2 Position, Vec2 Velocity) OrbitState(double orbitRadius, double angle, bool clockwise) =>
        OrbitalMechanics.CircularOrbitState(_sun.Position, _gravitationalParameter, orbitRadius, angle, clockwise);
}
