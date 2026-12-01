using Tycoon.Core.Domain;
using static Tycoon.Tests.TestCards;

namespace Tycoon.Tests.Domain;

public class PlayTests
{
    [Fact]
    public void Pair_HasCountTwoAndCorrectRank()
    {
        var play = Pair(Rank.Nine);

        Assert.Equal(2, play.Count);
        Assert.Equal(Rank.Nine, play.Rank);
    }

    [Fact]
    public void FourOfSameRank_IsRevolution()
    {
        Assert.True(Quad(Rank.Nine).IsRevolution);
    }

    [Fact]
    public void PairOrTriple_IsNotRevolution()
    {
        Assert.False(Pair(Rank.Nine).IsRevolution);
        Assert.False(Triple(Rank.Nine).IsRevolution);
    }

    [Fact]
    public void DifferentRanks_Throws()
    {
        Assert.Throws<ArgumentException>(() =>
            new Play(new[] { C(Rank.Five), C(Rank.Seven, Suit.Hearts) }));
    }

    [Fact]
    public void NoCards_Throws()
    {
        Assert.Throws<ArgumentException>(() => new Play(Array.Empty<Card>()));
    }

    [Fact]
    public void FiveCards_Throws()
    {
        var cards = new[]
        {
            C(Rank.Nine, Suit.Spades), C(Rank.Nine, Suit.Hearts),
            C(Rank.Nine, Suit.Diamonds), C(Rank.Nine, Suit.Clubs),
            C(Rank.Nine, Suit.Spades)
        };

        Assert.Throws<ArgumentException>(() => new Play(cards));
    }
}
