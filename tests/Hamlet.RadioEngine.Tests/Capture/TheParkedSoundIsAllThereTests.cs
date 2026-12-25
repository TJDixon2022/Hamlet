using System.Runtime.InteropServices;
using Hamlet.RadioEngine.Audio;
using Hamlet.RadioEngine.Capture;
using Xunit;

namespace Hamlet.RadioEngine.Tests.Capture;

/// <summary>
/// **EVERY SAMPLE HEARD IS WRITTEN** (work instruction 607, task 1, HM-DEC-313): the recorder on made audio and a made clock, with pieces of two
/// seconds where a test counts them. No sound card, no radio.
/// </summary>
public sealed class TheParkedSoundIsAllThereTests : ParkFolder
{
    private const int Card = 48000;

    // The filter down to 8 kHz gives a sample once it has heard 4.5 ms past it, so a cut falls that much before the newest sound.
    private const int Behind = 36;

    private static readonly ParkRadio At7055 = new(7_055_000, "CW", 500);

    private readonly List<ParkPiece> _closed = [];
    private readonly List<string> _ended = [];
    private long _at;

    private ParkRecorder Recorder(int pieceSeconds = 2, long free = 100L << 30, long cap = ParkDisk.CapBytes, bool threaded = false)
        => new(Parked, () => Now, new ParkDisk(Parked, () => free, cap), threaded, pieceSeconds)
        {
            PieceClosed = _closed.Add,
            SessionEnded = _ended.Add,
        };

    // A tone that never repeats within a test, so a sample out of its place shows.
    private static float Sample(long i) => (float)(0.4 * Math.Sin(2 * Math.PI * 600 * i / Card) * (0.5 + (0.5 * Math.Sin(2 * Math.PI * 0.03 * i / Card))));

    private void Hear(ParkRecorder recorder, double seconds, int rate = Card)
    {
        for (var left = (int)Math.Round(seconds * rate); left > 0;)
        {
            var chunk = new float[Math.Min(left, rate / 10)];

            for (var i = 0; i < chunk.Length; i++)
            {
                chunk[i] = Sample(_at + i);
            }

            recorder.Hear(_at, rate, chunk);
            _at += chunk.Length;
            left -= chunk.Length;
            Now += TimeSpan.FromSeconds(chunk.Length / (double)rate);
        }
    }

    private static ParkConditions In(ParkRadio radio, bool? cw = true, bool sending = false, string sheet = "") => new(cw, sending, radio, sheet);

    private float[] Written() => _closed.SelectMany(p => WavAudio.Read(p.WavPath).Samples).ToArray();

    [Fact]
    public void PiecesAddUpToWhatWasHeardAndTheSoundIsTheSame()
    {
        using var recorder = Recorder();
        var began = Now;

        Assert.Null(recorder.Start());
        recorder.Tick(In(At7055));
        Hear(recorder, 7.25);
        recorder.Stop("he turned it off");

        // 7.25 s in pieces of two: three whole and what was left, back to back on the session's clock.
        Assert.Equal([16000, 16000, 16000, 10000], _closed.Select(p => p.EndSample - p.FirstSample));
        Assert.Equal([0, 16000, 32000, 48000], _closed.Select(p => p.FirstSample));

        var written = Written();

        Assert.Equal(58000, written.Length);

        // The same sound: each sample is the one heard at its own moment, away from the very ends of the filter.
        for (var i = 400; i < written.Length - 400; i++)
        {
            Assert.InRange(written[i] - Sample(i * 6L), -0.002f, 0.002f);
        }

        // And each says when its first sample was heard, not when it was written.
        Assert.All(_closed, p => Assert.InRange((p.StartUtc - began).TotalSeconds - (p.FirstSample / 8000.0), -0.2, 0.2));
        Assert.Equal(TimeSpan.FromSeconds(7.25), recorder.Recorded);
        Assert.Equal([Path.Combine(Parked, "2026-12-24-020000")], _ended);
        Assert.False(recorder.On);
        Assert.Null(recorder.StoppedBy);
    }

    /// <summary>Two holes are two holes: the session's clock moves on by each once.</summary>
    [Fact]
    public void TwoHolesAreCountedOnce()
    {
        using var recorder = Recorder(pieceSeconds: 10);

        recorder.Start();
        recorder.Tick(In(At7055));

        for (var i = 0; i < 3; i++)
        {
            Hear(recorder, 0.5);
            _at += Card / 2;
        }

        recorder.Stop("done");
        Assert.InRange(_closed[^1].EndSample - _closed[0].FirstSample, 20_000 - 8, 20_000 + 8);
    }

