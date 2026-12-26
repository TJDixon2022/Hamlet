using Hamlet.RadioEngine.Audio;
using Hamlet.RadioEngine.Capture;
using Hamlet.RadioEngine.Cw;
using Hamlet.RadioEngine.Tests.Cw;
using Xunit;

namespace Hamlet.RadioEngine.Tests.Capture;

/// <summary>
/// **ONE UNTOUCHED MINUTE EVERY HALF HOUR, WHATEVER IS IN IT** (work instruction 610, HM-DEC-315). Broken, the only Morse kept would again be the Morse Hamlet
/// could read, and nothing could show how much it misses. Made sound, a made clock and a library on this PC's own disk.
/// </summary>
public sealed class TheClockKeepsAMinuteTests : LibraryFolder
{
    private static readonly DateTime TwoOClock = new(2026, 12, 24, 2, 0, 0, DateTimeKind.Utc);
    private static readonly ParkRadio At7055 = new(7_055_000, "CW", 500, 600);

    private string Session => Path.Combine(Parked, "a-session");

    // Reads nothing at all, as Hamlet does where a station is too hard for it.
    private sealed class Deaf(int rate) : IBackedReader
    {
        private long _heard;

        public List<CwDecided> Decided { get; } = [];

        public List<(double Seconds, IReadOnlyList<CwReadingSaid> Said)> Missed { get; } = [];

        public double DecidedToSeconds => _heard / (double)rate;

        public void Turn(double pitchHz)
        {
        }

        public void Push(ReadOnlySpan<float> samples) => _heard += samples.Length;

        public void Finish()
        {
        }
    }

    // Every sample says when it was heard: the seconds in it, and the sample within the second.
    private static float Said(long sample) => ((((sample / Rate) % 200) - 100) / 128f) + ((sample % Rate) / (float)Rate / 256f);

    // A piece of a session that began at this many seconds past two o'clock.
    private ParkPiece Lay(int number, double at, double seconds, long firstSample, ParkRadio? radio = null, params CaptureHole[] holes)
    {
        var samples = (long)(seconds * Rate);
        var missing = holes.Sum(h => h.Samples);
        var piece = new ParkPiece(number, firstSample, firstSample + samples + missing, TwoOClock.AddSeconds(at), radio ?? At7055) { Folder = Session, Holes = holes };
        var from = (long)((at + 1000) * Rate);
        var sound = new List<float>();

        for (var i = 0L; i < samples + missing; i++)
        {
            if (!holes.Any(h => firstSample + i >= h.Before - h.Samples && firstSample + i < h.Before))
            {
                sound.Add(Said(from + i));
            }
        }

        WavAudio.Write(piece.WavPath, new MonoAudio(Rate, sound.ToArray()));
        File.WriteAllText(piece.PathOf(".txt"), $"captured   by a test{Environment.NewLine}hole       1 samples never arrived{Environment.NewLine}closed     the dial moved{Environment.NewLine}{Environment.NewLine}ended with CQ DE W1AW at 22 WPM");
        ParkFiles.Save(piece.PathOf(".json"), piece);

        return piece;
    }

    private ParkSorter Sort(bool end, params ParkPiece[] pieces)
    {
        var sorter = new ParkSorter(Parked) { MakeReader = rate => new Deaf(rate) };

        Array.ForEach(pieces, sorter.Add);

        if (end)
        {
            sorter.End(Session);
        }

        sorter.SortAll();

        return sorter;
    }

    private ClockMinute Minute(string name) => ParkFiles.Load<ClockMinute>(Path.Combine(Session, name + ".json"))!;

    private short[] Sound(string name) => WavAudio.Read(Path.Combine(Session, name + ".wav")).Samples.Select(s => (short)Math.Round(s * short.MaxValue)).ToArray();

    // The sound of so many seconds from a moment, as it was heard.
    private static short[] Heard(double at, double seconds)
        => Enumerable.Range(0, (int)(seconds * Rate)).Select(i => (short)Math.Round(Said((long)((at + 1000) * Rate) + i) * short.MaxValue)).ToArray();

    private static void SameSound(short[] expected, short[] actual)
    {
        Assert.Equal(expected.Length, actual.Length);
        Assert.All(expected.Zip(actual), p => Assert.InRange(p.First - p.Second, -1, 1));
    }

