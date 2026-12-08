using System.Buffers.Binary;
using Hamlet.RadioEngine.Capture;
using Hamlet.RadioEngine.Cw;
using Xunit;

namespace Hamlet.RadioEngine.Tests.Capture;

/// <summary>
/// **THE CAPTURE PIECES HOLD WHAT ARRIVED** (nightshift 2026-12-08, task T-1; §0.0.1, HM-DEC-252, HM-DEC-253). The
/// paths of <see cref="WavPieceWriter"/>, <see cref="ContinuousCapture"/>, <see cref="CaptureFeed"/> and
/// <see cref="TroubleWatch"/> that the capture tests driven through <see cref="CwAutoCapture"/> never reached, as measured
/// by coverage on that night: a hole in the audio, a capture ended exactly on a piece boundary, a disk refusal, a value
/// past full scale, a sheet or a piece that cannot be written, and stray letters that age out. Each records what the code
/// does today. A fake clock and 100 samples a second; no recording is read.
/// </summary>
public sealed class TheCapturePiecesHoldWhatArrivedTests : IDisposable
{
    private const int Rate = 100;

    private static readonly DateTime Start = new(2026, 12, 8, 3, 0, 0, DateTimeKind.Utc);

    private readonly string _folder = Path.Combine(Path.GetTempPath(), "hamlet-ns-t1-" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        try
        {
            Directory.Delete(_folder, recursive: true);
        }
        catch (IOException)
        {
        }
    }

