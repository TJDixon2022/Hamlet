using Hamlet.RadioEngine.Capture;
using Xunit;

namespace Hamlet.RadioEngine.Tests.Capture;

/// <summary>**A NIGHT IN ONE LINE, NAMED FOR WHAT IT IS** (work instruction 608, task 4, HM-DEC-314): agreement between readings, by strength and by speed.</summary>
public sealed class ANightInOneLineTests : LibraryFolder
{
    private static ParkCatch Of(double? strength, params (int Letters, int Agreed)[] parts) => new("night", parts.Select((p, n) =>
        new ParkKept($"kept-{n + 1:0000}-000", new DateTime(2026, 12, 24, 2, 0, 0, DateTimeKind.Utc), 60, null, "CW", 500, null, p.Agreed,
            Enumerable.Range(0, p.Letters).Select(i => new ParkLetter("E", 0, i < p.Agreed, 600)).Append(new ParkLetter(" ", 999, false, null)).ToList())
        { StrengthDb = strength }).ToList());

    // Backed E's this far apart are sent at 1.2 / (seconds / 4) words a minute.
    private static ParkCatch At(double apart) => new("night", [new ParkKept("kept-0001-000", DateTime.UnixEpoch, 60, null, "CW", 500, null, 10,
        Enumerable.Range(0, 10).Select(i => new ParkLetter("E", i * apart, true, 600)).ToList())]);

    /// <summary>Every letter kept is counted, each part of a stretch by its own strength, and a line's edges go to the stronger and the faster.</summary>
    [Fact]
    public void LettersAgreedByStrengthAndBySpeed()
    {
        Assert.Equal(
            "Agreement between readings, not letters right: 1,130 of 1,240 letters (91%). By strength: under 10 dB 50% of 100, 10 to 20 dB 80% of 100, over 20 dB 100% of 1,000, not measured 0% of 40. By speed: not known 91% of 1,240.",
            ParkAgreement.Line([Of(9.9, (60, 30), (40, 20)), Of(10, (100, 80)), Of(20, (1000, 1000)), Of(null, (40, 0))]));
        Assert.EndsWith("By speed: under 15 WPM 100% of 10, 15 to 25 WPM 100% of 20, over 25 WPM 100% of 10.", ParkAgreement.Line([At(0.35), At(0.32), At(0.2), At(0.19)]), StringComparison.Ordinal);
        Assert.Equal(string.Empty, ParkAgreement.Line([]));
        Assert.Equal(string.Empty, ParkAgreement.Line([Of(10, (0, 0))]));
    }

    /// <summary>The list has the line of the night its counts are of, and not of an older one.</summary>
    [Fact]
    public void TheListHasTheNightsLine()
    {
        Keep("2026-12-23-020000", "kept-0001-000", "cq");
        Keep("2026-12-24-020000", "kept-0001-000", "CQ");
        ParkFiles.Save(Path.Combine(Parked, "2026-12-23-020000", ParkSession.FileName), new ParkSession([new ParkSorted(1, Now.AddDays(-1), null, 300, 60, 0, 240, null, [])]));
        ParkFiles.Save(Path.Combine(Parked, "2026-12-24-020000", ParkSession.FileName), new ParkSession([new ParkSorted(1, Now, null, 300, 60, 0, 240, null, [])]));

        Assert.StartsWith("Agreement between readings, not letters right: 2 of 2 letters (100%).", ParkCatches.Read(Parked, Now).Agreement, StringComparison.Ordinal);
        Assert.StartsWith("Agreement between readings, not letters right: 2 of 4 letters (50%).", ParkCatches.Read(Parked, null).Agreement, StringComparison.Ordinal);
        Assert.Equal(string.Empty, ParkCatches.Read(Path.Combine(Captures, "none"), null).Agreement);
    }

    /// <summary>In the library a session has one line, over everything it kept whether or not all of it has gone yet, and another night adds its own.</summary>
    [Fact]
    public void TheLibraryHasALineASession()
    {
        MakeRemote();
        Keep("one", "kept-0001-000", "CQDE", 10);
        Keep("one", "kept-0002-000", "cqde", 10);

        using var library = Library();

        library.DayLimit = 200_000;
        library.SendNow();

        var first = Text("nights.txt");

        Assert.Matches("^one  Agreement between readings, not letters right: 4 of 8 letters \\(50%\\)\\. .+\n$", first);
        library.DayLimit = ParkLibrary.DayBytes;
        Keep("two", "kept-0001-000", "CQ");
        library.SendNow();
        Assert.Equal(2, Text("nights.txt").Split('\n', StringSplitOptions.RemoveEmptyEntries).Length);
        Assert.StartsWith(first, Text("nights.txt"), StringComparison.Ordinal);
        Assert.Contains("\ntwo  Agreement", Text("nights.txt"), StringComparison.Ordinal);

        // More from a session whose line is there already changes that line, and adds none.
        Keep("one", "kept-0003-000", "TEST");
        library.SendNow();
        Assert.Matches("^one  Agreement between readings, not letters right: 8 of 12 letters \\(66%\\)\\. .+\ntwo  .+\n$", Text("nights.txt"));
    }
}
