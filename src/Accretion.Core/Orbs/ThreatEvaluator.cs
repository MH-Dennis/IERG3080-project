namespace Accretion.Core.Orbs;

public enum Threat
{
    /// <summary>Smaller than the player: can be eaten. Drawn purple.</summary>
    Prey,

    /// <summary>Larger than (or equal to) the player: dangerous. Drawn red.</summary>
    Danger,
}

/// <summary>
/// Decides how an enemy is presented relative to the player. [SPEC-R6]
/// Kept in the model (not the view) so that the rule is unit-tested.
/// </summary>
public static class ThreatEvaluator
{
    public static Threat Evaluate(Orb enemy, Orb? player)
    {
        if (player is null || !player.IsAlive)
        {
            return Threat.Danger;
        }

        return enemy.Radius < player.Radius ? Threat.Prey : Threat.Danger;
    }
}
