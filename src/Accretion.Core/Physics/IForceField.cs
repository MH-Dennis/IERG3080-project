using Accretion.Core.Mathematics;
using Accretion.Core.Orbs;

namespace Accretion.Core.Physics;

/// <summary>
/// Pattern: Strategy. A source of acceleration acting on orbs.
/// The world sums every registered field, so new forces (wind, a second sun, ...)
/// can be added without touching <see cref="GameWorld"/>.
/// </summary>
public interface IForceField
{
    Vec2 AccelerationOn(Orb orb);
}
