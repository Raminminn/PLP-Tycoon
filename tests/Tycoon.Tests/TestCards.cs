using Tycoon.Core.Domain;

namespace Tycoon.Tests;

// Small helpers so tests can create cards and plays in one short line.
internal static class TestCards
{
    public static Card C(Rank rank, Suit suit = Suit.Spades) => new(rank, suit);

    public static Play Single(Rank rank) =>
        new(new[] { C(rank, Suit.Spades) });

    public static Play Pair(Rank rank) =>
        new(new[] { C(rank, Suit.Spades), C(rank, Suit.Hearts) });

    public static Play Triple(Rank rank) =>
        new(new[] { C(rank, Suit.Spades), C(rank, Suit.Hearts), C(rank, Suit.Diamonds) });

    public static Play Quad(Rank rank) =>
        new(new[] { C(rank, Suit.Spades), C(rank, Suit.Hearts),
                    C(rank, Suit.Diamonds), C(rank, Suit.Clubs) });
}
