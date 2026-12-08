using Accretion.Core;
using Accretion.Core.Game;
using Accretion.Core.Mathematics;
using Accretion.Core.Orbs;
using Accretion.Core.Physics;
using Accretion.Core.Stages;

namespace Accretion.Tests;

/// <summary>[SPEC-R7] [SPEC-R8] win / lose and the State pattern; stage generation.</summary>
public class GameSessionTests
{
    private static readonly StageDefinition SmallStage = new() { WinRadius = 30 };

    private static (GameSession Session, GameWorld World, PlayerOrb Player) CreateSession(double playerRadius = 20)
    {
        GameWorld world = TestWorlds.Empty();
        var player = new PlayerOrb(Vec2.Zero, Vec2.Zero, playerRadius);
        world.Add(player);
        return (new GameSession(SmallStage, world), world, player);
    }

    [Fact]
    public void PlayerWinsWhenLargerThanThreshold()
    {
        var (session, world, _) = CreateSession(playerRadius: 25);
        world.Add(new EnemyOrb(new Vec2(3, 0), Vec2.Zero, 24)); // fully absorbed => radius ~34.7 > 30
        var statuses = new List<GameStatus>();
        session.StatusChanged += (_, s) => statuses.Add(s);

        session.Advance(0.1);

        Assert.Equal(GameStatus.Won, session.Status);
        Assert.Equal(new[] { GameStatus.Won }, statuses);
    }

    [Fact]
    public void PlayerLosesWhenCompletelyAbsorbed()
    {
        var (session, world, player) = CreateSession();
        world.Add(new EnemyOrb(new Vec2(3, 0), Vec2.Zero, 40));

        session.Advance(0.1);

        Assert.False(player.IsAlive);
        Assert.Equal(GameStatus.Lost, session.Status);
    }

    [Fact]
    public void PausedGameDoesNotAdvanceOrEject()
    {
        var (session, world, player) = CreateSession();
        player.Velocity = new Vec2(10, 0);

        session.TogglePause();
        session.Advance(1.0);

        Assert.Equal(GameStatus.Paused, session.Status);
        Assert.Equal(Vec2.Zero, player.Position);
        Assert.False(session.Eject(new Vec2(100, 0)));
        Assert.Single(world.Orbs);

        session.TogglePause();
        Assert.Equal(GameStatus.Playing, session.Status);
    }

    [Fact]
    public void FinishedGameIgnoresInput()
    {
        var (session, world, _) = CreateSession();
        world.Add(new EnemyOrb(new Vec2(3, 0), Vec2.Zero, 40));
        session.Advance(0.1);

        session.TogglePause();

        Assert.Equal(GameStatus.Lost, session.Status);
        Assert.False(session.Eject(new Vec2(100, 0)));
    }

    [Fact]
    public void EjectWhilePlayingAddsEnemy()
    {
        var (session, world, _) = CreateSession();

        Assert.True(session.Eject(new Vec2(100, 0)));
        Assert.Equal(2, world.Orbs.Count);
    }

    [Theory]
    [InlineData(Difficulty.Easy)]
    [InlineData(Difficulty.Normal)]
    [InlineData(Difficulty.Hard)]
    public void GeneratedStagesAreValidAndWinnable(Difficulty difficulty)
    {
        StageDefinition stage = StageFactory.Create(difficulty);

        for (int seed = 0; seed < 20; seed++)
        {
            GameWorld world = WorldBuilder.Build(stage, new Random(seed));
            var orbs = world.Orbs;

            Assert.NotNull(world.Player);
            Assert.NotNull(world.Sun);
            Assert.Equal(stage.EnemyCount, orbs.Count(o => o.Kind == OrbKind.Enemy));

            // nothing overlaps and everything is inside the universe
            for (int i = 0; i < orbs.Count; i++)
            {
                Assert.True(Vec2.Distance(orbs[i].Position, Vec2.Zero) + orbs[i].Radius < stage.UniverseRadius);
                for (int j = i + 1; j < orbs.Count; j++)
                {
                    Assert.False(orbs[i].Overlaps(orbs[j]), $"{orbs[i]} overlaps {orbs[j]} (seed {seed})");
                }
            }

            // every moving orb starts on a circular orbit
            foreach (Orb orb in orbs.Where(o => !o.IsStatic))
            {
                double r = Vec2.Distance(orb.Position, Vec2.Zero);
                Assert.Equal(OrbitalMechanics.CircularSpeed(stage.SunGravitationalParameter, r), orb.Velocity.Length, 6);
                Assert.Equal(0, Vec2.Dot(orb.Position, orb.Velocity), 3);
            }

            // there is enough matter in the stage for the player to win
            double available = orbs.Where(o => !o.IsStatic).Sum(o => o.Mass);
            Assert.True(available > stage.WinRadius * stage.WinRadius * 1.5);
        }
    }

    [Fact]
    public void UntouchedStageKeepsPlayerAliveForTenSeconds()
    {
        StageDefinition stage = StageFactory.Create(Difficulty.Normal);
        for (int seed = 0; seed < 10; seed++)
        {
            var session = new GameSession(stage, new Random(seed));
            for (int frame = 0; frame < 600; frame++)
            {
                session.Advance(1.0 / 60);
            }

            Assert.True(session.Player.IsAlive, $"player died without input (seed {seed})");
        }
    }
}
