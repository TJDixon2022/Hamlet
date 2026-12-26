using System.Globalization;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace Hamlet.RadioEngine.Capture;

/// <summary>Some of a clock minute, as one piece held it (work instruction 610).</summary>
/// <param name="Piece">The piece.</param>
/// <param name="At">Where it begins in the minute's recording, in seconds.</param>
/// <param name="StartUtc">When its first sample was heard.</param>
/// <param name="Seconds">How long it is.</param>
/// <param name="MissingSeconds">How much is missing inside it, and was not filled.</param>
/// <param name="Radio">Where the radio was.</param>
/// <param name="Lost">What the piece's sheet says was lost, and why the piece was closed.</param>
public sealed record ClockPart(int Piece, double At, DateTime StartUtc, double Seconds, double MissingSeconds, ParkRadio Radio, IReadOnlyList<string> Lost);

/// <summary>A minute the clock chose (work instruction 610, HM-DEC-315), beside its WAV as JSON. It says nothing of what Hamlet read in it.</summary>
/// <param name="Name">The files' name without an extension.</param>
/// <param name="MinuteUtc">The minute.</param>
/// <param name="Seconds">How much of it there is.</param>
/// <param name="Parts">What it was put together from, in order.</param>
public sealed record ClockMinute(string Name, DateTime MinuteUtc, double Seconds, IReadOnlyList<ClockPart> Parts)
{
    /// <summary>Whether there is less than a minute of it: he stopped, Hamlet closed or crashed, the radio left CW or was sending, or sound never arrived.</summary>
    [JsonPropertyName("CutShort")]
    public bool CutShort => Seconds < ParkClock.Seconds - ParkClock.WholeWithin;
}

/// <summary>
/// **ONE UNTOUCHED MINUTE EVERY HALF HOUR, WHATEVER IS IN IT** (work instruction 610, HM-DEC-315). Tim, 2026-12-25: *"Yes, keep and send."* What Hamlet could
/// not read is deleted, so the Morse it kept can never show how much it misses. The minute that begins at each hour and half hour, UTC, is kept as it was
/// recorded: the clock alone chooses it, and nothing Hamlet read, measured or decided has a say.
/// </summary>
/// <remarks>
/// <para>**A MINUTE HAS NO LETTERS WITH IT**, no draft, callsign or speed, here or in the library: whoever works out what was sent must not have seen Hamlet's
/// answer. A piece's own sheet has them, so only what was lost is taken from it.</para>
/// <para>**A PART FROM EACH PIECE, THEN THE MINUTE.** Each part is written and read back before its piece is deleted, and they are put together once no later
/// piece can hold any of it. A crash leaves the parts, and they are put together the next time Hamlet opens.</para>
/// </remarks>
internal static partial class ParkClock
{
    /// <summary>What a minute's files are named, so that nobody takes one for Morse that was caught.</summary>
    public const string Prefix = "clock-";

    /// <summary>How long each is.</summary>
    public const double Seconds = 60;

    /// <summary>What a whole one may be short by: the clock is read to a chunk of sound, about a tenth of a second.</summary>
    public const double WholeWithin = 0.25;

    private const string PartPrefix = "minute-";
    private const string NameFormat = "yyyyMMdd-HHmm";
    private const int EveryMinutes = 30;

    // What a piece's sheet says before the app's own lines, that is about the sound and not about what was read in it.
    private static readonly string[] AboutTheSound = ["hole ", "closed ", "ended "];

    /// <summary>The minutes that begin at an hour or half hour and have something in a stretch of time.</summary>
    /// <param name="fromUtc">When the stretch begins.</param>
    /// <param name="toUtc">When it ends.</param>
    /// <returns>When each begins.</returns>
    public static IEnumerable<DateTime> Between(DateTime fromUtc, DateTime toUtc)
    {
        var every = TimeSpan.FromMinutes(EveryMinutes).Ticks;

        for (var at = new DateTime(fromUtc.Ticks / every * every, DateTimeKind.Utc); at < toUtc; at = at.AddTicks(every))
        {
            if (at.AddSeconds(Seconds) > fromUtc)
            {
                yield return at;
            }
        }
    }

