using System.Globalization;
using Hamlet.RadioEngine.Capture;
using Xunit;

namespace Hamlet.RadioEngine.Tests.Capture;

/// <summary>
/// **A CLOSED OR CRASHED HAMLET LOSES NOTHING** (work instruction 607, task 2, HM-DEC-313): what is left behind, and what may be deleted. No radio.
/// </summary>
public sealed class WhatACrashLeavesIsSortedTests : ParkPieces
{
    /// <summary>
    /// **HAMLET CLOSED OR CRASHED**: the pieces left behind are sorted the next time it opens, the last with a header that says it holds nothing, and one
    /// sorted already but not yet deleted is deleted and not sorted twice. Nothing else in the captures folder is touched.
    /// </summary>
    [Fact]
    public void WhatACrashLeftIsSortedNextTime()
    {
        var pieces = Lay(Hiss(75, (25, "CQ CQ DE W1AW K")), 10, 45, 20);

        // His own Record press beside the parked folder, and a file of his in the session's.
        File.WriteAllBytes(Path.Combine(Captures, "piece-01.wav"), new byte[64]);
        File.WriteAllText(Path.Combine(Session, "notes.txt"), "his");

        // The first was sorted and its files not yet deleted; the last was being written.
        ParkFiles.Save(Path.Combine(Session, ParkSession.FileName), new ParkSession([new ParkSorted(1, Now, 7_055_000, 10, 0, 0, 10, null, [])]));

        using (var last = new FileStream(pieces[2].WavPath, FileMode.Open))
        {
            last.Position = 40;
            last.Write(new byte[4]);
        }

        ParkFiles.Save(pieces[2].PathOf(".json"), pieces[2] with { EndSample = 0 });
        File.Delete(pieces[2].PathOf(".txt"));

        using var sorter = new ParkSorter(Parked);

        sorter.Recover();
        Assert.Equal(2, sorter.Left);
        sorter.SortAll();

        Assert.Empty(Files("piece-*"));
        Assert.Equal(["kept-0002-000", "kept-0003-000"], Files("kept-*.wav").Select(f => Path.GetFileNameWithoutExtension(f)));
        Assert.Equal("CQ CQ DE W1AW K", Text(Kept("kept-0002-000")));
        Assert.Equal((75.0, 3), (ParkSorter.SessionOf(Session).HeardSeconds, ParkSorter.SessionOf(Session).Pieces.Count));
        Assert.True(File.Exists(Path.Combine(Captures, "piece-01.wav")));
        Assert.True(File.Exists(Path.Combine(Session, "notes.txt")));
    }

    /// <summary>A crash after the Morse was written and before the record was: the piece is sorted again, and there is one of each recording and not two.</summary>
    [Fact]
    public void SortingAPieceAgainWritesOverItsOwn()
    {
        var pieces = Lay(Hiss(30, (5, "CQ CQ DE W1AW K")), 30);

        File.WriteAllText(Path.Combine(Session, "kept-0001-003.wav"), "half of one");
        using var sorter = Sort(pieces);

        Assert.Equal(["kept-0001-000.draft.txt", "kept-0001-000.json", "kept-0001-000.txt", "kept-0001-000.wav"], Files("kept-*"));
    }

    /// <summary>A piece named by a path that is not a session's directly under the parked folder is never deleted, whatever it is.</summary>
    [Fact]
    public void NothingOutsideTheParkedFolderIsDeleted()
    {
        var piece = Lay(Hiss(10), 10)[0];
        var outside = Path.Combine(Captures, "elsewhere");

        Directory.Move(Session, outside);
        using var sorter = new ParkSorter(Parked);

        sorter.Add(piece with { Folder = outside });
        sorter.End(outside);
        sorter.SortAll();

        Assert.True(File.Exists(Path.Combine(outside, "piece-01.wav")));
    }

    /// <summary>While the live reading needs the computer a piece waits, on its own thread, and is read once it may be; closing does not wait for it.</summary>
    [Fact]
    public void APieceWaitsForTheLiveReading()
    {
        var may = false;
        using var done = new ManualResetEventSlim();
        var asked = new ManualResetEventSlim();
        using var sorter = new ParkSorter(Parked, () =>
        {
            asked.Set();
            return Volatile.Read(ref may);
        })
        {
            Sorted = done.Set,
            Priority = ThreadPriority.Normal,
        };

        Lay(Hiss(10), 10).ForEach(sorter.Add);
        sorter.End(Session);
        sorter.Start();

        Assert.True(asked.Wait(TimeSpan.FromSeconds(30)), "the sorter never asked whether it may read");
        Assert.False(done.Wait(TimeSpan.FromMilliseconds(700)));
        Assert.Equal(1, sorter.Left);
        Volatile.Write(ref may, true);
        Assert.True(done.Wait(TimeSpan.FromSeconds(60)), "the piece was not sorted in a minute");
        Assert.True(SpinWait.SpinUntil(() => sorter.Left == 0 && Files("piece-*").Length == 0, TimeSpan.FromSeconds(60)), "the piece was not deleted in a minute");
    }

    [Theory]
    [InlineData("0,1,2,3", "")]
    [InlineData("0,1,2,3,30", "")]
    [InlineData("0,1,2,3,29.9", "-30 to 60")]
    [InlineData("100,101,102,103,104,105", "70 to 161")]
    [InlineData("0,1,2,3,4,90,91,92,93,94", "-30 to 150")]
    [InlineData("0,1,2,3,4,90.1,91,92,93,94", "-30 to 60; 60.1 to 150.1")]
    public void WhichStretchesAreKept(string backed, string want)
        => Assert.Equal(want, string.Join("; ", ParkWindows.Keep(backed.Split(',').Select(b => double.Parse(b, CultureInfo.InvariantCulture)).ToList())
            .Select(k => string.Create(CultureInfo.InvariantCulture, $"{k.From:0.#} to {k.To:0.#}"))));
}