    /// <summary>Which minutes the clock chooses: those that begin at an hour or half hour and have something in the stretch, to the very edge.</summary>
    [Theory]
    [InlineData(0, 60, 0)]
    [InlineData(-10, 0)]
    [InlineData(-10, 0.1, 0)]
    [InlineData(59.9, 100, 0)]
    [InlineData(60, 1800)]
    [InlineData(60, 1800.1, 1800)]
    [InlineData(-1, 3601, 0, 1800, 3600)]
    public void TheClockChoosesTheMinute(double from, double to, params int[] minutes)
        => Assert.Equal(minutes.Select(m => TwoOClock.AddSeconds(m)), ParkClock.Between(TwoOClock.AddSeconds(from), TwoOClock.AddSeconds(to)));

    /// <summary>A minute in the middle of a piece nobody could read a letter in: whole, sample for sample, the piece gone and the record saying how much.</summary>
    [Fact]
    public void WhatCouldNotBeReadIsKeptAsItWasRecorded()
    {
        using var sorter = Sort(end: true, Lay(1, -20, 100, 0));

        Assert.Equal(["clock-20261224-0200.json", "clock-20261224-0200.txt", "clock-20261224-0200.wav"], Files("clock-*"));
        Assert.Empty(Files("piece-*"));
        Assert.Empty(Files("minute-*"));
        Assert.Empty(Files("kept-*"));
        SameSound(Heard(0, 60), Sound("clock-20261224-0200"));

        var minute = Minute("clock-20261224-0200");

        Assert.Equal((TwoOClock, 60.0, false, 1), (minute.MinuteUtc, minute.Seconds, minute.CutShort, sorter.Minutes));
        Assert.Equal((1, 0.0, TwoOClock, 60.0, 0.0, At7055), (minute.Parts[0].Piece, minute.Parts[0].At, minute.Parts[0].StartUtc, minute.Parts[0].Seconds, minute.Parts[0].MissingSeconds, minute.Parts[0].Radio));
        Assert.Equal(60.0, ParkSorter.SessionOf(Session).Pieces[0].ClockSeconds);
        Assert.Equal(1, ParkCatches.Read(Parked, null).Minutes);
        Assert.Empty(ParkCatches.Read(Parked, null).Catches);
        Assert.Equal(0, ParkCatches.CountNew(Parked, null));
    }

    /// <summary>**NOTHING HAMLET READ GOES WITH IT**: of a piece's own sheet only what was lost is taken, and never the app's lines beneath.</summary>
    [Fact]
    public void ItsSheetSaysNothingOfWhatWasRead()
    {
        using var sorter = Sort(end: true, Lay(1, 0, 60, 0));
        var sheet = File.ReadAllText(Path.Combine(Session, "clock-20261224-0200.txt"));
        var json = File.ReadAllText(Path.Combine(Session, "clock-20261224-0200.json"));

        Assert.All((string[])[sheet, json], said =>
        {
            Assert.DoesNotContain("W1AW", said, StringComparison.Ordinal);
            Assert.DoesNotContain("WPM", said, StringComparison.Ordinal);
            Assert.DoesNotContain("etters\"", said, StringComparison.Ordinal);
            Assert.Contains("hole       1 samples never arrived", said, StringComparison.Ordinal);
            Assert.Contains("closed     the dial moved", said, StringComparison.Ordinal);
        });
        Assert.Contains("frequency  7055000 Hz", sheet, StringComparison.Ordinal);
        Assert.Contains("filter     500 Hz", sheet, StringComparison.Ordinal);
        Assert.Contains("seconds    60.0" + Environment.NewLine, sheet, StringComparison.Ordinal);
    }

    /// <summary>A minute over two pieces is one, whole. It waits for the second, and its part is there before the first piece is deleted.</summary>
    [Fact]
    public void AMinuteOverTwoPiecesIsWhole()
    {
        var (first, second) = (Lay(1, -200, 230, 0), Lay(2, 30, 300, 230 * Rate));

        using (Sort(end: false, first, second))
        {
            Assert.Equal(["piece-02.wav"], Files("piece-*.wav"));
            Assert.Equal(["minute-20261224-0200-0001.wav"], Files("minute-*.wav"));
            Assert.Empty(Files("clock-*"));
        }

        // Hamlet closed there. The next one finishes it.
        using var sorter = new ParkSorter(Parked) { MakeReader = rate => new Deaf(rate) };

        sorter.Recover();
        sorter.SortAll();
        SameSound(Heard(0, 60), Sound("clock-20261224-0200"));
        Assert.Equal([1, 2], Minute("clock-20261224-0200").Parts.Select(p => p.Piece));
        Assert.Equal([0.0, 30.0], Minute("clock-20261224-0200").Parts.Select(p => p.At));
        Assert.Empty(Files("minute-*"));
    }

