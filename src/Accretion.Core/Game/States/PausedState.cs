namespace Accretion.Core.Game.States;

/// <summary>Time is frozen; clicks are ignored until the game is resumed.</summary>
public sealed class PausedState : GameStateBase
{
    public static readonly PausedState Instance = new();

    private PausedState()
    {
    }

    public override GameStatus Status => GameStatus.Paused;

    public override void TogglePause(GameSession session)
    {
        session.Accumulator = 0;
        session.TransitionTo(PlayingState.Instance);
    }
}
