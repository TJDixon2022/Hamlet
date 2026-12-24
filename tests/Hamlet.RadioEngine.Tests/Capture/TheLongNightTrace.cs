using System.Diagnostics;
using System.Globalization;
using Hamlet.RadioEngine.Audio;
using Hamlet.RadioEngine.Capture;
using Hamlet.RadioEngine.Tests.Cw;
using Xunit;
using Xunit.Abstractions;

namespace Hamlet.RadioEngine.Tests.Capture;

/// <summary>
/// **UNIT 607'S LONG RUN**: three hours of made sound through the whole path, faster than real time, with nothing left out of it but the radio and the
/// sound card. On no line: it takes many minutes, and it is run by its name.
/// </summary>
/// <remarks>
/// The bed is noise, a kind of it every ten minutes: white, through a 250 and a 500 Hz filter, a carrier under it, and static crashes. Over it lie the
/// recorded hands of October and made calls, one about every six minutes. The dial moves at 50 minutes, five seconds of sound go missing at 80, and
/// at 110 Hamlet closes and another opens.
/// </remarks>
[Trait("Category", "Survey")]
public sealed class TheLongNightTrace(ITestOutputHelper output) : ParkFolder
{
    private const int Card = 48000;
    private const int Minutes = 180;
    private const int DialMovesAt = 50;
    private const int HoleAt = 80;
    private const int ClosesAt = 110;

    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    private sealed record Sent(string What, double From, double To);

    [Fact]
    public void ThreeHours()
    {
        var began = Now;
        var (sent, laid) = Lay();
        var random = new Random(607);
        var state = new double[2];
        var block = new float[Card / 4];
        var conditions = new ParkConditions(true, false, new ParkRadio(7_055_000, "CW", 500));
        var clock = Stopwatch.StartNew();
        var folders = new List<string>();
        var source = new Source();
        var station = Station(source);
        var memory = new List<string>();

        for (var tick = 0; tick < Minutes * 60 * 4; tick++)
        {
            var at = tick / 4.0;

            if (tick % (30 * 60 * 4) == 0)
            {
                memory.Add(string.Create(Inv, $"{at / 60:0} min {GC.GetTotalMemory(true) / 1048576.0:0} MB managed, {Process.GetCurrentProcess().WorkingSet64 / 1048576.0:0} MB working set"));
                Tell($"{memory[^1]}, {clock.Elapsed.TotalMinutes:0.0} min gone, {station.Line}");
            }

            if (at == DialMovesAt * 60)
            {
                conditions = conditions with { Radio = conditions.Radio with { FrequencyHz = 7_030_000 } };
            }

            if (at == ClosesAt * 60)
            {
                folders.Add(station.Folder!);
                station.Dispose();
                source = new Source();
                station = Station(source);
            }

            Bed((int)(at / 600) % 5, random, state, block, tick);

            if (laid.TryGetValue(tick, out var over))
            {
                over.CopyTo(block, 0);
            }

            Now = began.AddSeconds(at + 0.25);

            if (at >= HoleAt * 60 && at < (HoleAt * 60) + 5)
            {
                source.Miss(block.Length);
            }
            else
            {
                source.Deliver(block);
            }

            Assert.True(station.WaitUntilWritten(TimeSpan.FromSeconds(30)), "the recorder did not write a quarter second in thirty");
            station.Tick(conditions);
        }

        folders.Add(station.Folder!);
        station.TurnOff("he turned it off");
        Tell($"all heard at {clock.Elapsed.TotalMinutes:0.0} min, {station.Line}");

        var (left, worked) = (station.Left, Process.GetCurrentProcess().TotalProcessorTime);

        // The sorter's own thread finishes behind it, as it does in the app.
        for (var minute = 0; station.Left > 0; minute++)
        {
            Assert.True(minute < 75, "the sorting was not finished in 75 minutes");
            SpinWait.SpinUntil(() => station.Left == 0, TimeSpan.FromMinutes(1));

            if (minute % 5 == 4)
            {
                Tell($"{clock.Elapsed.TotalMinutes:0} min gone, {station.Left} left");
            }
        }

        // Everything but the sorter is idle by now, so the processor's time is its own.
        Tell(string.Create(Inv, $"sorting the last {left} pieces: {(Process.GetCurrentProcess().TotalProcessorTime - worked).TotalSeconds / (left * 300):0.000} s of the processor a second of sound"));
        memory.Add(string.Create(Inv, $"end {GC.GetTotalMemory(true) / 1048576.0:0} MB managed, {Process.GetCurrentProcess().WorkingSet64 / 1048576.0:0} MB working set"));
        station.Dispose();
        Report(began, sent, folders, memory, clock.Elapsed);
    }

