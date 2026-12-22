using Hamlet.RadioEngine.Cw;
using Xunit;

namespace Hamlet.RadioEngine.Tests.Cw;

/// <summary>
/// **THE QUIET RULE AND THE PROSIGN JOIN, ON MADE LETTERS** (work instruction 604, HM-DEC-308, <c>DEEPCW_SPEC.md</c> section 3).
/// </summary>
public sealed class TheDeepRulesTests
{
    private static CwDeepLetter L(string text, double seconds, double probability = 0.9) => new(text, seconds, probability, seconds, seconds);

    // The letters handed over whole, and then again a letter at a time as audio would bring them: both must print the same.
    private static string Printed(CwDeepLetter[] letters, params (string Text, double Seconds)[] prosigns)
    {
        var whole = new CwDeepRules();

        Array.ForEach(letters, whole.Hear);
        Array.ForEach(prosigns, p => whole.HearProsign(p.Text, p.Seconds));

        var atOnce = Text(whole.Take(double.PositiveInfinity, double.PositiveInfinity));
        var live = new CwDeepRules();
        var printed = new List<CwDeepLetter>();

        for (var now = 0.0; now < 40; now += 1)
        {
            foreach (var l in letters.Where(l => l.Seconds >= now - 1 && l.Seconds < now))
            {
                live.Hear(l);
            }

            foreach (var p in prosigns.Where(p => p.Seconds >= now - 1 && p.Seconds < now))
            {
                live.HearProsign(p.Text, p.Seconds);
            }

            printed.AddRange(live.Take(now, now));
        }

        Assert.Equal(atOnce, Text(printed));

        return atOnce;
    }

    private static string Text(IEnumerable<CwDeepLetter> letters)
        => string.Join(' ', string.Concat(letters.Select(l => l.Text)).Split(' ', StringSplitOptions.RemoveEmptyEntries));

    [Fact]
    public void ALoneLetterInTheQuietPrintsNothing()
        => Assert.Equal(string.Empty, Printed([L("E", 5, 0.969)]));

    [Fact]
    public void ALoneSureLetterPrints()
        => Assert.Equal("E", Printed([L("E", 5, 0.97)]));

    /// <remarks>Two letters stand or fall by their mean, not by the better of them.</remarks>
    [Theory]
    [InlineData(1.0, 0.95, "EE")]
    [InlineData(1.0, 0.93, "")]
    public void TwoLettersStandByTheirMean(double first, double second, string prints)
        => Assert.Equal(prints, Printed([L("E", 5, first), L("E", 6, second)]));

    [Fact]
    public void AGroupThatReachesThreePrintsHoweverUnsure()
        => Assert.Equal("TEN", Printed([L("T", 5, 0.3), L("E", 7, 0.3), L("N", 9, 0.3)]));

    /// <remarks>2.0 s apart is one group; a hair over is two, and neither is three.</remarks>
    [Fact]
    public void AGroupEndsPastTwoSeconds()
        => Assert.Equal(string.Empty, Printed([L("T", 5, 0.3), L("E", 7, 0.3), L("N", 9.03, 0.3)]));

    /// <remarks>Spaces do not count and do not part a group; one left by a dropped letter opens nothing.</remarks>
    [Fact]
    public void SpacesDoNotCount()
        => Assert.Equal("T E N", Printed([L("E", 1, 0.3), L(" ", 9), L("T", 9.5, 0.3), L(" ", 10), L("E", 10.5, 0.3), L(" ", 11), L("N", 11.5, 0.3)]));

    /// <remarks>Nothing prints until three have come or the two seconds are out.</remarks>
    [Fact]
    public void ALetterWaitsForItsGroup()
    {
        var rules = new CwDeepRules();

        rules.Hear(L("O", 5, 0.99));
        Assert.Empty(rules.Take(7, 100));
        Assert.Equal("O", Text(rules.Take(7.1, 100)));

        rules.Hear(L("O", 20, 0.5));
        rules.Hear(L("L", 20.5, 0.5));
        Assert.Empty(rules.Take(21, 100));
        rules.Hear(L("D", 21, 0.5));
        Assert.Equal("OLD", Text(rules.Take(21.03, 100)));
        rules.Hear(L("E", 21.5, 0.1));
        Assert.Equal("E", Text(rules.Take(21.6, 100)));
    }

    [Fact]
    public void APairTheLearnedReaderNamesIsAProsign()
        => Assert.Equal("HAT<BT> 73", Printed([L("H", 1), L("A", 2), L("T", 3), L("B", 4), L("T", 4.6), L(" ", 6), L("7", 6.5), L("3", 7)], ("<BT>", 5.1)));

    /// <remarks>The pair's probability is the lesser of its two, its time the first's.</remarks>
    [Fact]
    public void AProsignCarriesTheLesserProbability()
    {
        var rules = new CwDeepRules();

        rules.Hear(L("E", 1, 0.99));
        rules.Hear(L("S", 2, 0.8));
        rules.Hear(L("K", 2.6, 0.7));
        rules.HearProsign("<SK>", 2.7);

        var sign = rules.Take(double.PositiveInfinity, double.PositiveInfinity)[^1];

        Assert.Equal(("<SK>", 2.0, 0.7, 2.6), (sign.Text, sign.Seconds, sign.Probability, sign.EndSeconds));
    }

    /// <remarks>A space between them, a different prosign, or one more than half a second off: two letters as they were read.</remarks>
    [Fact]
    public void APairThatOnlyLooksLikeOneStays()
    {
        Assert.Equal("CAB T", Printed([L("C", 1), L("A", 2), L("B", 3), L(" ", 3.5), L("T", 4)], ("<BT>", 4)));
        Assert.Equal("DEBT", Printed([L("D", 1), L("E", 2), L("B", 3), L("T", 3.5)]));
        Assert.Equal("DEBT", Printed([L("D", 1), L("E", 2), L("B", 3), L("T", 3.5)], ("<SK>", 3.5)));
        Assert.Equal("DEBT", Printed([L("D", 1), L("E", 2), L("B", 3), L("T", 3.5)], ("<BT>", 4.1)));
    }

    /// <remarks>One naming joins one pair, the first that fits.</remarks>
    [Fact]
    public void OneNamingJoinsOnePair()
        => Assert.Equal("<BT>BT", Printed([L("B", 1), L("T", 1.3), L("B", 1.5), L("T", 1.7)], ("<BT>", 1.5)));

    /// <remarks>A pair waits until the learned reader is final half a second past its second letter.</remarks>
    [Fact]
    public void APairWaitsForTheLearnedReader()
    {
        var rules = new CwDeepRules();

        rules.Hear(L("O", 1));
        rules.Hear(L("K", 2));
        rules.Hear(L("N", 3));
        Assert.Equal("O", Text(rules.Take(3.1, 3.5)));
        Assert.Equal("KN", Text(rules.Take(3.1, 3.51)));
    }

    /// <remarks>A last letter that could open a prosign is not held for ever: past the silence that makes a space it prints.</remarks>
    [Fact]
    public void ALastLetterThatCouldOpenAPairPrints()
    {
        var rules = new CwDeepRules();

        rules.Hear(L("7", 1));
        rules.Hear(L("3", 2));
        rules.Hear(L("K", 3));
        Assert.Equal("73", Text(rules.Take(4, 100)));
        Assert.Equal("K", Text(rules.Take(5.1, 100)));
    }
}
