using Hamlet.RadioEngine.Audio;
using Hamlet.RadioEngine.Capture;
using Xunit;

namespace Hamlet.RadioEngine.Tests.Capture;

/// <summary>
/// **ON, OFF, AND WHAT THE LINE SAYS** (work instruction 607, tasks 1 and 3, HM-DEC-313): the station on a made clock and a made sound card. No radio.
/// </summary>
public sealed class OnePressOnAndOnePressOffTests : ParkFolder
{
    private const int Card = 8000;

    private static readonly ParkConditions Cw = new(true, false, new ParkRadio(7_055_000, "CW", 500));

    private readonly List<uint> _asked = [];
    private long _free = 100L << 30;

    private ParkStation Station(Func<bool>? mayRead = null) => new(
        Parked, () => Now, mayRead ?? (() => false), new ParkDisk(Parked, () => _free), new KeepAwake(state =>
        {
            _asked.Add(state);
            return 0x80000001;
        }), threaded: false);

    // Sound for this long, with a tick every quarter of a second, as the app does it.
    private bool Run(ParkStation station, Source? source, double seconds, ParkConditions now)
    {
        var reopen = false;

        for (var i = 0; i < seconds * 4; i++)
        {
            Now += TimeSpan.FromMilliseconds(250);
            source?.Deliver(Card / 4);
            reopen |= station.Tick(now);
        }

        return reopen;
    }

    [Fact]
    public void TheLineSaysWhatIsMeasured()
    {
        using var station = Station();
        var source = new Source();

        Assert.Equal((string.Empty, new ParkState("off", "not_asked")), (station.Line, station.State));
        station.Listen(source);
        Assert.Null(station.TurnOn());
        station.Tick(Cw);
        Run(station, source, 40, Cw);
        Assert.Equal("recording · 7.055 · 40 s · 0 kept", station.Line);
        Assert.Equal(new ParkState("recording", "asked"), station.State);

        Run(station, source, 5, Cw with { InCw = false, Radio = Cw.Radio with { Mode = "LSB" } });
        Assert.StartsWith("recording waits · the radio is in LSB, not CW · 4", station.Line, StringComparison.Ordinal);
        Assert.Equal(new ParkState("waiting", "not_in_cw"), station.State);

        station.TurnOff("he turned it off");
        Assert.False(station.On);
        Assert.Equal("sorting · 1 left", station.Line);
        Assert.Equal(new ParkState("off", "sorting"), station.State);

        var diary = File.ReadAllText(Path.Combine(station.Folder!, "diary.txt"));

        Assert.Contains("UTC  recording at 7.055", diary, StringComparison.Ordinal);
        Assert.Contains("UTC  waits: the radio is in LSB, not CW", diary, StringComparison.Ordinal);
        Assert.Contains("UTC  off: he turned it off", diary, StringComparison.Ordinal);
        Assert.Equal(3, File.ReadAllLines(Path.Combine(station.Folder!, "diary.txt")).Length);
    }

    /// <summary>The PC is held from the press that turns it on to the one that turns it off, and by nothing else; a refusal by Windows is on the line.</summary>
    [Fact]
    public void ThePcIsHeldWhileItIsOnAndNoLonger()
    {
        using var station = Station();

        Assert.Empty(_asked);
        station.TurnOn();
        Assert.True(station.HoldsAwake);
        Assert.All(_asked, a => Assert.Equal(0x80000001u, a));
        station.TurnOff("he turned it off");
        Assert.False(station.HoldsAwake);
        Assert.Equal(0x80000000u, _asked[^1]);

        using var refused = new ParkStation(Path.Combine(Captures, "other"), () => Now, () => false, new ParkDisk(Parked, () => _free), new KeepAwake(_ => 0), threaded: false);

        refused.TurnOn();
        Assert.EndsWith(" · this PC may still go to sleep", refused.Line, StringComparison.Ordinal);
    }

    /// <summary>A sound card that goes away is asked for again once a minute and no more, the line says so, and the session goes on when it is back.</summary>
    [Fact]
    public void ASoundCardThatWentAwayIsTriedOnceAMinute()
    {
        using var station = Station();
        var source = new Source();

        station.Listen(source);
        station.TurnOn();
        Assert.False(Run(station, source, 90, Cw));

        var tries = 0;

        for (var second = 0; second < 180; second++)
        {
            tries += Run(station, null, 1, Cw) ? 1 : 0;
        }

        Assert.Equal(3, tries);
        Assert.Equal("recording waits · no sound is reaching Hamlet, trying again every minute · 1 min · 0 kept", station.Line);
        Assert.Equal(new ParkState("waiting", "no_sound"), station.State);

        var back = new Source();

        station.Listen(back);
        Run(station, back, 40, Cw);
        Assert.Equal("recording · 7.055 · 2 min · 0 kept", station.Line);
    }

