using Tycoon.Core.Game;
using Tycoon.Core.Players;

namespace Tycoon.Tests.Game;

public class GameEngineTests
{
    private static List<IPlayer> FourBots() =>
        Enumerable.Range(1, 4)
            .Select(i => new BotPlayer($"Bot {i}", new GreedyStrategy()))
            .ToList<IPlayer>();

    [Fact]
    public async Task Game_DistributesAllPoints()
    {
        var engine = new GameEngine(FourBots());

        await engine.PlayGameAsync();

        Assert.Equal(18, engine.Scores.Values.Sum());   // 3 rounds × (3+2+1+0)
    }

    [Fact]
    public async Task Game_EveryPlayerHasATitle()
    {
        var engine = new GameEngine(FourBots());

        await engine.PlayGameAsync();

        Assert.Equal(4, engine.Titles.Count);
        Assert.Equal(4, engine.Titles.Values.Distinct().Count());
    }

    [Fact]
    public async Task Winner_HasHighestScore()
    {
        var engine = new GameEngine(FourBots());

        await engine.PlayGameAsync();

        Assert.Equal(engine.Scores.Values.Max(), engine.Scores[engine.Winner]);
    }

    // Stress test: exchange and bankruptcy only happen in rounds 2 and 3,
    // so play many full games to hit the rarer edge cases.
    [Fact]
    public async Task ManyGames_NeverHangOrCrash()
    {
        for (int i = 0; i < 200; i++)
        {
            var engine = new GameEngine(FourBots());

            await engine.PlayGameAsync();

            Assert.Equal(18, engine.Scores.Values.Sum());
        }
    }
}
