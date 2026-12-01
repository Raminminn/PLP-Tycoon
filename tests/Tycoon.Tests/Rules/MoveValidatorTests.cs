using Tycoon.Core.Domain;
using Tycoon.Core.Rules;
using static Tycoon.Tests.TestCards;

namespace Tycoon.Tests.Rules;

public class MoveValidatorTests
{
    [Fact]
    public void EmptyPile_AnyPlayIsValid()
    {
        Assert.True(MoveValidator.IsValid(Single(Rank.Three), null, revolution: false));
        Assert.True(MoveValidator.IsValid(Triple(Rank.Five), null, revolution: false));
        Assert.True(MoveValidator.IsValid(Quad(Rank.Nine), null, revolution: true));
    }

    [Fact]
    public void HigherPair_BeatsLowerPair()
    {
        Assert.True(MoveValidator.IsValid(Pair(Rank.Nine), Pair(Rank.Seven), revolution: false));
    }

    [Fact]
    public void LowerPair_DoesNotBeatHigherPair()
    {
        Assert.False(MoveValidator.IsValid(Pair(Rank.Seven), Pair(Rank.Nine), revolution: false));
    }

    [Fact]
    public void SameRank_DoesNotBeat()
    {
        Assert.False(MoveValidator.IsValid(Pair(Rank.Seven), Pair(Rank.Seven), revolution: false));
    }

    [Fact]
    public void DifferentCount_IsInvalid()
    {
        Assert.False(MoveValidator.IsValid(Single(Rank.Nine), Pair(Rank.Seven), revolution: false));
        Assert.False(MoveValidator.IsValid(Triple(Rank.Nine), Pair(Rank.Seven), revolution: false));
    }

    [Fact]
    public void Two_BeatsAce()
    {
        Assert.True(MoveValidator.IsValid(Single(Rank.Two), Single(Rank.Ace), revolution: false));
    }

    [Fact]
    public void Revolution_LowerBeatsHigher()
    {
        Assert.True(MoveValidator.IsValid(Single(Rank.Five), Single(Rank.King), revolution: true));
    }

    [Fact]
    public void Revolution_HigherDoesNotBeatLower()
    {
        Assert.False(MoveValidator.IsValid(Single(Rank.King), Single(Rank.Five), revolution: true));
    }

    [Fact]
    public void Revolution_ThreeBeatsEverything()
    {
        Assert.True(MoveValidator.IsValid(Single(Rank.Three), Single(Rank.Four), revolution: true));
        Assert.False(MoveValidator.IsValid(Single(Rank.Two), Single(Rank.Three), revolution: true));
    }

    [Fact]
    public void CustomDelegate_DecidesWhatBeats()
    {
        Assert.True(MoveValidator.IsValid(Single(Rank.Five), Single(Rank.King), RankOrder.Reversed));
        Assert.False(MoveValidator.IsValid(Single(Rank.Five), Single(Rank.King), RankOrder.Normal));
    }
}