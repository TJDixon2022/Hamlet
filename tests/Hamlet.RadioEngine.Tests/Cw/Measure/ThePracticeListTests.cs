using Xunit;

namespace Hamlet.RadioEngine.Tests.Cw.Measure;

/// <summary>**PRACTICE IS EVERY RECORDING USED SO FAR** (work instruction 610, task 4), and its keys are the boards' own.</summary>
public sealed class ThePracticeListTests
{
    [Fact]
    public void TheListInTheTreeIsWhatTheTreeHolds()
    {
        var list = File.ReadAllText(Path.Combine(CwFixtures.Folder, "PRACTICE.md")).ReplaceLineEndings("\n");

        Assert.Equal(CwPractice.Document(), list);
        Assert.Contains("2026-12-25 20:26:37", list, StringComparison.Ordinal);
        Assert.Contains("2026-12-25 20:29:57", list, StringComparison.Ordinal);
    }

    [Fact]
    public void EveryKeyOfTheBoardsIsScored()
    {
        var sounds = CwPractice.OffAir();
        var keys = sounds.SelectMany(s => s.Keys).ToList();

        Assert.Equal(sounds.Count, sounds.Select(s => s.Name).Distinct().Count());
        Assert.Equal(7, CwPractice.August().Count);
        Assert.All(sounds.Where(s => !s.Name.Contains('/', StringComparison.Ordinal) && s.Name.Contains("2026-08", StringComparison.Ordinal)), s => Assert.True(s.Audio().Samples.Length > 0));

        // As many letters as the boards count, and the low-confidence ones, which are doubtful here to a letter.
        var board = TheRecordingsScoreboardTests.Stretches.ToList();

        Assert.Equal(
            board.Sum(s => TheRecordingsScoreboardTests.Letters(s.Reference).Length) + TheW1awTableTests.Stretches.Sum(s => TheRecordingsScoreboardTests.Letters(s.Reference).Length),
            keys.Where(k => k.KeyFrom.StartsWith("the ", StringComparison.Ordinal)).Sum(k => k.Text.Letters.Length));
        Assert.All(keys.Where(k => k.KeyFrom.EndsWith("low", StringComparison.Ordinal)), k => Assert.DoesNotContain(false, k.Text.Doubtful));
        Assert.Equal([76, 144], keys.Where(k => k.KeyFrom == "a draft").Select(k => k.Text.Letters.Length));
    }

    /// <remarks>Marking a letter doubtful changes no reference: without the marks each is the board's, letter for letter.</remarks>
    [Fact]
    public void ADoubtfulLetterChangesNoReference()
    {
        Assert.Equal(4, CwPractice.CannotTell.Count);

        foreach (var ((recording, pitch), marked) in CwPractice.CannotTell)
        {
            Assert.Equal(TheRecordingsScoreboardTests.Stretches.Single(s => s.Recording == recording && s.PitchHz == pitch).Reference, CwKeyText.Plain(marked));
            Assert.Single(CwKeyText.Parse(marked).Doubtful, d => d);
        }
    }

    [Fact]
    public void AMadeFixtureKnowsAllThatWasSent()
    {
        var made = CwPractice.Fixtures();
        var two = made.Single(s => s.Name == "two-station");

        Assert.Equal(6 + 21 + 12, made.Count);
        Assert.All(made.SelectMany(s => s.Keys), k => Assert.True(k.Whole && k.Text.Letters.Length > 0));
        Assert.Equal([(double?)615, 730], two.Keys.Select(k => k.PitchHz));
        Assert.Equal(96 + 48, CwPractice.Banks().Count);
    }

    [Fact]
    public void AKeyFileIsRead()
    {
        const string key = """
            # a key made for this test
            sender   first
            kind     hand
            cwpitch  550
            filter   250
            pitch    540
            from     2
            to       30
            text     CQ {D}E ? TE{?}T

            sender   second
            text     {E}E
            """;
        var (keys, pitch, width) = CwKeyFolder.Parse("a sound", key);

        Assert.Equal((550.0, 250.0), (pitch, width));
        Assert.Equal((CwSenderKind.Hand, 540.0, 2.0, 30.0, 8), (keys[0].Kind, keys[0].PitchHz!.Value, keys[0].From, keys[0].To, keys[0].Text.Letters.Length));
        Assert.Equal(2, keys[0].Text.Doubtful.Count(d => d));
        Assert.Equal(CwSenderKind.Unknown, keys[1].Kind);

        // Somebody listened: the second is an S, the third nothing at all; two did not agree on the first.
        var heard = CwKeyFolder.Parse("a sound", key, "1 D\n1 B\n2 s\n2 S\n3 -\n").Keys;

        Assert.Equal([true, false], [heard[0].Text.Doubtful[2], heard[0].Text.Doubtful[6]]);
        Assert.Equal('S', heard[0].Text.Letters[6]);
        Assert.Equal(("E", false), (heard[1].Text.Letters, heard[1].Text.Doubtful[0]));
    }
}
