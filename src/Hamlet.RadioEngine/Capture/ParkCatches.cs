using System.Text.RegularExpressions;
using Hamlet.RadioEngine.Cw;

namespace Hamlet.RadioEngine.Capture;

/// <summary>One recording as the morning list shows it (work instruction 607, HM-DEC-313): a stretch kept across pieces is one, not several.</summary>
/// <param name="Folder">The session's folder.</param>
/// <param name="Parts">Its files in order, each going on from the one before.</param>
public sealed record ParkCatch(string Folder, IReadOnlyList<ParkKept> Parts)
{
    /// <summary>When its first sample was heard.</summary>
    public DateTime StartUtc => Parts[0].StartUtc;

    /// <summary>How long it is.</summary>
    public double Seconds => Parts.Sum(p => p.Seconds);

    /// <summary>The dial, or null where the radio had not said.</summary>
    public long? FrequencyHz => Parts[0].FrequencyHz;

    /// <summary>How many letters are backed.</summary>
    public int BackedLetters => Parts.Sum(p => p.BackedLetters);

    /// <summary>Every letter read in it, in order.</summary>
    public IEnumerable<ParkLetter> Letters => Parts.SelectMany(p => p.Letters);

    /// <summary>How strong it was: the middle of its parts, or null where none could be measured. A part kept before that was done is measured now.</summary>
    public double? StrengthDb => Parts.Select(p => p.StrengthDb ?? ParkStrength.Of(Path.Combine(Folder, p.Name + ".wav"), p.Letters, p.FilterHz, p.PitchHz)).OfType<double>().Order().ToList()
        is { Count: > 0 } found ? found[found.Count / 2] : null;

    /// <summary>What share of its letters every reading that can hear them has: agreement between readings, and not letters right.</summary>
    public double AgreedShare => Letters.Count(l => l.T != " ") is var all and > 0 ? BackedLetters / (double)all : 0;

    /// <summary>The callsigns Hamlet is prepared to claim, by HM-DEC-073's rule and no other: in a ritual place, every letter backed.</summary>
    public IReadOnlyList<string> Callsigns => CallsignResolver.Resolve(
        Letters.Select(l => new CwCharacter(l.T, l.Backed || l.T == " " ? CwConfidence.High : CwConfidence.Low, 1, string.Empty, 0, 0, TimeSpan.Zero)).ToList())
        .Select(c => c.Callsign).Distinct(StringComparer.Ordinal).ToList();

    /// <summary>
    /// About how fast it was sent, in words a minute, or null where too few letters say. An estimate: from the start of one backed letter to the next in the
    /// same word is the first letter's length and three dits, and the middle one of those is taken.
    /// </summary>
    public int? WordsPerMinute
    {
        get
        {
            var dits = Parts.SelectMany(p => p.Letters.Zip(p.Letters.Skip(1)))
                .Where(p => p.First.Backed && p.Second.Backed && Length(p.First.T) > 0 && Length(p.Second.T) > 0)
                .Select(p => (p.Second.At - p.First.At) / (Length(p.First.T) + 3))
                .Where(d => d > 0)
                .Order()
                .ToList();

            return dits.Count < 4 ? null : (int)Math.Round(1.2 / dits[dits.Count / 2]);
        }
    }

    // A letter's length in dits: a dit is one, a dah three, and one between each.
    private static int Length(string text)
        => MorseAlphabet.All.FirstOrDefault(p => p.Value == text).Key is { } pattern ? pattern.Sum(e => e == '-' ? 4 : 2) - 1 : 0;
}

/// <summary>What the parked folder holds, for the morning list (work instruction 607, HM-DEC-313).</summary>
/// <param name="Catches">Every recording, newest first.</param>
/// <param name="Night">The session or sessions the counts on top are of: those since he last looked, or else the newest.</param>
/// <param name="NightUtc">When the first of those began, or null where nothing has been recorded.</param>
public sealed partial record ParkCatches(IReadOnlyList<ParkCatch> Catches, ParkSession Night, DateTime? NightUtc)
{
    /// <summary>That night in one line: agreement between readings, and not letters right (<see cref="ParkAgreement"/>). Empty where no letter was kept.</summary>
    public string Agreement { get; init; } = string.Empty;

    /// <summary>How many of the clock's untouched minutes that night kept (work instruction 610). They are not Morse that was caught, and are in no count of it.</summary>
    public int Minutes { get; init; }

