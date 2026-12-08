using Accretion.Core.Mathematics;

namespace Accretion.Core.Orbs;

/// <summary>
/// The sun: the source of gravity. It grows when it absorbs orbs but never moves,
/// no matter how much momentum it receives. [SPEC-R2] [SPEC-R5]
/// </summary>
public sealed class SunOrb : Orb
{
    public SunOrb(Vec2 position, double radius)
        : base(position, Vec2.Zero, radius)
    {
    }

    public override OrbKind Kind => OrbKind.Sun;

    /// <summary>Overrides the template-method hook in <see cref="Orb"/>. [SPEC-R5]</summary>
    public override bool IsStatic => true;
}
