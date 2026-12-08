using Accretion.Core.Mathematics;

namespace Accretion.Core.Orbs;

public enum OrbKind
{
    Player,
    Enemy,
    Sun,
}

/// <summary>
/// Base class of every orb in the universe. [SPEC-R2]
/// <para>
/// Pattern: Template Method. <see cref="Absorb"/> and <see cref="Integrate"/> fix the
/// algorithm skeleton (mass transfer, momentum update, motion) and consult the
/// <see cref="IsStatic"/> hook, which <see cref="SunOrb"/> overrides so the sun never moves.
/// </para>
/// </summary>
public abstract class Orb
{
    /// <summary>An orb whose radius drops below this value is considered completely absorbed.</summary>
    public const double MinimumRadius = 0.5;

    private static int s_nextId;

    protected Orb(Vec2 position, Vec2 velocity, double radius)
    {
        if (radius <= 0 || double.IsNaN(radius))
        {
            throw new ArgumentOutOfRangeException(nameof(radius), radius, "Orb radius must be positive.");
        }

        Id = Interlocked.Increment(ref s_nextId);
        Position = position;
        Velocity = velocity;
        Radius = radius;
    }

    public int Id { get; }

    public abstract OrbKind Kind { get; }

    public Vec2 Position { get; set; }

    public Vec2 Velocity { get; set; }

    public double Radius { get; private set; }

    /// <summary>
    /// Mass is proportional to the orb's area in this 2D world (the constant factor pi is dropped
    /// because it cancels out in every formula that uses mass).
    /// </summary>
    public double Mass => Radius * Radius;

    public Vec2 Momentum => Velocity * Mass;

    public bool IsAlive { get; private set; } = true;

    /// <summary>Hook for the template methods. Static orbs never move or change velocity. [SPEC-R5]</summary>
    public virtual bool IsStatic => false;

    public bool Overlaps(Orb other) =>
        Vec2.Distance(Position, other.Position) < Radius + other.Radius;

    public void SetRadius(double radius)
    {
        if (radius < MinimumRadius)
        {
            Destroy();
            return;
        }

        Radius = radius;
    }

    public void SetMass(double mass) => SetRadius(mass > 0 ? Math.Sqrt(mass) : 0);

    /// <summary>Marks the orb as completely absorbed; the world removes it at the end of the step.</summary>
    public void Destroy()
    {
        IsAlive = false;
        Radius = 0;
    }

    /// <summary>
    /// Template method: gains <paramref name="mass"/> that was moving with <paramref name="sourceVelocity"/>.
    /// Momentum is conserved: v' = (m v + dm u) / (m + dm), so a moving orb usually slows down
    /// after absorbing something. [SPEC-R3] [SPEC-R4]
    /// </summary>
    public void Absorb(double mass, Vec2 sourceVelocity)
    {
        if (mass <= 0 || !IsAlive)
        {
            return;
        }

        double newMass = Mass + mass;
        if (!IsStatic)
        {
            Velocity = (Velocity * Mass + sourceVelocity * mass) / newMass;
        }

        SetMass(newMass);
    }

    /// <summary>
    /// Template method: advances the orb by one time step using semi-implicit (symplectic) Euler,
    /// which keeps circular orbits stable over long periods. [SPEC-R9]
    /// </summary>
    public void Integrate(double dt, Vec2 acceleration)
    {
        if (IsStatic || !IsAlive)
        {
            return;
        }

        Velocity += acceleration * dt;
        Position += Velocity * dt;
    }

    public override string ToString() => $"{Kind}#{Id} r={Radius:0.##} at {Position}";
}
