using System.Globalization;
using Hamlet.RadioEngine.Audio;
using Hamlet.RadioEngine.Cw;

namespace Hamlet.RadioEngine.Capture;

/// <summary>What the app knows at a tick, for the recording (work instruction 607).</summary>
/// <param name="InCw">Whether the radio is in CW or CW-R, or null where it has not said.</param>
/// <param name="Sending">Whether the radio is transmitting, or has only just stopped.</param>
/// <param name="Radio">Where the radio is.</param>
/// <param name="Sheet">The app's own lines for a piece's sheet, as it last composed them.</param>
/// <param name="PitchSettingHz">The CW pitch in Hamlet's settings, taken until the radio has said its own; null where there is none.</param>
/// <param name="NoRadio">Why there is no radio to record from while Hamlet looks for it, in the line's words, or null (work instruction 610).</param>
public sealed record ParkConditions(bool? InCw, bool Sending, ParkRadio Radio, string Sheet = "", double? PitchSettingHz = null, string? NoRadio = null);

/// <summary>
/// **RECORD EVERYTHING, SORT AFTERWARDS** (work instruction 607, HM-DEC-313). Tim, 2026-12-23: *"I wanted a mode where I'd sit on a site that is
/// known for activity and then stuff would record automatically for me."* While it is on, every sample heard in CW is written, 8 kHz 16-bit mono,
/// in five-minute pieces; nothing has to be recognized for it to be kept, because <see cref="ParkSorter"/> decides later, from the file.
/// </summary>
/// <remarks>
/// <para>**IT ONLY LISTENS.** Nothing here tunes, changes a setting, keys or writes to the radio.</para>
/// <para>**A PIECE IS ONE FREQUENCY.** A dial that moves closes the piece. The last second heard is held back before it is written, so a move or a
/// transmission the app learns of a moment late falls on the right side of the cut.</para>
/// <para>**HIS OWN SENDING IS NOT RECORDED AS SOMEBODY'S** (HM-DEC-147): while the radio transmits nothing is written, and the piece's sheet says
/// how long that was.</para>
/// </remarks>
public sealed class ParkRecorder : IDisposable
{
    /// <summary>The rate a piece is written at.</summary>
    public const int Rate = 8000;

    /// <summary>What it is waiting for before a source is given.</summary>
    public const string NoSoundWords = "no sound is reaching Hamlet";

    /// <summary>What it is waiting for before the radio has named its mode.</summary>
    public const string NoModeWords = "the radio has not said which mode it is in";

    // How much of the newest sound waits to be written, in samples: a second, against a radio asked four times a second.
    private const int Held = Rate;

    private readonly string _root;
    private readonly Func<DateTime> _clock;
    private readonly ParkDisk _disk;
    private readonly bool _threaded;
    private readonly int _pieceSeconds;

    // Taken by the capture thread for each chunk and by the app for each tick: never by the sound card's thread.
    private readonly object _gate = new();
    private readonly List<float> _held = [];

    private IAudioSource? _source;
    private CaptureFeed? _feed;
    private ContinuousCapture? _capture;
    private CwRationalResampler? _resampler;
    private int _inputRate;
    private long _inputNext;

    // The session's own clock, in samples at 8 kHz: it runs on over a reopened sound card, which starts its own again.
    private long _outNext;
    private double _outOwed;

    private ParkConditions _now = new(null, false, ParkRadio.Unknown);
    private ParkRadio _pieceRadio = ParkRadio.Unknown;
    private string _sheet = string.Empty;
    private bool _writes;
    private long _written;
    private DateTime _cutAt;

    /// <summary>A recorder.</summary>
    /// <param name="parkedFolder">Where sessions go: <c>captures\parked</c>.</param>
    /// <param name="clock">The clock, in UTC.</param>
    /// <param name="disk">The folder's limit.</param>
    /// <param name="threaded">True to write behind a queue on a thread of its own, as the app does; false on the caller's, for tests.</param>
    /// <param name="pieceSeconds">How long a piece is.</param>
    public ParkRecorder(string parkedFolder, Func<DateTime> clock, ParkDisk disk, bool threaded = true, int pieceSeconds = ContinuousCapture.PieceSeconds)
    {
        _root = parkedFolder ?? throw new ArgumentNullException(nameof(parkedFolder));
        _clock = clock ?? throw new ArgumentNullException(nameof(clock));
        _disk = disk ?? throw new ArgumentNullException(nameof(disk));
        _threaded = threaded;
        _pieceSeconds = pieceSeconds;
    }

