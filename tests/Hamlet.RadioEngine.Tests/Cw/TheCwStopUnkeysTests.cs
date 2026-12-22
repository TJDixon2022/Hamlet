using Hamlet.RadioEngine.Civ;
using Hamlet.RadioEngine.Cw;
using Hamlet.RadioEngine.Rig;
using Hamlet.RadioEngine.Tests.Rig;
using Xunit;

namespace Hamlet.RadioEngine.Tests.Cw;

/// <summary>
/// The CW Stop sends the stop code and then PTT off, and neither waits on the other (T-20, CLAUDE.md 0.2).
/// </summary>
/// <remarks>Every test drives the real rig class over a port that opens nothing. No radio is involved.</remarks>
public sealed class TheCwStopUnkeysTests
{
    private static readonly byte[] StopFrame = { 0xFE, 0xFE, 0x94, 0xE0, 0x17, 0xFF, 0xFD };
    private static readonly byte[] PttOffFrame = { 0xFE, 0xFE, 0x94, 0xE0, 0x1C, 0x00, 0x00, 0xFD };

    /// <remarks>T-20: the ordinary case, both frames on the wire in order.</remarks>
    [Fact]
    public void TheStopCodeAndThenPttOffReachTheWire()
    {
        var (port, rig, records) = Radio();
        using var _ = rig;

        new KeyerCwSender(rig).Abort();

        Assert.Equal(StopFrame.Concat(PttOffFrame), port.Written);
        Assert.True(Assert.Single(records) is { CwStop.Written: true, PttOff.Written: true });
    }

    /// <remarks>T-20: the fault itself. The port refuses the stop code, and the radio is still unkeyed.</remarks>
    [Fact]
    public void AStopCodeTheWireRefusesIsStillFollowedByPttOff()
    {
        var (port, rig, records) = Radio();
        using var _ = rig;

        port.WritesThatThrow.Add(1);

        new KeyerCwSender(rig).Abort();

        Assert.Equal(2, port.WritesAttempted);
        Assert.Equal(PttOffFrame, port.Written);

        var record = Assert.Single(records);

        Assert.False(record.CwStop.Written);
        Assert.True(record.PttOff.Written);
    }

    /// <remarks>T-20: a log that throws cannot cost the operator his stop, and the other log still gets both frames.</remarks>
    [Fact]
    public void ATraceHandlerThatThrowsStopsNeitherFrame()
    {
        var port = new FakeSerialPort();
        using var rig = new Ic7300Rig(port);
        var attemptedWhenTraced = new List<int>();
        var records = 0;

        rig.FrameTrace += (_, _) =>
        {
            attemptedWhenTraced.Add(port.WritesAttempted);
            throw new InvalidOperationException("a broken log");
        };
        rig.CwAborted += _ => throw new InvalidOperationException("a broken record");
        rig.CwAborted += _ => records++;

        new KeyerCwSender(rig).Abort();

        Assert.Equal(StopFrame.Concat(PttOffFrame), port.Written);

        // Traced once each, and only after both frames had gone.
        Assert.Equal(new[] { 2, 2 }, attemptedWhenTraced);

        // One broken listener does not silence the next.
        Assert.Equal(1, records);
    }

    /// <remarks>T-20: neither frame gets out. Nothing throws, and the record says so rather than nothing.</remarks>
    [Fact]
    public void WhereNeitherFrameGetsOutNothingThrowsAndTheRecordSaysSo()
    {
        var (port, rig, records) = Radio();
        using var _ = rig;

        port.WritesThatThrow.Add(1);
        port.WritesThatThrow.Add(2);

        new KeyerCwSender(rig).Abort();

        Assert.Empty(port.Written);
        Assert.Equal(2, port.WritesAttempted);

        var record = Assert.Single(records);

        Assert.False(record.AnythingReachedTheRadio);
        Assert.NotNull(record.CwStop.Failure);
        Assert.NotNull(record.PttOff.Failure);
    }

    /// <remarks>T-20: the frames go out on the thread that pressed Stop, before the call returns (CLAUDE.md 0.2).</remarks>
    [Fact]
    public void TheRecordArrivesOnTheThreadThatPressedStop()
    {
        using var rig = new Ic7300Rig(new FakeSerialPort());
        var thread = 0;

        rig.CwAborted += _ => thread = Environment.CurrentManagedThreadId;
        rig.AbortCw();

        Assert.Equal(Environment.CurrentManagedThreadId, thread);
    }

    private static (FakeSerialPort Port, Ic7300Rig Rig, List<AbortRecord> Records) Radio()
    {
        var port = new FakeSerialPort();
        var rig = new Ic7300Rig(port);
        var records = new List<AbortRecord>();

        rig.CwAborted += records.Add;

        return (port, rig, records);
    }
}
