using Accretion.Core.Mathematics;

namespace Accretion.Core.Physics;

/// <summary>
/// Helper formulae for uniform circular motion. [SPEC-R14]
/// <para>
/// For a circular orbit the gravitational force supplies exactly the centripetal force:
/// <code>m v² / r = G M m / r²   =>   v = sqrt(G M / r)</code>
/// The velocity is perpendicular to the radius vector.
/// </para>
/// </summary>
public static class OrbitalMechanics
{
    public static double CircularSpeed(double gravitationalParameter, double orbitRadius) =>
        Math.Sqrt(gravitationalParameter / orbitRadius);

    /// <summary>Orbital period T = 2πr / v.</summary>
    public static double CircularPeriod(double gravitationalParameter, double orbitRadius) =>
        2 * Math.PI * orbitRadius / CircularSpeed(gravitationalParameter, orbitRadius);

    /// <summary>
    /// Position and velocity of a body on a circular orbit around <paramref name="center"/>.
    /// </summary>
    /// <param name="angle">Angle on the orbit in radians.</param>
    /// <param name="clockwise">Direction of travel as seen on screen (y axis points down).</param>
    public static (Vec2 Position, Vec2 Velocity) CircularOrbitState(
        Vec2 center, double gravitationalParameter, double orbitRadius, double angle, bool clockwise)
    {
        Vec2 radial = Vec2.FromAngle(angle);
        Vec2 position = center + radial * orbitRadius;
        Vec2 tangent = clockwise ? radial.Perpendicular() : -radial.Perpendicular();
        Vec2 velocity = tangent * CircularSpeed(gravitationalParameter, orbitRadius);
        return (position, velocity);
    }
}
