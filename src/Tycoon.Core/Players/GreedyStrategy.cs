using Tycoon.Core.Domain;

namespace Tycoon.Core.Players;

public class GreedyStrategy : IBotStrategy
{
    public Play? ChooseMove(IReadOnlyList<Play> legalMoves, bool revolution)
    {
        var sorted = revolution ? legalMoves.OrderByDescending(p => p.Rank) : legalMoves.OrderBy(p => p.Rank);
        return sorted.FirstOrDefault();
    }

    public IReadOnlyList<Card> ChooseCardsToGive(Hand hand, int count)
    {
        return hand.Cards.OrderBy(c => c.Rank)
                         .Take(count)
                         .ToList();
    }
}