using Tycoon.Core.Domain;

namespace Tycoon.Core.Rules;

public static class Scoring
{
    public static Title TitleFor(int position)
    {
        switch (position)
        {
            case 0:
                return Title.Tycoon;
            case 1:
                return Title.Rich;
            case 2:
                return Title.Poor;
            case 3:
                return Title.Beggar;
            default:
                throw new ArgumentOutOfRangeException(nameof(position));
        }
    }

    public static int PointsFor(Title title)
    {
        switch(title)
        {
            case Title.Tycoon:
                return 3;
            case Title.Rich:
                return 2;
            case Title.Poor:
                return 1;
            case Title.Beggar:
                return 0;
            default:
                throw new ArgumentOutOfRangeException(nameof(title));
        }
    }
}