    [Fact]
    public void AWavPieceIsClampedToFullScaleAndItsHeaderCountsTheSamples()
    {
        var path = Path.Combine(_folder, "clamp.wav");

        using (var writer = new WavPieceWriter(path, Rate))
        {
            writer.Write(new[] { 2f, -2f, 0.5f, 0f });
            writer.Write(ReadOnlySpan<float>.Empty);
            Assert.Equal(4, writer.Samples);
        }

        var bytes = File.ReadAllBytes(path);

        Assert.Equal(44 + 8, bytes.Length);
        Assert.Equal(36 + 8, BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(4)));
        Assert.Equal(Rate, BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(24)));
        Assert.Equal(8, BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(40)));
        Assert.Equal(short.MaxValue, BinaryPrimitives.ReadInt16LittleEndian(bytes.AsSpan(44)));
        Assert.Equal(-short.MaxValue, BinaryPrimitives.ReadInt16LittleEndian(bytes.AsSpan(46)));
        Assert.Equal((short)Math.Round(0.5 * short.MaxValue), BinaryPrimitives.ReadInt16LittleEndian(bytes.AsSpan(48)));
        Assert.Equal(0, BinaryPrimitives.ReadInt16LittleEndian(bytes.AsSpan(50)));
    }

    [Fact]
    public void AWavPieceTakesAChunkLongerThanItsBufferAndNothingAfterItIsClosed()
    {
        var path = Path.Combine(_folder, "long.wav");
        var writer = new WavPieceWriter(path, Rate);
        var chunk = Enumerable.Repeat(0.25f, 5000).ToArray();

        writer.Write(chunk);
        writer.Close();
        writer.Write(chunk);
        writer.Close();

        Assert.Equal(5000, writer.Samples);
        Assert.Equal(44 + 10000, new FileInfo(path).Length);
        Assert.Equal(10000, BinaryPrimitives.ReadInt32LittleEndian(File.ReadAllBytes(path).AsSpan(40)));
    }

    [Fact]
    public void AHoleInTheAudioIsCountedAndNotedOnItsPiecesSheet()
    {
        var capture = Capture();

        capture.Append(0, Rate, new float[50]);
        capture.Append(80, Rate, new float[20]);   // 30 samples never arrived.
        capture.End("operator stopped");

        // A chunk that arrives back in time is deliberately not exercised: today it is written as if it followed on, so the
        // piece no longer adds up (nightshift 2026-12-08, task T-26). This test does not pin that.
        var piece = Assert.Single(capture.Pieces);

        Assert.Equal(30, piece.MissingSamples);
        Assert.Equal(70, piece.Samples);
        Assert.Equal(100, piece.FirstSampleIndex + piece.Samples + piece.MissingSamples);
        Assert.Equal("operator stopped", piece.EndReason);
        Assert.Contains(piece.Notes, n => n.StartsWith("hole       30 samples (300 ms)", StringComparison.Ordinal));
        Assert.Contains("hole       30 samples", File.ReadAllText(piece.SheetPath), StringComparison.Ordinal);
    }

    [Fact]
    public void ACaptureEndedExactlyOnAPieceBoundaryRewritesTheLastSheetWithWhy()
    {
        var capture = Capture(pieceSeconds: 1);

        capture.Append(0, Rate, new float[Rate]);
        capture.Note("a note after the piece closed");
        Assert.Null(Assert.Single(capture.Pieces).EndReason);

        capture.End("left the W1AW frequency");
        capture.End("a second end is ignored");

        var piece = Assert.Single(capture.Pieces);

        Assert.Equal("left the W1AW frequency", capture.EndReason);
        Assert.Equal("left the W1AW frequency", piece.EndReason);
        Assert.Contains("a note after the piece closed", piece.Notes);
        Assert.Contains("end=left the W1AW frequency", File.ReadAllText(piece.SheetPath), StringComparison.Ordinal);
    }

    [Fact]
    public void ADiskRefusalBeforeTheFirstPieceEndsTheCaptureWithNoPiece()
    {
        var capture = Capture(refusal: _ => "under 20 GB free");

        capture.Append(0, Rate, new float[Rate]);
        capture.Append(Rate, Rate, new float[Rate]);

        Assert.True(capture.Ended);
        Assert.Equal("under 20 GB free", capture.EndReason);
        Assert.Empty(capture.Pieces);
        Assert.False(Directory.Exists(_folder) && Directory.EnumerateFiles(_folder, "*.wav").Any());
    }

    [Fact]
    public void ADiskRefusalAtTheSecondPieceMarksTheFirstAsTheLast()
    {
        var asked = 0;
        var capture = Capture(pieceSeconds: 1, refusal: bytes =>
        {
            Assert.Equal(ContinuousCapture.PieceBytes(Rate, 1), bytes);
            return ++asked > 1 ? "the 10 GB cap" : null;
        });

        capture.Append(0, Rate, new float[Rate + 10]);

        var piece = Assert.Single(capture.Pieces);

        Assert.Equal("the 10 GB cap", capture.EndReason);
        Assert.Equal("the 10 GB cap", piece.EndReason);
        Assert.Equal(Rate, piece.Samples);
        Assert.Contains("end=the 10 GB cap", File.ReadAllText(piece.SheetPath), StringComparison.Ordinal);
    }

    [Fact]
    public void ASheetThatCannotBeWrittenLosesTheSheetAndKeepsTheAudio()
    {
        var capture = new ContinuousCapture(_folder, () => Start, _ => throw new InvalidOperationException("sheet"), pieceSeconds: 1);

        capture.Append(0, Rate, new float[Rate]);

        var piece = Assert.Single(capture.Pieces);

        Assert.True(File.Exists(piece.WavPath));
        Assert.False(File.Exists(piece.SheetPath));
    }

    [Fact]
    public void TheFeedLivesThroughAPieceThatCannotBeOpened()
    {
        // A file where the capture's folder should be: the piece cannot be created, and Append throws on the feed's thread.
        var blocked = Path.Combine(_folder, "blocked");

        Directory.CreateDirectory(_folder);
        File.WriteAllText(blocked, "not a folder");

        var capture = new ContinuousCapture(blocked, () => Start, Sheet);
        var feed = new CaptureFeed(capture, Rate);

        try
        {
            feed.Offer(0, Rate, new float[10]);
            Assert.True(feed.WaitUntilWritten(TimeSpan.FromSeconds(5)));
            Assert.Empty(capture.Pieces);

            File.Delete(blocked);
            feed.Offer(10, Rate, new float[10]);
            Assert.True(feed.WaitUntilWritten(TimeSpan.FromSeconds(5)));
            // What this proves is only that the feed's thread lived. The chunk lost when the piece could not be opened is
            // counted nowhere today, neither as a drop nor as a hole (nightshift 2026-12-08, task T-27), so nothing is
            // asserted about the counts.
        }
        finally
        {
            feed.Stop();
        }

        capture.End("done");

        var piece = Assert.Single(capture.Pieces);

        Assert.Equal(10, piece.FirstSampleIndex);
        Assert.Equal(10, piece.Samples);
    }

    [Fact]
    public void StrayLettersOlderThanTenSecondsDoNotCountTowardABurst()
    {
        var watch = new TroubleWatch();
        var at = Start;

        // Five lone E's a second apart, then twelve quiet seconds: they age out.
        for (var i = 0; i < 5; i++)
        {
            Stray(watch, at);
            Assert.Empty(watch.Observe(at, 0, 0));
            at = at.AddSeconds(1);
        }

        at = at.AddSeconds(12);
        Assert.Empty(watch.Observe(at, 0, 0));

        // One more makes six seen, but only one inside ten seconds.
        Stray(watch, at);
        Assert.Empty(watch.Observe(at, 0, 0));

        // Five more inside the window make six that count, and it fires.
        for (var i = 0; i < 5; i++)
        {
            at = at.AddSeconds(1);
            Stray(watch, at);
        }

        Assert.Equal(TroubleKind.StrayLetters, Assert.Single(watch.Observe(at, 0, 0)).Kind);
    }

    private static void Stray(TroubleWatch watch, DateTime at)
    {
        watch.Character(new CwCharacter("E", CwConfidence.High, 1, ".", double.NaN, 18, TimeSpan.Zero), at);
        watch.Character(new CwCharacter(MorseAlphabet.WordGap, CwConfidence.High, 1, string.Empty, double.NaN, 18, TimeSpan.Zero), at);
    }

    private static string Sheet(CapturePiece piece)
        => $"piece={piece.Number} end={piece.EndReason}" + Environment.NewLine + string.Join(Environment.NewLine, piece.Notes);

    private ContinuousCapture Capture(int pieceSeconds = ContinuousCapture.PieceSeconds, Func<long, string?>? refusal = null)
        => new(_folder, () => Start, Sheet, refusal, pieceSeconds);
}