    /// <summary>
    /// **EACH PIECE HAS ONE CW PITCH, AND THE RIGHT ONE** (work instruction 609): his setting until the radio has said its own, that one from then on, still that
    /// where the radio stops saying it; and a turned one starts a new piece.
    /// </summary>
    [Fact]
    public void ATurnedPitchStartsANewPiece()
    {
        using var station = Station();
        var source = new Source();

        ParkConditions At(double? pitchHz, double? filterHz = 500) => Cw with { Radio = Cw.Radio with { PitchHz = pitchHz, FilterHz = filterHz }, PitchSettingHz = 650 };

        station.Listen(source);
        station.TurnOn();
        Run(station, source, 6, At(null));
        Run(station, source, 6, At(700));
        Run(station, source, 6, At(null, null));
        Run(station, source, 6, At(450));
        station.TurnOff("he turned it off");

        var pieces = Directory.GetFiles(station.Folder!, "piece-*.json").Order(StringComparer.Ordinal).Select(f => ParkFiles.Load<ParkPiece>(f)!).ToList();

        Assert.Equal([650.0, 700.0, 450.0], pieces.Select(p => p.Radio.PitchHz!.Value));
        Assert.All(pieces, p => Assert.Equal(500.0, p.Radio.FilterHz));

        var sheets = Directory.GetFiles(station.Folder!, "piece-*.txt").Order(StringComparer.Ordinal).Select(File.ReadAllText).ToList();

        Assert.Contains("the radio's mode, filter or CW pitch changed", sheets[0], StringComparison.Ordinal);
        Assert.Contains("pitch      650 Hz, the radio's CW pitch, or Hamlet's setting", sheets[0], StringComparison.Ordinal);
        Assert.Contains("pitch      450 Hz", sheets[2], StringComparison.Ordinal);
    }

    /// <summary>
    /// A radio that went off is what the line waits for, before the sound that went with it, and no sound card is opened again for it (work instruction 610). Back
    /// again it is not taken to be in CW until it has said so, and the session is the same.
    /// </summary>
    [Fact]
    public void ARadioThatWentOffIsWaitedFor()
    {
        using var station = Station();
        var source = new Source();

        station.Listen(source);
        station.TurnOn();
        Run(station, source, 10, Cw);

        var folder = station.Folder;

        Assert.False(Run(station, null, 180, new ParkConditions(null, false, ParkRadio.Unknown, NoRadio: ParkStation.RadioOffWords)));
        Assert.StartsWith("recording waits · the radio is off or not answering, trying again every ten seconds · ", station.Line, StringComparison.Ordinal);
        Assert.Equal(new ParkState("waiting", "radio_not_answering"), station.State);
        Run(station, source, 10, new ParkConditions(null, false, ParkRadio.Unknown));
        Assert.Equal(new ParkState("waiting", "mode_not_read"), station.State);
        Assert.InRange(station.Recorded.TotalSeconds, 9, 10);
        Run(station, source, 10, Cw);
        Assert.Equal(folder, station.Folder);
        Assert.InRange(station.Recorded.TotalSeconds, 18.5, 20);

        Assert.Equal("port_busy", ParkStation.TokenOf(ParkStation.PortBusyWords));
        Assert.Equal("disconnected_by_hand", ParkStation.TokenOf(ParkStation.DisconnectedWords));
    }

    /// <summary>Left on for days, each day from five past noon is a session of its own, with nothing of the sound lost between two (work instruction 610).</summary>
    [Fact]
    public void ADayIsASessionOfItsOwn()
    {
        Now = new DateTime(2026, 12, 26, 12, 4, 50, DateTimeKind.Local).ToUniversalTime();

        using var station = Station();
        var source = new Source();

        station.Listen(source);
        station.TurnOn();

        var first = station.Folder;

        Run(station, source, 9, Cw);
        Assert.Equal(first, station.Folder);
        Run(station, source, 21, Cw);
        Assert.NotEqual(first, station.Folder);
        Assert.True(station.On);
        Assert.Equal(2, Directory.GetDirectories(Parked).Length);
        station.TurnOff("he turned it off");
        Assert.InRange(Directory.GetFiles(Parked, "piece-*.wav", SearchOption.AllDirectories).Sum(f => WavAudio.Read(f).Samples.Length) / 8000.0, 29.5, 30.1);

        // And turned on after noon it goes on to the next day's.
        station.TurnOn();
        var second = station.Folder;
        Now = Now.AddHours(20);
        Run(station, source, 5, Cw);
        Assert.Equal(second, station.Folder);
        Now = Now.AddHours(4);
        Run(station, source, 5, Cw);
        Assert.NotEqual(second, station.Folder);
    }