    /// <summary>Read the folder.</summary>
    /// <param name="parkedFolder">The parked folder.</param>
    /// <param name="seenUtc">When he last closed the list, or null.</param>
    /// <returns>What it holds; nothing where there is no folder.</returns>
    public static ParkCatches Read(string parkedFolder, DateTime? seenUtc)
    {
        var sessions = Sessions(parkedFolder).Select(f => (Folder: f, Session: ParkSorter.SessionOf(f))).Where(s => s.Session.Pieces.Count > 0).ToList();
        var night = sessions.Where(s => seenUtc is null || s.Session.Pieces.Max(p => p.StartUtc.AddSeconds(p.HeardSeconds)) > seenUtc).ToList();

        if (night.Count == 0)
        {
            night = sessions.TakeLast(1).ToList();
        }

        var pieces = night.SelectMany(s => s.Session.Pieces).ToList();

        var catches = Sessions(parkedFolder).SelectMany(InSession).OrderByDescending(c => c.StartUtc).ToList();

        return new ParkCatches(catches, new ParkSession(pieces), pieces.Count == 0 ? null : pieces.Min(p => p.StartUtc))
        {
            Agreement = ParkAgreement.Line(catches.Where(c => night.Exists(s => s.Folder == c.Folder))),
            Minutes = night.Sum(s => ParkClock.InSession(s.Folder).Count()),
        };
    }

    /// <summary>How many recordings were kept since he last closed the list.</summary>
    /// <param name="parkedFolder">The parked folder.</param>
    /// <param name="seenUtc">When he last closed it, or null.</param>
    /// <returns>How many, one that goes on across pieces counted once.</returns>
    public static int CountNew(string parkedFolder, DateTime? seenUtc)
        => Sessions(parkedFolder).SelectMany(f => Directory.GetFiles(f, "kept-*.json"))
            .Where(f => seenUtc is null || File.GetLastWriteTimeUtc(f) > seenUtc)
            .Count(f => ParkFiles.Load<ParkKept>(f) is { FollowsOn: null });

    /// <summary>Delete a recording: its own files, in a session's folder directly under the parked one, and nothing else.</summary>
    /// <param name="parkedFolder">The parked folder.</param>
    /// <param name="caught">The recording.</param>
    /// <returns>Whether all of it is gone.</returns>
    public static bool Delete(string parkedFolder, ParkCatch caught)
    {
        ArgumentNullException.ThrowIfNull(caught);

        var folder = Path.GetFullPath(caught.Folder);

        if (!string.Equals(Path.GetDirectoryName(folder), Path.TrimEndingDirectorySeparator(Path.GetFullPath(parkedFolder)), StringComparison.OrdinalIgnoreCase)
            || !caught.Parts.All(p => KeptName().IsMatch(p.Name)))
        {
            return false;
        }

        try
        {
            foreach (var part in caught.Parts)
            {
                foreach (var extension in new[] { ".wav", ".txt", ParkDraft.Extension, ".json" })
                {
                    File.Delete(Path.Combine(folder, part.Name + extension));
                }
            }

            return true;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            // Open in a player, say. It stays in the list and can be deleted next time.
            return false;
        }
    }

    /// <summary>The sessions' folders, oldest first.</summary>
    internal static IEnumerable<string> Sessions(string parkedFolder)
        => Directory.Exists(parkedFolder) ? Directory.GetDirectories(parkedFolder).Order(StringComparer.Ordinal) : [];

    /// <summary>A session's recordings, oldest first.</summary>
    internal static IEnumerable<ParkCatch> InSession(string folder)
    {
        var kept = Directory.GetFiles(folder, "kept-*.json").Select(f => ParkFiles.Load<ParkKept>(f)).OfType<ParkKept>()
            .Where(k => File.Exists(Path.Combine(folder, k.Name + ".wav"))).OrderBy(k => k.StartUtc).ToList();
        var next = kept.Where(k => k.FollowsOn is not null).GroupBy(k => k.FollowsOn!, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.First(), StringComparer.Ordinal);
        var names = kept.Select(k => k.Name).ToHashSet(StringComparer.Ordinal);

        foreach (var first in kept.Where(k => k.FollowsOn is null || !names.Contains(k.FollowsOn)))
        {
            var parts = new List<ParkKept> { first };

            while (next.TryGetValue(parts[^1].Name, out var more) && parts.Count < kept.Count)
            {
                parts.Add(more);
            }

            yield return new ParkCatch(folder, parts);
        }
    }

    [GeneratedRegex(@"^kept-\d+-\d+$")]
    private static partial Regex KeptName();
}
