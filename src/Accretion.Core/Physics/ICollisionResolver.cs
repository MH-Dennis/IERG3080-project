using Accretion.Core.Orbs;

namespace Accretion.Core.Physics;

/// <summary>
/// Pattern: Strategy. Decides what happens when two orbs touch.
/// </summary>
public interface ICollisionResolver
{
    /// <returns>True if the two orbs interacted.</returns>
    bool Resolve(Orb a, Orb b);
}
