using Hamlet.App.ViewModels;
using Xunit;

namespace Hamlet.App.Tests.ViewModels;

/// <summary>
/// **AN ACHIEVEMENT CARD SAYS WHAT IT HOLDS** (nightshift 2026-12-08, task T-5; HM-DEC-211). The derived lines a tile
/// and a group draw from, which the app line never reads: the ring's percent and what stands in for it, the tile's line,
/// a group's fraction, and a signed figure. Each test records what the code does today.
/// </summary>
public sealed class AnAchievementCardSaysWhatItHoldsTests
{
    [Fact]
    public void ARingShowsItsPercentUntilEarnedAndThenItsTarget()
    {
        var open = Card(earned: false);
        var halfway = new AchievementCard("k", AchievementKind.Challenge, "t", "", "", "", earned: false)
        {
            HasRing = true,
            Ring = 0.456,
            Target = "50 grids",
        };
        var earned = new AchievementCard("k", AchievementKind.Challenge, "t", "", "", "", earned: true)
        {
            HasRing = true,
            Ring = 1,
            Target = "50 grids",
        };

        Assert.Equal("46%", halfway.Percent);
        Assert.Equal("46%", halfway.RingWord);
        Assert.False(halfway.RingIsOpen);
        Assert.Equal("", earned.Percent);
        Assert.Equal("50 grids", earned.RingWord);
        Assert.Equal("", open.Percent);
        Assert.True(open.RingIsOpen);
    }

    [Fact]
    public void TheTileLineIsWhatIsUnderItOrElseTheStation()
    {
        var station = new AchievementCard("k", AchievementKind.Record, "t", "", "LA8ENA · Norway", "", earned: true);
        var under = new AchievementCard("k", AchievementKind.Record, "t", "", "LA8ENA · Norway", "", earned: true, under: "3 of 5");
        var blank = Card(earned: false);

        Assert.Equal("LA8ENA · Norway", station.TileLine);
        Assert.Equal("3 of 5", under.TileLine);
        Assert.False(blank.HasTileLine);
        Assert.Equal(1.0, station.CardOpacity);
        Assert.Equal(0.78, blank.CardOpacity);
        Assert.False(blank.HasFigure || blank.HasStation || blank.HasDetail || blank.HasProgress || blank.HasRingMeans);
    }

    [Fact]
    public void AGroupWithNoTotalHasNoFraction()
    {
        var none = new AchievementGroup("g", "t", "", "", "", Array.Empty<AchievementCard>());
        var some = none with { Worked = 3, Total = 4, Note = "n" };

        Assert.Equal(0, none.Fraction);
        Assert.False(none.HasFraction);
        Assert.Equal(0.75, some.Fraction);
        Assert.True(some.HasFraction);
        Assert.True(some.HasNote);
        Assert.False(some.HasNudge);
        Assert.Equal(0, some.Count);
    }

    [Fact]
    public void AFigureIsSignedAndNoContactIsNoLine()
    {
        Assert.Equal("+7", AchievementCard.Signed(7));
        Assert.Equal("-21", AchievementCard.Signed(-21));
        Assert.Equal("0", AchievementCard.Signed(0));
        Assert.Equal("", AchievementCard.StationLine(null));
        Assert.Equal("", AchievementCard.ShortStation(null));
    }

    private static AchievementCard Card(bool earned) => new("k", AchievementKind.Record, "t", "", "", "", earned);
}
