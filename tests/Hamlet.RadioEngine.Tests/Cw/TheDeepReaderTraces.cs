using System.Diagnostics;
using System.Globalization;
using System.Text;
using Hamlet.RadioEngine.Audio;
using Hamlet.RadioEngine.Cw;
using Xunit;
using Xunit.Abstractions;

namespace Hamlet.RadioEngine.Tests.Cw;

/// <summary>
/// **UNIT 604'S QUICK MEASURE**: DeepCW against its reference's texts, on the boards, and what it costs. Each asserts nothing and none is on a line.
/// </summary>
[Trait("Category", "Survey")]
public sealed class TheDeepReaderTraces(ITestOutputHelper output)
{
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    private static List<string[]> Expected()
        => File.ReadAllLines(Path.Combine(CwFixtures.Folder, "..", "deepcw", "deepcw-expected.csv")).Skip(1).Where(l => l.Length > 0).Select(Cells).ToList();

    private static string[] Cells(string line)
    {
        var cells = new List<StringBuilder> { new() };
        var quoted = false;

        foreach (var c in line)
        {
            if (c == '"')
            {
                quoted = !quoted;
            }
            else if (c == ',' && !quoted)
            {
                cells.Add(new StringBuilder());
            }
            else
            {
                cells[^1].Append(c);
            }
        }

        return cells.Select(c => c.ToString()).ToArray();
    }

    private static string Printed(string recording)
    {
        var (pitch, width) = TheRecordingsScoreboardTests.RadioState(recording);
        var audio = WavAudio.Read(TheOwnersRecordingReadsTests.Wav(recording));

        return TheRecordingsScoreboardTests.ReadLive(audio.Samples, audio.SampleRate, pitch, width).Text;
    }

    private void Compare(Func<string, bool> which)
    {
        using var on = CwRules.Choose(CwRules.DeepCw);
        var rules = CwRules.Current;
        var rows = new System.Collections.Concurrent.ConcurrentDictionary<string, string>();
        var expected = Expected().Where(e => which(e[0])).ToList();

        Parallel.ForEach(expected, new ParallelOptions { MaxDegreeOfParallelism = 8 }, e =>
        {
            using var here = CwRules.Use(rules);

            rows[e[0]] = Printed(e[0]);
        });

        foreach (var e in expected)
        {
            var have = rows[e[0]];

            output.WriteLine(have == e[2] ? $"{e[0]}: the same, {have.Length} characters" : $"{e[0]}: DIFFERS{Environment.NewLine}  engine    `{have}`{Environment.NewLine}  reference `{e[2]}`");
        }
    }

    /// <remarks>The seventeen short recordings against the reference's text.</remarks>
    [Fact]
    public void TheExpectedShort() => Compare(r => !r.StartsWith("w1aw", StringComparison.Ordinal));

    /// <remarks>W1AW's four pieces against the reference's text.</remarks>
    [Fact]
    public void TheExpectedW1aw() => Compare(r => r.StartsWith("w1aw", StringComparison.Ordinal));

    /// <remarks>The twelve-plus-three by stretch, the first recording, the silences and the noise, with the reader now shipped or DeepCW chosen.</remarks>
    [Fact]
    public void TheBoard()
    {
        using var on = CwRules.Choose(CwRules.DeepCw);
        var board = TheRecordingsScoreboardTests.Score(limits: false);

        foreach (var s in board.Stretches)
        {
            output.WriteLine(string.Create(Inv, $"{s.Stretch.Recording} {s.Stretch.From:0.#}-{s.Stretch.To:0.#} s @{s.Stretch.PitchHz:0} ({s.Stretch.Confidence}): {s.Right} of {s.ReferenceLetters}, {s.Wrong} wrong, {s.Invented} invented, spaces {s.Spaces.Right} of {s.Spaces.OfReference} +{s.Spaces.Added} `{s.PrintedText}` against `{s.Stretch.Reference}`"));
        }

        foreach (var (recording, letters) in board.Unassigned)
        {
            output.WriteLine($"in no stretch, {recording}: `{letters}`");
        }

        output.WriteLine(string.Create(Inv, $"TWELVE {board.Score}: {board.Total} of {board.OutOf}, {board.Wrong} wrong, {board.Invented} invented; spaces {board.SpacesRight} of {board.SpacesOutOf}, {board.SpacesAdded} added; first `{board.FirstReads}`; silences {board.SilencePrints.Count}"));

        foreach (var (recording, quiet, l) in board.SilencePrints)
        {
            output.WriteLine(string.Create(Inv, $"  silence {recording} {quiet.From:0.0}-{quiet.To:0.0}: `{l.Text}` {l.From:0.00}-{l.Seconds:0.00} s, {l.PitchHz:0} Hz, {l.Probability:0.000}"));
        }

        foreach (var (recording, letters) in board.InventedBy.Where(i => i.Value.Count > 0))
        {
            output.WriteLine($"  invented {recording}: " + string.Join(", ", letters.Select(l => string.Create(Inv, $"`{l.Text}` {l.From:0.00}-{l.Seconds:0.00} s {l.PitchHz:0} Hz"))));
        }

        foreach (var n in board.Noise)
        {
            output.WriteLine($"  {n.What}: `{n.Reads}`");
        }
    }

