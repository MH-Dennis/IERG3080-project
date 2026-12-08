using Accretion.Core.Game.States;
using Accretion.Core.Mathematics;
using Accretion.Core.Orbs;
using Accretion.Core.Physics;
using Accretion.Core.Stages;

namespace Accretion.Core.Game;

public enum GameStatus
{
    Playing,
    Paused,
    Won,
    Lost,
}

/// <summary>
/// One play-through of a stage. This is the façade the user interface talks to.
/// <para>
/// Pattern: State. Behaviour that depends on whether the game is playing, paused, won or lost
/// (advancing time, pausing, ejecting) is delegated to an <see cref="IGameState"/> object.
/// Pattern: Observer. <see cref="StatusChanged"/> notifies the UI of state transitions.
/// </para>
/// </summary>
public sealed class GameSession
{
    /// <summary>Physics runs at a fixed 240 Hz regardless of the monitor's refresh rate.</summary>
    public const double FixedTimeStep = 1.0 / 240.0;

    /// <summary>Longest real time simulated per frame, so a stall cannot freeze the game.</summary>
    public const double MaxFrameTime = 0.25;

    private IGameState _state;

    public GameSession(StageDefinition stage)
        : this(stage, stage.Seed is int seed ? new Random(seed) : new Random())
    {
    }

    public GameSession(StageDefinition stage, Random random)
        : this(stage, WorldBuilder.Build(stage, random))
    {
    }

    /// <summary>Creates a session around an existing world (used by unit tests).</summary>
    public GameSession(StageDefinition stage, GameWorld world)
    {
        Stage = stage;
        World = world;
        Player = world.Player ?? throw new ArgumentException("The world has no player.", nameof(world));
        Ejector = new EjectionSystem(stage.EjectMassFraction, stage.EjectSpeed, stage.MinimumPlayerRadius);
        _state = PlayingState.Instance;
    }

    public event EventHandler<GameStatus>? StatusChanged;

    public StageDefinition Stage { get; }

    public GameWorld World { get; }

    public PlayerOrb Player { get; }

    public EjectionSystem Ejector { get; }

    public GameStatus Status => _state.Status;

    /// <summary>Unsimulated real time carried over to the next frame (fixed-timestep accumulator).</summary>
    internal double Accumulator { get; set; }

    /// <summary>Player size as a fraction of the winning size, 0..1.</summary>
    public double Progress => Math.Clamp(Player.Radius / Stage.WinRadius, 0, 1);

    /// <summary>Advances the game by the real time elapsed since the last frame.</summary>
    public void Advance(double realSeconds) => _state.Advance(this, realSeconds);

    public void TogglePause() => _state.TogglePause(this);

    /// <summary>Left click: fire part of the player towards <paramref name="target"/>. [SPEC-R12]</summary>
    public bool Eject(Vec2 target) => _state.Eject(this, target);

    internal void TransitionTo(IGameState next)
    {
        if (ReferenceEquals(next, _state))
        {
            return;
        }

        _state = next;
        StatusChanged?.Invoke(this, next.Status);
    }

    /// <summary>Checks the win and lose conditions after a physics step.</summary>
    internal void EvaluateOutcome()
    {
        if (!Player.IsAlive)
        {
            // The player has been completely absorbed by another orb or by the boundary. [SPEC-R8]
            TransitionTo(LostState.Instance);
        }
        else if (Player.Radius > Stage.WinRadius)
        {
            // The player grew beyond the stage's threshold. [SPEC-R7]
            TransitionTo(WonState.Instance);
        }
    }
}
