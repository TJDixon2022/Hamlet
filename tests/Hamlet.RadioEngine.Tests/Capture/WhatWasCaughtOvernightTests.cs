using Hamlet.RadioEngine.Audio;
using Hamlet.RadioEngine.Capture;
using Hamlet.RadioEngine.Tests.Cw;
using Xunit;
using Xunit.Abstractions;

namespace Hamlet.RadioEngine.Tests.Capture;

/// <summary>**THE MORNING LIST'S FACTS** (work instruction 607, task 4, HM-DEC-313), from made files in a folder of the test's own. No radio.</summary>
public sealed class WhatWasCaughtOvernightTests(ITestOutputHelper output) : ParkFolder
{
    // A session of one piece with these recordings in it: name, what it goes on from, and its text, a letter in lower case doubted.
    private string Session(string name, DateTime start, double heard, params (string Name, string? FollowsOn, string Text)[] kept)
    {
        var folder = Path.Combine(Parked, name);

        Directory.CreateDirectory(folder);

        for (var i = 0; i < kept.Length; i++)
        {
            var letters = kept[i].Text.Select((c, n) => new ParkLetter(char.ToUpperInvariant(c).ToString(), n, char.IsUpper(c) || char.IsDigit(c), 600)).ToList();

            ParkFiles.Save(
                Path.Combine(folder, kept[i].Name + ".json"),
                new ParkKept(kept[i].Name, start.AddSeconds(i * 60), 60, 7_055_000, "CW", 500, kept[i].FollowsOn, letters.Count(l => l.Backed), letters));
            File.WriteAllText(Path.Combine(folder, kept[i].Name + ".wav"), "made");
            File.WriteAllText(Path.Combine(folder, kept[i].Name + ".txt"), "made");
        }

        ParkFiles.Save(
            Path.Combine(folder, ParkSession.FileName),
            new ParkSession([new ParkSorted(1, start, 7_055_000, heard, kept.Length * 60, 15, heard - (kept.Length * 60) - 15, null, kept.Select(k => k.Name).ToList())]));

        return folder;
    }

    [Fact]
    public void NewestFirstAndAStretchAcrossPiecesIsOne()
    {
        Session("one", Now, 3600, ("kept-0001-240", null, "CQ DE W1AW"), ("kept-0002-000", "kept-0001-240", " W1AW K"), ("kept-0002-200", null, "TEST"));
        Session("two", Now.AddHours(9), 600, ("kept-0001-010", null, "CQ DE K1aBC K"));

        var read = ParkCatches.Read(Parked, null);

        Assert.Equal(["kept-0001-010", "kept-0002-200", "kept-0001-240"], read.Catches.Select(c => c.Parts[0].Name));
        Assert.Equal((2, 120.0, 13), (read.Catches[2].Parts.Count, read.Catches[2].Seconds, read.Catches[2].BackedLetters));
        Assert.Equal(["W1AW"], read.Catches[2].Callsigns);
        Assert.Equal((4200.0, 240.0), (read.Night.HeardSeconds, read.Night.KeptSeconds));
        Assert.Equal(3, ParkCatches.CountNew(Parked, null));
        Assert.Equal(0, ParkCatches.CountNew(Parked, DateTime.UtcNow.AddMinutes(1)));
    }

    /// <summary>One doubted letter in it and no callsign is claimed, and none is claimed from loose text (HM-DEC-073).</summary>
    [Fact]
    public void ADoubtedCallsignIsNotNamed()
    {
        Session("one", Now, 600, ("kept-0001-010", null, "CQ DE K1aBC K"), ("kept-0001-200", null, "TU W1AW 73"));

        Assert.All(ParkCatches.Read(Parked, null).Catches, c => Assert.Empty(c.Callsigns));
    }

    /// <summary>The counts are of what he has not looked at, or of the last session where he has looked at all of it.</summary>
    [Fact]
    public void TheCountsAreOfTheNightSinceHeLooked()
    {
        Session("one", Now, 3600);
        Session("two", Now.AddHours(9), 600);

        Assert.Equal((600.0, Now.AddHours(9)), (ParkCatches.Read(Parked, Now.AddHours(5)).Night.HeardSeconds, ParkCatches.Read(Parked, Now.AddHours(5)).NightUtc));
        Assert.Equal(600.0, ParkCatches.Read(Parked, Now.AddDays(1)).Night.HeardSeconds);
        Assert.Null(ParkCatches.Read(Path.Combine(Captures, "none"), null).NightUtc);
    }