    /// <summary>Another sound card counts from a number of its own, and that is no hole.</summary>
    [Fact]
    public void AnotherCardsClockIsNoHole()
    {
        using var recorder = Recorder(pieceSeconds: 60);

        recorder.Start();
        recorder.Tick(In(At7055));
        Hear(recorder, 3);
        recorder.Hear(10 * 44100, 44100, new float[2 * 44100]);
        recorder.Stop("done");

        Assert.InRange(_closed[^1].EndSample - _closed[0].FirstSample, 40_000 - 8, 40_000 + 8);
    }

    /// <summary>What a crash is sorted from: beside each piece stands where it is from and on what frequency, from its first moment on.</summary>
    [Fact]
    public void EachPieceSaysWhatItIsWhileItIsWritten()
    {
        using var recorder = Recorder();

        recorder.Start();
        recorder.Tick(In(At7055));
        Hear(recorder, 4);

        var closed = Assert.Single(_closed);
        var open = ParkFiles.Load<ParkPiece>(Path.Combine(closed.Folder, "piece-02.json"))!;

        Assert.Equal((2, 16000L, 0L, At7055), (open.Number, open.FirstSample, open.EndSample, open.Radio));
        Assert.Equal((1, 0L, 16000L, At7055, closed.StartUtc), ParkFiles.Load<ParkPiece>(closed.PathOf(".json")) is { } one ? (one.Number, one.FirstSample, one.EndSample, one.Radio, one.StartUtc) : default);
        recorder.Stop("done");
    }

    /// <summary>Full with the last second of a sound card that has gone: it is off, and says why, without waiting for another.</summary>
    [Fact]
    public void FullAsTheSoundStopsIsSaid()
    {
        using var recorder = Recorder(cap: 40_000);
        var source = new Source(Card);

        recorder.Start();
        recorder.Tick(In(At7055));
        recorder.Listen(source);
        source.Deliver(5 * Card / 2);
        Assert.True(recorder.On);
        recorder.Listen(null);

        Assert.Equal((false, ParkDisk.FullWords), (recorder.On, recorder.StoppedBy));
        Assert.Single(_ended);
    }

    /// <summary>Off the sound card's thread, through the queue, nothing goes missing either; and turned off, what was queued is written first.</summary>
    [Fact]
    public void BehindItsQueueNothingIsLost()
    {
        using var recorder = Recorder(threaded: true);
        var source = new Source(Card);

        recorder.Start();
        recorder.Tick(In(At7055));
        recorder.Listen(source);

        for (var i = 0; i < 25; i++)
        {
            source.Deliver(4800);
            Assert.True(recorder.WaitUntilWritten(TimeSpan.FromSeconds(10)), "the queue was not written in ten seconds");
        }

        source.Deliver(4800);
        recorder.Stop("he turned it off");

        Assert.Equal(26 * 800, _closed.Sum(p => p.EndSample - p.FirstSample));
    }

    [Fact]
    public void AHoleIsNotedAndNothingIsWrittenInItsPlace()
    {
        using var recorder = Recorder(pieceSeconds: 10);

        recorder.Start();
        recorder.Tick(In(At7055));
        Hear(recorder, 2);
        _at += Card / 2;
        Hear(recorder, 2);
        recorder.Stop("he turned it off");

        var piece = Assert.Single(_closed);
        var sheet = File.ReadAllText(piece.PathOf(".txt"));

        Assert.Equal(32000, WavAudio.Read(piece.WavPath).Samples.Length);
        Assert.Equal(36000, piece.EndSample);
        Assert.Contains("hole       4000 samples (500 ms) never arrived before sample 20000", sheet, StringComparison.Ordinal);
        Assert.Contains("missing    4000 samples", sheet, StringComparison.Ordinal);
    }

    /// <summary>
    /// **ONE PIECE IS ONE FREQUENCY**: the dial moves a second before the app hears of it at most, and the second held back is written after the cut, so
    /// nothing heard at the new place is in the old piece and nothing is lost between them. The sheet has the lines from before the move.
    /// </summary>
    [Fact]
    public void AMovedDialBeginsANewPiece()
    {
        using var recorder = Recorder(pieceSeconds: 60);

        recorder.Start();
        recorder.Tick(In(At7055, sheet: "S-meter  before"));
        Hear(recorder, 5);
        recorder.Tick(In(At7055 with { FrequencyHz = 7_030_000 }, sheet: "S-meter  after"));
        Hear(recorder, 3);

        // One that has stopped answering is where it last said it was.
        recorder.Tick(In(ParkRadio.Unknown, cw: null));
        Hear(recorder, 1);
        recorder.Stop("he turned it off");

        Assert.Equal([(0L, 32000L - Behind, (long?)7_055_000), (32000L - Behind, 72000L, (long?)7_030_000)], _closed.Select(p => (p.FirstSample, p.EndSample, p.Radio.FrequencyHz)));

        var sheets = _closed.ConvertAll(p => File.ReadAllText(p.PathOf(".txt")));

        Assert.Contains("frequency  7055000 Hz", sheets[0], StringComparison.Ordinal);
        Assert.Contains("mode       CW", sheets[0], StringComparison.Ordinal);
        Assert.Contains("filter     500 Hz", sheets[0], StringComparison.Ordinal);
        Assert.Contains("closed     the dial moved", sheets[0], StringComparison.Ordinal);
        Assert.Contains("S-meter  before", sheets[0], StringComparison.Ordinal);
        Assert.Contains("frequency  7030000 Hz", sheets[1], StringComparison.Ordinal);
        Assert.Contains("ended      he turned it off", sheets[1], StringComparison.Ordinal);
    }

