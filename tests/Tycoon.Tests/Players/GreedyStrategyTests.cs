using Tycoon.Core.Domain;
using Tycoon.Core.Players;
using static Tycoon.Tests.TestCards;

namespace Tycoon.Tests.Players;

public class GreedyStrategyTests
{
    private readonly GreedyStrategy _strategy = new();

    [Fact]
    public void ChooseMove_PicksLowestRank()
    {
        var moves = new List<Play> { Single(Rank.King), Single(Rank.Five), Single(Rank.Nine) };

        var move = _strategy.ChooseMove(moves, revolution: false);

        Assert.Equal(Rank.Five, move!.Rank);
    }

    [Fact]
    public void ChooseMove_Revolution_PicksHighestRank()
    {
        var moves = new List<Play> { Single(Rank.King), Single(Rank.Five), Single(Rank.Nine) };

        var move = _strategy.ChooseMove(moves, revolution: true);

        Assert.Equal(Rank.King, move!.Rank);
    }

    [Fact]
    public void ChooseMove_NoLegalMoves_Passes()
    {
        var move = _strategy.ChooseMove(new List<Play>(), revolution: false);

        Assert.Null(move);
    }

    [Fact]
    public void ChooseCardsToGive_GivesWeakestCards()
    {
        var hand = new Hand(new[] { C(Rank.Two), C(Rank.Three), C(Rank.Ace), C(Rank.Four) });

        var cards = _strategy.ChooseCardsToGive(hand, 2);

        Assert.Equal(new[] { Rank.Three, Rank.Four }, cards.Select(c => c.Rank));
    }
}
