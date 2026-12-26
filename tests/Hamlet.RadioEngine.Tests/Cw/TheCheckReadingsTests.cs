using System.Globalization;
using Hamlet.RadioEngine.Audio;
using Hamlet.RadioEngine.Cw;
using Xunit;
using Xunit.Abstractions;

namespace Hamlet.RadioEngine.Tests.Cw;

/// <summary>
/// **WHICH LETTERS TO DOUBT** (work instruction 605, HM-DEC-309): the check readings against their reference, and what a letter they back, do
/// not back, or never answer for looks like when it prints.
/// </summary>
public sealed class TheCheckReadingsTests(ITestOutputHelper output)
{
    private const int Rate = 48000;

    // The net hears 3200 samples a second whatever the rate, so the long calls are pushed at a sixth of the work.
    private const int Light = 8000;

    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    /// <remarks>
    /// Every letter DeepCW reads on the sixteen short October recordings, before Hamlet's two rules, with its backing, against
    /// <c>deepcw-checks.csv</c>. Hamlet resamples by a filter of its own, so 4 letters in 100 may differ, and each is listed.
    /// </remarks>
    [Fact]
    public void TheReferenceIsMatched()
    {
        var want = File.ReadAllLines(Path.Combine(CwFixtures.Folder, "..", "deepcw", "deepcw-checks.csv")).Skip(1)
            .Select(l => l.Split(','))
            .Where(c => c.Length == 4 && c[0].StartsWith("cw-", StringComparison.Ordinal) && c[0] != CwWildHands.Recording)
            .Select(c => (Recording: c[0], Seconds: double.Parse(c[1], Inv), Letter: c[2], Backed: c[3] == "1"))
            .ToLookup(c => c.Recording);
        var found = new System.Collections.Concurrent.ConcurrentBag<string>();

        Parallel.ForEach(want, new ParallelOptions { MaxDegreeOfParallelism = 6 }, recording =>
        {
            var left = Read(recording.Key);

            foreach (var w in recording)
            {
                var at = left.FindIndex(l => l.Text == w.Letter && Math.Abs(l.Seconds - w.Seconds) <= 0.1);

                if (at < 0)
                {
                    found.Add(string.Create(Inv, $"{w.Recording} {w.Seconds:0.00} s `{w.Letter}`: not read"));
                    continue;
                }

                if (left[at].Backed != w.Backed)
                {
                    found.Add(string.Create(Inv, $"{w.Recording} {w.Seconds:0.00} s `{w.Letter}`: backed {left[at].Backed}, the reference {w.Backed}"));
                }

                left.RemoveAt(at);
            }

            // One the reference does not have, where it is not the other half of a letter read differently.
            foreach (var l in left)
            {
                found.Add(string.Create(Inv, $"{recording.Key} {l.Seconds:0.00} s `{l.Text}`: not in the reference"));
            }
        });

        var letters = want.Sum(r => r.Count());

        output.WriteLine($"{letters} letters, {want.Sum(r => r.Count(w => !w.Backed))} not backed in the reference, {found.Count} differ");
        found.Order(StringComparer.Ordinal).ToList().ForEach(output.WriteLine);

        Assert.Equal(16, want.Count);
        Assert.True(found.Count <= 0.04 * letters, $"{found.Count} of {letters} letters differ from the reference");
    }

    private static List<(string Text, double Seconds, bool Backed)> Read(string recording)
    {
        var audio = WavAudio.Read(TheOwnersRecordingReadsTests.Wav(recording));
        var reader = new CwDeepReader(audio.SampleRate);
        var checks = new CwCheckReadings(audio.SampleRate, 0);

        foreach (var sample in audio.Samples)
        {
            reader.Push(sample);
            checks.Push(sample);
        }

        reader.Finish();
        checks.Finish();

        return reader.Committed.Where(l => !l.IsSpace).Select(l => (l.Text, l.Seconds, checks.Backed(l) == true)).ToList();
    }