    /// <summary>A dial being spun is cut once a second and not at every step.</summary>
    [Fact]
    public void ASpunDialIsNotAHundredPieces()
    {
        using var recorder = Recorder(pieceSeconds: 60);

        recorder.Start();
        recorder.Tick(In(At7055));
        Hear(recorder, 3);

        for (var step = 1; step <= 20; step++)
        {
            recorder.Tick(In(At7055 with { FrequencyHz = 7_055_000 + (step * 100) }));
            Hear(recorder, 0.25);
        }

        Hear(recorder, 2);
        recorder.Tick(In(At7055 with { FrequencyHz = 7_057_000 }));
        Hear(recorder, 2);
        recorder.Stop("he turned it off");

        Assert.InRange(_closed.Count, 4, 8);
        Assert.Equal(7_057_000, _closed[^1].Radio.FrequencyHz);
        Assert.Equal(12 * 8000, _closed.Sum(p => p.EndSample - p.FirstSample));
    }

    [Fact]
    public void OutsideCwItWaitsAndSaysSo()
    {
        using var recorder = Recorder(pieceSeconds: 60);

        recorder.Start();
        recorder.Listen(new Source(Card));
        Assert.Equal("the radio has not said which mode it is in", recorder.Waiting);

        recorder.Tick(In(new ParkRadio(7_055_000, "LSB", 2400), cw: false));
        Hear(recorder, 3);
        Assert.Equal("the radio is in LSB, not CW", recorder.Waiting);
        Assert.Equal(TimeSpan.Zero, recorder.Recorded);
        Assert.Empty(Files("*"));

        recorder.Tick(In(At7055));
        Assert.Null(recorder.Waiting);
        Hear(recorder, 3);
        recorder.Tick(In(At7055 with { Mode = "USB" }, cw: false));
        Hear(recorder, 3);
        recorder.Stop("he turned it off");

        var piece = Assert.Single(_closed);

        Assert.Equal((24000 - Behind, 48000 - Behind), (piece.FirstSample, piece.EndSample));
        Assert.Contains("closed     the radio left CW", File.ReadAllText(piece.PathOf(".txt")), StringComparison.Ordinal);
    }

    /// <summary>
    /// **HIS OWN SENDING IS NOT RECORDED AS SOMEBODY'S** (HM-DEC-147): nothing from the second before the radio said it was sending until it stops, and
    /// the sheet says how long that was and why.
    /// </summary>
    [Fact]
    public void HisOwnSendingIsLeftOutAndSaid()
    {
        using var recorder = Recorder(pieceSeconds: 60);

        recorder.Start();
        recorder.Tick(In(At7055));
        Hear(recorder, 4);
        recorder.Tick(In(At7055, sending: true));
        Hear(recorder, 3);
        recorder.Tick(In(At7055));
        Hear(recorder, 4);
        recorder.Stop("he turned it off");

        var piece = Assert.Single(_closed);
        var samples = WavAudio.Read(piece.WavPath).Samples;

        Assert.Equal(7 * 8000, samples.Length);
        Assert.InRange(samples[(3 * 8000) - Behind - 1] - Sample(((3 * 8000) - Behind - 1) * 6L), -0.002f, 0.002f);
        Assert.InRange(samples[(3 * 8000) - Behind] - Sample(((7 * 8000) - Behind) * 6L), -0.002f, 0.002f);
        Assert.Contains("(4000 ms) were the radio's own sending, which is not recorded, before sample 55964", File.ReadAllText(piece.PathOf(".txt")), StringComparison.Ordinal);
    }

    /// <summary>A sound card that goes away and comes back starts its clock again; the session goes on in a new piece.</summary>
    [Fact]
    public void AReopenedSoundCardGoesOnInANewPiece()
    {
        using var recorder = Recorder(pieceSeconds: 60);
        var first = new Source(Card);
        var second = new Source(44100);

        recorder.Start();
        recorder.Tick(In(At7055));
        recorder.Listen(first);
        first.Deliver(3 * Card);
        recorder.Listen(null);
        Assert.Equal("no sound is reaching Hamlet", recorder.Waiting);
        first.Deliver(Card);
        recorder.Listen(second);
        second.Deliver(2 * 44100);
        recorder.Stop("he turned it off");

        Assert.Equal([24000L, 16000L], _closed.Select(p => p.EndSample - p.FirstSample));
        Assert.Contains("closed     the sound stopped arriving", File.ReadAllText(_closed[0].PathOf(".txt")), StringComparison.Ordinal);
    }