    /// <remarks>W1AW's four pieces on their own table.</remarks>
    [Fact]
    public void TheW1aw()
    {
        using var on = CwRules.Choose(CwRules.DeepCw);
        var w1aw = TheW1awTableTests.Score();

        output.WriteLine(string.Create(Inv, $"W1AW {w1aw.Score}: {w1aw.Right} of {w1aw.OutOf}, {w1aw.Wrong} wrong, {w1aw.Invented} invented"));

        foreach (var s in w1aw.Stretches.Where(s => s.Right < s.ReferenceLetters || s.Wrong > 0))
        {
            output.WriteLine(string.Create(Inv, $"  {s.Stretch.Recording} {s.Stretch.From:0.#}-{s.Stretch.To:0.#}: {s.Right} of {s.ReferenceLetters}, {s.Wrong} wrong; spaces {s.Spaces.Right} of {s.Spaces.OfReference} +{s.Spaces.Added}"));
        }
    }

    /// <remarks>One thread's own time for a second of audio: the learned reader alone, and both together.</remarks>
    [Fact]
    public void TheCost()
    {
        var audio = WavAudio.Read(TheOwnersRecordingReadsTests.Wav("cw-2026-10-08-121414"));
        var seconds = audio.Samples.Length / (double)audio.SampleRate;

        double Time(bool deep)
        {
            var learned = new CwLearnedReader(audio.SampleRate);
            var printer = new CwDeepPrinter(audio.SampleRate, 0);
            var clock = Stopwatch.StartNew();

            foreach (var sample in audio.Samples)
            {
                learned.Push(sample);

                if (deep)
                {
                    printer.Push(sample);
                }
            }

            _ = deep ? printer.Take(learned, 0, true) : learned.Take(true);

            return clock.Elapsed.TotalSeconds / seconds;
        }

        Time(true);

        for (var i = 0; i < 3; i++)
        {
            output.WriteLine(string.Create(Inv, $"COST a second of audio: the learned reader alone {Time(false):0.0000} s, both {Time(true):0.0000} s"));
        }
    }

    /// <remarks>
    /// Where DeepCW and a reference part, what the sound itself holds, with no reader in it: the tone's level at the letters' own pitch every 5 ms,
    /// cut halfway in decibels between its key-up and key-down levels, as marks and gaps in milliseconds beside DeepCW's letters.
    /// </remarks>
    [Theory]
    [InlineData("cw-2026-10-03-221745", "HARD")]
    [InlineData("w1aw-2026-10-07/piece-01", "K9OM")]
    [InlineData("w1aw-2026-10-07/piece-02", "K9OM")]
    [InlineData("w1aw-2026-10-07/piece-03", "K9OM")]
    [InlineData("w1aw-2026-10-07/piece-04", "K9OM")]
    [InlineData("w1aw-2026-10-07/piece-04", "MICROWAVE")]
    public void TheSoundUnderAWord(string recording, string word)
    {
        var audio = WavAudio.Read(TheOwnersRecordingReadsTests.Wav(recording));
        var reader = new CwDeepReader(audio.SampleRate);

        Array.ForEach(audio.Samples, reader.Push);
        reader.Finish();

        var letters = reader.Committed.Where(l => !l.IsSpace).ToList();
        var text = string.Concat(letters.Select(l => l.Text));

        for (var at = text.IndexOf(word, StringComparison.Ordinal); at >= 0; at = text.IndexOf(word, at + 1, StringComparison.Ordinal))
        {
            var mine = letters.Skip(at).Take(word.Length).ToList();
            var pitch = mine.Select(l => l.PitchHz).Order().ElementAt(mine.Count / 2);
            var from = Math.Max(0, mine[0].Seconds - 1);
            var to = Math.Min(audio.Samples.Length / (double)audio.SampleRate, mine[^1].Seconds + 0.4);
            var half = (int)(0.008 * audio.SampleRate);
            var levels = new List<(double At, double Db)>();

            for (var s = from; s < to; s += 0.005)
            {
                var middle = (int)(s * audio.SampleRate);
                var (re, im) = (0.0, 0.0);

                for (var i = Math.Max(0, middle - half); i < Math.Min(audio.Samples.Length, middle + half); i++)
                {
                    var angle = 2 * Math.PI * pitch * i / audio.SampleRate;
                    var weight = 0.5 + (0.5 * Math.Cos(Math.PI * (i - middle) / half));

                    re += weight * audio.Samples[i] * Math.Cos(angle);
                    im += weight * audio.Samples[i] * Math.Sin(angle);
                }

                levels.Add((s, 10 * Math.Log10((re * re) + (im * im) + 1e-12)));
            }

            var sorted = levels.Select(l => l.Db).Order().ToList();
            var line = (sorted[sorted.Count / 10] + sorted[sorted.Count * 9 / 10]) / 2;
            var runs = new List<(bool Down, double From, int Hops)>();

            foreach (var (s, db) in levels)
            {
                if (runs.Count > 0 && runs[^1].Down == (db > line))
                {
                    runs[^1] = runs[^1] with { Hops = runs[^1].Hops + 1 };
                }
                else
                {
                    runs.Add((db > line, s, 1));
                }
            }

            output.WriteLine(string.Create(Inv, $"{recording} `{word}` at {pitch:0} Hz, {sorted[sorted.Count * 9 / 10] - sorted[sorted.Count / 10]:0} dB between key-up and key-down: ") + string.Join(" ", mine.Select(l => string.Create(Inv, $"{l.Text}@{l.Seconds:0.00}({l.Probability:0.00})"))));
            output.WriteLine("  sound: " + string.Join(" ", runs.Select(r => string.Create(Inv, $"{(r.Down ? "+" : "-")}{r.Hops * 5}"))) + string.Create(Inv, $", from {from:0.00} s"));
        }

        output.WriteLine($"{recording}: {word} looked for in {letters.Count} letters");
    }

