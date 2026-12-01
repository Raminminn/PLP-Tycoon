using Tycoon.Core.Players;

namespace Tycoon.Core.Game;

public static class CardExchange
{
    // finishOrder from the previous round: [Tycoon, Rich, Poor, Beggar]
    public static async Task ExchangeAsync(IReadOnlyList<IPlayer> finishOrder)
    {
        var tycoon = finishOrder[0];
        var rich   = finishOrder[1];
        var poor   = finishOrder[2];
        var beggar = finishOrder[3];

        await SwapAsync(upper: tycoon, lower: beggar, count: 2);
        await SwapAsync(upper: rich,   lower: poor,   count: 1);
    }

    private static async Task SwapAsync(IPlayer upper, IPlayer lower, int count)
    {
        // lower player must give their best cards (no choice)
        var fromLower = lower.Hand.Best(count);

        // upper player chooses which cards to give back
        var fromUpper = await upper.ChooseCardsToGiveAsync(count);

        lower.Hand.Remove(fromLower);
        upper.Hand.Remove(fromUpper);

        upper.Hand.Add(fromLower);
        lower.Hand.Add(fromUpper);
    }
}