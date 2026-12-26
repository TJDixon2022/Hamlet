using Hamlet.RadioEngine.Cw;
using Xunit;
using Printed = Hamlet.RadioEngine.Tests.Cw.TheRecordingsScoreboardTests.Printed;

namespace Hamlet.RadioEngine.Tests.Cw.Measure;

/// <summary>
/// **THE MEASURE COUNTS WHAT IT SAYS** (work instruction 610, task 3): letters sent, right, wrong, missed and invented, the percentage as right less
/// invented out of the letters sent, a doubtful letter as a range, and no figure across two kinds of sender. Nothing here reads a sound.
/// </summary>
public sealed class TheMeasureCountsTests
{
    private const double Hz = 600;

    // Letters a tenth of a second long, five to a second, from the first second on; a space in the text opens a word.
    private static List<Printed> Letters(string text, double from = 1, double pitch = Hz)
    {
        var letters = new List<Printed>();
        var space = false;

        foreach (var c in text)
        {
            if (c == ' ')
            {
                space = true;
                continue;
            }

            letters.Add(new Printed(from + (letters.Count * 0.2) + 0.1, pitch, c.ToString(), space, null, from + (letters.Count * 0.2)));
            space = false;
        }

        return letters;
    }

    private static CwKeyedStretch Key(string text, bool whole = true, string sender = "A", string kind = CwSenderKind.Hand, bool doubtful = false)
        => new(sender, kind, "a group", "a sound", CwKeyText.Parse(text, doubtful), 0, 100, null, whole, "a key");

    private static CwSenderCount Count(string printed, CwKeyedStretch key)
        => CwMeasure.Count([key], Letters(printed), (_, _, _) => true).Senders.Single();

    [Theory]
    [InlineData("PARIS", "PARIS", 5, 0, 0, 0, 1.0)]
    [InlineData("PARIS", "PAXIS", 4, 1, 0, 0, 0.8)]
    [InlineData("PARIS", "PAIS", 4, 0, 1, 0, 0.8)]
    [InlineData("PARIS", "PARXIS", 5, 0, 0, 1, 0.8)]
    [InlineData("PARIS", "PARISEE", 5, 0, 0, 2, 0.6)]
    [InlineData("PARIS", "", 0, 0, 5, 0, 0.0)]
    [InlineData("EE", "ETTTTE", 2, 0, 0, 4, -1.0)]
    public void ALineIsRightLessInventedOutOfTheLettersSent(string sent, string printed, int right, int wrong, int missed, int invented, double share)
    {
        var line = Count(printed, Key(sent));

        Assert.Equal((right, wrong, missed, invented), (line.Right, line.Wrong, line.Missed, line.Invented));
        Assert.Equal(sent.Length, line.Sent);
        Assert.Equal(line.Sent, line.Right + line.Wrong + line.Missed + line.Doubtful);
        Assert.Equal(share, line.Low, 6);
        Assert.Equal(share, line.High, 6);
    }

    [Fact]
    public void ADoubtfulLetterStaysInTheCountAndGivesARange()
    {
        var line = Count("PARIS", Key("PA{R}I{?}"));

        Assert.Equal((5, 3, 0, 0, 2), (line.Sent, line.Right, line.Wrong, line.Missed, line.Doubtful));
        Assert.Equal(1, line.DoubtfulAgreed);
        Assert.Equal(0.6, line.Low, 6);
        Assert.Equal(1.0, line.High, 6);
        Assert.Equal("60 to 100%", line.Percentage);

        // A doubtful letter nothing was printed for is doubtful still: it is neither missed nor wrong.
        var missed = Count("PAIS", Key("PA{R}IS"));

        Assert.Equal((4, 0, 0, 1), (missed.Right, missed.Wrong, missed.Missed, missed.Doubtful));
    }

    [Fact]
    public void AKeyNobodyIsSureOfIsDoubtfulLetterByLetter()
    {
        var line = Count("CQ CQ", Key("CQ CQ", doubtful: true));

        Assert.Equal((4, 0, 4, 4), (line.Sent, line.Right, line.Doubtful, line.DoubtfulAgreed));
        Assert.Equal("0 to 100%", line.Percentage);
    }

    [Fact]
    public void ASpanNobodyReadCountsNothingEitherWay()
    {
        var line = Count("CQ XYZZY DE", Key("CQ ? DE", whole: false));

        Assert.Equal((4, 4, 0, 0, 0), (line.Sent, line.Right, line.Wrong, line.Missed, line.Invented));
        Assert.Equal(1, line.Unread);
    }

    [Fact]
    public void AProsignIsOneLetter()
    {
        var line = CwMeasure.Count([Key("TU <SK>")], [.. Letters("TU"), new Printed(2, Hz, "<SK>", true, null, 1.8)], (_, _, _) => true).Senders.Single();

        Assert.Equal((3, 3, 0), (line.Sent, line.Right, line.Invented));
    }

    [Fact]
    public void SpacesAreBesideAndNotIn()
    {
        var run = Count("CQDEW1AW", Key("CQ DE W1AW"));
        var apart = Count("C Q DE W1AW", Key("CQ DE W1AW"));

        Assert.Equal(run.Low, apart.Low);
        Assert.Equal((0, 2, 0), (run.SpacesRight, run.SpacesSent, run.SpacesAdded));
        Assert.Equal((2, 2, 1), (apart.SpacesRight, apart.SpacesSent, apart.SpacesAdded));
    }