    /// <remarks>
    /// Work instruction 605: what waiting for the check readings adds to a letter, in seconds of audio, over the hands and one minute of W1AW;
    /// and one thread's own time for a second of audio with everything running in step.
    /// </remarks>
    [Fact]
    public void TheWaitAndTheCostOfTheChecks()
    {
        var waits = new List<double>();
        var asked = 0L;

        foreach (var recording in new[] { "cw-2026-10-02-200157", "cw-2026-10-03-143951", "cw-2026-10-03-221745", "cw-2026-10-08-121414" })
        {
            var audio = WavAudio.Read(TheOwnersRecordingReadsTests.Wav(recording));
            var clock = Stopwatch.StartNew();
            var off = TheCheckReadingsTests.PrintAt(audio.Samples, false, null, out _, audio.SampleRate);
            var alone = clock.Elapsed.TotalSeconds;

            clock.Restart();

            var on = TheCheckReadingsTests.PrintAt(audio.Samples, true, null, out var printer, audio.SampleRate);
            var all = clock.Elapsed.TotalSeconds;
            var seconds = audio.Samples.Length / (double)audio.SampleRate;

            asked += printer.LettersUnchecked;

            // The last letters come out together at the end of the recording and waited for nothing.
            waits.AddRange(off.Zip(on).Where(p => p.First.PrintedAt < seconds - 5).Select(p => p.Second.PrintedAt - p.First.PrintedAt));
            output.WriteLine(string.Create(Inv, $"{recording}: {on.Count} letters, {on.Count(l => l.Letter.Confidence == CwConfidence.Low)} dimmed; COST a second of audio {alone / seconds:0.000} s without, {all / seconds:0.000} s with"));
        }

        waits.Sort();
        output.WriteLine(string.Create(Inv, $"WAIT added over {waits.Count} letters: middle {waits[waits.Count / 2]:0.00} s, mean {waits.Average():0.00} s, nine in ten under {waits[waits.Count * 9 / 10]:0.00} s, longest {waits[^1]:0.00} s; printed without an answer {asked}"));
    }

    // What a stretch printed with its dimmed letters in brackets, and how many right and wrong ones they are by the board's own alignment.
    private static (string Text, int Right, int Wrong) Dimmed(IReadOnlyList<TheRecordingsScoreboardTests.Printed> letters, Func<int, bool?> right)
        => (string.Concat(letters.Select((l, i) => (l.SpaceBefore && i > 0 ? " " : string.Empty) + (l.Dimmed ? $"[{l.Text}]" : l.Text))),
            letters.Where((l, i) => l.Dimmed && right(i) == true).Count(),
            letters.Where((l, i) => l.Dimmed && right(i) == false).Count());

    private static bool? IsRight(TheRecordingsScoreboardTests.LetterMark mark) => mark switch
    {
        TheRecordingsScoreboardTests.LetterMark.Right => true,
        TheRecordingsScoreboardTests.LetterMark.Wrong or TheRecordingsScoreboardTests.LetterMark.Added => false,
        _ => null,
    };

