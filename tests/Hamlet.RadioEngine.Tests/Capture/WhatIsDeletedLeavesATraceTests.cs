using Hamlet.RadioEngine.Audio;
using Hamlet.RadioEngine.Capture;
using Xunit;

namespace Hamlet.RadioEngine.Tests.Capture;

/// <summary>
/// **NOTHING IS LOST WITHOUT A TRACE** (work instruction 607, task 2, HM-DEC-313): the sorter over pieces with nothing in them, or that cannot be read. No radio.
/// </summary>
public sealed class WhatIsDeletedLeavesATraceTests : ParkPieces
{
    /// <summary>
    /// An empty hour and ten minutes is deleted, all but one stretch an hour to check the rule by, and the record says so. The pieces are short and an
    /// hour apart is told by their own times, so little sound is read.
    /// </summary>
    [Fact]
    public void NoiseIsDeletedAndAnHourlyStretchIsKeptToCheckTheRule()
    {
        var pieces = Lay(Hiss(96), 32, 32, 32);

        // Ten minutes, and then an hour, after the first.
        pieces[1] = pieces[1] with { StartUtc = Now.AddMinutes(59) };
        pieces[2] = pieces[2] with { StartUtc = Now.AddMinutes(60) };
        using var sorter = Sort(pieces);

        Assert.Empty(Files("kept-*"));
        Assert.Empty(Files("piece-*"));
        Assert.Equal(["quiet-0001-001.wav", "quiet-0003-001.wav"], Files("quiet-*"));
        Assert.Equal(30 * Rate, WavAudio.Read(Path.Combine(Session, "quiet", "quiet-0001-001.wav")).Samples.Length);

        var record = ParkSorter.SessionOf(Session);

        Assert.Equal((96.0, 0.0, 60.0, 36.0), (record.HeardSeconds, record.KeptSeconds, record.QuietSeconds, record.DeletedSeconds));
        Assert.Equal([1, 2, 3], record.Pieces.Select(p => p.Number));
    }

    /// <summary>A piece that cannot be read is left where it is and the record says why; the ones around it are sorted.</summary>
    [Fact]
    public void APieceThatCannotBeReadIsKeptWhole()
    {
        var pieces = Lay(Hiss(60), 20, 20, 20);

        File.WriteAllText(pieces[1].WavPath, "this was a recording once, and something else has written over it since then");
        using var sorter = Sort(pieces);

        Assert.Equal(["piece-02.json", "piece-02.txt", "piece-02.wav"], Files("piece-*"));

        var record = ParkSorter.SessionOf(Session);

        Assert.Equal("not a recording Hamlet wrote", record.Pieces.Single(p => p.KeptWhole is not null).KeptWhole);
        Assert.Equal(40, record.HeardSeconds);

        // And it is not tried again, nor deleted, when Hamlet next opens.
        using var next = new ParkSorter(Parked);

        next.Recover();
        Assert.Equal(0, next.Left);
        next.SortAll();
        Assert.Equal(3, Files("piece-*").Length);
    }
}