    /// <summary>Copy out of a piece whatever it holds of the clock's minutes, each written and read back.</summary>
    /// <param name="piece">The piece.</param>
    /// <returns>How many seconds were copied.</returns>
    /// <exception cref="IOException">One did not read back; the piece may not be deleted.</exception>
    public static double Take(ParkPiece piece)
    {
        var (stream, rate, samples) = ParkFiles.OpenWav(piece.WavPath);

        stream.Dispose();

        var taken = 0.0;
        var length = samples + piece.Holes.Sum(h => h.Samples);

        foreach (var minute in Between(piece.StartUtc, piece.StartUtc.AddSeconds(length / (double)rate)))
        {
            var from = Math.Clamp((long)Math.Round((minute - piece.StartUtc).TotalSeconds * rate), 0, length);
            var to = Math.Clamp((long)Math.Round((minute.AddSeconds(Seconds) - piece.StartUtc).TotalSeconds * rate), 0, length);
            var (first, end) = (piece.WrittenBefore(from), Math.Min(samples, piece.WrittenBefore(to)));

            if (end <= first)
            {
                continue;
            }

            var path = Path.Combine(piece.Folder, string.Create(CultureInfo.InvariantCulture, $"{PartPrefix}{minute.ToString(NameFormat, CultureInfo.InvariantCulture)}-{piece.Number:0000}"));
            var seconds = (end - first) / (double)rate;

            ParkFiles.CopyStretch(piece.WavPath, first, end - first, path + ".wav");
            ParkFiles.Save(path + ".json", new ClockPart(
                piece.Number, 0, piece.StartUtc.AddSeconds(from / (double)rate), Math.Round(seconds, 3), Math.Round(((to - from) / (double)rate) - seconds, 3), piece.Radio, Lost(piece)));
            taken += seconds;
        }

        return taken;
    }

    /// <summary>Whether a session's folder has parts still to be put together.</summary>
    /// <param name="folder">The session's folder.</param>
    /// <returns>Whether it has.</returns>
    public static bool HasParts(string folder) => Directory.EnumerateFiles(folder, PartPrefix + "*").Any(f => PartName().IsMatch(Path.GetFileName(f)));

    /// <summary>Put together every minute that is over.</summary>
    /// <param name="folder">The session's folder.</param>
    /// <param name="decidedToUtc">How far the session's pieces have been decided; the end of time where the session is over.</param>
    /// <returns>How many were made.</returns>
    public static int Join(string folder, DateTime decidedToUtc)
    {
        var made = 0;
        var parts = Directory.GetFiles(folder, PartPrefix + "*.json").Select(f => PartName().Match(Path.GetFileName(f))).Where(m => m.Success)
            .GroupBy(m => m.Groups[1].Value, m => m.Groups[2].Value, StringComparer.Ordinal);

        foreach (var minute in parts)
        {
            var at = DateTime.ParseExact(minute.Key, NameFormat, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal);

            if (at.AddSeconds(Seconds) > decidedToUtc)
            {
                continue;
            }

            try
            {
                made += JoinOne(folder, at, minute.Order(StringComparer.Ordinal).Select(n => Path.Combine(folder, $"{PartPrefix}{minute.Key}-{n}")).ToList()) ? 1 : 0;
            }
            catch (Exception)
            {
                // Never-throw (§8): its parts are still there and are tried again, and the other minutes do not wait for it.
            }
        }

        return made;
    }

    /// <summary>A session's minutes, oldest first.</summary>
    /// <param name="folder">The session's folder.</param>
    /// <returns>Those whose sound is there.</returns>
    public static IEnumerable<ClockMinute> InSession(string folder)
        => Directory.GetFiles(folder, Prefix + "*.json").Order(StringComparer.Ordinal).Select(f => ParkFiles.Load<ClockMinute>(f)).OfType<ClockMinute>()
            .Where(m => File.Exists(Path.Combine(folder, m.Name + ".wav")));

