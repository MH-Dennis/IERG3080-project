using Accretion.Core.Mathematics;

namespace Accretion.Core.Orbs;

/// <summary>
/// Any orb that is neither the player nor the sun. [SPEC-R2]
/// Mass ejected by the player also becomes an enemy orb (<see cref="IsEjecta"/> = true). [SPEC-R12]
/// </summary>
public sealed class EnemyOrb : Orb
{
    public EnemyOrb(Vec2 position, Vec2 velocity, double radius, bool isEjecta = false)
        : base(position, velocity, radius)
    {
        IsEjecta = isEjecta;
    }

    public override OrbKind Kind => OrbKind.Enemy;

    /// <summary>True when this orb was split off from the player.</summary>
    public bool IsEjecta { get; }
}
