using Tycoon.Core.Domain;
using Tycoon.Core.Rules;

namespace Tycoon.Tests.Rules;

public class ScoringTests
{
    [Theory]
    [InlineData(0, Title.Tycoon)]
    [InlineData(1, Title.Rich)]
    [InlineData(2, Title.Poor)]
    [InlineData(3, Title.Beggar)]
    public void TitleFor_MapsPositionToTitle(int position, Title expected)
    {
        Assert.Equal(expected, Scoring.TitleFor(position));
    }

    [Theory]
    [InlineData(Title.Tycoon, 3)]
    [InlineData(Title.Rich, 2)]
    [InlineData(Title.Poor, 1)]
    [InlineData(Title.Beggar, 0)]
    public void PointsFor_MapsTitleToPoints(Title title, int expected)
    {
        Assert.Equal(expected, Scoring.PointsFor(title));
    }

    [Fact]
    public void TitleFor_InvalidPosition_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Scoring.TitleFor(4));
        Assert.Throws<ArgumentOutOfRangeException>(() => Scoring.TitleFor(-1));
    }
}
