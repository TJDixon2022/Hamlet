using System.Buffers.Binary;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Hamlet.RadioEngine.Capture;

/// <summary>Where the radio was while a piece was recorded (work instruction 607).</summary>
/// <param name="FrequencyHz">The dial, or null where the radio has not said.</param>
/// <param name="Mode">The mode in the radio's words, empty where it has not said.</param>
/// <param name="FilterHz">The filter's width, or null where the radio has not said.</param>
/// <param name="PitchHz">The CW pitch, which is the middle of the filter: the radio's, or the setting where it has not said; null in files made before work instruction 609.</param>
public sealed record ParkRadio(long? FrequencyHz, string Mode, double? FilterHz, double? PitchHz = null)
{
    /// <summary>Nothing known.</summary>
    public static readonly ParkRadio Unknown = new(null, string.Empty, null);
}

/// <summary>A closed piece waiting to be sorted (work instruction 607), and the file beside its WAV that says so after a restart.</summary>
/// <param name="Number">Its number in its session, from one.</param>
/// <param name="FirstSample">Its first sample on the session's own clock.</param>
/// <param name="EndSample">The sample after its last on that clock, holes counted; nought while it is being written.</param>
/// <param name="StartUtc">When its first sample was heard.</param>
/// <param name="Radio">Where the radio was.</param>
public sealed record ParkPiece(int Number, long FirstSample, long EndSample, DateTime StartUtc, ParkRadio Radio)
{
    /// <summary>The session's folder.</summary>
    [JsonIgnore]
    public string Folder { get; init; } = string.Empty;

    /// <summary>Where sound is missing inside it, on the session's own clock; none in files made before work instruction 610.</summary>
    public IReadOnlyList<CaptureHole> Holes { get; init; } = [];

    /// <summary>How many of its samples were written before a moment.</summary>
    /// <param name="after">The moment, in samples after its first on the session's clock.</param>
    /// <returns>How many: the holes before it are not among them.</returns>
    internal long WrittenBefore(long after)
        => after - Holes.Sum(h => Math.Clamp(after - (h.Before - FirstSample - h.Samples), 0, h.Samples));

    /// <summary>Its WAV.</summary>
    [JsonIgnore]
    public string WavPath => PathOf(".wav");

    /// <summary>A file of this piece's.</summary>
    /// <param name="extension">Its extension.</param>
    /// <returns>The path.</returns>
    public string PathOf(string extension) => Path.Combine(Folder, $"piece-{Number:00}{extension}");
}

