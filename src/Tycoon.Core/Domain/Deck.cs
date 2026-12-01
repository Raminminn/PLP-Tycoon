namespace Tycoon.Core.Domain;

public class Deck
{
    // all cards in the deck
    private readonly List<Card> _cards;

    // constructor
    public Deck()
    {
        // create card deck of 52 cards
        _cards = Enum.GetValues<Suit>() // heart, diamond, spade, club
                 .SelectMany(suit => Enum.GetValues<Rank>() // SelectMany "flattens" into one list
                     .Select(rank => new Card(rank, suit))) // create new card for each rank and suit combo
                 .ToList();
    }
    
    // properties
    public int Count => _cards.Count;

    // methods
    public void Shuffle(Random? rng = null)
    {
        // if rng null, assign random number
        rng ??= Random.Shared;

        for(int i = _cards.Count - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1); // random int from 0 to i
            (_cards[i], _cards[j]) = (_cards[j], _cards[i]); // swap cards in position i and j
        }
    }

    public List<List<Card>> Deal(int players)
    {
        // create one hand per player
        var hands = Enumerable.Range(0, players)
                    .Select(_ => new List<Card>())
                    .ToList();

        for (int i = 0; i < _cards.Count; i++)
        {
            // 13 cards per hand
            hands[i % players].Add(_cards[i]);
        }

        return hands;
    }
}