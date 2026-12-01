using Tycoon.Core.Domain;

namespace Tycoon.Core.Players;

public interface IBotStrategy
{
    Play? ChooseMove(IReadOnlyList<Play> legalMoves, bool revolution);
    IReadOnlyList<Card> ChooseCardsToGive(Hand hand, int count);
}