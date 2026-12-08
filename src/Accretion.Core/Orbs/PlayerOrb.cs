using Accretion.Core.Mathematics;

namespace Accretion.Core.Orbs;

/// <summary>The orb controlled by the user. [SPEC-R2]</summary>
public sealed class PlayerOrb : Orb
{
    public PlayerOrb(Vec2 position, Vec2 velocity, double radius)
        : base(position, velocity, radius)
    {
    }

    public override OrbKind Kind => OrbKind.Player;
}