    [Fact]
    public void DeletingTakesItsOwnFilesAndNoOthers()
    {
        var folder = Session("one", Now, 3600, ("kept-0001-240", null, "CQ"), ("kept-0002-000", "kept-0001-240", "DE"), ("kept-0002-200", null, "TEST"));
        var caught = ParkCatches.Read(Parked, null).Catches[1];

        Assert.True(ParkCatches.Delete(Parked, caught));
        Assert.Equal(["kept-0002-200.json", "kept-0002-200.txt", "kept-0002-200.wav", "session.json"], Files("*"));

        // Outside the parked folder, or by another name, nothing is touched.
        Assert.False(ParkCatches.Delete(Path.Combine(Captures, "other"), ParkCatches.Read(Parked, null).Catches[0]));
        Assert.False(ParkCatches.Delete(Parked, new ParkCatch(folder, [caught.Parts[0] with { Name = @"..\kept-0002-200" }])));
        Assert.False(ParkCatches.Delete(Parked, new ParkCatch(folder, [caught.Parts[0] with { Name = "kept-0002-200" }, caught.Parts[0] with { Name = @"..\x" }])));
        Assert.Equal(4, Files("*").Length);
    }

    /// <summary>One that goes on from a recording that is no longer there is a recording by itself, and is not lost from the list or the library.</summary>
    [Fact]
    public void WhatGoesOnFromNothingIsStillListed()
    {
        Session("one", Now, 3600, ("kept-0002-000", "kept-0001-240", "DE W1AW K"), ("kept-0003-000", "kept-0002-000", "TU"));

        var caught = Assert.Single(ParkCatches.Read(Parked, null).Catches);

        Assert.Equal(["kept-0002-000", "kept-0003-000"], caught.Parts.Select(p => p.Name));
    }

    /// <summary>A recording open in a player is not deleted, and its row comes back; a file cut short is a file that is not there.</summary>
    [Fact]
    public void WhatIsOpenStaysAndWhatIsBrokenIsLeftOut()
    {
        var folder = Session("one", Now, 3600, ("kept-0001-240", null, "CQ"));
        var caught = ParkCatches.Read(Parked, null).Catches[0];

        using (new FileStream(Path.Combine(folder, "kept-0001-240.wav"), FileMode.Open, FileAccess.Read, FileShare.Read))
        {
            Assert.False(ParkCatches.Delete(Parked, caught));
        }

        Assert.Single(ParkCatches.Read(Parked, null).Catches);
        File.WriteAllText(Path.Combine(folder, "kept-0001-240.json"), "{ \"Name\": ");
        Assert.Empty(ParkCatches.Read(Parked, null).Catches);
        Assert.Equal(0, ParkCatches.CountNew(Parked, null));
    }

    /// <summary>The speed of a call made at 18 words a minute, read as the sorter reads it.</summary>
    [Fact]
    public void TheSpeedIsNearWhatWasSent()
    {
        const int Rate = 8000;
        var folder = Path.Combine(Parked, "one");
        var call = TheDeepReaderTests.Call(Rate, "CQ CQ DE W1AW W1AW K", 600, 0.02);

        Directory.CreateDirectory(folder);

        using (var writer = new WavPieceWriter(Path.Combine(folder, "piece-01.wav"), Rate))
        {
            writer.Write(call);
        }

        using var sorter = new ParkSorter(Parked);

        sorter.Add(new ParkPiece(1, 0, call.Length, Now, new ParkRadio(7_055_000, "CW", 500)) { Folder = folder });
        sorter.End(folder);
        sorter.SortAll();

        var caught = Assert.Single(ParkCatches.Read(Parked, null).Catches);

        output.WriteLine($"made at 18, read as {caught.WordsPerMinute}; {string.Join(' ', caught.Letters.Select(l => FormattableString.Invariant($"{l.T}@{l.At:0.00}")))}");
        Assert.InRange(caught.WordsPerMinute!.Value, 16, 20);
        Assert.Equal(["W1AW"], caught.Callsigns);
    }
}
