using Accretion.Core.Mathematics;

namespace Accretion.Core.Game.States;

/// <summary>The game is running: time advances and the player can eject mass.</summary>
public sealed class PlayingState : GameStateBase
{
    public static readonly PlayingState Instance = new();

    private PlayingState()
    {
    }

    public override GameStatus Status => GameStatus.Playing;

    /// <summary>
    /// Fixed-timestep game loop: real frame time is accumulated and consumed in constant
    /// physics steps, which makes the simulation deterministic and the orbits stable.
    /// </summary>
    public override void Advance(GameSession session, double realSeconds)
    {
        session.Accumulator += Math.Clamp(realSeconds, 0, GameSession.MaxFrameTime);

        while (session.Accumulator >= GameSession.FixedTimeStep)
        {
            session.World.Step(GameSession.FixedTimeStep);
            session.Accumulator -= GameSession.FixedTimeStep;

            session.EvaluateOutcome();
            if (session.Status != GameStatus.Playing)
            {
                session.Accumulator = 0;
                return;
            }
        }
    }

    public override void TogglePause(GameSession session) => session.TransitionTo(PausedState.Instance);

    public override bool Eject(GameSession session, Vec2 target) =>
        session.Ejector.Eject(session.World, session.Player, target) is not null;
}
