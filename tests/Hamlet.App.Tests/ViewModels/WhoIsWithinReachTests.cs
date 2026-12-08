using Hamlet.App.ViewModels;
using Hamlet.RadioEngine.Contacts;
using Hamlet.RadioEngine.Explore;
using Xunit;

namespace Hamlet.App.Tests.ViewModels;

/// <summary>
/// **WHO IS WITHIN REACH** (nightshift 2026-12-08, task T-5; work instruction 506, HM-DEC-211). The achievements
/// window's list of stations calling CQ that would earn something new, ranked and cut to three, measured by coverage
/// through the app line at none of its lines, and asserted on by no test. Each test records what it does today.
/// The log holds one contact: W3YNI in the United States, square FN20.
/// </summary>
public sealed class WhoIsWithinReachTests
{
    private static readonly DateTime ReadAt = new(2026, 9, 12, 21, 41, 0, DateTimeKind.Utc);

    [Fact]
    public void ANewContinentRanksFirstThenANewCountryAndGridAndOnlyThreeAreShown()
    {
        var reach = new AchievementWithinReach(Log(), Calling(
            "CQ K1ABC FN42",      // United States again, a new square: a new grid.
            "CQ DX J38DX FK92",   // Grenada, North America already worked: a new country and grid.
            "CQ OE8DDX JN76",     // Austria: opens Europe.
            "CQ ZL1ABC RF72"));   // New Zealand: opens Oceania.

        Assert.Equal(AchievementWithinReach.Most, reach.Stations.Count);
        Assert.Equal(new[] { "OE8DDX", "ZL1ABC", "J38DX" }, reach.Stations.Select(s => s.Callsign));
        Assert.Equal("opens " + ContinentOf("OE8DDX"), reach.Stations[0].Earns);
        Assert.Equal("opens " + ContinentOf("ZL1ABC"), reach.Stations[1].Earns);
        Assert.Equal("a new country and grid", reach.Stations[2].Earns);
        Assert.True(reach.Stations[0].OpensContinent);
        Assert.False(reach.Stations[0].IsCounter);
        Assert.True(reach.Stations[2].IsCounter);
        Assert.True(reach.HasStations);
        Assert.False(reach.HasNobody);
        Assert.Equal("from the CQ list read at 21:41 UTC", reach.Heading);
    }

    [Fact]
    public void ANewGridAloneIsStillWorthNaming()
    {
        var reach = new AchievementWithinReach(Log(), Calling("CQ K1ABC FN42"));

        var station = Assert.Single(reach.Stations);

        Assert.Equal("a new grid", station.Earns);
        Assert.False(station.OpensContinent);
    }

    [Fact]
    public void TheSameCountryAndSquareEarnNothing()
    {
        var reach = new AchievementWithinReach(Log(), Calling("CQ K1ABC FN20"));

        Assert.Empty(reach.Stations);
        Assert.Equal("Nobody calling CQ would earn you something new.", reach.NobodyLine);
        Assert.True(reach.HasNobody);
    }

    [Fact]
    public void AStationWithNoGridIsJudgedOnItsCountryAlone()
    {
        // A PSK31 CQ with no grid: an FT8 CQ without one has two words and is not split.
        var known = new AchievementWithinReach(Log(), Psk31("CQ CQ CQ de K1ABC K1ABC K"));
        var grenada = new AchievementWithinReach(Log(), Psk31("CQ CQ CQ de J38DX J38DX K"));

        Assert.Equal("", Assert.Single(Psk31("CQ CQ CQ de J38DX J38DX K").Calls).Grid);

        Assert.Empty(known.Stations);
        Assert.Equal("a new country", Assert.Single(grenada.Stations).Earns);
    }

    [Fact]
    public void AnEmptyListAndNoListAreSaidDifferently()
    {
        var empty = new AchievementWithinReach(Log(), Calling());
        var none = new AchievementWithinReach(Log(), CqSnapshot.None);

        Assert.Equal("Nobody was calling CQ when this opened.", empty.NobodyLine);
        Assert.Equal("from the CQ list read at 21:41 UTC", empty.Heading);
        Assert.Equal("No CQ list was read when this opened.", none.NobodyLine);
        Assert.Equal("", none.Heading);
        Assert.False(none.HasStations);
    }

    private static string ContinentOf(string call)
        => DxccContinents.NameOf(DxccContinents.Of(DxccPrefixes.EntityOf(call)));

    private static CqSnapshot Calling(params string[] messages)
        => CqSnapshot.From(messages.Select(m => new DigitalDecodeRow("214100", "-10", "0.2", "1200", m)), ReadAt);

    private static CqSnapshot Psk31(string text)
        => CqSnapshot.From(
            new[]
            {
                new DigitalDecodeRow(
                    "214100", "+10", DigitalDecodeRow.NotMeasured, "1000", text,
                    IsTextOnly: true, Reading: Hamlet.RadioEngine.Psk31.Psk31ExchangeParser.Read(text, "KC3QIS")),
            },
            ReadAt);

    private static AchievementLog Log()
        => new(
            new[]
            {
                new AdifLogRecord(
                    new AdifContact
                    {
                        Call = "W3YNI",
                        StationCallsign = "KC3QIS",
                        Mode = "FT8",
                        Band = "20m",
                        GridSquare = "FN20",
                        MyGridSquare = "FN00",
                        StartedUtc = new DateTime(2026, 8, 14, 21, 41, 30, DateTimeKind.Utc),
                        EndedUtc = new DateTime(2026, 8, 14, 21, 43, 30, DateTimeKind.Utc),
                    },
                    Array.Empty<string>(),
                    true),
            },
            "FN00");
}
