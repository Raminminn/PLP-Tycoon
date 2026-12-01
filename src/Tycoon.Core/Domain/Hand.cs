namespace Tycoon.Core.Domain;

public class Hand
{
    // all cards in player's hand
    private readonly List<Card> _cards;


    // constructor
    public Hand(IEnumerable<Card> cards)
    {
        _cards = cards.ToList();
    }


    // properties
    public int Count => _cards.Count;
    public bool IsEmpty => Count == 0;
    public IReadOnlyList<Card> Cards => _cards;


    // methods
    public void Add(IEnumerable<Card> cards)
    {
        _cards.AddRange(cards);
    }

    public bool Remove(IEnumerable<Card> cards)
    {
        var list = cards.ToList();

        if (!Contains(list))
            return false; // at least one card not in hand -> remove nothing

        foreach (var card in list)
            _cards.Remove(card);

        return true;
    }

    public bool Contains(IEnumerable<Card> cards)
    {
        return cards.All(c => _cards.Contains(c));
    }

    public IReadOnlyList<Card> Best(int count)
    {
        return _cards.OrderByDescending(c => c.Rank)
                     .Take(count)
                     .ToList();
    }

    public void Clear()
    {
        _cards.Clear();
    }
}