    /// <summary>Under twenty gigabytes free it does not start; when the folder is full it stops, says so, and deletes nothing.</summary>
    [Fact]
    public void AtALimitItStopsAndDeletesNothing()
    {
        using var low = Recorder(free: (20L << 30) - 1);

        Assert.Equal(ParkDisk.LowWords, low.Start());
        Assert.False(low.On);
        Assert.Equal(ParkDisk.LowWords, low.StoppedBy);
        Assert.Empty(Files("*"));

        // An old night's Morse, and room for two pieces of two seconds beside it.
        Directory.CreateDirectory(Path.Combine(Parked, "2026-12-01-010000"));
        File.WriteAllBytes(Path.Combine(Parked, "2026-12-01-010000", "kept-0001-000.wav"), new byte[50_000]);

        using var full = Recorder(free: 20L << 30, cap: 50_000 + 75_000);

        Assert.Null(full.Start());
        full.Tick(In(At7055));
        Hear(full, 10);

        Assert.False(full.On);
        Assert.Equal(ParkDisk.FullWords, full.StoppedBy);
        Assert.Equal(2, _closed.Count);
        Assert.Single(_ended);
        Assert.Contains("ended      " + ParkDisk.FullWords, File.ReadAllText(_closed[1].PathOf(".txt")), StringComparison.Ordinal);
        Assert.Single(Files("kept-*.wav"));
        Assert.Equal(2, Files("piece-*.wav").Length);
    }

    [Fact]
    public void ADiskThatWillNotAnswerIsNotWrittenTo()
        => Assert.Equal(ParkDisk.UnreadWords, new ParkDisk(Parked, () => throw new IOException()).Refuses(1));

    /// <summary>Off and on within a second is two sessions, and the second writes over nothing.</summary>
    [Fact]
    public void TwoSessionsInOneSecondAreTwoFolders()
    {
        using var recorder = Recorder(pieceSeconds: 60);
        var began = Now;

        for (var i = 0; i < 2; i++)
        {
            Now = began;
            recorder.Start();
            recorder.Tick(In(At7055));
            Hear(recorder, 2);
            recorder.Stop("he turned it off");
        }

        Assert.Equal(2, _ended.Distinct().Count());
        Assert.Equal(2, Files("piece-01.wav").Length);
    }

    /// <summary>
    /// **THE PC DOES NOT SLEEP WHILE IT IS ON** (task 1). Windows answers each request with the one it replaces, so the test asks Windows itself: held,
    /// this thread's request says the computer is needed and does not name the screen; released, it says neither.
    /// </summary>
    [Fact]
    public void WindowsIsHoldingThePcAwakeAndLetsItGo()
    {
        if (!OperatingSystem.IsWindows())
        {
            return;
        }

        var awake = new KeepAwake();

        Assert.True(awake.Hold());
        Assert.Equal(0x80000001u, InForce(0x80000001u));
        awake.Release();
        Assert.False(awake.Holding);
        Assert.Equal(0x80000000u, InForce(0x80000000u));
    }

    /// <summary>A Windows that refuses, or no Windows, is not called holding, and nothing is thrown.</summary>
    [Fact]
    public void ARefusalIsNotCalledHolding()
    {
        Assert.False(new KeepAwake(_ => 0).Hold());
        Assert.False(new KeepAwake(_ => 0x80000000).Hold());
        Assert.False(new KeepAwake(_ => throw new DllNotFoundException()).Hold());

        // It takes the asking and fails the reading back: not known to be holding, so not said to be.
        var asked = 0;

        Assert.False(new KeepAwake(_ => asked++ == 0 ? 0x80000000 : throw new DllNotFoundException()).Hold());
    }

    [DllImport("kernel32.dll", EntryPoint = "SetThreadExecutionState")]
    private static extern uint InForce(uint state);

    /// <summary>A sound card that delivers when told to.</summary>
    private sealed class Source(int rate) : IAudioSource
    {
        private long _at;

        public event AudioChunkHandler? SamplesReady;

        public string DeviceName => "made";

        public int SampleRate { get; } = rate;

        public bool IsSimulated => false;

        public bool IsRunning => true;

        public void Start()
        {
        }

        public void Stop()
        {
        }

        public void Dispose()
        {
        }

        public void Deliver(int samples)
        {
            var chunk = new AudioChunk(_at, SampleRate, Enumerable.Range(0, samples).Select(i => Sample(_at + i)).ToArray());

            _at += samples;
            SamplesReady?.Invoke(in chunk);
        }
    }
}