    private ParkStation Station(Source source)
    {
        var station = new ParkStation(Parked, () => Now, null, new ParkDisk(Parked, () => 100L << 30), new KeepAwake(_ => 0x80000001)) { SortingPriority = ThreadPriority.Normal };

        station.Open();
        station.Listen(source);
        Assert.Null(station.TurnOn());

        return station;
    }

    private void Report(DateTime began, List<Sent> sent, List<string> folders, List<string> memory, TimeSpan took)
    {
        var kept = Directory.GetFiles(Parked, "kept-*.json", SearchOption.AllDirectories)
            .Select(f => ParkFiles.Load<ParkKept>(f)!)
            .Select(k => (Kept: k, From: (k.StartUtc - began).TotalSeconds, To: (k.StartUtc - began).TotalSeconds + k.Seconds))
            .OrderBy(k => k.From)
            .ToList();

        // What was sent while the sound was missing never reached the recorder, so it cannot be kept.
        var missed = sent.Where(s => Covered(kept.Select(k => (k.From, k.To)).Append((HoleAt * 60, (HoleAt * 60) + 5)), s.From, s.To) < s.To - s.From - 1).ToList();
        var nothing = kept.Where(k => !sent.Exists(s => s.From < k.To && s.To > k.From) && k.Kept.FollowsOn is null).ToList();
        var sessions = folders.Select(ParkSorter.SessionOf).ToList();

        foreach (var s in sent)
        {
            Tell(string.Create(Inv, $"{s.From / 60:0.0} min, {s.To - s.From:0} s, {s.What}: {(missed.Contains(s) ? "MISSED" : "kept")}"));
        }

        foreach (var k in kept)
        {
            Tell(string.Create(Inv, $"kept {k.From / 60:0.00} to {k.To / 60:0.00} min, {k.Kept.BackedLetters} backed: {string.Concat(k.Kept.Letters.Select(l => l.T))}"));
        }

        Tell(string.Create(Inv, $"sent {sent.Count}, missed {missed.Count}, kept with nothing sent in it {nothing.Count}"));
        Tell(string.Create(Inv, $"heard {sessions.Sum(s => s.HeardSeconds):0.0} s, kept {sessions.Sum(s => s.KeptSeconds):0.0}, quiet {sessions.Sum(s => s.QuietSeconds):0.0}, deleted {sessions.Sum(s => s.DeletedSeconds):0.0}, whole {sessions.Sum(s => s.KeptWholeSeconds):0.0}"));
        Tell(string.Create(Inv, $"sent sound {sent.Sum(s => s.To - s.From):0} s; {took.TotalSeconds / (Minutes * 60):0.000} s of the clock a second of sound, all of it, on a PC busy with other work"));
        memory.ForEach(Tell);

        Assert.Empty(missed);
        Assert.Empty(Files("piece-*"));
        Assert.InRange(sessions.Sum(s => s.HeardSeconds), (Minutes * 60) - 7, (Minutes * 60) - 5);
    }

    private static double Covered(IEnumerable<(double From, double To)> kept, double from, double to)
        => kept.Sum(k => Math.Max(0, Math.Min(k.To, to) - Math.Max(k.From, from)));

