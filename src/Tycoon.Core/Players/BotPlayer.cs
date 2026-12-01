using Tycoon.Core.Domain;
using Tycoon.Core.Rules;

namespace Tycoon.Core.Players;

public class BotPlayer : IPlayer
{
    // fields
    private readonly IBotStrategy _strategy;
    
    // constructor
    public BotPlayer(string name, IBotStrategy strategy)
    {
        Name = name;
        _strategy = strategy;
        Hand = new Hand(Array.Empty<Card>()); // empty until cards are dealt
    }

    // properties
    public string Name { get; }
    public Hand Hand { get; set; }
    
    // methods
    public Task<Play?> ChooseMoveAsync(Play? currentTop, bool revolution)
    {
        var legalMoves = MoveGenerator.GenerateMoves(Hand, currentTop, revolution);
        var move = _strategy.ChooseMove(legalMoves, revolution);
        return Task.FromResult(move);
    }

    public Task<IReadOnlyList<Card>> ChooseCardsToGiveAsync(int count)
    {
        var cards = _strategy.ChooseCardsToGive(Hand, count);
        return Task.FromResult(cards);
    }
}