/// <summary>One letter in a kept recording's JSON (work instruction 607).</summary>
/// <param name="T">The letter, or a space.</param>
/// <param name="At">When it starts, in seconds of the recording beside it.</param>
/// <param name="Backed">Whether the check readings have it too (HM-DEC-309).</param>
/// <param name="Hz">Its pitch, or null on a space.</param>
/// <param name="Said">Where it is doubted, what each check reading said there; null on any other, and in files made before work instruction 608.</param>
public sealed record ParkLetter(
    string T, double At, bool Backed, double? Hz, [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<ParkSaid>? Said = null);

/// <summary>What one check reading said at a doubt (work instruction 608).</summary>
/// <param name="Speed">How many times as fast as it was the sound was played to it.</param>
/// <param name="Votes">Whether it can hear that pitch, and so counts (HM-DEC-310).</param>
/// <param name="T">What it had, or null where it had nothing.</param>
public sealed record ParkSaid(double Speed, bool Votes, string? T);

/// <summary>A place where both check readings have a letter and the reading of the sound as it was has nothing (work instruction 608).</summary>
/// <param name="At">When, in seconds of the recording beside it.</param>
/// <param name="Said">What each had.</param>
public sealed record ParkMissed(double At, IReadOnlyList<ParkSaid> Said);

/// <summary>What was kept, beside its WAV as JSON (work instruction 607).</summary>
/// <param name="Name">The files' name without an extension.</param>
/// <param name="StartUtc">When its first sample was heard.</param>
/// <param name="Seconds">How long it is.</param>
/// <param name="FrequencyHz">The dial, or null where the radio had not said.</param>
/// <param name="Mode">The mode.</param>
/// <param name="FilterHz">The filter's width, or null.</param>
/// <param name="FollowsOn">The recording this one goes on from without a break, in the piece before; null where it begins of itself.</param>
/// <param name="BackedLetters">How many letters are backed.</param>
/// <param name="Letters">Every letter read in it, with spaces.</param>
public sealed record ParkKept(
    string Name, DateTime StartUtc, double Seconds, long? FrequencyHz, string Mode, double? FilterHz, string? FollowsOn, int BackedLetters, IReadOnlyList<ParkLetter> Letters)
{
    /// <summary>Where only the check readings have a letter; null in files made before work instruction 608.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<ParkMissed>? Missed { get; init; }

    /// <summary>How far the station stood over the noise beside it, in decibels (<see cref="ParkStrength"/>); null where that could not be measured, or was not yet.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? StrengthDb { get; init; }

    /// <summary>The CW pitch it was read with, the middle of the filter; null in files made before work instruction 609.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? PitchHz { get; init; }
}

/// <summary>What became of one piece, in the session's record.</summary>
/// <param name="Number">The piece.</param>
/// <param name="StartUtc">When it began.</param>
/// <param name="FrequencyHz">The dial, or null.</param>
/// <param name="HeardSeconds">How long it was.</param>
/// <param name="KeptSeconds">How much of it was kept as Morse.</param>
/// <param name="QuietSeconds">How much was kept in <c>quiet</c> so the rule can be checked.</param>
/// <param name="DeletedSeconds">How much was deleted.</param>
/// <param name="KeptWhole">Why it was kept whole and not sorted, or null where it was sorted.</param>
/// <param name="Kept">The recordings kept from it, by name.</param>
public sealed record ParkSorted(
    int Number, DateTime StartUtc, long? FrequencyHz, double HeardSeconds, double KeptSeconds, double QuietSeconds, double DeletedSeconds, string? KeptWhole, IReadOnlyList<string> Kept)
{
    /// <summary>How much of it is in the clock's untouched minutes too (<see cref="ParkClock"/>), counted beside the others and in none of them.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public double ClockSeconds { get; init; }
}

/// <summary>A session's record: how much was heard, kept and deleted (work instruction 607), as <c>session.json</c> in its folder.</summary>
/// <param name="Pieces">What became of each piece.</param>
public sealed record ParkSession(IReadOnlyList<ParkSorted> Pieces)
{
    /// <summary>The record's file name.</summary>
    public const string FileName = "session.json";

    /// <summary>How much was heard and has been sorted.</summary>
    public double HeardSeconds => Pieces.Sum(p => p.HeardSeconds);

    /// <summary>How much was kept as Morse.</summary>
    public double KeptSeconds => Pieces.Sum(p => p.KeptSeconds);

    /// <summary>How much was kept in <c>quiet</c>.</summary>
    public double QuietSeconds => Pieces.Sum(p => p.QuietSeconds);

    /// <summary>How much was deleted.</summary>
    public double DeletedSeconds => Pieces.Sum(p => p.DeletedSeconds);

    /// <summary>How much could not be sorted and was kept whole.</summary>
    public double KeptWholeSeconds => Pieces.Where(p => p.KeptWhole is not null).Sum(p => p.HeardSeconds);
}

/// <summary>Reading and writing the parked folder's small files, and a WAV whose header a crash left unfinished (work instruction 607).</summary>
internal static class ParkFiles
{
    private const int HeaderBytes = 44;

    // A prosign's angle brackets are written as they are: the file is read by people too.
    private static readonly JsonSerializerOptions Json = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    /// <summary>Write a JSON file whole or not at all.</summary>
    /// <typeparam name="T">What it holds.</typeparam>
    /// <param name="path">The file.</param>
    /// <param name="value">What to write.</param>
    public static void Save<T>(string path, T value)
    {
        var part = path + ".part";

        File.WriteAllText(part, JsonSerializer.Serialize(value, Json));
        File.Move(part, path, overwrite: true);
    }

    /// <summary>Read a JSON file, or null where it is not there or cannot be read.</summary>
    /// <typeparam name="T">What it holds.</typeparam>
    /// <param name="path">The file.</param>
    /// <returns>It, or null.</returns>
    public static T? Load<T>(string path)
        where T : class
    {
        try
        {
            return File.Exists(path) ? JsonSerializer.Deserialize<T>(File.ReadAllText(path), Json) : null;
        }
        catch (Exception)
        {
            // Never-throw (§8): a file cut short by a crash is a file that is not there.
            return null;
        }
    }

    /// <summary>A WAV Hamlet wrote, opened at its first sample. Its length is the file's: a crash leaves a header that says no samples.</summary>
    /// <param name="path">The file.</param>
    /// <returns>The stream, its rate and how many samples it holds.</returns>
    /// <exception cref="InvalidDataException">It is not a 16-bit mono WAV with Hamlet's header.</exception>
    public static (FileStream Stream, int SampleRate, long Samples) OpenWav(string path)
    {
        var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);

        try
        {
            var header = new byte[HeaderBytes];

            stream.ReadExactly(header);

            var rate = BinaryPrimitives.ReadInt32LittleEndian(header.AsSpan(24));

            if (!header.AsSpan(0, 4).SequenceEqual("RIFF"u8) || !header.AsSpan(36, 4).SequenceEqual("data"u8) || rate <= 0
                || BinaryPrimitives.ReadInt16LittleEndian(header.AsSpan(22)) != 1 || BinaryPrimitives.ReadInt16LittleEndian(header.AsSpan(34)) != 16)
            {
                throw new InvalidDataException("not a recording Hamlet wrote");
            }

            return (stream, rate, (stream.Length - HeaderBytes) / 2);
        }
        catch
        {
            stream.Dispose();
            throw;
        }
    }

    /// <summary>Copy a stretch of one WAV into another, read it back, and only then give it its name.</summary>
    /// <param name="from">The WAV to copy from.</param>
    /// <param name="first">The first sample.</param>
    /// <param name="count">How many.</param>
    /// <param name="to">The WAV to write.</param>
    /// <exception cref="IOException">What was read back is not what was written.</exception>
    public static void CopyStretch(string from, long first, long count, string to)
    {
        var part = to + ".part";
        var samples = new short[8000];

        using (var writer = new WavPieceWriter(part, RateOf(from)))
        {
            ForEach(from, first, count, samples, block => writer.WriteRaw(block));
        }

        if (!ReadsBack(from, first, count, part))
        {
            File.Delete(part);
            throw new IOException("what was kept did not read back as it was written");
        }

        File.Move(part, to, overwrite: true);
    }

    /// <summary>Put WAVs of one rate end to end in another, read it back, and only then give it its name.</summary>
    /// <param name="from">The WAVs, in order.</param>
    /// <param name="to">The WAV to write.</param>
    /// <exception cref="IOException">What was read back is not what was written.</exception>
    public static void JoinWavs(IReadOnlyList<string> from, string to)
    {
        var part = to + ".part";
        var samples = new short[8000];
        var lengths = from.Select(LengthOf).ToList();

        using (var writer = new WavPieceWriter(part, RateOf(from[0])))
        {
            for (var i = 0; i < from.Count; i++)
            {
                ForEach(from[i], 0, lengths[i], samples, block => writer.WriteRaw(block));
            }
        }

        var at = 0L;
        var same = LengthOf(part) == lengths.Sum();

        for (var i = 0; same && i < from.Count; i++)
        {
            same = Same(from[i], 0, lengths[i], part, at);
            at += lengths[i];
        }

        if (!same)
        {
            File.Delete(part);
            throw new IOException("what was put together did not read back as it was written");
        }

        File.Move(part, to, overwrite: true);
    }

    /// <summary>**WHAT A DELETE RESTS ON**: whether a copy holds every sample of the stretch it was made from, and no other.</summary>
    /// <param name="from">The WAV it was copied from.</param>
    /// <param name="first">The first sample.</param>
    /// <param name="count">How many.</param>
    /// <param name="copy">The copy.</param>
    /// <returns>Whether it does.</returns>
    internal static bool ReadsBack(string from, long first, long count, string copy)
    {
        return LengthOf(copy) == count && Same(from, first, count, copy, 0);
    }

    // Whether a stretch of one WAV is, sample for sample, the stretch of another that begins there.
    private static bool Same(string from, long first, long count, string copy, long at)
    {
        var (back, _, _) = OpenWav(copy);

        using (back)
        {
            back.Position = HeaderBytes + (2 * at);

            var same = true;
            var samples = new short[8000];
            var other = new short[samples.Length];

            ForEach(from, first, count, samples, block =>
            {
                var bytes = System.Runtime.InteropServices.MemoryMarshal.AsBytes(other.AsSpan(0, block.Length));

                back.ReadExactly(bytes);
                same &= block.SequenceEqual(other.AsSpan(0, block.Length));
            });

            return same;
        }
    }

    private static long LengthOf(string path)
    {
        var (stream, _, samples) = OpenWav(path);

        stream.Dispose();

        return samples;
    }

    private static int RateOf(string path)
    {
        var (stream, rate, _) = OpenWav(path);

        stream.Dispose();

        return rate;
    }

    private static void ForEach(string path, long first, long count, short[] buffer, ReadOnlySpanAction use)
    {
        var (stream, _, _) = OpenWav(path);

        using (stream)
        {
            stream.Position = HeaderBytes + (2 * first);

            while (count > 0)
            {
                var block = buffer.AsSpan(0, (int)Math.Min(buffer.Length, count));

                stream.ReadExactly(System.Runtime.InteropServices.MemoryMarshal.AsBytes(block));
                use(block);
                count -= block.Length;
            }
        }
    }

    private delegate void ReadOnlySpanAction(ReadOnlySpan<short> block);
}
