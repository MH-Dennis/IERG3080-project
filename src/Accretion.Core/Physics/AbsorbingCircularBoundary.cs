using Accretion.Core.Mathematics;
using Accretion.Core.Orbs;

namespace Accretion.Core.Physics;

/// <summary>
/// The universe is a circle. Any part of an orb that crosses the circle is absorbed
/// by the boundary, so an orb pushed against the edge shrinks until it disappears. [SPEC-R10]
/// </summary>
public sealed class AbsorbingCircularBoundary : IBoundary
{
    public AbsorbingCircularBoundary(Vec2 center, double radius)
    {
        if (radius <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(radius));
        }

        Center = center;
        Radius = radius;
    }

    public Vec2 Center { get; }

    public double Radius { get; }

    public void Constrain(Orb orb)
    {
        if (!orb.IsAlive)
        {
            return;
        }

        double maxRadius = Radius - Vec2.Distance(orb.Position, Center);
        if (orb.Radius > maxRadius)
        {
            // SetRadius destroys the orb when it becomes smaller than Orb.MinimumRadius.
            orb.SetRadius(maxRadius);
        }
    }
}
