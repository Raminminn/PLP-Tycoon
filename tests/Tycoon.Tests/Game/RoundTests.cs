using Tycoon.Core.Game;
using Tycoon.Core.Players;

namespace Tycoon.Tests.Game;

public class RoundTests
{
    private static List<IPlayer> FourBots() =>
        Enumerable.Range(1, 4)
            .Select(i => new BotPlayer($"Bot {i}", new GreedyStrategy()))
            .ToList<IPlayer>();

    [Fact]
    public async Task Round_WithFourBots_FinishesWithAllPlayers()
    {
        var round = new Round(FourBots());
        round.DealCards();

        var finishOrder = await round.PlayAsync();

        Assert.Equal(4, finishOrder.Count);
        Assert.Equal(4, finishOrder.Distinct().Count());
    }

    [Fact]
    public async Task Round_FirstThreeFinishersHaveEmptyHands()
    {
        var round = new Round(FourBots());
        round.DealCards();

        var finishOrder = await round.PlayAsync();

        Assert.All(finishOrder.Take(3), p => Assert.True(p.Hand.IsEmpty));
    }

    [Fact]
    public void DealCards_Gives13CardsEach()
    {
        var players = FourBots();
        var round = new Round(players);

        round.DealCards();

        Assert.All(players, p => Assert.Equal(13, p.Hand.Count));
    }

    // Stress test: many random rounds must all end without hanging or throwing.
    [Fact]
    public async Task ManyRounds_NeverHangOrCrash()
    {
        for (int i = 0; i < 300; i++)
        {
            var round = new Round(FourBots());
            round.DealCards();

            var finishOrder = await round.PlayAsync();

            Assert.Equal(4, finishOrder.Distinct().Count());
        }
    }
}