    /// <remarks>
    /// **THE LETTERS DO NOT MOVE** (§10 of the instruction): the owner's weak recording of 2026-10-03 at 14:39 reads the same text with the check readings
    /// on and off; on, some letters dim and each names the rule; off, none of the machinery is built.
    /// </remarks>
    [Fact]
    public void OnlyTheDimmingChanges()
    {
        var off = Print("cw-2026-10-03-143951", on: false, out var without);
        var on = Print("cw-2026-10-03-143951", on: true, out var with);

        Assert.Null(without.Checks);
        Assert.Equal(CwDimming.ChecksOff, without.Dimming);
        Assert.Equal(CwDimming.Checks, with.Dimming);
        Assert.Equal(0, with.LettersUnchecked);
        Assert.Equal(off.Select(l => (l.Pattern, l.At)), on.Select(l => (l.Pattern, l.At)));
        Assert.All(off, l => Assert.NotEqual(CwDimming.Unbacked, l.DimmedBy));
        Assert.Contains(on, l => l.Confidence == CwConfidence.Low);
        Assert.Contains(on, l => l.Confidence == CwConfidence.High);
        Assert.All(on, l => Assert.Equal(l.Confidence == CwConfidence.Low ? CwDimming.Unbacked : null, l.DimmedBy));
    }

    /// <summary>
    /// **ONLY A READING THAT CAN HEAR A LETTER VOTES ON IT** (work instruction 606, HM-DEC-310): a reading moves the pitch with the speed, so at 420 Hz the
    /// slower one hears nothing and at 1000 Hz the faster one does not. A call 11 dB over the noise in 250 Hz reads right at each and none of it is dimmed.
    /// </summary>
    [Theory]
    [InlineData(420)]
    [InlineData(600)]
    [InlineData(1000)]
    public void ACallAtAnyPitchIsNotDimmed(double pitch)
    {
        var letters = PrintAt(TheDeepReaderTests.Call(Light, "CQ CQ DE W1AW W1AW K", pitch, noise: 0.82), on: true, null, out var printer, Light);

        Assert.Equal("CQCQDEW1AWW1AWK", string.Concat(letters.Select(l => MorseAlphabet.Lookup(l.Letter.Pattern))));
        Assert.All(letters, l => Assert.Equal((CwConfidence.High, null), (l.Letter.Confidence, l.Letter.DimmedBy)));
        Assert.Equal(0, printer.LettersUnchecked);
    }

    /// <summary>
    /// The two readings' edges: 0.90 hears a letter from 444.4 Hz up and 1.25 up to 960. A letter neither gave is backed by none of those that vote, and at
    /// every pitch at least one does.
    /// </summary>
    [Theory]
    [InlineData(400, false, true)]
    [InlineData(444, false, true)]
    [InlineData(445, true, true)]
    [InlineData(960, true, true)]
    [InlineData(961, true, false)]
    [InlineData(1200, true, false)]
    [InlineData(double.NaN, true, true)]
    public void WhichReadingsVote(double pitch, bool slower, bool faster)
        => Assert.Equal((slower, faster), (CwCheckReadings.CanHear(pitch, 9, 10), CwCheckReadings.CanHear(pitch, 5, 4)));

    /// <summary>
    /// **READINGS THAT FELL BEHIND START AGAIN** (work instruction 606, HM-DEC-310): once the work has caught up and half a minute has gone by. The
    /// letters in between print by the line of one half, no letter is lost or judged by a reading that did not hear it, and later ones are checked.
    /// </summary>
    [Fact]
    public void ReadingsThatFellBehindStartAgain()
    {
        using var hold = new ManualResetEventSlim();
        var audio = Enumerable.Repeat(CallAt(Light, "CQ CQ DE W1AW W1AW K"), 5).SelectMany(a => a).ToArray();
        var free = PrintAt(audio, on: false, null, out _, Light);
        CwCheckReadings? checks = null;
        double? stopped = null, back = null;

        var letters = PrintAt(audio, on: true, c => (checks, c.InBackground, c.SlowForTests) = (c, true, hold.Wait), out var printer, Light, during: at =>
        {
            if (stopped is null && checks!.Stopped is not null)
            {
                stopped = at;
                Assert.True(checks.WillStartAgain);
                hold.Set();
            }

            if (stopped is not null)
            {
                checks!.CatchUpForTests();
                back ??= checks.Restarts > 0 ? at : null;
            }
        });

        Assert.InRange(stopped!.Value, CwCheckReadings.GiveUpSeconds, CwCheckReadings.GiveUpSeconds + 1);
        Assert.InRange(back!.Value - stopped.Value, 30, 30.1);
        Assert.Equal(CwDimming.Checks, printer.Dimming);
        Assert.Equal(1, checks!.Restarts);
        Assert.Equal(free.Select(l => l.Letter.Pattern), letters.Select(l => l.Letter.Pattern));
        Assert.All(letters, l => Assert.Equal((CwConfidence.High, null), (l.Letter.Confidence, l.Letter.DimmedBy)));

        // Every letter sent from two seconds after the return was checked, and none before it.
        Assert.Equal(letters.Count(l => l.Letter.At.TotalSeconds < back.Value + 2), printer.LettersUnchecked);
        Assert.InRange(printer.LettersUnchecked, 20, letters.Count - 20);
    }

