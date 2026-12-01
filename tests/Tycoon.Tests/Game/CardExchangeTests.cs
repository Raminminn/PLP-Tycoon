using Tycoon.Core.Domain;
using Tycoon.Core.Game;
using Tycoon.Core.Players;
using static Tycoon.Tests.TestCards;

namespace Tycoon.Tests.Game;

public class CardExchangeTests
{
    private static BotPlayer Bot(string name, params Card[] cards)
    {
        var bot = new BotPlayer(name, new GreedyStrategy());
        bot.Hand = new Hand(cards);
        return bot;
    }

    [Fact]
    public async Task Exchange_SwapsCorrectCards()
    {
        var tycoon = Bot("Tycoon", C(Rank.Three), C(Rank.Four), C(Rank.King));
        var rich   = Bot("Rich",   C(Rank.Five), C(Rank.Queen));
        var poor   = Bot("Poor",   C(Rank.Six),  C(Rank.Jack));
        var beggar = Bot("Beggar", C(Rank.Seven), C(Rank.Ace), C(Rank.Two));

        await CardExchange.ExchangeAsync(new List<IPlayer> { tycoon, rich, poor, beggar });

        // Beggar gives best 2 (2, A); greedy Tycoon gives weakest 2 (3, 4)
        Assert.True(tycoon.Hand.Contains(new[] { C(Rank.Two), C(Rank.Ace), C(Rank.King) }));
        Assert.True(beggar.Hand.Contains(new[] { C(Rank.Three), C(Rank.Four), C(Rank.Seven) }));

        // Poor gives best 1 (J); greedy Rich gives weakest 1 (5)
        Assert.True(rich.Hand.Contains(new[] { C(Rank.Jack), C(Rank.Queen) }));
        Assert.True(poor.Hand.Contains(new[] { C(Rank.Five), C(Rank.Six) }));
    }

    [Fact]
    public async Task Exchange_KeepsHandSizes()
    {
        var tycoon = Bot("Tycoon", C(Rank.Three), C(Rank.Four), C(Rank.King));
        var rich   = Bot("Rich",   C(Rank.Five), C(Rank.Queen));
        var poor   = Bot("Poor",   C(Rank.Six),  C(Rank.Jack));
        var beggar = Bot("Beggar", C(Rank.Seven), C(Rank.Ace), C(Rank.Two));

        await CardExchange.ExchangeAsync(new List<IPlayer> { tycoon, rich, poor, beggar });

        Assert.Equal(3, tycoon.Hand.Count);
        Assert.Equal(2, rich.Hand.Count);
        Assert.Equal(2, poor.Hand.Count);
        Assert.Equal(3, beggar.Hand.Count);
    }
}
