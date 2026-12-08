using Accretion.Core.Mathematics;
using Accretion.Core.Orbs;

namespace Accretion.Core.Physics;

/// <summary>
/// When two orbs overlap, the larger one gradually absorbs the smaller one. [SPEC-R3]
/// <para>
/// Each step, just enough mass is moved from the smaller orb to the larger one so that the
/// two circles only touch again. Total mass (area) is conserved:
/// <code>
///   R' + r' = d                 (they touch)
///   R'² + r'² = R² + r²         (area conserved)
///   => r' = (d - sqrt(2(R²+r²) - d²)) / 2
/// </code>
/// If r' would be (almost) zero the smaller orb is absorbed completely.
/// The transferred mass carries the smaller orb's velocity, so momentum is conserved
/// (see <see cref="Orb.Absorb"/>). [SPEC-R4]
/// </para>
/// </summary>
public sealed class AreaConservingAbsorption : ICollisionResolver
{
    public bool Resolve(Orb a, Orb b)
    {
        if (!a.IsAlive || !b.IsAlive || ReferenceEquals(a, b))
        {
            return false;
        }

        double distance = Vec2.Distance(a.Position, b.Position);
        if (distance >= a.Radius + b.Radius)
        {
            return false;
        }

        (Orb larger, Orb smaller) = OrderBySize(a, b);
        double totalMass = larger.Mass + smaller.Mass;

        double newSmallRadius = distance * distance <= totalMass
            ? 0
            : (distance - Math.Sqrt(2 * totalMass - distance * distance)) / 2;

        if (newSmallRadius < Orb.MinimumRadius)
        {
            // Completely absorbed.
            double mass = smaller.Mass;
            Vec2 velocity = smaller.Velocity;
            smaller.Destroy();
            larger.Absorb(mass, velocity);
        }
        else
        {
            double transferred = smaller.Mass - newSmallRadius * newSmallRadius;
            smaller.SetRadius(newSmallRadius);
            larger.Absorb(transferred, smaller.Velocity);
        }

        return true;
    }

    /// <summary>The larger radius wins; ties go to a static orb, then to the older orb.</summary>
    private static (Orb Larger, Orb Smaller) OrderBySize(Orb a, Orb b)
    {
        if (a.Radius > b.Radius) return (a, b);
        if (b.Radius > a.Radius) return (b, a);
        if (a.IsStatic != b.IsStatic) return a.IsStatic ? (a, b) : (b, a);
        return a.Id < b.Id ? (a, b) : (b, a);
    }
}