    /// <summary>
    /// **A SLOW COMPUTER DOES NOT CYCLE ALL EVENING**: the waits are half a minute, two minutes and eight, then the readings stay stopped. While the work
    /// has not caught up they do not start whatever the wait.
    /// </summary>
    [Fact]
    public void TheyStartAgainThreeTimesAndNoMore()
    {
        const int Slow = 4000;
        using var hold = new ManualResetEventSlim();
        using var held = new ManualResetEventSlim();
        var checks = new CwCheckReadings(Slow, 0)
        {
            InBackground = true,
            SlowForTests = () =>
            {
                held.Set();
                hold.Wait();
            },
        };

        void Hear(double seconds)
        {
            for (var i = 0; i < seconds * Slow; i++)
            {
                checks.Push(0);
            }
        }

        // Each longer than the wait after that stop.
        var longer = new[] { 31, 121, 481 };

        for (var i = 0; i < longer.Length; i++)
        {
            hold.Reset();
            held.Reset();
            Hear(1);

            // The work is under way and held, or it would find itself stopped before it began and be caught up at once.
            Assert.True(held.Wait(TimeSpan.FromSeconds(30)));
            Hear(10);
            Assert.Equal(CwDimming.Behind, checks.Stopped);
            Assert.True(checks.WillStartAgain);

            // Not caught up: no wait is long enough.
            Hear(longer[i]);
            Assert.Equal(i, checks.Restarts);
            hold.Set();
            checks.CatchUpForTests();
            Hear(0.01);
            Assert.Null(checks.Stopped);
            Assert.Equal(i + 1, checks.Restarts);
        }

        hold.Reset();
        Hear(11);
        hold.Set();
        checks.CatchUpForTests();
        Hear(600);

        Assert.Equal((CwDimming.Behind, 3, false), (checks.Stopped, checks.Restarts, checks.WillStartAgain));
    }

    /// <summary>Each wait is counted from its own stop: under it the readings stay stopped, and at it they start.</summary>
    [Fact]
    public void EachWaitIsLongerThanTheLast()
    {
        const int Slow = 4000;
        const double Origin = 5;
        using var hold = new ManualResetEventSlim();
        var batches = 0;
        var checks = new CwCheckReadings(Slow, Origin)
        {
            InBackground = true,
            SlowForTests = () =>
            {
                hold.Wait();
                Interlocked.Increment(ref batches);
            },
        };

        var heard = 0L;

        foreach (var wait in new[] { 30, 120, 480 })
        {
            var before = checks.Restarts;
            var pushed = 0;
            var stopping = 0;

            hold.Reset();

            while (checks.Stopped is null)
            {
                checks.Push(0);
                stopping++;
            }

            Assert.False(checks.WillAnswer(At(1000)));
            hold.Set();
            checks.CatchUpForTests();

            while (checks.Stopped is not null && pushed < 1000 * Slow)
            {
                checks.Push(0);
                pushed++;
            }

            // The sample after the whole wait is the first they hear again.
            Assert.Equal((wait * Slow) + 1, pushed);
            Assert.Equal(before + 1, checks.Restarts);

            // Nobody waits for a letter the stop or the new start may have cut, and none is judged; two seconds on, one is.
            heard += pushed + stopping;

            var now = Origin + (heard / (double)Slow);

            Assert.False(checks.WillAnswer(At(now + 1.9)));
            Assert.Null(checks.Backed(At(now + 1.9)));
            Assert.True(checks.WillAnswer(At(now + 2.1)));

            // The sample they started with is heard: with the next 999 it fills the first quarter of a second.
            var read = Volatile.Read(ref batches);

            for (var i = 0; i < (Slow / 4) - 1; i++)
            {
                checks.Push(0);
            }

            checks.CatchUpForTests();
            Assert.Equal(read + 1, Volatile.Read(ref batches));
            heard += (Slow / 4) - 1;
        }
    }

