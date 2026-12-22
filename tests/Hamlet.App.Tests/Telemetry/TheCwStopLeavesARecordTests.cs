using System.Text.Json;
using Hamlet.App.ViewModels;
using Hamlet.RadioEngine.Cw;
using Hamlet.RadioEngine.Rig;
using Hamlet.RadioEngine.Telemetry;
using Hamlet.RadioEngine.Transport;
using Xunit;

namespace Hamlet.App.Tests.Telemetry;

/// <summary>
/// A CW Stop leaves a line saying whether anything reached the radio (T-20, CLAUDE.md 8.1).
/// </summary>
public sealed class TheCwStopLeavesARecordTests
{
    /// <remarks>T-20: the outcome, the reason token and the level for each way the two frames can go.</remarks>
    [Theory]
    [InlineData(false, false, "proceeded", "stop_and_ptt_off_sent", TelemetryLevel.Info)]
    [InlineData(true, false, "degraded", "cw_stop_not_sent", TelemetryLevel.Warn)]
    [InlineData(false, true, "degraded", "ptt_off_not_sent", TelemetryLevel.Warn)]
    [InlineData(true, true, "failed", "nothing_reached_the_radio", TelemetryLevel.Error)]
    public void EveryStopSaysWhatBecameOfBothFrames(
        bool refuseStop, bool refusePttOff, string outcome, string reason, TelemetryLevel level)
    {
        var rows = new Rows();
        using var rig = new Ic7300Rig(new PickyPort(refuseStop, refusePttOff));

        MainWindowViewModel.RecordTheCwStop(rig, rows);
        new KeyerCwSender(rig).Abort();

        var row = Assert.Single(rows.Written);

        Assert.Equal(TelemetryCategory.Transmit, row.Category);
        Assert.Equal("cw_stop", row.Event);
        Assert.Equal(level, row.Level);
        Assert.Equal(outcome, row.Data["outcome"]);
        Assert.Equal(reason, row.Data["reason"]);
        Assert.Equal(!refuseStop, row.Data["cwStopSent"]);
        Assert.Equal(!refusePttOff, row.Data["pttOffSent"]);
        Assert.Contains("CwStopFrame", JsonSerializer.Serialize(row.Data), StringComparison.Ordinal);
    }

    /// <remarks>The training radio has no transmitter, so there is nothing to record and nothing to break.</remarks>
    [Fact]
    public void TheTrainingRadioLeavesNoLine()
    {
        var rows = new Rows();
        var rig = new TrainingRig();

        MainWindowViewModel.RecordTheCwStop(rig, rows);
        new KeyerCwSender(rig).Abort();

        Assert.Empty(rows.Written);
    }

    private sealed class Rows : ITelemetry
    {
        public List<(TelemetryCategory Category, string Event, IReadOnlyDictionary<string, object?> Data, TelemetryLevel Level)> Written { get; } = [];

        public long DroppedEventCount => 0;

        public void Write(TelemetryCategory category, string eventName,
            IReadOnlyDictionary<string, object?>? data = null, TelemetryLevel level = TelemetryLevel.Info)
            => Written.Add((category, eventName, data ?? new Dictionary<string, object?>(), level));
    }

    /// <summary>A port that opens nothing and refuses the frames a test names.</summary>
    private sealed class PickyPort(bool refuseStop, bool refusePttOff) : ISerialPort
    {
        public bool IsOpen => true;

        public string PortName => "FAKE1";

        public int BaudRate => 115_200;

        public void Open()
        {
        }

        public void Close()
        {
        }

        public ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken) => ValueTask.FromResult(0);

        public ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken) => ValueTask.CompletedTask;

        public void Write(ReadOnlySpan<byte> buffer)
        {
            // The command byte follows the two preambles and the two addresses.
            if (buffer[4] == 0x17 ? refuseStop : refusePttOff)
            {
                throw new IOException("refused (scripted)");
            }
        }

        public void Dispose()
        {
        }
    }
}