    /// <summary>Parts left where no piece is left to sort are put together the next time Hamlet opens, and a minute already made is not made again.</summary>
    [Fact]
    public void PartsLeftAloneArePutTogether()
    {
        var piece = Lay(1, 0, 40, 0);

        ParkClock.Take(piece);
        File.Delete(piece.WavPath);

        using var sorter = new ParkSorter(Parked);

        sorter.Recover();
        sorter.SortAll();
        Assert.Equal((40.0, true, 1), (Minute("clock-20261224-0200").Seconds, Minute("clock-20261224-0200").CutShort, sorter.Minutes));
        Assert.Contains("seconds    40.0 of 60: it is cut short", File.ReadAllText(Path.Combine(Session, "clock-20261224-0200.txt")), StringComparison.Ordinal);

        // A crash after the minute was made and before its part was deleted.
        ParkClock.Take(Lay(1, 0, 20, 0));
        Assert.Equal(0, ParkClock.Join(Session, DateTime.MaxValue));
        Assert.Equal(40.0, Minute("clock-20261224-0200").Seconds);
        Assert.Empty(Files("minute-*"));
    }

    /// <summary>
    /// **A HOLE DOES NOT MOVE THE CLOCK**: what is missing inside a piece, his own sending or sound that never came, is counted, so that the minute is still the one that
    /// begins at the half hour; and what is missing inside the minute is said.
    /// </summary>
    [Fact]
    public void AHoleDoesNotMoveTheMinute()
    {
        // From two minutes before: ninety seconds missing before the minute, and ten in it.
        using var sorter = Sort(end: true, Lay(1, -120, 100, 5000, null, new CaptureHole(5000 + (100 * Rate), 90 * Rate), new CaptureHole(5000 + (150 * Rate), 10 * Rate)));
        var minute = Minute("clock-20261224-0200");

        SameSound([.. Heard(0, 20), .. Heard(30, 30)], Sound("clock-20261224-0200"));
        Assert.Equal((50.0, true, 10.0, TwoOClock), (minute.Seconds, minute.CutShort, minute.Parts[0].MissingSeconds, minute.Parts[0].StartUtc));
    }

    /// <summary>A minute through which the dial was turned says both places, and one of which nothing was recorded is not there.</summary>
    [Fact]
    public void EachPartSaysWhereTheRadioWas()
    {
        using var sorter = Sort(end: true, Lay(1, 0, 10, 0), Lay(2, 15, 100, 15 * Rate, At7055 with { FrequencyHz = 7_030_000 }), Lay(3, 1700, 50, 1700 * Rate));
        var minute = Minute("clock-20261224-0200");

        Assert.Equal([7_055_000L, 7_030_000L], minute.Parts.Select(p => p.Radio.FrequencyHz));
        Assert.Equal((55.0, true), (minute.Seconds, minute.CutShort));
        Assert.Equal(["clock-20261224-0200.wav"], Files("clock-*.wav"));
    }

    /// <summary>A piece that could not be sorted is kept whole, and its minute is there all the same.</summary>
    [Fact]
    public void APieceKeptWholeStillGivesItsMinute()
    {
        using var sorter = new ParkSorter(Parked) { MakeReader = _ => throw new InvalidOperationException("no reader") };

        sorter.Add(Lay(1, 0, 70, 0));
        sorter.End(Session);
        sorter.SortAll();
        Assert.Equal(["piece-01.wav"], Files("piece-*.wav"));
        SameSound(Heard(0, 60), Sound("clock-20261224-0200"));
    }

    /// <summary>
    /// **THE MINUTES GO TO THE LIBRARY FIRST, AS THEY ARE**: before the best read Morse where a day has not room for both, with no draft, in the index with no letters
    /// and on neither side of it. One he deleted never goes.
    /// </summary>
    [Fact]
    public void TheMinutesGoFirstAndSayNothingOfWhatWasRead()
    {
        MakeRemote();
        Now = TwoOClock.AddHours(2);

        using (Sort(end: true, Lay(1, 0, 60, 0), Lay(2, 1800, 60, 1800 * Rate)))
        {
            File.Delete(Path.Combine(Session, "clock-20261224-0230.wav"));
        }

        Keep("a-session", "kept-0009-000", "CQ DE W1AW K", 10);

        using var library = Library();

        library.DayLimit = 1_000_000;
        library.SendNow();

        string[] each = [".json", ".txt", ".wav"];

        Assert.Equal(each.Select(e => "recordings/a-session/clock-20261224-0200" + e), Held().Where(p => p.StartsWith("recordings/", StringComparison.Ordinal)));

        var row = Text(ParkIndex.FileName).Split('\n')[1].Split(',');

        Assert.Equal(["a-session/clock-20261224-0200", "clock-20261224-0200", "2026-12-24T02:00:00Z", "60", "7055000", "", "", "", "0", "0", "", "unknown", ""], row);
        Assert.Equal(1, library.State.Waiting);

        Now = Now.AddDays(2);
        library.SendNow();
        Assert.Contains("recordings/a-session/kept-0009-000.draft.txt", Held());
        Assert.DoesNotContain(Held(), p => p.Contains("0230", StringComparison.Ordinal) || p.Contains("clock-20261224-0200.draft", StringComparison.Ordinal));
        Assert.Single(Text("nights.txt").Split('\n', StringSplitOptions.RemoveEmptyEntries));
    }