    /// <summary>
    /// A letter the new start may have cut is never judged, however long they listen after it: they could only say they do not have it, and dim it. One
    /// that began two seconds after the start, to the sample, is judged.
    /// </summary>
    [Fact]
    public void ALetterTheNewStartCutIsNeverJudged()
    {
        const int Slow = 4000;
        using var hold = new ManualResetEventSlim();
        var checks = new CwCheckReadings(Slow, 0) { InBackground = true, SlowForTests = hold.Wait };
        var heard = 0;

        void Hear()
        {
            checks.Push(0);
            heard++;
        }

        while (checks.Stopped is null)
        {
            Hear();
        }

        hold.Set();
        checks.CatchUpForTests();

        while (checks.Stopped is not null && heard < 100 * Slow)
        {
            Hear();
        }

        // The sample that started them is the last one heard.
        var first = ((heard - 1) / (double)Slow) + 2;

        Assert.True(checks.WillAnswer(At(first)));
        Assert.False(checks.WillAnswer(At(first - (1.0 / Slow))));

        for (var second = 0; second < 20; second++)
        {
            for (var i = 0; i < Slow; i++)
            {
                Hear();
            }

            checks.CatchUpForTests();
        }

        Assert.Null(checks.Backed(At(first - (1.0 / Slow))));
        Assert.False(checks.Backed(At(first)));
    }

    private static CwDeepLetter At(double seconds) => new("E", seconds, 1, seconds + 0.1, seconds - 0.1, 600);

    /// <summary>What the record says of the readings is what they say of themselves, and nought where none run.</summary>
    [Fact]
    public void TheDetectorSaysHowTheyStand()
    {
        const int Slow = 4000;
        using var on = CwRules.Choose(CwRules.CheckReadings);
        using var hold = new ManualResetEventSlim();
        var detector = new CwEnvelopeDetector(Slow);

        Assert.Equal((0, false), (detector.CheckRestarts, detector.ChecksWillStartAgain));

        detector.SetPassband(600, 500);
        detector.CheckInBackground();

        var checks = detector.Checks!;

        checks.SlowForTests = hold.Wait;

        for (var i = 0; i < 11 * Slow; i++)
        {
            checks.Push(0);
        }

        Assert.Equal((0, true), (detector.CheckRestarts, detector.ChecksWillStartAgain));
        hold.Set();
        checks.CatchUpForTests();

        for (var i = 0; i < 31 * Slow; i++)
        {
            checks.Push(0);
        }

        Assert.Equal((1, false), (detector.CheckRestarts, detector.ChecksWillStartAgain));
    }

    /// <summary>A reading that threw would throw again: it stays stopped, and says it will.</summary>
    [Fact]
    public void ReadingsThatFailedDoNotStartAgain()
    {
        const int Slow = 4000;
        var checks = new CwCheckReadings(Slow, 0) { InBackground = true, SlowForTests = () => throw new InvalidOperationException() };

        for (var i = 0; i < 100 * Slow; i++)
        {
            checks.Push(0);
            checks.CatchUpForTests();
        }

        Assert.Equal((CwDimming.Failed, 0, false), (checks.Stopped, checks.Restarts, checks.WillStartAgain));
    }

    /// <remarks>A prosign is backed where both its letters are, each at its own time, and not where either is missing.</remarks>
    [Fact]
    public void AProsignIsBackedByBothItsLetters()
    {
        var checks = new CwCheckReadings(Rate, 0);
        var audio = CallAt(Rate, "CQ BT K");

        Array.ForEach(audio, checks.Push);
        checks.Finish();

        var letters = new CwDeepReader(Rate);

        Array.ForEach(audio, letters.Push);
        letters.Finish();

        var b = letters.Committed.Single(l => l.Text == "B");
        var t = letters.Committed.Single(l => l.Text == "T");
        var break_ = b with { Text = "<BT>", Of = [("B", b.Seconds), ("T", t.Seconds)] };

        Assert.True(checks.Backed(break_));
        Assert.False(checks.Backed(break_ with { Of = [("B", b.Seconds), ("K", t.Seconds)] }));
        Assert.False(checks.Backed(break_ with { Of = [("B", b.Seconds - 1), ("T", t.Seconds)] }));
        Assert.False(checks.Backed(break_ with { Of = null }));
    }

