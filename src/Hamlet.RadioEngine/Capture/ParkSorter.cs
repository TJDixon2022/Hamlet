using System.Globalization;
using System.Text.RegularExpressions;
using Hamlet.RadioEngine.Cw;

namespace Hamlet.RadioEngine.Capture;

/// <summary>
/// **EVERYTHING RECORDED IS READ BACK, AND WHAT IS KEPT IS THE MORSE** (work instruction 607, task 2, HM-DEC-313): each closed piece is read from its
/// file by DeepCW and its check readings, the stretches <see cref="ParkWindows"/> names are written as recordings of their own, and only once they
/// have been closed and read back is the piece deleted.
/// </summary>
/// <remarks>
/// <para>**NEVER IN THE WAY.** One thread at the lowest priority, which also waits whenever the live reading is behind. Nothing here is live, so
/// a piece that has to wait, waits, and is read the same.</para>
/// <para>**A CALL ACROSS TWO PIECES IS ONE CALL.** The reading carries on from a piece into the one that follows it, and a piece is decided once the
/// minute after it has been read, or nothing follows.</para>
/// <para>**NOTHING IS LOST WITHOUT A TRACE.** <see cref="ParkSession"/> says what became of each piece and is written before the piece is deleted, so
/// a crash at any moment leaves either the piece or its entry. One stretch an hour of what would be deleted is kept in <c>quiet</c>.</para>
/// <para>**THE CLOCK'S MINUTES COME FIRST** (<see cref="ParkClock"/>, work instruction 610): what a piece holds of one is copied out before the piece may be
/// deleted, whatever was read in it.</para>
/// <para>**ONLY A PIECE IS EVER DELETED**, by its own name, in a session's folder directly under the parked folder.</para>
/// </remarks>
public sealed partial class ParkSorter : IDisposable
{
    /// <summary>The folder in a session's that holds the checks on the rule.</summary>
    public const string QuietFolder = "quiet";

    // How far past a piece's end the reading must be before the piece is decided: a window that begins in the margin after it, whole.
    private const double AfterSeconds = ParkWindows.Margin + ParkWindows.Seconds;

    // A dial nudged by less than this is on the same station, so the reading goes on.
    private const long SameStationHz = 100;

    private const double QuietEverySeconds = 3600;

    private readonly string _root;
    private readonly Func<bool> _mayRead;
    private readonly object _gate = new();
    private readonly Queue<(ParkPiece? Piece, string Folder)> _queue = new();
    private readonly CancellationTokenSource _closing = new();
    private readonly List<Heard> _pending = [];

    private readonly Dictionary<string, int> _kept = new(StringComparer.OrdinalIgnoreCase);
    private int _minutes;

    private Thread? _worker;
    private int _busy;

    // The stretch being read: its reader, what it has read, and how much sound it has been given.
    private IBackedReader? _reader;
    private readonly List<CwDecided> _letters = [];
    private readonly List<(double Seconds, IReadOnlyList<CwReadingSaid> Said)> _missed = [];
    private double _given;
    private string? _goesOnFrom;

    /// <summary>A sorter for one parked folder.</summary>
    /// <param name="parkedFolder">The parked folder: <c>captures\parked</c>.</param>
    /// <param name="mayRead">Whether it may read now: false while the live reading needs the computer. Null never waits.</param>
    public ParkSorter(string parkedFolder, Func<bool>? mayRead = null)
    {
        _root = Path.GetFullPath(parkedFolder ?? throw new ArgumentNullException(nameof(parkedFolder))).TrimEnd(Path.DirectorySeparatorChar);
        _mayRead = mayRead ?? (() => true);
    }

    // A piece being read, and where it lies in the stretch, in seconds.
    private sealed record Heard(ParkPiece Piece, double From, double To, int Rate);

