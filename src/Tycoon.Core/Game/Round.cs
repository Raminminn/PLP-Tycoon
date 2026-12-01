using System.Collections.Immutable;
using Tycoon.Core.Domain;
using Tycoon.Core.Players;
using Tycoon.Core.Rules;

namespace Tycoon.Core.Game;

public class Round
{
    // fields
    private readonly List<IPlayer> _players;
    private readonly HashSet<IPlayer> _passed = new();
    private readonly List<IPlayer> _finishOrder = new();
    private readonly IPlayer? _startingPlayer;
    private Play? _currentTop;
    private IPlayer? _lastPlayer;
    private bool _revolution;
    private int _currentPlayerIndex;
    private readonly IPlayer? _previousTycoon;
    private IPlayer? _bankrupt;

    // lets the engine (and the UI) see the current situation
    public event Action<string>? Changed;

    public Play? CurrentTop => _currentTop;
    public bool Revolution => _revolution;
    public IPlayer CurrentPlayer => _players[_currentPlayerIndex];
    public IReadOnlyList<IPlayer> FinishOrder => _finishOrder;

    // pause before bot moves so the human can follow; 0 in tests
    public TimeSpan BotDelay { get; init; } = TimeSpan.Zero;

    // constructor
    public Round(IEnumerable<IPlayer> players, IPlayer? startingPlayer = null, IPlayer? previousTycoon = null)
    {
        _players = players.ToList();
        _startingPlayer = startingPlayer;
        _previousTycoon = previousTycoon;
    }

    
    // properties
    private IEnumerable<IPlayer> ActivePlayers => _players.Where(p => !p.Hand.IsEmpty);


    // methods
    private void HandlePass(IPlayer player)
    {
        _passed.Add(player);
    }

    public void DealCards()
    {
        // create new deck, shuffle and deal cards, assign hands
        Deck deck = new();
        deck.Shuffle();
        var hands = deck.Deal(_players.Count);

        for (int i = 0; i < _players.Count; i++)
        {
            _players[i].Hand = new Hand(hands[i]);
        }
    }

    private int FindStartingPlayer(IPlayer? beggar)
    {
        // player who was beggar
        if (beggar is not null)
        {
            return _players.IndexOf(beggar);
        }

        // card 3 of diamonds
        var threeDiamonds = new Card(Rank.Three, Suit.Diamonds);
        // index of player who owns the card
        return _players.FindIndex(p => p.Hand.Contains(new[] {threeDiamonds}));
    }

    private void HandlePlay(IPlayer player, Play play)
    { 
        // valid card, player actually has the card
        if (!MoveValidator.IsValid(play, _currentTop, _revolution) || !player.Hand.Contains(play.Cards))
        {
            throw new InvalidOperationException("Invalid move by " + player.Name);
        }

        // remove cards from player's Hand
        player.Hand.Remove(play.Cards);
        
        _currentTop = play;
        _lastPlayer = player;
        _passed.Clear();
        if (play.IsRevolution)
        {
            _revolution = !_revolution;
        }

        if (player.Hand.IsEmpty)
        {
            // if player has gotten rid of all cards, add to _finishOrder
            _finishOrder.Add(player);

            // bankruptcy: someone other than the previous Tycoon finished first
            if (_finishOrder.Count == 1 &&
                _previousTycoon is not null &&
                player != _previousTycoon)
            {
                _bankrupt = _previousTycoon;
                _bankrupt.Hand.Clear(); // out of the round immediately
            }
        }
    }

    private bool AllPass()
    {
        // true if all remaining players passed
        return ActivePlayers.Where(p => p != _lastPlayer!)
                            .All(p => _passed.Contains(p));
    }

    private void ClearPile()
    {
        // reset _currentTop and _passed, _lastPlayer starts next
        _currentTop = null;
        _passed.Clear();
        _currentPlayerIndex = _players.IndexOf(_lastPlayer!);

        // _lastPlayer got rid of all cards -> go to next player
        if (_lastPlayer!.Hand.IsEmpty)
        {
            AdvanceToNextPlayer();
        }
    }

    private void AdvanceToNextPlayer()
    {
        // move to the next seat, skipping players who have already finished
        do
        {
            _currentPlayerIndex = (_currentPlayerIndex + 1) % _players.Count;
        }
        while (_players[_currentPlayerIndex].Hand.IsEmpty);
    }

    public async Task<List<IPlayer>> PlayAsync()
    {
        _currentPlayerIndex = FindStartingPlayer(_startingPlayer);

        while (ActivePlayers.Count() > 1)
        {
            var player = _players[_currentPlayerIndex];
            Changed?.Invoke($"{player.Name}'s turn");

            if (player is BotPlayer && BotDelay > TimeSpan.Zero)
                await Task.Delay(BotDelay);

            var play = await player.ChooseMoveAsync(_currentTop, _revolution);

            if (play is null)
            {
                HandlePass(player);
                Changed?.Invoke($"{player.Name} passed");
            }
            else
            {
                HandlePlay(player, play);
                Changed?.Invoke($"{player.Name} played {play}");
            }

            if (AllPass())
            {
                ClearPile();
                Changed?.Invoke("Pile cleared");
            }
            else
            {
                AdvanceToNextPlayer();
            }
        }

        // the one player still holding cards finishes last
        _finishOrder.AddRange(ActivePlayers);

        if (_bankrupt is not null)
            _finishOrder.Add(_bankrupt); // bankrupt Tycoon becomes Beggar
        
        return _finishOrder;
    }
}