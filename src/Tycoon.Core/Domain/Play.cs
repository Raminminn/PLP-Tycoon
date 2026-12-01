namespace Tycoon.Core.Domain;

public class Play
{
    // cards in current player's current play
    public IReadOnlyList<Card> Cards { get; } // read-only from outside

    // constructor: checks the rules for EVERY play, so an invalid Play can never exist
    public Play(IEnumerable<Card> cards)
    {
        var playedCards = cards.ToList();

        if (playedCards.Count < 1 || playedCards.Count > 4)
            throw new ArgumentException("A play must have 1 to 4 cards.");

        if (!playedCards.All(c => c.Rank == playedCards[0].Rank))
            throw new ArgumentException("All cards in a play must have the same rank.");

        Cards = playedCards;
    }

    // properties
    public int Count => Cards.Count;
    public Rank Rank => Cards[0].Rank;
    public bool IsRevolution => Count == 4;

    public override string ToString() => $"{Count} × {Rank}";
}