using Tycoon.Core.Domain;
using Tycoon.Core.Rules;

namespace Tycoon.Core.Players;

// player's decision comes from the UI
// engine calls ChooseMoveAsync / ChooseCardsToGiveAsync and awaits the result
// UI calls SubmitMove / SubmitCardsToGive when the user clicks
public class HumanPlayer : IPlayer
{
    // fields
    private TaskCompletionSource<Play?>? _pendingMove;
    private TaskCompletionSource<IReadOnlyList<Card>>? _pendingGive;

    // constructor
    public HumanPlayer(string name)
    {
        Name = name;
        Hand = new Hand(Array.Empty<Card>());   // empty until cards are dealt
    }

    // properties
    public string Name { get; }
    public Hand Hand { get; set; }

    // what the UI needs to know while waiting for the user
    public bool IsWaitingForMove => _pendingMove is not null;
    public bool IsWaitingForCards => _pendingGive is not null;
    public Play? CurrentTop { get; private set; }
    public bool Revolution { get; private set; }
    public int CardsToGive { get; private set; }

    // raised whenever the engine needs a decision, so the UI can redraw
    public event Action? DecisionRequested;

    // ---------- called by the engine ----------

    public Task<Play?> ChooseMoveAsync(Play? currentTop, bool revolution)
    {
        CurrentTop = currentTop;
        Revolution = revolution;

        // RunContinuationsAsynchronously: the engine continues after the click
        // handler has finished, instead of running inside it
        _pendingMove = new TaskCompletionSource<Play?>(
            TaskCreationOptions.RunContinuationsAsynchronously);

        DecisionRequested?.Invoke();
        return _pendingMove.Task;   // the engine awaits this until SubmitMove is called
    }

    public Task<IReadOnlyList<Card>> ChooseCardsToGiveAsync(int count)
    {
        CardsToGive = count;

        _pendingGive = new TaskCompletionSource<IReadOnlyList<Card>>(
            TaskCreationOptions.RunContinuationsAsynchronously);

        DecisionRequested?.Invoke();
        return _pendingGive.Task;
    }

    // ---------- called by the UI ----------

    // Returns false if the move is not allowed, so the UI can show a message
    // and let the user try again. A pass is submitted as null.
    public bool SubmitMove(Play? play)
    {
        if (_pendingMove is null)
            return false;   // not this player's turn

        if (play is null)
        {
            if (CurrentTop is null)
                return false;   // leading on an empty pile: passing is not allowed
        }
        else if (!Hand.Contains(play.Cards) ||
                 !MoveValidator.IsValid(play, CurrentTop, Revolution))
        {
            return false;
        }

        var pending = _pendingMove;
        _pendingMove = null;
        pending.SetResult(play);    // resumes the engine's await
        return true;
    }

    public bool SubmitCardsToGive(IEnumerable<Card> cards)
    {
        if (_pendingGive is null)
            return false;

        var list = cards.ToList();
        if (list.Count != CardsToGive || list.Distinct().Count() != list.Count || !Hand.Contains(list))
            return false;

        var pending = _pendingGive;
        _pendingGive = null;
        CardsToGive = 0;
        pending.SetResult(list);
        return true;
    }
}