    // Every sender, and the quarter seconds of sound that hold it. A recording takes the bed's place; a call lies in the same white noise throughout.
    private static (List<Sent> Sent, Dictionary<int, float[]> Laid) Lay()
    {
        var sent = new List<Sent>();
        var laid = new Dictionary<int, float[]>();
        var recordings = File.ReadAllLines(Path.Combine(CwFixtures.Folder, "..", "deepcw", "deepcw-checks.csv")).Skip(1).Select(l => l.Split(',')[0])
            .Where(n => n.StartsWith("cw-", StringComparison.Ordinal) && n != CwWildHands.Recording).Distinct().Order(StringComparer.Ordinal).ToList();
        var calls = new[] { ("CQ CQ DE W1AW W1AW K", 0.01), ("CQ DE K1ABC K1ABC K", 0.6), ("W1AW DE N2XYZ N2XYZ KN", 0.9), ("TEST DE W1AW", 0.3) };
        var minute = 3.0;

        for (var i = 0; minute < Minutes - 2; i++, minute += 5.9)
        {
            var recording = i % 2 == 0 && i / 2 < recordings.Count ? recordings[i / 2] : null;
            var (text, noise) = calls[(i / 2) % calls.Length];
            float[] sound;

            if (recording is not null)
            {
                var audio = WavAudio.Read(TheOwnersRecordingReadsTests.Wav(recording));

                Assert.Equal(Card, audio.SampleRate);
                sound = audio.Samples;
            }
            else
            {
                sound = TheDeepReaderTests.Call(Card, text, 600, noise);
            }

            var tick = (int)(minute * 60 * 4);

            sent.Add(new Sent(recording ?? $"{text} in noise {noise.ToString(Inv)}", tick / 4.0, (tick / 4.0) + (sound.Length / (double)Card)));

            for (var b = 0; (b + 1) * (Card / 4) <= sound.Length; b++)
            {
                laid[tick + b] = sound.AsSpan(b * (Card / 4), Card / 4).ToArray();
            }
        }

        return (sent, laid);
    }

    private static void Bed(int kind, Random random, double[] state, float[] block, int tick)
    {
        // A resonance at 600 Hz as wide as the filter named; the same for each kind that has one.
        var width = kind == 1 ? 250.0 : 500.0;
        var r = Math.Exp(-Math.PI * width / Card);
        var turn = 2 * r * Math.Cos(2 * Math.PI * 600 / Card);
        var crash = kind == 4 && random.NextDouble() < 0.1;

        for (var i = 0; i < block.Length; i++)
        {
            var white = random.NextDouble() - 0.5;

            if (kind is 1 or 2)
            {
                var y = (white * (1 - r) * 4) + (turn * state[0]) - (r * r * state[1]);

                (state[1], state[0]) = (state[0], y);
                block[i] = (float)Math.Clamp(y * 0.5, -1, 1);
                continue;
            }

            var carrier = kind == 3 ? 0.1 * Math.Sin(2 * Math.PI * 600 * (((long)tick * block.Length) + i) / Card) : 0;
            var burst = crash && i < Card / 50 ? 1.6 * white : 0;

            block[i] = (float)Math.Clamp((0.2 * white) + carrier + burst, -1, 1);
        }
    }

    private void Tell(string line)
    {
        output.WriteLine(line);

        if (Environment.GetEnvironmentVariable("HAMLET_LONG_NIGHT") is { Length: > 0 } path)
        {
            File.AppendAllText(path, line + Environment.NewLine);
        }
    }

    private sealed class Source : IAudioSource
    {
        private long _at;

        public event AudioChunkHandler? SamplesReady;

        public string DeviceName => "made";

        public int SampleRate => Card;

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

        public void Miss(int samples) => _at += samples;

        public void Deliver(float[] samples)
        {
            var chunk = new AudioChunk(_at, Card, samples);

            _at += samples.Length;
            SamplesReady?.Invoke(in chunk);
        }
    }
}