    /// <summary>Told of each closed piece, on the thread that closed it, and whether the next goes on from it.</summary>
    public Action<ParkPiece>? PieceClosed { get; set; }

    /// <summary>Told once a session is over and its last piece closed, with its folder.</summary>
    public Action<string>? SessionEnded { get; set; }

    /// <summary>Whether it is on.</summary>
    public bool On
    {
        get { lock (_gate) { return _capture is { Ended: false }; } }
    }

    /// <summary>The session's folder, or null before the first.</summary>
    public string? Folder
    {
        get { lock (_gate) { return _capture?.Folder; } }
    }

    /// <summary>What it is waiting for while it is on and writes nothing, or null while it writes.</summary>
    public string? Waiting
    {
        get
        {
            lock (_gate)
            {
                return _source is null ? NoSoundWords
                    : _writes ? null
                    : _now.InCw is null ? NoModeWords
                    : _now.Radio.Mode.Length > 0 ? $"the radio is in {_now.Radio.Mode}, not CW" : "the radio is not in CW";
            }
        }
    }

    /// <summary>Why the last session ended on its own, or null where he ended it.</summary>
    public string? StoppedBy { get; private set; }

    /// <summary>How much has been recorded this session.</summary>
    public TimeSpan Recorded
    {
        get { lock (_gate) { return TimeSpan.FromSeconds((_written + _held.Count) / (double)Rate); } }
    }

    /// <summary>Turn it on: a session of its own, in a folder named for now.</summary>
    /// <returns>Null, or why it cannot be on.</returns>
    public string? Start()
    {
        lock (_gate)
        {
            if (_capture is { Ended: false })
            {
                return null;
            }

            StoppedBy = _disk.Refuses(ContinuousCapture.PieceBytes(Rate, _pieceSeconds));

            if (StoppedBy is not null)
            {
                return StoppedBy;
            }

            var named = Path.Combine(_root, _clock().ToString("yyyy-MM-dd-HHmmss", CultureInfo.InvariantCulture));
            var folder = named;

            // Off and on again within the second is a session of its own, never written over the last.
            for (var again = 2; Directory.Exists(folder); again++)
            {
                folder = $"{named}-{again}";
            }

            _capture = new ContinuousCapture(folder, _clock, Sheet, _disk.Refuses, _pieceSeconds) { Opened = OnOpened, Closed = OnClosed };
            _held.Clear();
            _written = 0;
            _outNext = 0;
            _writes = false;
            _resampler = null;

            return null;
        }
    }

    /// <summary>Hear the audio a source delivers; a source given after another goes on in a piece of its own.</summary>
    /// <param name="source">The source, or null where there is none.</param>
    public void Listen(IAudioSource? source)
    {
        if (ReferenceEquals(_source, source))
        {
            return;
        }

        if (_source is not null)
        {
            _source.SamplesReady -= OnSamples;
        }

        // What the last source gave is written before the next one's: its queue is emptied, and its last piece closed.
        _feed?.Stop();
        _feed = null;

        string? full;

        lock (_gate)
        {
            var on = _capture is { Ended: false };

            FinishResampler();
            FlushLocked();
            _capture?.Cut("the sound stopped arriving");
            _source = source;
            full = on ? Full() : null;
        }

        Tell(full);

        if (source is not null)
        {
            _feed = _threaded ? new CaptureFeed(Write, source.SampleRate) : null;
            source.SamplesReady += OnSamples;
        }
    }

    /// <summary>Hear one chunk, as the source's callback does: a copy into the queue and nothing more.</summary>
    /// <param name="firstSampleIndex">Its place on the source's clock.</param>
    /// <param name="sampleRate">Samples per second.</param>
    /// <param name="samples">The samples.</param>
    public void Hear(long firstSampleIndex, int sampleRate, ReadOnlySpan<float> samples)
    {
        if (_feed is { } feed)
        {
            feed.Offer(firstSampleIndex, sampleRate, samples);
        }
        else if (!_threaded)
        {
            Write(firstSampleIndex, sampleRate, samples);
        }
    }

