using Hamlet.RadioEngine.Capture;
using Xunit;

namespace Hamlet.RadioEngine.Tests.Capture;

/// <summary>**THE LIBRARY'S INDEX** (work instruction 608, task 3, HM-DEC-314): one row a stretch, and no operator on both sides of the split.</summary>
public sealed class TheIndexKeepsOperatorsApartTests : LibraryFolder
{
    private static readonly DateTime At = new(2026, 12, 24, 2, 1, 10, DateTimeKind.Utc);

    private static IndexRow Row(string name, params string[] calls) => new("night/" + name, name, At, 75, 7_055_000, 12.34, 18, calls, 8, 10);

    private static List<string[]> Cells(string index) => index.Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(l => l.TrimEnd('\r').Split(',')).ToList();

    private static string SplitOf(string index, string name) => Cells(index).Single(c => c[0] == "night/" + name)[11];

    // One operator whose side is the one asked for, from made callsigns.
    private static string OperatorOn(string side, int skip = 0)
        => Enumerable.Range(0, 200).Select(i => $"K{i % 10}{(char)('A' + (i / 26))}{(char)('A' + (i % 26))}Z").Where(c => SplitOf(ParkIndex.Add(string.Empty, [Row("x", c)]), "x") == side).Skip(skip).First();

    /// <summary>A row, cell by cell, and one where nothing is known: empty, and never nought.</summary>
    [Fact]
    public void ARowSaysWhatIsKnownAndLeavesTheRestEmpty()
    {
        var index = ParkIndex.Add(string.Empty, [Row("a"), new IndexRow("night/b", "b b2", At, 60, null, null, null, [], 0, 0)]);

        Assert.Equal(
            "recording,files,started_utc,seconds,frequency_hz,strength_db,speed_wpm,callsigns,letters_agreed,letters,agreed_share,split,checked_by\n"
            + "night/a,a,2026-12-24T02:01:10Z,75,7055000,12.3,18,,8,10,0.80,unknown,\n"
            + "night/b,b b2,2026-12-24T02:01:10Z,60,,,,,0,0,,unknown,\n",
            index);
    }

    /// <summary>
    /// The same operator is always on the same side, by whichever form of the callsign; whoever he is heard with goes there too; and where two stand on different
    /// sides already the stretch is used for neither.
    /// </summary>
    [Fact]
    public void OneOperatorIsNeverInTwo()
    {
        var (train, test) = (OperatorOn("train"), OperatorOn("test"));
        var other = OperatorOn("test", 1);
        var index = ParkIndex.Add(string.Empty, [Row("a", train), Row("b", test), Row("c", train + "/4"), Row("d", "DL/" + test + "/P"), Row("e", train, other), Row("f", other), Row("g", train, test), Row("h")]);

        Assert.Equal(["train", "test", "train", "test", "train", "train", "unknown", "unknown"], "abcdefgh".Select(n => SplitOf(index, n.ToString())));

        // The same from one night to the next, and nothing twice.
        var next = ParkIndex.Add(index, [Row("i", other), Row("a", train), Row("j", test)]);

        Assert.StartsWith(index, next, StringComparison.Ordinal);
        Assert.Equal((11, "train", "test"), (Cells(next).Count, SplitOf(next, "i"), SplitOf(next, "j")));
    }

    /// <summary>Both sides are used: about one operator in five is a test.</summary>
    [Fact]
    public void AboutOneInFiveIsATest()
    {
        var index = ParkIndex.Add(string.Empty, Enumerable.Range(0, 1000).Select(i => Row("r" + i, $"W{i % 10}{(char)('A' + (i / 260))}{(char)('A' + (i / 10 % 26))}{(char)('A' + (i % 7))}")));

        Assert.InRange(Cells(index).Count(c => c[11] == "test"), 130, 270);
    }

