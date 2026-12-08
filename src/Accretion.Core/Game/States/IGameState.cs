using Accretion.Core.Mathematics;

namespace Accretion.Core.Game.States;

/// <summary>
/// Pattern: State. Each implementation is a stateless singleton (all per-game data lives in
/// <see cref="GameSession"/>), so one instance can be shared by every session.
/// </summary>
public interface IGameState
{
    GameStatus Status { get; }

    void Advance(GameSession session, double realSeconds);

    void TogglePause(GameSession session);

    bool Eject(GameSession session, Vec2 target);
}

/// <summary>Default behaviour: ignore every request. Concrete states override what they support.</summary>
public abstract class GameStateBase : IGameState
{
    public abstract GameStatus Status { get; }

    public virtual void Advance(GameSession session, double realSeconds)
    {
    }

    public virtual void TogglePause(GameSession session)
    {
    }

    public virtual bool Eject(GameSession session, Vec2 target) => false;
}