    /// <summary>
    /// **THE PROOF, FROM THE SOUND CARD TO THE LIBRARY** (work instruction 610, task 5), by the real recorder, reader and sender: a minute of a station Hamlet reads, one of a
    /// station too low in the filter for it, and one of nothing but hiss, stopped 25 seconds in. All three arrive, and only the first is Morse that was caught.
    /// </summary>
    [Fact]
    public void AStationReadAStationMissedAndSilenceAllArrive()
    {
        MakeRemote();
        Now = TwoOClock.AddSeconds(-5);

        using var sorter = new ParkSorter(Parked);
        using var recorder = new ParkRecorder(Parked, () => Now, new ParkDisk(Parked, () => 100L << 30), threaded: false) { PieceClosed = sorter.Add, SessionEnded = sorter.End };
        var random = new Random(610);
        var heard = 0L;
        var began = Now;

        // The radio is asked nothing between the three: half an hour less a little passes, and the sound card's clock with it.
        void Hear(double from, double seconds, Func<long, float> sound)
        {
            heard = (long)((TwoOClock.AddSeconds(from) - began).TotalSeconds * Rate);
            Now = TwoOClock.AddSeconds(from);

            for (var chunk = 0; chunk < seconds * 10; chunk++)
            {
                var some = new float[Rate / 10];

                for (var i = 0; i < some.Length; i++)
                {
                    some[i] = sound((chunk * some.Length) + i) + (float)(0.1 * (random.NextDouble() - 0.5));
                }

                Now = Now.AddSeconds(0.1);
                recorder.Hear(heard, Rate, some);
                heard += some.Length;
            }
        }

        var call = TheDeepReaderTests.Call(Rate, "CQ CQ DE W1AW W1AW K", noise: 0);
        float Calling(long i) => i % (30 * Rate) is var at && at > 2 * Rate && at - (2 * Rate) < call.Length ? call[at - (2 * Rate)] : 0;

        Assert.Null(recorder.Start());
        recorder.Tick(new ParkConditions(true, false, At7055));
        Hear(-5, 70, Calling);

        // The same call 350 Hz lower, which DeepCW does not hear: the tone is mixed down, its keying as it was.
        Hear(1795, 70, i => (float)(Math.Abs(Calling(i)) * Math.Sin(2 * Math.PI * 200 * i / Rate)));
        Hear(3595, 30, _ => 0);
        recorder.Stop("he turned it off");
        sorter.SortAll();

        var folder = Directory.GetDirectories(Parked).Single();
        var minutes = ParkClock.InSession(folder).ToList();

        Assert.Equal(["clock-20261224-0200", "clock-20261224-0230", "clock-20261224-0300"], minutes.Select(m => m.Name));
        Assert.Equal([false, false, true], minutes.Select(m => m.CutShort));
        Assert.InRange(minutes[2].Seconds, 24.5, 25.5);
        Assert.Contains(minutes[2].Parts[^1].Lost, l => l.Contains("he turned it off", StringComparison.Ordinal));
        Assert.Contains("W1AW", string.Concat(ParkCatches.InSession(folder).SelectMany(c => c.Letters).Select(l => l.T)), StringComparison.Ordinal);
        Assert.All(ParkCatches.InSession(folder), c => Assert.True(c.StartUtc < TwoOClock.AddMinutes(29), c.StartUtc.ToString("O")));
        Assert.Empty(Files("piece-*"));

        using var library = Library();

        library.SendNow();
        Assert.Equal(3, Held().Count(p => p.Contains("/clock-", StringComparison.Ordinal) && p.EndsWith(".wav", StringComparison.Ordinal)));
        Assert.Contains(Held(), p => p.Contains("/kept-", StringComparison.Ordinal));
        Assert.DoesNotContain("W1AW", Text(Held().First(p => p.EndsWith("clock-20261224-0200.txt", StringComparison.Ordinal))), StringComparison.Ordinal);
        Assert.Equal((0, "sent"), (library.State.Waiting, library.State.Doing));
    }
}
