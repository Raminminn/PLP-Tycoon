using Tycoon.Core.Domain;

namespace Tycoon.Core.Rules;

public static class MoveValidator
{
    // main version: receives the comparison as a delegate
    public static bool IsValid(Play play, Play? currentTop, Func<Rank, Rank, bool> beats)
    {
        return currentTop == null ||
            (play.Count == currentTop.Count && beats(play.Rank, currentTop.Rank));
    }

    // convenience version for existing callers: picks the delegate from the flag
    public static bool IsValid(Play play, Play? currentTop, bool revolution)
    {
        return IsValid(play, currentTop, RankOrder.For(revolution));
    }
}