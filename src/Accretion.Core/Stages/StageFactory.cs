namespace Accretion.Core.Stages;

/// <summary>
/// Pattern: Factory. Produces the preset stages offered in the main menu.
/// All presets share the same mechanism; only the numbers differ.
/// </summary>
public static class StageFactory
{
    public static StageDefinition Create(Difficulty difficulty) => difficulty switch
    {
        Difficulty.Easy => new StageDefinition
        {
            Name = "Gravity Well (Easy)",
            Difficulty = Difficulty.Easy,
            EnemyCount = 50,
            EnemyMaxRadius = 30,
            RetrogradeFraction = 0,
            PlayerRadius = 28,
            WinRadius = 43,
        },
        Difficulty.Normal => new StageDefinition
        {
            Name = "Gravity Well",
            Difficulty = Difficulty.Normal,
        },
        Difficulty.Hard => new StageDefinition
        {
            Name = "Gravity Well (Hard)",
            Difficulty = Difficulty.Hard,
            EnemyCount = 45,
            EnemyMaxRadius = 35,
            RetrogradeFraction = 0.10,
            PlayerRadius = 24,
            WinRadius = 49,
        },
        _ => throw new ArgumentOutOfRangeException(nameof(difficulty), difficulty, null),
    };
}
