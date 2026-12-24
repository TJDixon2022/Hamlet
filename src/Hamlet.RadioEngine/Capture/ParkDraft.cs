using System.Globalization;

namespace Hamlet.RadioEngine.Capture;

/// <summary>
/// **A DRAFT OF WHAT WAS SENT, FOR SOMEBODY WITH EARS** (work instruction 608, HM-DEC-314): the letters every reading that can hear them has, and each doubt with
/// its time and what each reading said, or that it had nothing. It says what it is on its first line. Nobody has listened to it, so nothing here or in the library
/// may be scored or trained against as if somebody had (§0.0).
/// </summary>
public static class ParkDraft
{
    /// <summary>What a draft's name ends in, beside its recording.</summary>
    public const string Extension = ".draft.txt";

    private const string Row = "           {0,7:0.00}  {1,-10} {2,-12} {3}";

    /// <summary>A recording's draft.</summary>
    /// <param name="kept">The recording.</param>
    /// <returns>The draft.</returns>
    public static string Text(ParkKept kept)
    {
        ArgumentNullException.ThrowIfNull(kept);

        var letters = kept.Letters.Count(l => l.T != " ");
        var missed = kept.Missed ?? [];
        var text = kept.Letters.Select(l => (l.At, T: l.Backed || l.T == " " ? l.T : $"({l.T})")).Concat(missed.Select(m => (m.At, T: "(_)"))).OrderBy(t => t.At);
        var lines = new List<string>
        {
            "A DRAFT, AND NOT KNOWN TO BE WHAT WAS SENT. It is what Hamlet's readings made of this recording. Nobody has checked it by ear.",
            string.Empty,
            $"recording  {kept.Name}",
            $"started    {kept.StartUtc:yyyy-MM-dd HH:mm:ss} UTC",
            "readings   one network, three times: the sound as it was, and played at 0.90 and 1.25 times the speed",
            $"agreed     {kept.BackedLetters} of {letters} letters, which is agreement between readings and not letters right",
            $"text       {string.Concat(text.Select(t => t.T)).Trim()}",
            "           a letter in brackets is a doubt; (_) is where the sound as it was gave nothing and both others gave something",
            string.Empty,
        };
        var doubts = kept.Letters.Where(l => !l.Backed && l.T != " ").Select(l => (l.At, T: (string?)l.T, l.Said))
            .Concat(missed.Select(m => (m.At, T: (string?)null, Said: (IReadOnlyList<ParkSaid>?)m.Said)))
            .OrderBy(d => d.At).ToList();

        if (doubts.Count == 0)
        {
            lines.Add("doubts     none");
        }
        else
        {
            lines.Add("doubts     seconds  as it was  at 0.90      at 1.25");
            lines.AddRange(doubts.Select(d => string.Format(CultureInfo.InvariantCulture, Row, d.At, d.T ?? "nothing", Said(d.Said, 0), Said(d.Said, 1))));

            if (doubts.Exists(d => d.Said is null))
            {
                lines.Add("           this recording was made before Hamlet kept what each reading said");
            }
        }

        return string.Join(Environment.NewLine, lines) + Environment.NewLine;
    }

    private static string Said(IReadOnlyList<ParkSaid>? said, int reading)
        => said is null || said.Count <= reading ? "not kept"
            : !said[reading].Votes ? "cannot hear"
            : said[reading].T ?? "nothing";
}
