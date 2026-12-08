using Accretion.Core.Orbs;

namespace Accretion.Core.Physics;

/// <summary>
/// Pattern: Strategy. The edge of the universe and what it does to orbs that touch it.
/// </summary>
public interface IBoundary
{
    void Constrain(Orb orb);
}
