using Accretion.Core.Mathematics;
using Accretion.Core.Orbs;

namespace Accretion.Core.Physics;

/// <summary>
/// Propulsion: the player splits off a small portion of itself and fires it towards the
/// mouse cursor. The portion becomes an enemy orb. [SPEC-R12]
/// <para>
/// Conservation of momentum gives the player's new velocity [SPEC-R13]:
/// <code>
///   m·v = (m - mₑ)·v' + mₑ·vₑ        with vₑ = v + speed·d̂
///   =>  v' = (m·v - mₑ·vₑ) / (m - mₑ)
/// </code>
/// so the player is pushed in the direction opposite to the cursor.
/// </para>
/// </summary>
public sealed class EjectionSystem
{
    /// <summary>Small gap so the ejecta does not touch the player on the frame it is created.</summary>
    private const double SeparationGap = 0.5;

    public EjectionSystem(double massFraction, double ejectSpeed, double minimumPlayerRadius)
    {
        if (massFraction is <= 0 or >= 1)
        {
            throw new ArgumentOutOfRangeException(nameof(massFraction));
        }

        MassFraction = massFraction;
        EjectSpeed = ejectSpeed;
        MinimumPlayerRadius = minimumPlayerRadius;
    }

    /// <summary>Fraction of the player's mass fired per click.</summary>
    public double MassFraction { get; }

    /// <summary>Speed of the ejecta relative to the player.</summary>
    public double EjectSpeed { get; }

    /// <summary>The player cannot eject when this would make it smaller than this radius.</summary>
    public double MinimumPlayerRadius { get; }

    /// <summary>Fires a portion of <paramref name="player"/> towards <paramref name="target"/>.</summary>
    /// <returns>The new enemy orb, or null when ejecting is not possible.</returns>
    public EnemyOrb? Eject(GameWorld world, PlayerOrb player, Vec2 target)
    {
        if (!player.IsAlive)
        {
            return null;
        }

        Vec2 direction = (target - player.Position).Normalized();
        if (direction == Vec2.Zero)
        {
            return null;
        }

        double mass = player.Mass;
        double ejectedMass = mass * MassFraction;
        double remainingMass = mass - ejectedMass;
        if (Math.Sqrt(remainingMass) < MinimumPlayerRadius)
        {
            return null;
        }

        Vec2 ejectaVelocity = player.Velocity + direction * EjectSpeed;
        Vec2 playerVelocity = (player.Velocity * mass - ejectaVelocity * ejectedMass) / remainingMass;

        player.SetMass(remainingMass);
        player.Velocity = playerVelocity;

        double ejectaRadius = Math.Sqrt(ejectedMass);
        Vec2 ejectaPosition = player.Position + direction * (player.Radius + ejectaRadius + SeparationGap);

        var ejecta = new EnemyOrb(ejectaPosition, ejectaVelocity, ejectaRadius, isEjecta: true);
        world.Add(ejecta);
        return ejecta;
    }
}
