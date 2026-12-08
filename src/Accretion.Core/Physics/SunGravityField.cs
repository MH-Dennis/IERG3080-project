using Accretion.Core.Mathematics;
using Accretion.Core.Orbs;

namespace Accretion.Core.Physics;

/// <summary>
/// Newton's law of universal gravitation, applied by the sun only. [SPEC-R9]
/// <code>a = G·M / d²</code>, pointing from the orb towards the sun.
/// Because a = F/m (Newton's second law) the orb's own mass cancels out, so every orb
/// has the same acceleration at the same distance. Players and enemies do NOT attract
/// each other: this is the only force field registered in the world.
/// </summary>
public sealed class SunGravityField : IForceField
{
    private readonly SunOrb _sun;

    /// <param name="sun">The attracting sun.</param>
    /// <param name="gravitationalParameter">G·M of the sun (world units³ / s²).</param>
    public SunGravityField(SunOrb sun, double gravitationalParameter)
    {
        if (gravitationalParameter <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(gravitationalParameter));
        }

        _sun = sun;
        GravitationalParameter = gravitationalParameter;
    }

    public double GravitationalParameter { get; }

    public Vec2 AccelerationOn(Orb orb)
    {
        if (!_sun.IsAlive || orb.IsStatic || ReferenceEquals(orb, _sun))
        {
            return Vec2.Zero;
        }

        Vec2 toSun = _sun.Position - orb.Position;

        // Softening: avoid an infinite pull when an orb is (almost) at the sun's centre.
        // Such an orb is being absorbed by the sun anyway.
        double softening = _sun.Radius * 0.5;
        double distanceSquared = Math.Max(toSun.LengthSquared, softening * softening);

        return toSun.Normalized() * (GravitationalParameter / distanceSquared);
    }
}
