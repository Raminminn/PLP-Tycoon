using Tycoon.Core.Domain;
using static Tycoon.Tests.TestCards;

namespace Tycoon.Tests.Domain;

public class HandTests
{
    [Fact]
    public void NewHand_HasCorrectCount()
    {
        var hand = new Hand(new[] { C(Rank.Three), C(Rank.Four), C(Rank.Five) });

        Assert.Equal(3, hand.Count);
        Assert.False(hand.IsEmpty);
    }

    [Fact]
    public void Add_IncreasesCount()
    {
        var hand = new Hand(new[] { C(Rank.Three) });

        hand.Add(new[] { C(Rank.King), C(Rank.Ace) });

        Assert.Equal(3, hand.Count);
    }

    [Fact]
    public void Remove_CardsInHand_RemovesThem()
    {
        var hand = new Hand(new[] { C(Rank.Nine, Suit.Spades), C(Rank.Nine, Suit.Hearts), C(Rank.King) });

        var result = hand.Remove(new[] { C(Rank.Nine, Suit.Spades), C(Rank.Nine, Suit.Hearts) });

        Assert.True(result);
        Assert.Equal(1, hand.Count);
        Assert.False(hand.Contains(new[] { C(Rank.Nine, Suit.Spades) }));
    }

    [Fact]
    public void Remove_CardNotInHand_LeavesHandUnchanged()
    {
        var hand = new Hand(new[] { C(Rank.Nine, Suit.Spades) });

        // 9♥ is not in the hand → nothing should be removed (all-or-nothing)
        var result = hand.Remove(new[] { C(Rank.Nine, Suit.Spades), C(Rank.Nine, Suit.Hearts) });

        Assert.False(result);
        Assert.Equal(1, hand.Count);
    }

    [Fact]
    public void RemoveLastCard_MakesHandEmpty()
    {
        var hand = new Hand(new[] { C(Rank.Two) });

        hand.Remove(new[] { C(Rank.Two) });

        Assert.True(hand.IsEmpty);
    }

    [Fact]
    public void Contains_ChecksRankAndSuit()
    {
        var hand = new Hand(new[] { C(Rank.Three, Suit.Diamonds) });

        Assert.True(hand.Contains(new[] { C(Rank.Three, Suit.Diamonds) }));
        Assert.False(hand.Contains(new[] { C(Rank.Three, Suit.Spades) }));
    }

    [Fact]
    public void Best_ReturnsStrongestCards()
    {
        var hand = new Hand(new[] { C(Rank.Three), C(Rank.Two), C(Rank.King), C(Rank.Ace) });

        var best = hand.Best(2);

        Assert.Equal(new[] { Rank.Two, Rank.Ace }, best.Select(c => c.Rank));
    }

    [Fact]
    public void Clear_EmptiesHand()
    {
        var hand = new Hand(new[] { C(Rank.Three), C(Rank.Four) });

        hand.Clear();

        Assert.True(hand.IsEmpty);
    }
}
