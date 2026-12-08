using Accretion.Core.Mathematics;
using Accretion.Core.Orbs;
using Accretion.Core.Physics;

namespace Accretion.Core;

public sealed class OrbEventArgs(Orb orb) : EventArgs
{
    public Orb Orb { get; } = orb;
}

/// <summary>
/// The simulated universe: owns the orbs and advances the physics one fixed step at a time.
/// <para>
/// Pattern: Observer. <see cref="OrbAdded"/> / <see cref="OrbRemoved"/> let the view create and
/// delete visuals without the model knowing anything about WPF.
/// Pattern: Strategy. Forces, collision response and the boundary are injected interfaces.
/// </para>
/// </summary>
public sealed class GameWorld
{
    private readonly List<Orb> _orbs = new();
    private readonly List<IForceField> _forceFields = new();

    public GameWorld(double universeRadius, ICollisionResolver collisionResolver, IBoundary boundary)
    {
        UniverseRadius = universeRadius;
        CollisionResolver = collisionResolver;
        Boundary = boundary;
    }

    public event EventHandler<OrbEventArgs>? OrbAdded;

    public event EventHandler<OrbEventArgs>? OrbRemoved;

    public double UniverseRadius { get; }

    public Vec2 Center => Vec2.Zero;

    public ICollisionResolver CollisionResolver { get; }

    public IBoundary Boundary { get; }

    public IReadOnlyList<IForceField> ForceFields => _forceFields;

    public IReadOnlyList<Orb> Orbs => _orbs;

    public PlayerOrb? Player { get; private set; }

    public SunOrb? Sun { get; private set; }

    /// <summary>Simulated time in seconds.</summary>
    public double ElapsedTime { get; private set; }

    public void AddForceField(IForceField field) => _forceFields.Add(field);

    public void Add(Orb orb)
    {
        _orbs.Add(orb);
        switch (orb)
        {
            case PlayerOrb player:
                Player = player;
                break;
            case SunOrb sun:
                Sun = sun;
                break;
        }

        OrbAdded?.Invoke(this, new OrbEventArgs(orb));
    }

    public Vec2 AccelerationOn(Orb orb)
    {
        Vec2 total = Vec2.Zero;
        foreach (IForceField field in _forceFields)
        {
            total += field.AccelerationOn(orb);
        }

        return total;
    }

    /// <summary>Advances the simulation by <paramref name="dt"/> seconds.</summary>
    public void Step(double dt)
    {
        // 1. Forces and motion (only the sun's gravity is registered). [SPEC-R9]
        foreach (Orb orb in _orbs)
        {
            if (orb.IsAlive && !orb.IsStatic)
            {
                orb.Integrate(dt, AccelerationOn(orb));
            }
        }

        // 2. Orb-orb collisions: larger absorbs smaller. [SPEC-R3]
        for (int i = 0; i < _orbs.Count; i++)
        {
            for (int j = i + 1; j < _orbs.Count; j++)
            {
                CollisionResolver.Resolve(_orbs[i], _orbs[j]);
            }
        }

        // 3. The edge of the universe absorbs whatever touches it. [SPEC-R10]
        foreach (Orb orb in _orbs)
        {
            Boundary.Constrain(orb);
        }

        RemoveAbsorbedOrbs();
        ElapsedTime += dt;
    }

    private void RemoveAbsorbedOrbs()
    {
        for (int i = _orbs.Count - 1; i >= 0; i--)
        {
            Orb orb = _orbs[i];
            if (!orb.IsAlive)
            {
                _orbs.RemoveAt(i);
                OrbRemoved?.Invoke(this, new OrbEventArgs(orb));
            }
        }
    }
}