    // Not knowing is not having left: a radio that stops answering is where it last said it was. One that was switched off may come back anywhere.
    private static ParkConditions Known(ParkConditions now, ParkConditions before)
    {
        var (inCw, radio) = now.NoRadio is null ? (before.InCw, before.Radio) : (null, ParkRadio.Unknown);

        return now with
        {
            InCw = now.InCw ?? inCw,
            Radio = new ParkRadio(
                now.Radio.FrequencyHz ?? radio.FrequencyHz,
                now.Radio.Mode.Length > 0 ? now.Radio.Mode : radio.Mode,
                now.Radio.FilterHz ?? radio.FilterHz,
                now.Radio.PitchHz ?? radio.PitchHz ?? now.PitchSettingHz),
        };
    }

    /// <summary>Take in what the app knows now: whether the radio is in CW, whether it is sending, and where the dial is.</summary>
    /// <param name="now">What it knows.</param>
    public void Tick(ParkConditions now)
    {
        ArgumentNullException.ThrowIfNull(now);

        lock (_gate)
        {
            var before = _now;

            _now = Known(now, before);

            if (_capture is not { Ended: false } capture)
            {
                return;
            }

            if (_now.Sending && !before.Sending)
            {
                // The second held may already be his own sending, heard before the radio said so.
                _held.Clear();
                capture.Skipping("were the radio's own sending, which is not recorded,");
            }

            var writes = _now.InCw == true;

            if (_writes && !writes)
            {
                FlushLocked();
                capture.Cut(now.NoRadio is null ? "the radio left CW" : "the radio stopped answering");
            }

            _writes = writes;

            // A dial being spun is cut once a second, not at every step of it.
            if (_now.Radio != _pieceRadio && _clock() - _cutAt >= TimeSpan.FromSeconds(1))
            {
                _cutAt = _clock();
                capture.Cut(_now.Radio.FrequencyHz != _pieceRadio.FrequencyHz ? "the dial moved" : "the radio's mode, filter or CW pitch changed");
            }

            // Last, so a piece closed above has the lines from before the change that closed it.
            _sheet = now.Sheet;
        }
    }

    /// <summary>Turn it off: what was heard is written, the last piece closed, and the session is over.</summary>
    /// <param name="why">Why, for the last sheet.</param>
    public void Stop(string why)
    {
        // The queue is emptied first, so nothing heard before the press is lost.
        _feed?.WaitUntilWritten(TimeSpan.FromSeconds(2));

        string? folder;

        lock (_gate)
        {
            if (_capture is not { Ended: false } capture)
            {
                return;
            }

            FinishResampler();
            FlushLocked();
            folder = capture.Folder;
            capture.End(why);
        }

        SessionEnded?.Invoke(folder);
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        Listen(null);
        Stop("Hamlet closed");
    }

    /// <summary>Wait until everything handed over has been written: for the tests.</summary>
    /// <param name="timeout">How long to wait.</param>
    /// <returns>Whether it was written in time.</returns>
    internal bool WaitUntilWritten(TimeSpan timeout) => _feed?.WaitUntilWritten(timeout) ?? true;

    private void OnSamples(in AudioChunk chunk) => Hear(chunk.FirstSampleIndex, chunk.SampleRate, chunk.Samples);

    // On the capture thread: down to 8 kHz, through the second held back, and into the piece.
    private void Write(long first, int rate, ReadOnlySpan<float> samples)
    {
        string? full;

        lock (_gate)
        {
            if (_capture is not { Ended: false } || rate < Rate)
            {
                return;
            }

            if (_resampler is null || rate != _inputRate || first != _inputNext)
            {
                Rejoin(first, rate);
            }

            _inputNext = first + samples.Length;

            foreach (var sample in samples)
            {
                _resampler!.Push(sample);

                while (_resampler.TryTake(out var taken))
                {
                    Hold(taken);
                }
            }

            if (_held.Count > Held)
            {
                Put(_held.Count - Held);
            }

            full = Full();
        }

        Tell(full);
    }

    // The folder of a session the disk has just ended, or null.
    private string? Full()
    {
        if (_capture is not { Ended: true } ended)
        {
            return null;
        }

        StoppedBy = ended.EndReason;

        return ended.Folder;
    }

    private void Tell(string? ended)
    {
        if (ended is not null)
        {
            SessionEnded?.Invoke(ended);
        }
    }

