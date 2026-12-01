using Tycoon.Core.Domain;
using Tycoon.Core.Players;
using Tycoon.Core.Rules;

namespace Tycoon.Core.Game;

public class GameEngine
{
    // fields
    private const int TotalRounds = 3;
    private readonly List<IPlayer> _players;
    private readonly Dictionary<IPlayer, int> _scores = new();
    private readonly Dictionary<IPlayer, Title> _titles = new();
    private Round? _currentRound;
    private int _roundNumber;
    private GamePhase _phase = GamePhase.NotStarted;
    private string _lastAction = "";
    public event Action<GameState>? StateChanged;
    public TimeSpan BotDelay { get; init; } = TimeSpan.Zero;

    public GameState State => new(
        _phase,
        _roundNumber,
        _currentRound?.CurrentTop,
        _currentRound?.Revolution ?? false,
        _currentRound?.CurrentPlayer,
        _players.ToDictionary(p => p, p => p.Hand.Count),
        _scores,
        _titles,
        _currentRound?.FinishOrder ?? new List<IPlayer>(),
        _lastAction);


    // constructor
    public GameEngine(IEnumerable<IPlayer> players)
    {
        _players = players.ToList();
        foreach (var p in _players)
        {
            _scores[p] = 0;
        }
    }


    // properties
    public IReadOnlyDictionary<IPlayer, int> Scores => _scores;
    public IReadOnlyDictionary<IPlayer, Title> Titles => _titles;
    
    // most points wins; tie -> better title in the last round wins
    public IPlayer Winner => _players
        .OrderByDescending(p => _scores[p])
        .ThenBy(p => _titles[p])
        .First();


    // methods
    private void Publish(string action)
    {
        _lastAction = action;
        StateChanged?.Invoke(State);
    }

    public async Task PlayGameAsync()
    {
        List<IPlayer>? previousOrder = null;

        for (int i = 0; i < TotalRounds; i++)
        {
            _roundNumber = i + 1;

            _currentRound = new Round(_players,
                                    startingPlayer: previousOrder?[^1],
                                    previousTycoon: previousOrder?[0])
            {
                BotDelay = BotDelay
            };
            _currentRound.Changed += Publish; // forward every round event

            _currentRound.DealCards();

            if (previousOrder is not null)
            {
                _phase = GamePhase.Exchanging;
                Publish("Exchanging cards");
                await CardExchange.ExchangeAsync(previousOrder);
            }

            _phase = GamePhase.Playing;
            Publish($"Round {_roundNumber} started");

            var finishOrder = await _currentRound.PlayAsync();

            // scoreboard and titles at the end of round
            for (int pos = 0; pos < finishOrder.Count; pos++)
            {
                var player = finishOrder[pos];
                var title = Scoring.TitleFor(pos);
                _titles[player] = title;
                _scores[player] += Scoring.PointsFor(title);
            }

            _phase = GamePhase.RoundOver;
            Publish($"Round {_roundNumber} over");

            previousOrder = finishOrder;
        }

        _phase = GamePhase.GameOver;
        Publish($"{Winner.Name} is the Tycoon!");
    }
}