    /// <remarks>The rules hand a joined prosign on with both its letters, so the question above can be asked of it.</remarks>
    [Fact]
    public void TheJoinKeepsBothLetters()
    {
        var rules = new CwDeepRules();

        rules.Hear(new CwDeepLetter("B", 1.0, 1, 1.2, 0.9));
        rules.Hear(new CwDeepLetter("T", 1.6, 1, 1.7, 1.5));
        rules.HearProsign("<BT>", 1.6);

        var joined = Assert.Single(rules.Take(double.PositiveInfinity, double.PositiveInfinity));

        Assert.Equal("<BT>", joined.Text);
        Assert.Equal([("B", 1.0), ("T", 1.6)], joined.Of!);
    }

    /// <remarks>
    /// **READINGS THAT FALL BEHIND COST THE DIMMING AND NEVER THE LETTERS**: held still on their own work, no letter waits more than three
    /// seconds of audio, all of them print, by the old line, and the record's reason says so.
    /// </remarks>
    [Fact]
    public void ReadingsThatFallBehindHoldNothingUp()
    {
        using var hold = new ManualResetEventSlim();
        var audio = CallAt(Rate, "CQ CQ DE W1AW W1AW K");
        var free = PrintAt(audio, on: false, null, out _);
        var held = PrintAt(audio, on: true, c => (c.InBackground, c.SlowForTests) = (true, hold.Wait), out var printer);

        hold.Set();

        Assert.Equal(free.Select(l => l.Letter.Pattern), held.Select(l => l.Letter.Pattern));
        Assert.All(held, l => Assert.Equal((CwConfidence.High, null), (l.Letter.Confidence, l.Letter.DimmedBy)));
        Assert.All(free.Zip(held), p => Assert.InRange(p.Second.PrintedAt - p.First.PrintedAt, 0, CwCheckReadings.LongestWaitSeconds + 0.02));
        Assert.Equal(held.Count, printer.LettersUnchecked);
        Assert.Equal(CwDimming.ChecksBehind, printer.Dimming);
    }

    /// <remarks>Readings that throw are given up with their own reason, and the letters still print.</remarks>
    [Fact]
    public void ReadingsThatFailHoldNothingUp()
    {
        var audio = CallAt(Rate, "CQ CQ DE W1AW W1AW K");
        var letters = PrintAt(audio, on: true, c => (c.InBackground, c.SlowForTests) = (true, () => throw new InvalidOperationException()), out var printer, keepPace: true);

        Assert.Equal("CQCQDEW1AWW1AWK", string.Concat(letters.Select(l => MorseAlphabet.Lookup(l.Letter.Pattern))));
        Assert.Equal(CwDimming.ChecksFailed, printer.Dimming);
    }

    /// <summary>
    /// On work of their own the answers are the ones they give in step, however busy the PC is: silence carries the last answers out, and not
    /// <see cref="CwCheckReadings.Finish"/>, which gives the work one second by the clock and then goes on without it. That second is what a busy PC outlasted
    /// in unit 607.
    /// </summary>
    [Fact]
    public void InTheBackgroundTheyAnswerTheSame()
    {
        var audio = WavAudio.Read(TheOwnersRecordingReadsTests.Wav("cw-2026-10-03-221851"));
        var letters = new CwDeepReader(audio.SampleRate);
        var step = new CwCheckReadings(audio.SampleRate, 0);
        var apart = new CwCheckReadings(audio.SampleRate, 0) { InBackground = true };
        var sound = audio.Samples.Concat(new float[10 * audio.SampleRate]).ToArray();

        for (var i = 0; i < sound.Length; i++)
        {
            letters.Push(sound[i]);
            step.Push(sound[i]);
            apart.Push(sound[i]);

            // Live audio comes far slower than the background work reads it, so it is let catch up each second, however long that takes.
            if (i % audio.SampleRate == 0)
            {
                apart.CatchUpForTests();
            }
        }

        apart.CatchUpForTests();

        var asked = letters.Committed.Where(l => !l.IsSpace && l.Seconds < audio.Samples.Length / (double)audio.SampleRate).ToList();

        Assert.Null(apart.Stopped);
        Assert.NotEmpty(asked);
        Assert.All(asked, l => Assert.NotNull(step.Backed(l)));
        Assert.All(asked, l => Assert.Equal(step.Backed(l), apart.Backed(l)));
    }