    private (int Right, int Wrong) Show(TheRecordingsScoreboardTests.Scored s)
    {
        var (text, right, wrong) = Dimmed(s.Letters!, i => IsRight(s.Marks![i]));

        output.WriteLine(string.Create(Inv, $"{s.Stretch.Recording} {s.Stretch.From:0.#}-{s.Stretch.To:0.#} s ({s.Stretch.Confidence}), {right} right and {wrong} wrong dimmed: `{text}` against `{s.Stretch.Reference}`"));

        return (right, wrong);
    }

    /// <remarks>Work instruction 605: the letters dimmed on the twelve-plus-three, right and wrong by the board, every stretch as it prints.</remarks>
    [Fact]
    public void TheDimmedLetters()
    {
        var board = TheRecordingsScoreboardTests.Score(limits: false);
        var counted = board.Stretches.Select(s => (s, Show(s))).Where(s => s.s.Stretch.Confidence >= TheRecordingsScoreboardTests.Confidence.Medium).ToList();

        output.WriteLine($"TWELVE {board.Score}, {board.Wrong} wrong, {board.Invented} invented; DIMMED {counted.Sum(c => c.Item2.Right)} right, {counted.Sum(c => c.Item2.Wrong)} wrong; of {board.SilencePrints.Count} in silences {board.SilencePrints.Count(p => p.Letter.Dimmed)} dimmed");
    }

    /// <remarks>Work instruction 605: the same on Ken and Bryan, by the survey's draft truth.</remarks>
    [Fact]
    public void TheDimmedHands()
    {
        var hands = WavAudio.Read(TheOwnersRecordingReadsTests.Wav(CwWildHands.Recording));
        var (pitch, width) = TheRecordingsScoreboardTests.RadioState(CwWildHands.Recording);
        var (letters, _) = CwWildHands.Read(hands.Samples, hands.SampleRate, pitch, width, []);
        var map = TheKeyingMapTests.Read(CwWildHands.Recording, hands.Samples, hands.SampleRate);

        foreach (var s in CwWildHands.Truths().Select(t => CwWildHands.ScoreOf(t, letters, map)))
        {
            var judged = new bool?[s.Letters.Count];

            for (var d = 0; d < s.Kinds.Count; d++)
            {
                judged[s.Of[d]] = s.Kinds[d] switch
                {
                    CwWildHands.LetterIs.Same => true,
                    CwWildHands.LetterIs.Wrong or CwWildHands.LetterIs.Added => false,
                    _ => null,
                };
            }

            var (text, right, wrong) = Dimmed(s.Letters, i => judged[i]);

            output.WriteLine(string.Create(Inv, $"{s.Truth.Name} {s.Right} of {s.OutOf}, {s.Wrong} wrong, {s.Invented} invented; DIMMED {right} right, {wrong} wrong: `{text}`"));
        }
    }

    /// <remarks>Work instruction 605: the same on W1AW, only the stretches with a letter dimmed or not right.</remarks>
    [Fact]
    public void TheDimmedLettersOnW1aw()
    {
        var w1aw = TheW1awTableTests.Score();
        var counted = w1aw.Stretches.Where(s => s.Letters!.Any(l => l.Dimmed) || s.Wrong > 0).Select(Show).ToList();

        output.WriteLine($"W1AW {w1aw.Score}: {w1aw.Right} of {w1aw.OutOf}, {w1aw.Wrong} wrong, {w1aw.Invented} invented; DIMMED {counted.Sum(c => c.Right)} right, {counted.Sum(c => c.Wrong)} wrong");
    }

    /// <remarks>Work instruction 605: every board recording and Ken and Bryan's prints the same text with the check readings on as off.</remarks>
    [Theory]
    [InlineData("cw-2026-10-0")]
    [InlineData("cw-2026-10-19")]
    [InlineData("w1aw-2026-10-07")]
    public void NothingPrintedMoves(string start)
    {
        var folder = Path.GetDirectoryName(TheOwnersRecordingReadsTests.Wav("cw-2026-10-02-200157"))!;
        var names = Directory.GetFiles(folder, "*.wav", SearchOption.AllDirectories)
            .Select(f => Path.GetRelativePath(folder, f).Replace('\\', '/')[..^4]).Where(n => n.StartsWith(start, StringComparison.Ordinal)).Order(StringComparer.Ordinal).ToList();

        Assert.NotEmpty(names);
        Parallel.ForEach(names, new ParallelOptions { MaxDegreeOfParallelism = 4 }, name =>
        {
            string on, off;

            using (CwRules.Off(CwRules.CheckReadings))
            {
                off = Printed(name);
            }

            using (CwRules.Choose(CwRules.CheckReadings))
            {
                on = Printed(name);
            }

            Assert.Equal(off, on);
        });

        output.WriteLine($"{names.Count} recordings the same, letter and space: {string.Join(", ", names)}");
    }
}
