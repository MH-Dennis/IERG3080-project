namespace Accretion.Core.Mathematics;

/// <summary>
/// Immutable 2D vector used by the whole simulation.
/// The engine deliberately does not depend on WPF types (System.Windows.Vector)
/// so that the model can be unit-tested and reused by another front end.
/// </summary>
public readonly record struct Vec2(double X, double Y)
{
    public static readonly Vec2 Zero = new(0, 0);

    public double LengthSquared => X * X + Y * Y;

    public double Length => Math.Sqrt(LengthSquared);

    /// <summary>Unit vector in the same direction, or <see cref="Zero"/> for a (near) zero vector.</summary>
    public Vec2 Normalized()
    {
        double length = Length;
        return length > 1e-12 ? new Vec2(X / length, Y / length) : Zero;
    }

    /// <summary>The vector rotated by +90 degrees.</summary>
    public Vec2 Perpendicular() => new(-Y, X);

    public static Vec2 FromAngle(double radians) => new(Math.Cos(radians), Math.Sin(radians));

    public static double Dot(Vec2 a, Vec2 b) => a.X * b.X + a.Y * b.Y;

    public static double Distance(Vec2 a, Vec2 b) => (a - b).Length;

    public static Vec2 Lerp(Vec2 a, Vec2 b, double t) => a + (b - a) * t;

    public static Vec2 operator +(Vec2 a, Vec2 b) => new(a.X + b.X, a.Y + b.Y);
    public static Vec2 operator -(Vec2 a, Vec2 b) => new(a.X - b.X, a.Y - b.Y);
    public static Vec2 operator -(Vec2 v) => new(-v.X, -v.Y);
    public static Vec2 operator *(Vec2 v, double s) => new(v.X * s, v.Y * s);
    public static Vec2 operator *(double s, Vec2 v) => new(v.X * s, v.Y * s);
    public static Vec2 operator /(Vec2 v, double s) => new(v.X / s, v.Y / s);

    public override string ToString() => $"({X:0.###}, {Y:0.###})";
}
