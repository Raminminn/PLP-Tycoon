using Tycoon.Core.Domain;

namespace Tycoon.Core.Rules;

public static class RankOrder
{
    public static readonly Func<Rank, Rank, bool> Normal   = (a, b) => a > b;
    public static readonly Func<Rank, Rank, bool> Reversed = (a, b) => a < b;

    public static Func<Rank, Rank, bool> For(bool revolution)
    {
        return revolution ? Reversed : Normal;
    }
}