    /// <remarks>
    /// The live feed puts the readings on work of their own, before or after the radio says its pitch; the scan's ear runs none. The sound is not moved here,
    /// so that a low pitch stops them and a higher one builds them again.
    /// </remarks>
    [Fact]
    public void LiveListeningReadsThemApart()
    {
        using var still = CwRules.Off(CwRules.PitchMove);
        using var on = CwRules.Choose(CwRules.CheckReadings);
        using var chain = new CwChain(Rate);

        chain.Detector.SetPassband(600, 500);
        Assert.False(chain.Detector.Checks!.InBackground);

        using var feed = new CwLiveFeed(chain.Decoder, chain.Detector);

        Assert.True(chain.Detector.Checks!.InBackground);

        chain.Detector.SetPassband(440, 500);
        Assert.Null(chain.Detector.Checks);
        Assert.Equal(CwDimming.NotDeepCw, chain.Detector.DimmingInForce);

        chain.Detector.SetPassband(600, 500);
        Assert.True(chain.Detector.Checks!.InBackground);
        Assert.Equal(CwDimming.Checks, chain.Detector.DimmingInForce);
    }

    /// <remarks>
    /// **THE RECORD COUNTS THEM AND NAMES THE RULE** (§8.1): the chain's own counts, which the capture sheet and the <c>cw_listen</c> row read,
    /// hold every letter printed and every one dimmed. Before this unit they stood at nought while a net printed.
    /// </remarks>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void TheCountsAreWhatPrinted(bool on)
    {
        using var rule = on ? CwRules.Choose(CwRules.CheckReadings) : CwRules.Off(CwRules.CheckReadings);
        using var chain = new CwChain(Rate);
        var audio = WavAudio.Read(TheOwnersRecordingReadsTests.Wav("cw-2026-10-03-143951"));
        var printed = new List<CwCharacter>();

        chain.Decoder.CharacterSettled += c => printed.AddRange(c.IsWordGap ? [] : [c]);
        chain.Detector.SetPassband(500, 500);

        for (var at = 0; at + 4800 <= audio.Samples.Length; at += 4800)
        {
            chain.Process(new AudioChunk(at, Rate, audio.Samples.AsSpan(at, 4800)));
        }

        chain.Decoder.Flush();

        var shape = chain.Decoder.ShapeSide;

        Assert.NotEmpty(printed);
        Assert.Equal(printed.Count, shape.LettersPrinted);
        Assert.Equal(printed.Count(c => c.DimmedBy == CwDimming.Unbacked), shape.LettersUnbacked);
        Assert.Equal(printed.Count(c => c.DimmedBy == CwDimming.UnderHalf), shape.LettersUnderHalf);
        Assert.Equal(on, shape.LettersUnbacked > 0);
        Assert.InRange(shape.HeardSeconds, 29, 31);
        Assert.Equal(on ? CwDimming.Checks : CwDimming.ChecksOff, chain.Detector.DimmingInForce);
    }

    private static List<CwCharacter> Print(string recording, bool on, out CwDeepPrinter printer)
    {
        var audio = WavAudio.Read(TheOwnersRecordingReadsTests.Wav(recording));

        return PrintAt(audio.Samples, on, null, out printer, audio.SampleRate).Select(l => l.Letter).ToList();
    }

    /// <summary>Every letter the printer lets out, with the second of audio it was let out at.</summary>
    internal static List<(CwCharacter Letter, double PrintedAt)> PrintAt(float[] samples, bool on, Action<CwCheckReadings>? set, out CwDeepPrinter printer, int rate = Rate, bool keepPace = false, Action<double>? during = null)
    {
        using var rule = on ? CwRules.Choose(CwRules.CheckReadings) : CwRules.Off(CwRules.CheckReadings);
        var learned = new CwLearnedReader(rate);
        var letters = new List<(CwCharacter, double)>();

        printer = new CwDeepPrinter(rate, 0);

        if (printer.Checks is { } checks)
        {
            set?.Invoke(checks);
        }

        for (var i = 0; i < samples.Length; i++)
        {
            learned.Push(samples[i]);
            printer.Push(samples[i]);

            if (i % (rate / 100) == 0)
            {
                during?.Invoke(i / (double)rate);
            }

            if (keepPace && i % rate == 0)
            {
                printer.Checks!.CatchUpForTests();
            }

            if (i % (rate / 100) == 0 || i == samples.Length - 1)
            {
                letters.AddRange(printer.Take(learned, 0, i == samples.Length - 1)
                    .Where(s => s.Kind == CwSymbolKind.LetterEnd)
                    .Select(s => (s.Reading!, i / (double)rate)));
            }
        }

        return letters;
    }

    private static float[] CallAt(int rate, string text) => TheDeepReaderTests.Call(rate, text);
}