    [Fact]
    public void TheTrainingRadioIsNotRecorded()
    {
        using var station = Station();
        var source = new Source { IsSimulated = true };

        station.Listen(source);
        station.TurnOn();
        Assert.False(Run(station, source, 70, Cw));
        Assert.Equal("recording waits · the training radio is not on the air · 0 s · 0 kept", station.Line);
        Assert.Empty(Files("*.wav"));
    }

    /// <summary>At the disk's limit it turns itself off, says why, and lets the PC sleep; asked again, it says the same.</summary>
    [Fact]
    public void AtALimitItStopsAndSaysSo()
    {
        using var station = Station();
        var source = new Source();

        station.Listen(source);
        station.TurnOn();
        Run(station, source, 10, Cw);
        _free = 0;
        Run(station, source, 300, Cw);

        Assert.False(station.On);
        Assert.False(station.HoldsAwake);
        Assert.Equal("recording stopped · the disk has under 20 GB free · sorting · 1 left", station.Line);
        Assert.Equal(new ParkState("stopped", "disk_low"), station.State);
        Assert.Equal(ParkDisk.LowWords, station.TurnOn());
        Assert.False(station.On);

        _free = 100L << 30;
        Assert.Null(station.TurnOn());
        Assert.True(station.On);
    }

    /// <summary>A second Hamlet on the same PC may not have the folder, and sorts nothing of the first one's.</summary>
    [Fact]
    public void OneHamletAtATimeHasTheFolder()
    {
        using (var first = Station())
        {
            first.TurnOn();

            using var second = Station();

            second.Open();
            Assert.Equal(ParkStation.TakenWords, second.TurnOn());
            Assert.Equal("another_hamlet", second.State.Reason);
        }

        using var third = Station();

        Assert.Null(third.TurnOn());
    }

    /// <summary>Hamlet closed with it on: the last piece is closed, and the next Hamlet finds it waiting to be sorted.</summary>
    [Fact]
    public void WhatWasBeingWrittenWhenHamletClosedIsSortedByTheNext()
    {
        using (var station = Station())
        {
            var source = new Source();

            station.Listen(source);
            station.TurnOn();
            Run(station, source, 10, Cw);
        }

        Assert.Single(Files("piece-*.wav"));

        using var next = Station();

        next.Open();
        Assert.Equal("sorting · 1 left", next.Line);
    }

    /// <summary>A diary that cannot be written costs its lines and nothing else.</summary>
    [Fact]
    public void ADiaryThatCannotBeWrittenStopsNothing()
    {
        using var station = Station();
        var source = new Source();

        station.Listen(source);
        station.TurnOn();
        Directory.CreateDirectory(Path.Combine(station.Folder!, "diary.txt"));
        station.Tick(Cw);
        Run(station, source, 20, Cw);
        Assert.StartsWith("recording · 7.055 · 20 s", station.Line, StringComparison.Ordinal);
    }

    /// <summary>A Hamlet that has never recorded makes no folder by opening.</summary>
    [Fact]
    public void OpeningMakesNoFolder()
    {
        using var station = Station();

        station.Open();
        Assert.False(Directory.Exists(Parked));
    }

    [Theory]
    [InlineData(0, "0 s")]
    [InlineData(59, "59 s")]
    [InlineData(60, "1 min")]
    [InlineData(3599, "59 min")]
    [InlineData(3600, "1 h 0 min")]
    [InlineData(11520, "3 h 12 min")]
    [InlineData(93600, "26 h 0 min")]
    public void TheLengthInWords(int seconds, string words) => Assert.Equal(words, ParkStation.Length(TimeSpan.FromSeconds(seconds)));

    [Theory]
    [InlineData(7_055_000, "7.055")]
    [InlineData(14_030_000, "14.030")]
    [InlineData(7_055_100, "7.0551")]
    public void TheDialInMegahertz(long hz, string words) => Assert.Equal(words, ParkStation.Megahertz(hz));

    private sealed class Source : IAudioSource
    {
        private long _at;

        public event AudioChunkHandler? SamplesReady;

        public string DeviceName => "made";

        public int SampleRate => Card;

        public bool IsSimulated { get; init; }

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
            var chunk = new AudioChunk(_at, Card, new float[samples]);

            _at += samples;
            SamplesReady?.Invoke(in chunk);
        }
    }
}