    private static bool JoinOne(string folder, DateTime minute, List<string> parts)
    {
        var name = Prefix + minute.ToString(NameFormat, CultureInfo.InvariantCulture);
        var path = Path.Combine(folder, name);
        var fresh = !File.Exists(path + ".json");

        if (fresh)
        {
            var (known, at) = (new List<ClockPart>(), 0.0);

            foreach (var part in parts)
            {
                var held = ParkFiles.Load<ClockPart>(part + ".json") ?? throw new IOException("a part of a clock minute could not be read");

                known.Add(held with { At = Math.Round(at, 3) });
                at += held.Seconds;
            }

            var whole = new ClockMinute(name, minute, Math.Round(at, 3), known);

            ParkFiles.JoinWavs(parts.ConvertAll(p => p + ".wav"), path + ".wav");
            File.WriteAllText(path + ".txt", Sheet(whole));

            // Last, so a minute that can be sent is a minute that is all there.
            ParkFiles.Save(path + ".json", whole);
        }

        // Its JSON last: a crash between the two leaves a part that is found again and deleted.
        parts.ForEach(p => File.Delete(p + ".wav"));
        parts.ForEach(p => File.Delete(p + ".json"));

        return fresh;
    }

    private static List<string> Lost(ParkPiece piece)
        => File.Exists(piece.PathOf(".txt"))
            ? File.ReadLines(piece.PathOf(".txt")).TakeWhile(l => l.Length > 0).Where(l => AboutTheSound.Any(a => l.StartsWith(a, StringComparison.Ordinal))).ToList()
            : ["ended      not known: Hamlet closed while the piece was being written"];

    private static string Sheet(ClockMinute minute)
    {
        var lines = new List<string>
        {
            "kept       by the clock (work instruction 610): the minute that begins at each hour and half hour, untouched, whatever is in it",
            $"minute     {minute.MinuteUtc:yyyy-MM-dd HH:mm:ss} UTC",
            string.Create(CultureInfo.InvariantCulture, $"seconds    {minute.Seconds:0.0}{(minute.CutShort ? $" of {Seconds:0}: it is cut short, and the rest was not recorded" : string.Empty)}"),
            "read       nothing here says what Hamlet read in it, so that whoever works out what was sent has not seen it",
        };

        foreach (var part in minute.Parts)
        {
            var radio = part.Radio;

            lines.Add(string.Empty);
            lines.Add(string.Create(CultureInfo.InvariantCulture, $"from       {part.At:0.0} s on, piece {part.Piece}, heard from {part.StartUtc:HH:mm:ss.f} UTC for {part.Seconds:0.0} s"));
            lines.Add($"frequency  {(radio.FrequencyHz is { } hz ? hz.ToString(CultureInfo.InvariantCulture) + " Hz" : "not read from the radio")}");
            lines.Add($"mode       {(radio.Mode.Length > 0 ? radio.Mode : "not read from the radio")}");
            lines.Add($"filter     {(radio.FilterHz is { } width ? width.ToString("0", CultureInfo.InvariantCulture) + " Hz" : "not read from the radio")}");
            lines.Add($"pitch      {(radio.PitchHz is { } pitch ? pitch.ToString("0", CultureInfo.InvariantCulture) + " Hz" : "not known")}");
            lines.Add(string.Create(CultureInfo.InvariantCulture, $"missing    {part.MissingSeconds:0.0} s inside this part, not filled"));
            lines.AddRange(part.Lost.Select(l => "piece's    " + l));
        }

        return string.Join(Environment.NewLine, lines) + Environment.NewLine;
    }

    [GeneratedRegex(@"^minute-(\d{8}-\d{4})-(\d+)\.json$")]
    private static partial Regex PartName();
}
