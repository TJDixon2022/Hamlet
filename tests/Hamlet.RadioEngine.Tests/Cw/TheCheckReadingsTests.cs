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
        var letters = PrintAt(audio, on: true, c => (c.InBackground, c.SlowForTests) = (true, () => throw new InvalidOperationException()), out var printer);

        Assert.Equal("CQCQDEW1AWW1AWK", string.Concat(letters.Select(l => MorseAlphabet.Lookup(l.Letter.Pattern))));
        Assert.Equal(CwDimming.ChecksFailed, printer.Dimming);
    }

    /// <remarks>On work of their own the answers are the ones they give in step.</remarks>
    [Fact]
    public void InTheBackgroundTheyAnswerTheSame()
    {
        var audio = WavAudio.Read(TheOwnersRecordingReadsTests.Wav("cw-2026-10-03-221851"));
        var letters = new CwDeepReader(audio.SampleRate);
        var step = new CwCheckReadings(audio.SampleRate, 0);
        var apart = new CwCheckReadings(audio.SampleRate, 0) { InBackground = true };

        for (var i = 0; i < audio.Samples.Length; i++)
        {
            letters.Push(audio.Samples[i]);
            step.Push(audio.Samples[i]);
            apart.Push(audio.Samples[i]);

            // About as fast as the background work can read, as live audio comes far slower than it.
            if (i % audio.SampleRate == 0)
            {
                Thread.Sleep(400);
            }
        }

        letters.Finish();
        step.Finish();
        apart.Finish();

        Assert.Null(apart.Stopped);
        Assert.All(letters.Committed.Where(l => !l.IsSpace), l => Assert.Equal(step.Backed(l), apart.Backed(l)));
    }

    /// <remarks>The live feed puts the readings on work of their own, before or after the radio says its pitch; the scan's ear runs none.</remarks>
    [Fact]
    public void LiveListeningReadsThemApart()
    {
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
    internal static List<(CwCharacter Letter, double PrintedAt)> PrintAt(float[] samples, bool on, Action<CwCheckReadings>? set, out CwDeepPrinter printer, int rate = Rate)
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