    private void Hold(float sample)
    {
        _outNext++;

        // Nothing is held while nothing is to be written; the clock still runs, so the next piece begins where it should.
        if (_writes && !_now.Sending)
        {
            _held.Add(sample);
        }
    }

    // A new source, or a hole: the filter starts afresh, and the session's clock moves on by what the source's clock says is missing.
    private void Rejoin(long first, int rate)
    {
        var goesOn = _resampler is not null;

        FinishResampler();
        FlushLocked();

        if (goesOn && rate == _inputRate && first > _inputNext)
        {
            _outOwed += (first - _inputNext) * (double)Rate / rate;

            var whole = (long)_outOwed;

            _outNext += whole;
            _outOwed -= whole;
        }

        _inputRate = rate;
        _resampler = new CwRationalResampler(rate, Rate, passHz: 3400, stopHz: 4000);
    }

    private void FinishResampler()
    {
        if (_resampler is null)
        {
            return;
        }

        _resampler.Finish();

        while (_resampler.TryTake(out var taken))
        {
            Hold(taken);
        }

        _resampler = null;
    }

    private void FlushLocked() => Put(_held.Count);

    // Writes the oldest of what is held. The newest held sample is the one before the clock's next.
    private void Put(int count)
    {
        if (count <= 0 || _capture is null)
        {
            return;
        }

        _capture.Append(_outNext - _held.Count, Rate, System.Runtime.InteropServices.CollectionsMarshal.AsSpan(_held)[..count]);
        _held.RemoveRange(0, count);
        _written += count;
    }

    private void OnOpened(CapturePiece piece)
    {
        _pieceRadio = _now.Radio;
        SaveBeside(Of(piece, 0));
    }

    private void OnClosed(CapturePiece piece)
    {
        var closed = Of(piece, piece.FirstSampleIndex + piece.Samples + piece.MissingSamples);

        SaveBeside(closed);
        PieceClosed?.Invoke(closed);
    }

    // The first sample of a piece was heard about a second before it is written.
    private ParkPiece Of(CapturePiece piece, long end)
        => new(piece.Number, piece.FirstSampleIndex, end, piece.StartUtc - TimeSpan.FromSeconds(Held / (double)Rate), _pieceRadio) { Folder = Path.GetDirectoryName(piece.WavPath)!, Holes = piece.Holes };

    private static void SaveBeside(ParkPiece piece)
    {
        try
        {
            ParkFiles.Save(piece.PathOf(".json"), piece);
        }
        catch (Exception)
        {
            // Never-throw (§8): without it the piece is sorted as one whose frequency nobody knows, and the sheet still says.
        }
    }

    private string Sheet(CapturePiece piece)
    {
        var lines = new List<string>
        {
            "captured   by Park & record (work instruction 607)",
            $"piece      {piece.Number}",
            $"started    {Of(piece, 0).StartUtc:yyyy-MM-dd HH:mm:ss} UTC",
            string.Format(CultureInfo.InvariantCulture, "seconds    {0:0.0}", piece.Seconds),
            $"sampleRate {piece.SampleRate}",
            $"frequency  {(_pieceRadio.FrequencyHz is { } hz ? hz.ToString(CultureInfo.InvariantCulture) + " Hz" : "not read from the radio")}",
            $"mode       {(_pieceRadio.Mode.Length > 0 ? _pieceRadio.Mode : "not read from the radio")}",
            $"filter     {(_pieceRadio.FilterHz is { } width ? width.ToString("0", CultureInfo.InvariantCulture) + " Hz" : "not read from the radio")}",
            $"pitch      {(_pieceRadio.PitchHz is { } pitch ? pitch.ToString("0", CultureInfo.InvariantCulture) + " Hz, the radio's CW pitch, or Hamlet's setting where the radio has not said it" : "not known")}",
            $"missing    {piece.MissingSamples} samples  (inside this piece; not filled)",
        };

        lines.AddRange(piece.Notes);

        if (piece.CutReason is { } cut)
        {
            lines.Add($"closed     {cut}");
        }

        if (piece.EndReason is { } ended)
        {
            lines.Add($"ended      {ended}");
        }
        else if (piece.CutReason is null)
        {
            lines.Add($"continues  piece-{piece.Number + 1:00}.wav");
        }

        if (_sheet.Length > 0)
        {
            lines.Add(string.Empty);
            lines.Add(_sheet);
        }

        return string.Join(Environment.NewLine, lines) + Environment.NewLine;
    }
}
