using System.Globalization;
using Hamlet.RadioEngine.Audio;
using Hamlet.RadioEngine.Cw;
using Xunit;
using Xunit.Abstractions;

namespace Hamlet.RadioEngine.Tests.Cw;

/// <summary>
/// **THE REFERENCES AGAINST THE SOUND** (work instruction 605, task 4): every letter DeepCW prints on a medium-or-better hand stretch that its
/// reference lacks or contradicts, with the marks and gaps the sound holds there. The reader says only where to look and at what pitch; the
/// marks are the tone's own level against a line halfway between its key-up and key-down levels. The table read from this is
/// <c>docs\unit605-references.md</c>.
/// </summary>
public sealed class TheReferencesAgainstTheSoundTraces(ITestOutputHelper output)
{
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    [Fact]
    public void EveryDisputedLetter()
    {
        var board = TheRecordingsScoreboardTests.Score(limits: false);
        var disputed = 0;

        foreach (var s in board.Stretches.Where(s => s.Stretch.Confidence >= TheRecordingsScoreboardTests.Confidence.Medium && s.Stretch.Recording != "cw-2026-10-06-212015"))
        {
            var audio = WavAudio.Read(TheOwnersRecordingReadsTests.Wav(s.Stretch.Recording));
            var letters = s.Letters!;
            var ours = Enumerable.Range(0, letters.Count).Where(i => s.Marks![i] != TheRecordingsScoreboardTests.LetterMark.Right).ToList();

            output.WriteLine(string.Create(Inv, $"== {s.Stretch.Recording} {s.Stretch.From:0.#}-{s.Stretch.To:0.#} s: `{s.Stretch.Reference}`"));
            output.WriteLine("   " + string.Join(" ", letters.Select((l, i) => string.Create(Inv, $"{l.Text}@{l.From:0.00}{Mark(s.Marks![i])}"))));

            // Neighbors within a second and a half are one passage, read once.
            for (var i = 0; i < ours.Count;)
            {
                var last = i;

                while (last + 1 < ours.Count && letters[ours[last + 1]].From - letters[ours[last]].Seconds < 1.5)
                {
                    last++;
                }

                var mine = letters.Skip(ours[i]).Take(ours[last] - ours[i] + 1).ToList();

                disputed += last - i + 1;
                output.WriteLine($"  `{string.Concat(mine.Select(l => l.Text))}`");
                output.WriteLine("    " + Sound(audio, mine.Average(l => l.PitchHz), mine[0].From - 1.2, mine[^1].Seconds + 1.0));
                i = last + 1;
            }
        }

        output.WriteLine($"DISPUTED {disputed} letters");
    }

    // The six references work instruction 606 took from the table, each with what the board marked against before.
    private static readonly Dictionary<string, string> Before = new(StringComparer.Ordinal)
    {
        ["WX IN NETAGIT IAN TEMP E"] = "WX IN NETAGIT IUN TEMP E",
        ["YRHEE MY SCOET T MASTER"] = "YRHEE MY SCOUT MASTER",
        ["E E LAND ON 40M TONITE . EURO EE HARD TOO"] = "E E DAND ON 40M TONITE . EUR EE HARD TOO",
        ["ET ON 40M S THESE DAYS . TNX FER ANOTHER FT"] = "ET ON 40T S THESE DAYS . TNX FER ANOTHER FT",
        ["RR UR 55N 55N VA VA BK BK T"] = "55N 55N VA VA BK BK",
        ["R 55N 55N VA VA BK BK TU RON VA ES 72 KM3STU EE"] = "R 55N 55N VA VA BK BK TU RON VA ES 72 KM3STU",
    };

    /// <summary>
    /// The same printed letters marked against the six references as they were and as they are, so what the correction is worth is never read as
    /// better reading (work instruction 606).
    /// </summary>
    [Fact]
    public void TheBoardBeforeAndAfterTheSix()
    {
        var board = TheRecordingsScoreboardTests.Score(limits: false);
        var counted = board.Stretches.Where(s => s.Stretch.Confidence >= TheRecordingsScoreboardTests.Confidence.Medium).ToList();
        var taken = 0;

        (int Right, int Of, int Wrong, int Spaces, int SpacesOf, int Added) Sum(bool before)
        {
            var sum = (0, 0, 0, 0, 0, 0);

            foreach (var s in counted)
            {
                var reference = before && Before.TryGetValue(s.Stretch.Reference, out var older) ? older : s.Stretch.Reference;
                var invented = board.InventedBy[s.Stretch.Recording];
                var spaces = TheRecordingsScoreboardTests.SpacesOf(s.PrintedText, reference);

                taken += reference != s.Stretch.Reference ? 1 : 0;
                sum = (sum.Item1 + TheRecordingsScoreboardTests.Right(s.PrintedText, reference),
                    sum.Item2 + TheRecordingsScoreboardTests.Letters(reference).Length,
                    sum.Item3 + TheRecordingsScoreboardTests.WrongAt(s.PrintedText, reference).Count(i => i < s.Letters!.Count && !invented.Contains(s.Letters[i])),
                    sum.Item4 + spaces.Right, sum.Item5 + spaces.Right + spaces.Missing, sum.Item6 + spaces.Added);
            }

            return sum;
        }

        foreach (var before in new[] { true, false })
        {
            var b = Sum(before);

            output.WriteLine($"{(before ? "AS THEY WERE" : "AS THEY ARE")}: score {b.Right - b.Wrong - board.Invented}, {b.Right} of {b.Of} right, {b.Wrong} wrong, {board.Invented} invented; spaces {b.Spaces} of {b.SpacesOf}, {b.Added} added");
        }

        Assert.Equal(Before.Count, taken);
    }

    private static string Mark(TheRecordingsScoreboardTests.LetterMark mark) => mark switch
    {
        TheRecordingsScoreboardTests.LetterMark.Wrong => "~",
        TheRecordingsScoreboardTests.LetterMark.Added => "+",
        TheRecordingsScoreboardTests.LetterMark.Free => "*",
        _ => string.Empty,
    };

    /// <summary>
    /// The tone's level at one pitch every 5 ms, through a 40 ms Hann window, as marks and gaps in milliseconds: <c>+</c> key down, <c>-</c> key
    /// up, each mark with the second it starts and how far its loudest hop stands over the line, in dB.
    /// </summary>
    internal static string Sound(MonoAudio audio, double pitch, double from, double to)
    {
        var half = (int)(0.02 * audio.SampleRate);
        var levels = new List<(double At, double Db)>();

        for (var s = Math.Max(0, from); s < Math.Min(audio.Samples.Length / (double)audio.SampleRate, to); s += 0.005)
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
        var (up, down) = (sorted[sorted.Count / 10], sorted[sorted.Count * 9 / 10]);
        var line = (up + down) / 2;
        var runs = new List<(bool Down, double From, int Hops, double Peak)>();

        foreach (var (s, db) in levels)
        {
            if (runs.Count > 0 && runs[^1].Down == (db > line))
            {
                runs[^1] = runs[^1] with { Hops = runs[^1].Hops + 1, Peak = Math.Max(runs[^1].Peak, db) };
            }
            else
            {
                runs.Add((db > line, s, 1, db));
            }
        }

        return string.Create(Inv, $"{pitch:0} Hz, {down - up:0} dB: ")
            + string.Join(" ", runs.Select(r => r.Down ? string.Create(Inv, $"+{r.Hops * 5}@{r.From:0.00}({r.Peak - line:0})") : $"-{r.Hops * 5}"));
    }
}
