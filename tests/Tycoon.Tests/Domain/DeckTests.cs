using Tycoon.Core.Domain;

namespace Tycoon.Tests.Domain;

public class DeckTests
{
    [Fact]
    public void NewDeck_Has52Cards()
    {
        var deck = new Deck();

        Assert.Equal(52, deck.Count);
    }

    [Fact]
    public void Deal_FourPlayers_Gives13CardsEach()
    {
        var deck = new Deck();

        var hands = deck.Deal(4);

        Assert.Equal(4, hands.Count);
        Assert.All(hands, h => Assert.Equal(13, h.Count));
    }

    [Fact]
    public void Deal_ContainsNoDuplicateCards()
    {
        var deck = new Deck();
        deck.Shuffle();

        var allCards = deck.Deal(4).SelectMany(h => h).ToList();

        Assert.Equal(52, allCards.Distinct().Count());
    }

    [Fact]
    public void Deal_ContainsEveryRankFourTimes()
    {
        var deck = new Deck();

        var allCards = deck.Deal(4).SelectMany(h => h);

        Assert.All(allCards.GroupBy(c => c.Rank), g => Assert.Equal(4, g.Count()));
    }

    [Fact]
    public void Shuffle_WithSameSeed_GivesSameOrder()
    {
        var deck1 = new Deck();
        var deck2 = new Deck();

        deck1.Shuffle(new Random(42));
        deck2.Shuffle(new Random(42));

        Assert.Equal(deck1.Deal(4)[0], deck2.Deal(4)[0]);
    }
}
