using Tycoon.Core.Domain;
using Tycoon.Core.Rules;
using static Tycoon.Tests.TestCards;

namespace Tycoon.Tests.Rules;

public class MoveGeneratorTests
{
    private static Hand NinesAndKing() =>
        new(new[] { C(Rank.Nine, Suit.Spades), C(Rank.Nine, Suit.Hearts), C(Rank.King, Suit.Diamonds) });

    [Fact]
    public void EmptyPile_ReturnsAllSinglesPairsEtc()
    {
        var moves = MoveGenerator.GenerateMoves(NinesAndKing(), null, revolution: false);

        // single 9, pair of 9s, single K
        Assert.Equal(3, moves.Count);
        Assert.Contains(moves, m => m.Rank == Rank.Nine && m.Count == 1);
        Assert.Contains(moves, m => m.Rank == Rank.Nine && m.Count == 2);
        Assert.Contains(moves, m => m.Rank == Rank.King && m.Count == 1);
    }

    [Fact]
    public void PairOnTop_ReturnsOnlyHigherPairs()
    {
        var moves = MoveGenerator.GenerateMoves(NinesAndKing(), Pair(Rank.Seven), revolution: false);

        var move = Assert.Single(moves);
        Assert.Equal(Rank.Nine, move.Rank);
        Assert.Equal(2, move.Count);
    }

    [Fact]
    public void NothingBeatsTop_ReturnsEmptyList()
    {
        var hand = new Hand(new[] { C(Rank.Three), C(Rank.Four) });

        var moves = MoveGenerator.GenerateMoves(hand, Single(Rank.Ace), revolution: false);

        Assert.Empty(moves);
    }

    [Fact]
    public void Revolution_LowCardsBecomePlayable()
    {
        var hand = new Hand(new[] { C(Rank.Five), C(Rank.Two) });

        var moves = MoveGenerator.GenerateMoves(hand, Single(Rank.King), revolution: true);

        Assert.Contains(moves, m => m.Rank == Rank.Five);
        Assert.DoesNotContain(moves, m => m.Rank == Rank.Two);
    }

    [Fact]
    public void FourOfARank_IncludesRevolutionMove()
    {
        var hand = new Hand(Quad(Rank.Six).Cards);

        var moves = MoveGenerator.GenerateMoves(hand, null, revolution: false);

        Assert.Equal(4, moves.Count);   // single, pair, triple, quad
        Assert.Contains(moves, m => m.IsRevolution);
    }
}