    /// <summary>As a spreadsheet saves it, with quotes, commas and a line break inside a cell, it is read the same; and every form of a callsign is the one operator.</summary>
    /// <param name="side">The side a person put him on.</param>
    [Theory]
    [InlineData("train")]
    [InlineData("test")]
    public void ASpreadsheetsQuotesAreRead(string side)
    {
        var index = "notes,recording,callsigns,split\n\"slow, he \"\"said\"\"\nand clear\",\"night/a\",\"K1ABC N2XYZ\",\"" + side + "\"\n";
        string[] forms = ["K1ABC", "N2XYZ", "K1ABC/P", "K1ABC/M", "DL/K1ABC", "N2XYZ/0", "N2XYZ/3", "VE3/N2XYZ/P"];
        var next = ParkIndex.Add(index, [Row("a", "W1AW"), .. forms.Select((f, i) => Row("f" + i, f))]);

        Assert.Equal(index + string.Concat(forms.Select((f, i) => $",night/f{i},{f},{side}\n")), next);
    }

    /// <summary>
    /// **WHAT A PERSON WROTE IN IT STAYS**: who checked a row, a column of his own, a side he chose, which later rows follow. A row he put a callsign to is given its
    /// side, and nothing else in it changes.
    /// </summary>
    [Fact]
    public void WhatAPersonWroteStays()
    {
        var train = OperatorOn("train");
        var index =
            "\uFEFFchecked_by,recording,callsigns,split,notes\r\n"
            + "Tim,night/a," + train + ",test,\"slow, and clear\"\r\n"
            + ",night/b," + train + ",unknown,\"he said \"\"hello\"\"\"\r\n"
            + ",night/c,,unknown,\r\n";
        var next = ParkIndex.Add(index, [Row("d", train), Row("e")]);

        Assert.Equal(
            index.Replace(",night/b," + train + ",unknown,", ",night/b," + train + ",test,", StringComparison.Ordinal)
            + ",night/d," + train + ",test,\r\n,night/e,,unknown,\r\n", next);

        // An operator he put on both sides is on neither from then on; and a file that is no index is left, with one begun beneath it.
        var both = ParkIndex.Add("recording,callsigns,split\nnight/a,W1AW,train\nnight/b,W1AW,test\n", [Row("c", "W1AW")]);

        Assert.EndsWith("night/c,W1AW,unknown\n", both, StringComparison.Ordinal);
        Assert.StartsWith("my notes\nrecording,files,", ParkIndex.Add("my notes", [Row("a")]), StringComparison.Ordinal);
    }

    /// <summary>In the library: a row for each stretch sent, one across pieces with all its files, and what a person wrote there still there after the next night.</summary>
    [Fact]
    public void ItGrowsWithTheLibrary()
    {
        MakeRemote();
        Keep("night", "kept-0001-200", "CQ DE W1AW K");
        Keep("night", "kept-0002-000", "tEST", 1, "kept-0001-200");
        Keep("night", "kept-0002-100", "TEST");

        using var library = Library();

        library.SendNow();

        var rows = Cells(Text("index.csv"));

        Assert.Equal(["recording", "night/kept-0001-200", "night/kept-0002-100"], rows.Select(r => r[0]));
        Assert.Equal(("kept-0001-200 kept-0002-000", "3", "W1AW", "12", "13"), (rows[1][1], rows[1][3], rows[1][7], rows[1][8], rows[1][9]));
        Assert.Equal(("unknown", ""), (rows[2][11], rows[2][12]));

        // Somebody checks one in the library itself.
        var edited = Path.Combine(Captures, "edited.csv");

        File.WriteAllText(edited, Text("index.csv").Replace("unknown,\n", "unknown,Tim\n", StringComparison.Ordinal));

        var blob = Git("hash-object", "-w", "--no-filters", edited).Trim();

        Git("read-tree", "main");
        Git("update-index", "--cacheinfo", "100644," + blob + ",index.csv");
        Git("update-ref", "refs/heads/main", Git("-c", "user.name=t", "-c", "user.email=t@t", "commit-tree", "-p", "main", "-m", "checked", Git("write-tree").Trim()).Trim());

        Keep("night2", "kept-0001-000", "CQ CQ");
        library.SendNow();
        rows = Cells(Text("index.csv"));
        Assert.Equal((4, "Tim", "night2/kept-0001-000"), (rows.Count, rows[2][12], rows[3][0]));
        Assert.Equal("sent", library.State.Doing);
    }
}
