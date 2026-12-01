using Tycoon.Core.Domain;

namespace Tycoon.Core.Rules;

public class MoveGenerator
{
    public static List<Play> GenerateMoves(Hand hand, Play? currentTop, bool revolution)
    {
        // for each rank, for each category (single, pair, ...) -> add to list
        return hand.Cards.GroupBy(card => card.Rank)
                         .SelectMany(group => Enumerable.Range(1, group.Count())
                         .Select(n => new Play(group.Take(n))))
                         .Where(p => MoveValidator.IsValid(p, currentTop, revolution))
                         .ToList();
    }
}