    /// <summary>How many recordings have been kept from a session since Hamlet opened, one that goes on across pieces counted once.</summary>
    /// <param name="folder">The session's folder.</param>
    /// <returns>How many.</returns>
    public int KeptFrom(string folder)
    {
        lock (_gate)
        {
            return _kept.GetValueOrDefault(folder);
        }
    }

    /// <summary>How many of the clock's untouched minutes have been kept since Hamlet opened (work instruction 610).</summary>
    public int Minutes => Volatile.Read(ref _minutes);

    /// <summary>Told when a piece has been sorted, on the sorter's thread.</summary>
    public Action? Sorted { get; set; }

    /// <summary>How many pieces are still to be sorted.</summary>
    public int Left
    {
        get { lock (_gate) { return _queue.Count(q => q.Piece is not null) + _pending.Count + _busy; } }
    }

    /// <summary>A piece has closed and is to be sorted.</summary>
    /// <param name="piece">The piece.</param>
    public void Add(ParkPiece piece)
    {
        ArgumentNullException.ThrowIfNull(piece);
        Enqueue(piece, piece.Folder);
    }

    /// <summary>A session is over: no piece follows its last.</summary>
    /// <param name="folder">Its folder.</param>
    public void End(string folder) => Enqueue(null, folder);

    /// <summary>Queue every piece an earlier Hamlet left behind. Called once, before anything is recorded.</summary>
    public void Recover()
    {
        if (!Directory.Exists(_root))
        {
            return;
        }

        foreach (var folder in Directory.GetDirectories(_root).Order(StringComparer.Ordinal))
        {
            var done = SessionOf(folder).Pieces.ToDictionary(p => p.Number);
            var left = Directory.GetFiles(folder, "piece-*.wav")
                .Select(f => PieceName().Match(Path.GetFileName(f)))
                .Where(m => m.Success)
                .Select(m => int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture))
                .Order()
                .ToList();

            foreach (var number in left)
            {
                if (done.TryGetValue(number, out var sorted))
                {
                    // Sorted, and closed before its files were deleted; or kept whole, and left as it is.
                    if (sorted.KeptWhole is null)
                    {
                        Delete(new ParkPiece(number, 0, 0, sorted.StartUtc, ParkRadio.Unknown) { Folder = folder });
                    }

                    continue;
                }

                Enqueue(LeftBehind(folder, number), folder);
            }

            if (left.Count > 0 || ParkClock.HasParts(folder))
            {
                Enqueue(null, folder);
            }
        }
    }

    /// <summary>Makes what reads a stretch, at its sample rate.</summary>
    internal Func<int, IBackedReader> MakeReader { get; set; } = rate => new CwBackedReader(rate);

    /// <summary>The lowest, so that anything else on the PC goes first; the long run raises it, on a PC that is busy with other work.</summary>
    internal ThreadPriority Priority { get; set; } = ThreadPriority.Lowest;

    /// <summary>Start sorting on a thread of its own, at the lowest priority.</summary>
    public void Start()
    {
        if (_worker is not null)
        {
            return;
        }

        _worker = new Thread(() => Work(untilEmpty: false)) { IsBackground = true, Name = "park-sorter", Priority = Priority };
        _worker.Start();
    }

    /// <summary>Sort everything queued, on the caller's thread: for the tests.</summary>
    internal void SortAll() => Work(untilEmpty: true);

    /// <summary>Stop: what is not sorted is sorted when Hamlet next opens.</summary>
    public void Dispose()
    {
        _closing.Cancel();

        lock (_gate)
        {
            Monitor.PulseAll(_gate);
        }

        _worker?.Join(TimeSpan.FromSeconds(2));
    }

    /// <summary>A session's record, or an empty one.</summary>
    /// <param name="folder">The session's folder.</param>
    /// <returns>The record.</returns>
    public static ParkSession SessionOf(string folder) => ParkFiles.Load<ParkSession>(Path.Combine(folder, ParkSession.FileName)) ?? new ParkSession([]);

    /// <summary>Whether every piece of a session has been decided: none is still being recorded, read or waited on.</summary>
    /// <param name="folder">The session's folder.</param>
    /// <returns>Whether what is kept from it is all that will be, for now.</returns>
    internal static bool IsSorted(string folder)
    {
        var decided = SessionOf(folder).Pieces.Select(p => p.Number).ToHashSet();

        return Directory.GetFiles(folder, "piece-*.wav").Select(f => PieceName().Match(Path.GetFileName(f)))
            .All(m => !m.Success || decided.Contains(int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture)));
    }

    private void Enqueue(ParkPiece? piece, string folder)
    {
        lock (_gate)
        {
            _queue.Enqueue((piece, folder));
            Monitor.PulseAll(_gate);
        }
    }

    private void Work(bool untilEmpty)
    {
        while (!_closing.IsCancellationRequested)
        {
            (ParkPiece? Piece, string Folder) next;

            lock (_gate)
            {
                if (_queue.Count == 0)
                {
                    if (untilEmpty)
                    {
                        return;
                    }

                    Monitor.Wait(_gate);
                    continue;
                }

                next = _queue.Dequeue();
                _busy = next.Piece is null ? 0 : 1;
            }

            try
            {
                if (next.Piece is { } piece)
                {
                    Read(piece);
                }
                else
                {
                    EndStretch();
                    Join(next.Folder, DateTime.MaxValue);
                }
            }
            catch (OperationCanceledException)
            {
                // Hamlet is closing: the pieces are all still there.
                return;
            }

            lock (_gate)
            {
                _busy = 0;
            }

            Sorted?.Invoke();
        }
    }

    // Read one piece into the stretch, or into a new one where it does not follow, and decide what can be decided.
    private void Read(ParkPiece piece)
    {
        if (_pending.Count == 0 || !Follows(_pending[^1].Piece, piece))
        {
            EndStretch();
        }

        try
        {
            ReadFile(piece);
        }
        catch (Exception error) when (error is not OperationCanceledException)
        {
            // What was read before it is decided without it; it is left as it is, and the record says why.
            EndStretch();
            TakeMinutes(piece);
            Record(piece, KeptWhole(piece, error));
            return;
        }

        DecideUpTo(_reader!.DecidedToSeconds - AfterSeconds);
    }

    private void ReadFile(ParkPiece piece)
    {
        var (stream, rate, samples) = ParkFiles.OpenWav(piece.WavPath);

        using (stream)
        {
            _reader ??= MakeReader(rate);
            _reader.Turn(PitchOf(piece));

            var from = _given;
            var bytes = new byte[2 * rate];
            var block = new float[rate];

            for (var left = samples; left > 0;)
            {
                // The live reading comes first: this waits, however long that takes.
                while (!_mayRead())
                {
                    _closing.Token.WaitHandle.WaitOne(TimeSpan.FromMilliseconds(500));
                    _closing.Token.ThrowIfCancellationRequested();
                }

                _closing.Token.ThrowIfCancellationRequested();

                var count = (int)Math.Min(rate, left);

                stream.ReadExactly(bytes.AsSpan(0, 2 * count));

                for (var i = 0; i < count; i++)
                {
                    block[i] = BitConverter.ToInt16(bytes, 2 * i) / 32768f;
                }

                _reader.Push(block.AsSpan(0, count));
                left -= count;
            }

            _given += samples / (double)rate;

            lock (_gate)
            {
                _pending.Add(new Heard(piece, from, _given, rate));
                _busy = 0;
            }
        }
    }

    // A piece from before the pitch was written down is moved as for 600.
    private static double PitchOf(ParkPiece piece) => piece.Radio.PitchHz ?? CwPitchMove.UnknownPitchHz;

    private static bool Follows(ParkPiece last, ParkPiece next)
        => last.Folder == next.Folder && last.EndSample > 0 && next.FirstSample == last.EndSample
            && (last.Radio.FrequencyHz == next.Radio.FrequencyHz || Math.Abs((last.Radio.FrequencyHz ?? 0) - (next.Radio.FrequencyHz ?? 0)) <= SameStationHz);

    // Nothing follows what has been read: decide all of it, and let the reader go.
    private void EndStretch()
    {
        try
        {
            _reader?.Finish();
            DecideUpTo(double.PositiveInfinity);
        }
        catch (Exception error) when (error is not OperationCanceledException)
        {
            foreach (var heard in _pending.ToList())
            {
                Record(heard.Piece, KeptWhole(heard.Piece, error));
                Drop(heard);
            }
        }

        _reader = null;
        _letters.Clear();
        _missed.Clear();
        _given = 0;
        _goesOnFrom = null;
    }

    private void DecideUpTo(double seconds)
    {
        if (_reader is null)
        {
            return;
        }

        _letters.AddRange(_reader.Decided);
        _reader.Decided.Clear();
        _missed.AddRange(_reader.Missed);
        _reader.Missed.Clear();

        while (_pending.Count > 0 && _pending[0].To <= seconds)
        {
            var heard = _pending[0];

            Decide(heard);
            Drop(heard);
            _letters.RemoveAll(l => l.Letter.Seconds < heard.To - AfterSeconds);
            _missed.RemoveAll(m => m.Seconds < heard.To);
        }
    }

    private void Drop(Heard heard)
    {
        lock (_gate)
        {
            _pending.Remove(heard);
        }
    }

    private void Decide(Heard heard)
    {
        var piece = heard.Piece;

        try
        {
            var minutes = ParkClock.Take(piece);
            var stretches = ParkWindows.Keep(_letters.Where(l => l.Backed).Select(l => l.Letter.Seconds).ToList())
                .Select(k => (From: Math.Max(k.From, heard.From), To: Math.Min(k.To, heard.To)))
                .Where(k => k.To > k.From)
                .ToList();

            // What an earlier sorting of this piece left, cut short by a crash: the piece is still whole, so all of it is written again.
            foreach (var stale in Directory.GetFiles(piece.Folder, $"kept-{piece.Number:0000}-*"))
            {
                File.Delete(stale);
            }

            var names = new List<string>();
            var kept = 0.0;

            foreach (var (from, to) in stretches)
            {
                var name = Name("kept", piece, from - heard.From);

                Write(heard, from, to, Path.Combine(piece.Folder, name), from == heard.From ? _goesOnFrom : null);
                names.Add(name);
                kept += to - from;
            }

            _goesOnFrom = stretches.Count > 0 && stretches[^1].To == heard.To ? names[^1] : null;

            var quiet = Quiet(heard, stretches);
            var length = heard.To - heard.From;

            Record(piece, new ParkSorted(piece.Number, piece.StartUtc, piece.Radio.FrequencyHz, Round(length), Round(kept), Round(quiet), Round(length - kept - quiet), null, names) { ClockSeconds = Round(minutes) });
            Delete(piece);
            Join(piece.Folder, piece.StartUtc.AddSeconds(length + piece.Holes.Sum(h => h.Samples / (double)heard.Rate)));
        }
        catch (Exception error)
        {
            _goesOnFrom = null;
            Record(piece, KeptWhole(piece, error));
        }
    }

    // From a piece that stays because it could not be read: its minutes may be readable all the same.
    private static void TakeMinutes(ParkPiece piece)
    {
        try
        {
            ParkClock.Take(piece);
        }
        catch (Exception)
        {
            // Never-throw (§8): the piece is kept whole, so nothing of the minute is lost.
        }
    }

    private void Join(string folder, DateTime decidedToUtc)
    {
        try
        {
            if (Directory.Exists(folder))
            {
                Interlocked.Add(ref _minutes, ParkClock.Join(folder, decidedToUtc));
            }
        }
        catch (Exception)
        {
            // Never-throw (§8): a folder that will not be listed is tried again with the next piece, or when Hamlet next opens.
        }
    }

    // One stretch an hour of what is about to be deleted, from the middle of the longest there is.
    private static double Quiet(Heard heard, List<(double From, double To)> kept)
    {
        var piece = heard.Piece;
        var last = SessionOf(piece.Folder).Pieces.Where(p => p.QuietSeconds > 0).Max(p => (DateTime?)p.StartUtc);

        if (last is { } before && (piece.StartUtc - before).TotalSeconds < QuietEverySeconds)
        {
            return 0;
        }

        var edges = kept.Select(k => k.From).Append(heard.To).Zip(kept.Select(k => k.To).Prepend(heard.From), (to, from) => (From: from, To: to));
        var longest = edges.MaxBy(e => e.To - e.From);

        if (longest.To - longest.From < ParkWindows.Seconds)
        {
            return 0;
        }

        var begins = Math.Floor((longest.From + longest.To - ParkWindows.Seconds) / 2);
        var from = Math.Max(begins, longest.From);
        var folder = Path.Combine(piece.Folder, QuietFolder);

        Directory.CreateDirectory(folder);
        ParkFiles.CopyStretch(piece.WavPath, Sample(heard, from), (long)(ParkWindows.Seconds * heard.Rate), Path.Combine(folder, Name("quiet", piece, from - heard.From) + ".wav"));

        return ParkWindows.Seconds;
    }

    private void Write(Heard heard, double from, double to, string path, string? followsOn)
    {
        var piece = heard.Piece;
        var first = Sample(heard, from);
        var letters = _letters.Where(l => l.Letter.Seconds >= from && l.Letter.Seconds < to)
            .Select(l => new ParkLetter(l.Letter.Text, Math.Round(l.Letter.Seconds - from, 2), l.Backed, l.Letter.IsSpace ? null : Math.Round(l.Letter.PitchHz), l.Said is null ? null : Quote(l.Said)))
            .ToList();
        var kept = new ParkKept(
            Path.GetFileName(path), piece.StartUtc.AddSeconds(from - heard.From), Round(to - from), piece.Radio.FrequencyHz, piece.Radio.Mode, piece.Radio.FilterHz,
            followsOn, letters.Count(l => l.Backed), letters)
        {
            PitchHz = PitchOf(piece),
            Missed = _missed.Where(m => m.Seconds >= from && m.Seconds < to).Select(m => new ParkMissed(Math.Round(m.Seconds - from, 2), Quote(m.Said))).ToList(),
        };

        ParkFiles.CopyStretch(piece.WavPath, first, Sample(heard, to) - first, path + ".wav");
        kept = kept with { StrengthDb = ParkStrength.Of(path + ".wav", letters, kept.FilterHz, kept.PitchHz) is { } strength ? Math.Round(strength, 1) : null };
        File.WriteAllText(path + ".txt", Sheet(kept, piece));
        File.WriteAllText(path + ParkDraft.Extension, ParkDraft.Text(kept));

        // Last, so a recording the list can see is a recording that is all there.
        ParkFiles.Save(path + ".json", kept);

        if (followsOn is null)
        {
            lock (_gate)
            {
                _kept[piece.Folder] = _kept.GetValueOrDefault(piece.Folder) + 1;
            }
        }
    }

    private static List<ParkSaid> Quote(IReadOnlyList<CwReadingSaid> said) => said.Select(s => new ParkSaid(s.Speed, s.Votes, s.Text)).ToList();

    private static string Sheet(ParkKept kept, ParkPiece piece)
    {
        var lines = new List<string>
        {
            "kept       by Park & record (work instruction 607): at least 5 letters in 30 seconds that both check readings back, with 30 seconds either side",
            $"started    {kept.StartUtc:yyyy-MM-dd HH:mm:ss} UTC",
            string.Format(CultureInfo.InvariantCulture, "seconds    {0:0.0}", kept.Seconds),
            $"letters    {kept.Letters.Count(l => l.Hz is not null)}, {kept.BackedLetters} of them backed",
            $"text       {string.Concat(kept.Letters.Select(l => l.T))}",
            NotReadLine(kept),
            $"cut from   piece {piece.Number}, whose own sheet follows",
            string.Empty,
        };
        var sheet = piece.PathOf(".txt");

        lines.Add(File.Exists(sheet) ? File.ReadAllText(sheet) : "no sheet: Hamlet closed while the piece was being written");

        return string.Join(Environment.NewLine, lines);
    }

    // What was cut off is said: DeepCW hears 800 Hz, and a wider filter lets through more than it reads.
    private static string NotReadLine(ParkKept kept)
        => kept.FilterHz is not { } width ? "not read   not known, because the radio had not said its filter's width"
            : CwPitchMove.NotRead(kept.PitchHz!.Value, width) is { } parts ? $"not read   {parts} of the filter, where DeepCW does not hear"
            : "not read   nothing: DeepCW hears all of the filter";

    private static long Sample(Heard heard, double at) => (long)Math.Round((at - heard.From) * heard.Rate);

    private static string Name(string kind, ParkPiece piece, double at) => string.Create(CultureInfo.InvariantCulture, $"{kind}-{piece.Number:0000}-{(int)at:000}");

    private static double Round(double seconds) => Math.Round(seconds, 2);

    private static ParkSorted KeptWhole(ParkPiece piece, Exception error)
        => new(piece.Number, piece.StartUtc, piece.Radio.FrequencyHz, Round(SecondsOf(piece)), 0, 0, 0, error.Message, []);

    private static double SecondsOf(ParkPiece piece)
    {
        try
        {
            var (stream, rate, samples) = ParkFiles.OpenWav(piece.WavPath);

            stream.Dispose();

            return samples / (double)rate;
        }
        catch (Exception)
        {
            return 0;
        }
    }

    private static void Record(ParkPiece piece, ParkSorted sorted)
    {
        try
        {
            var before = SessionOf(piece.Folder).Pieces.Where(p => p.Number != piece.Number);

            ParkFiles.Save(Path.Combine(piece.Folder, ParkSession.FileName), new ParkSession(before.Append(sorted).OrderBy(p => p.Number).ToList()));
        }
        catch (Exception) when (sorted.KeptWhole is not null)
        {
            // Never-throw (§8): the piece is there and nothing says it was sorted, so it is tried again when Hamlet next opens.
        }
    }

    // **THE GUARD ON EVERY DELETE**: a piece's own files, in a folder directly under the parked one, by their full paths.
    private void Delete(ParkPiece piece)
    {
        foreach (var extension in (string[])[".wav", ".json", ".txt"])
        {
            var path = Path.GetFullPath(piece.PathOf(extension));

            if (!string.Equals(Path.GetDirectoryName(Path.GetDirectoryName(path)), _root, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            try
            {
                File.Delete(path);
            }
            catch (Exception)
            {
                // Never-throw (§8): a file somebody has open is deleted when Hamlet next opens; its record says it was sorted.
            }
        }
    }

    // A crash leaves a piece's end unwritten beside it, and one from before its first save leaves nothing at all.
    private static ParkPiece LeftBehind(string folder, int number)
    {
        var bare = new ParkPiece(number, 0, 0, File.GetCreationTimeUtc(Path.Combine(folder, $"piece-{number:00}.wav")), ParkRadio.Unknown) { Folder = folder };

        return ParkFiles.Load<ParkPiece>(bare.PathOf(".json")) is { } known ? known with { Folder = folder } : bare;
    }

    [GeneratedRegex(@"^piece-(\d+)\.wav$")]
    private static partial Regex PieceName();
}
