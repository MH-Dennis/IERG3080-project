namespace Accretion.Core.Stages;

public enum Difficulty
{
    Easy,
    Normal,
    Hard,
}

/// <summary>
/// Data describing one stage. All lengths are in world units, times in seconds.
/// Being plain data, a stage can be tuned (or loaded from a file) without changing code.
/// </summary>
public sealed record StageDefinition
{
    public string Name { get; init; } = "Gravity Well";

    public Difficulty Difficulty { get; init; } = Difficulty.Normal;

    /// <summary>Seed for the random enemy layout; null picks a new layout every game.</summary>
    public int? Seed { get; init; }

    // --- Universe and sun -------------------------------------------------------------
    public double UniverseRadius { get; init; } = 1000;

    public double SunRadius { get; init; } = 70;

    /// <summary>G·M of the sun. Controls how fast orbits are.</summary>
    public double SunGravitationalParameter { get; init; } = 2.8e6;

    // --- Player ------------------------------------------------------------------------
    public double PlayerRadius { get; init; } = 24;

    public double PlayerOrbitRadius { get; init; } = 420;

    /// <summary>The player wins once its radius exceeds this threshold. [SPEC-R7]</summary>
    public double WinRadius { get; init; } = 52;

    // --- Enemies -----------------------------------------------------------------------
    public int EnemyCount { get; init; } = 45;

    public double EnemyMinRadius { get; init; } = 5;

    public double EnemyMaxRadius { get; init; } = 38;

    /// <summary>Probability that an enemy orbits in the opposite direction to the player.</summary>
    // Head-on collisions cancel orbital speed, so retrograde orbs make the stage harder.
    public double RetrogradeFraction { get; init; } = 0.05;

    /// <summary>Minimum free space kept between orbs when the stage is generated.</summary>
    public double SpawnMargin { get; init; } = 6;

    // --- Propulsion --------------------------------------------------------------------
    // Velocity change per click ≈ EjectMassFraction × EjectSpeed (≈ 5.5 units/s), costing 1% of the
    // player's mass. Balanced with an automated bot: cheaper, faster ejecta make chasing food pay off.
    public double EjectMassFraction { get; init; } = 0.01;

    public double EjectSpeed { get; init; } = 550;

    public double MinimumPlayerRadius { get; init; } = 4;
}
