namespace Accretion.Core.Game.States;

/// <summary>Terminal state: the player exceeded the winning size. [SPEC-R7]</summary>
public sealed class WonState : GameStateBase
{
    public static readonly WonState Instance = new();

    private WonState()
    {
    }

    public override GameStatus Status => GameStatus.Won;
}

/// <summary>Terminal state: the player was completely absorbed. [SPEC-R8]</summary>
public sealed class LostState : GameStateBase
{
    public static readonly LostState Instance = new();

    private LostState()
    {
    }

    public override GameStatus Status => GameStatus.Lost;
}
