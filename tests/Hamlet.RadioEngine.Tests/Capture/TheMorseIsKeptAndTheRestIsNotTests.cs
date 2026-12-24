using System.Diagnostics;
using Hamlet.RadioEngine.Audio;
using Hamlet.RadioEngine.Capture;
using Hamlet.RadioEngine.Tests.Cw;
using Xunit;
using Xunit.Abstractions;

namespace Hamlet.RadioEngine.Tests.Capture;

/// <summary>
/// **WHAT IS KEPT IS THE MORSE** (work instruction 607, task 2, HM-DEC-313): the sorter over made pieces with a call in them. No radio.
/// </summary>
public sealed class TheMorseIsKeptAndTheRestIsNotTests(ITestOutputHelper output) : ParkPieces
{
    /// <summary>
    /// A call a minute into a two-minute piece: it is kept with half a minute before its first letter and what the window asks after it, the sound
    /// in the recording is the piece's own, and the piece goes once that is written. What was heard is what was kept, checked and deleted.
    /// </summary>
    [Fact]
    public void ACallIsKeptAndTheRestOfThePieceIsDeleted()
    {
        var sound = Hiss(150, (62, "CQ CQ DE W1AW W1AW K"));
        var clock = Stopwatch.StartNew();
        using var sorter = Sort(Lay(sound, 150));

        output.WriteLine($"{clock.Elapsed.TotalSeconds / 150:0.000} s of work a second of sound");
        Assert.Equal(0, sorter.Left);
        Assert.Empty(Files("piece-*"));

        var kept = Kept(Path.GetFileNameWithoutExtension(Assert.Single(Files("kept-*.wav"))));

        Assert.Equal("CQ CQ DE W1AW W1AW K", Text(kept));
        Assert.Equal(15, kept.BackedLetters);
        Assert.All(kept.Letters.Where(l => l.Backed), l => Assert.InRange(l.Hz!.Value, 640, 660));
        Assert.Equal((7_055_000, "CW", 500.0, null), (kept.FrequencyHz, kept.Mode, kept.FilterHz, kept.FollowsOn));
        Assert.InRange(kept.Letters.First(l => l.Backed).At, 29.9, 30.1);
        Assert.InRange(kept.Seconds, 90, 108);

        // The recording is the piece's own sound, from where its start time says.
        var from = (int)Math.Round((kept.StartUtc - Now).TotalSeconds * Rate);
        var recording = WavAudio.Read(Path.Combine(Session, kept.Name + ".wav")).Samples;

        Assert.InRange(Math.Abs(recording.Length - (kept.Seconds * Rate)), 0, 80);
        Assert.InRange(Enumerable.Range(-90, 181).Min(shift => recording.Take(4000).Select((s, i) => Math.Abs(s - sound[from + shift + i])).Max()), 0, 0.0002);

        var sheet = File.ReadAllText(Path.Combine(Session, kept.Name + ".txt"));

        Assert.Contains("CQ CQ DE W1AW W1AW K", sheet, StringComparison.Ordinal);
        Assert.Contains("the sheet of piece 1", sheet, StringComparison.Ordinal);

        var record = ParkSorter.SessionOf(Session);

        Assert.Equal((150.0, kept.Seconds, 30.0), (record.HeardSeconds, record.KeptSeconds, record.QuietSeconds));
        Assert.Equal(record.HeardSeconds, record.KeptSeconds + record.QuietSeconds + record.DeletedSeconds, 1);
        Assert.Single(Files("quiet-*.wav"));
    }

    /// <summary>
    /// **A CALL ACROSS TWO PIECES IS ONE CALL**: three letters before the cut and three after it are too few on either side, and both sides are kept, the
    /// second saying which it goes on from. The same two halves with the dial moved between them are two stations, and neither is.
    /// </summary>
    [Theory]
    [InlineData(7_055_000, 2)]
    [InlineData(7_055_100, 2)]
    [InlineData(7_055_101, 0)]
    public void ACallAcrossTheCutIsKeptOnBothSides(long next, int kept)
    {
        var call = TheDeepReaderTests.Call(Rate, "DE W1AW", noise: 0).Length / (double)Rate;
        var pieces = Lay(Hiss(60, (30 - (call / 2), "DE W1AW")), 30, 30);

        pieces[1] = pieces[1] with { Radio = At7055 with { FrequencyHz = next } };
        using var sorter = Sort(pieces);

        var names = Files("kept-*.wav").Select(f => Path.GetFileNameWithoutExtension(f)).ToList();

        Assert.Equal(kept, names.Count);

        if (kept == 0)
        {
            return;
        }

        var (first, second) = (Kept(names[0]), Kept(names[1]));

        Assert.True(first.BackedLetters < ParkWindows.Letters && second.BackedLetters < ParkWindows.Letters, "neither side has five letters of its own");
        Assert.Equal("DE W1AW", string.Join(' ', (Text(first) + " " + Text(second)).Split(' ', StringSplitOptions.RemoveEmptyEntries)).Replace("W1 AW", "W1AW", StringComparison.Ordinal).Replace("W 1AW", "W1AW", StringComparison.Ordinal));
        Assert.Null(first.FollowsOn);
        Assert.Equal(first.Name, second.FollowsOn);
        Assert.Equal(first.StartUtc.AddSeconds(first.Seconds), second.StartUtc, TimeSpan.FromSeconds(0.1));
    }
}
