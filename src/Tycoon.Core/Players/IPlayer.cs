using Tycoon.Core.Domain;

namespace Tycoon.Core.Players;

public interface IPlayer
{
    // properties
    string Name { get; }
    Hand Hand { get; set; }

    // methods
    Task<Play?> ChooseMoveAsync(Play? currentTop, bool revolution);
    Task<IReadOnlyList<Card>> ChooseCardsToGiveAsync(int count);
}