    [Fact]
    public void WhatIsPrintedWhereNobodyWasSendingIsOnItsOwnLine()
    {
        // `TTT` before the station begins and `E` after it stops; the X in the middle is among his letters and is his line's.
        var letters = Letters("TTT", 1).Concat(Letters("PAXRIS", 10)).Concat(Letters("E", 30)).ToList();
        var count = CwMeasure.Count([Key("PARIS")], letters, (l, from, _) => from is >= 9.9 and < 12 && l != "X");
        var line = count.Senders.Single();

        Assert.Equal((5, 1), (line.Right, line.Invented));
        Assert.Equal(5, count.NobodySending);
        Assert.Equal(1, count.NobodySendingInALine);
    }

    [Fact]
    public void AKeyThatIsOnlyAPartLeavesWhatIsPrintedOutsideItUnscored()
    {
        var part = CwMeasure.Count([Key("PARIS", whole: false)], Letters("ABPARISCD"), (_, _, _) => true);

        Assert.Equal((5, 0), (part.Senders.Single().Right, part.Senders.Single().Invented));
        Assert.Equal(4, part.OutsideTheKeys);
        Assert.Equal(4, Count("ABPARISCD", Key("PARIS")).Invented);
    }

    [Fact]
    public void TwoSendersAtTwoPitchesEachGetTheirOwnLetters()
    {
        var low = Key("PARIS", whole: false) with { PitchHz = 500 };
        var high = Key("KEN", whole: false, sender: "B") with { PitchHz = 600 };
        var count = CwMeasure.Count([low, high], [.. Letters("PARIS", 1, 505), .. Letters("KEN", 1.05, 595), .. Letters("Q", 3, 900)], (_, _, _) => true);

        Assert.Equal([5, 3], count.Senders.Select(s => s.Right));
        Assert.Equal(1, count.OutsideTheKeys);
    }

    [Fact]
    public void NoFigureJoinsTwoKinds()
    {
        var a = Count("PARIS", Key("PARIS", sender: "A"));
        var b = Count("PAXIS", Key("PARIS", sender: "B"));
        var c = Count("PARIS", Key("PARIS", sender: "C", kind: CwSenderKind.Computer));
        var table = CwMeasure.Subtotals([a, b, c]);

        Assert.Equal([CwSenderKind.Computer, CwSenderKind.Hand], table.Select(t => t.Kind));
        Assert.Equal([5, 10], table.Select(t => t.Sent));
        Assert.Equal(0.9, table[1].Low, 6);
        Assert.Throws<ArgumentException>(() => CwMeasure.Sum("all", [a, c]));
        Assert.Throws<ArgumentException>(() => Key("PARIS", kind: "machine"));
    }

    [Fact]
    public void ASendersStretchesAreOneLine()
    {
        var first = Key("PARIS", whole: false) with { To = 5 };
        var second = Key("KEN", whole: false) with { From = 10 };
        var line = CwMeasure.Count([first, second], [.. Letters("PARIS"), .. Letters("KXN", 11)], (_, _, _) => true).Senders.Single();

        Assert.Equal((8, 7, 1), (line.Sent, line.Right, line.Wrong));
    }

    /// <remarks>
    /// The boards' "right" is the letters of the key less every edit, so an added letter has already come off it: it is the measure's right less its
    /// invented wherever nothing was printed at the ends.
    /// </remarks>
    [Theory]
    [InlineData("CQ DE W1AW", "CQ DE W1AW")]
    [InlineData("CQ DE W1AW", "CQ E W1TAW")]
    [InlineData("CQ DE W1AW", "C Q DDEE W1AW")]
    [InlineData("GM KEN NICE TO MEET U", "GMKEN NCE TO MMEET V")]
    public void ItIsTheBoardsScorer(string sent, string printed)
    {
        var line = Count(printed, Key(sent, whole: false));
        var spaces = TheRecordingsScoreboardTests.SpacesOf(printed, sent);

        Assert.Equal(TheRecordingsScoreboardTests.Right(printed, sent), line.Right - line.Invented);
        Assert.Equal(TheRecordingsScoreboardTests.WrongAt(printed, sent).Count, line.Wrong + line.Invented);
        Assert.Equal((spaces.Right, spaces.OfReference, spaces.Added), (line.SpacesRight, line.SpacesSent, line.SpacesAdded));
    }

    [Fact]
    public void TheReaderAndTheMoveAreChosen()
    {
        Assert.Equal((true, true, false), Rules(CwPrinting.DeepCw, false));
        Assert.Equal((true, true, true), Rules(CwPrinting.DeepCw, true));
        Assert.Equal((false, true, false), Rules(CwPrinting.Learned, false));
        Assert.Equal((false, false, false), Rules(CwPrinting.Sequence, false));

        // And they are put back: the move ships off.
        Assert.False(CwRules.On(CwRules.PitchMove));
        Assert.True(CwRules.On(CwRules.DeepCw));

        static (bool, bool, bool) Rules(CwPrinting reader, bool moved)
        {
            using var _ = CwMeasure.Choose(new CwSetting(reader, moved));

            return (CwRules.On(CwRules.DeepCw), CwRules.On(CwRules.LearnedReader), CwRules.On(CwRules.PitchMove));
        }
    }
}
