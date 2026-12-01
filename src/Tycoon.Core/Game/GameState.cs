using Tycoon.Core.Domain;
using Tycoon.Core.Players;

namespace Tycoon.Core.Game;

public enum GamePhase { NotStarted, Exchanging, Playing, RoundOver, GameOver }

// immutable snapshot of everything the UI needs to draw the table
public record GameState(
    GamePhase Phase,
    int RoundNumber,
    Play? CurrentTop,
    bool Revolution,
    IPlayer? CurrentPlayer,
    IReadOnlyDictionary<IPlayer, int> CardCounts,
    IReadOnlyDictionary<IPlayer, int> Scores,
    IReadOnlyDictionary<IPlayer, Title> Titles,
    IReadOnlyList<IPlayer> FinishOrder,
    string LastAction);