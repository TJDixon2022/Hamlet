using System.Globalization;

namespace Hamlet.RadioEngine.Capture;

/// <summary>
/// **A NIGHT IN ONE LINE** (work instruction 608, task 4, HM-DEC-314): how many of the letters kept every reading that can hear them has, by strength and by speed.
/// It is agreement between readings of one network and says so: where all three are wrong alike it is high, and nobody has listened.
/// </summary>
public static class ParkAgreement
{
    // The planner asked for strength and speed and left the lines to this unit.
    private const double WeakDb = 10;
    private const double StrongDb = 20;
    private const int SlowWpm = 15;
    private const int FastWpm = 25;

    /// <summary>The line for some recordings.</summary>
    /// <param name="caught">The recordings.</param>
    /// <returns>The line, or empty where no letter was kept.</returns>
    public static string Line(IEnumerable<ParkCatch> caught)
    {
        ArgumentNullException.ThrowIfNull(caught);

        // Each file by itself: a stretch may hold a strong station and then a weak one.
        var parts = caught.SelectMany(c => c.Parts.Select(p => new Part(p.StrengthDb, new ParkCatch(c.Folder, [p]).WordsPerMinute, p.BackedLetters, p.Letters.Count(l => l.T != " "))))
            .Where(p => p.Letters > 0).ToList();

        if (parts.Count == 0)
        {
            return string.Empty;
        }

        var (agreed, letters) = (parts.Sum(p => p.Agreed), parts.Sum(p => p.Letters));

        return string.Create(CultureInfo.InvariantCulture, $"Agreement between readings, not letters right: {agreed:#,0} of {letters:#,0} letters ({Percent(agreed, letters)}).")
            + By(parts, " By strength: ",
                ("under 10 dB", p => p.Decibels < WeakDb), ("10 to 20 dB", p => p.Decibels is >= WeakDb and < StrongDb), ("over 20 dB", p => p.Decibels >= StrongDb),
                ("not measured", p => p.Decibels is null))
            + By(parts, " By speed: ",
                ("under 15 WPM", p => p.Speed < SlowWpm), ("15 to 25 WPM", p => p.Speed is >= SlowWpm and < FastWpm), ("over 25 WPM", p => p.Speed >= FastWpm),
                ("not known", p => p.Speed is null));
    }

    private static string By(List<Part> parts, string heading, params (string Name, Func<Part, bool> Is)[] groups)
        => heading + string.Join(", ", groups.Select(g => (g.Name, Of: parts.Where(g.Is).ToList())).Where(g => g.Of.Count > 0)
            .Select(g => string.Create(CultureInfo.InvariantCulture, $"{g.Name} {Percent(g.Of.Sum(p => p.Agreed), g.Of.Sum(p => p.Letters))} of {g.Of.Sum(p => p.Letters):#,0}"))) + ".";

    private static string Percent(int agreed, int letters) => string.Create(CultureInfo.InvariantCulture, $"{Math.Floor(100.0 * agreed / letters):0}%");

    private sealed record Part(double? Decibels, int? Speed, int Agreed, int Letters);
}
