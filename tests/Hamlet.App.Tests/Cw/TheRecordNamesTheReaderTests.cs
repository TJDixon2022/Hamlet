using Hamlet.App.Telemetry;
using Hamlet.App.ViewModels;
using Hamlet.RadioEngine.Cw;
using Hamlet.RadioEngine.Telemetry;
using Xunit;

namespace Hamlet.App.Tests.Cw;

/// <summary>
/// **THE RECORD NAMES THE READER THAT PRINTED** (work instruction 604, HM-DEC-308, §0.0.1): the capture sheet's `reader` line and the
/// <c>cw_listen</c> row say whose letters printed and why, and the `senders` line no longer credits a reader that did not run.
/// </summary>
public sealed class TheRecordNamesTheReaderTests
{
    private static CwEnvelopeDetector Detector(bool deep, double? pitch)
    {
        using var rule = deep ? CwRules.Choose(CwRules.DeepCw) : CwRules.Off(CwRules.DeepCw);
        var detector = new CwEnvelopeDetector(48000);

        detector.SetPassband(pitch, pitch is null ? null : 500);

        return detector;
    }

    [Theory]
    [InlineData(true, 600.0, "reader     DeepCW  (")]
    [InlineData(true, 440.0, "reader     the learned reader  (the radio's CW pitch is under 450 Hz")]
    [InlineData(false, 600.0, "reader     the learned reader  (DeepCW is switched off)")]
    [InlineData(true, null, "reader     the sender gate  (the radio has not said")]
    public void TheSheetNamesIt(bool deep, double? pitch, string starts)
        => Assert.StartsWith(starts, MainWindowViewModel.ReaderSheetLine(Detector(deep, pitch)), StringComparison.Ordinal);

    [Fact]
    public void NothingListeningSaysSo()
        => Assert.Equal("reader     none  (nothing is listening)", MainWindowViewModel.ReaderSheetLine(null));

    /// <remarks>A net holds no senders, so the line says so and does not credit the sequence reader, which did not run.</remarks>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void TheSendersLineDoesNotCreditAnother(bool deep)
        => Assert.StartsWith("not held  (", MainWindowViewModel.SendersForTheRecord(CwShapeSideReading.Nothing, Detector(deep, 600)), StringComparison.Ordinal);

    [Theory]
    [InlineData(600.0, "deepcw", "deepcw_on")]
    [InlineData(440.0, "learned", "pitch_under_450_hz")]
    public void TheListenRowNamesIt(double pitch, string token, string reason)
    {
        var rows = new Rows();

        AppEvents.CwListen(rows, new CwListenSample(0, 0, 0, 0, [], 3, "reading", null), reader: Detector(true, pitch).ReaderInForce);

        Assert.Equal(token, rows.Data!["reader"]);
        Assert.Equal(reason, rows.Data["readerReason"]);
    }

    /// <summary>Keeps the last row written.</summary>
    private sealed class Rows : ITelemetry
    {
        public IReadOnlyDictionary<string, object?>? Data { get; private set; }

        public long DroppedEventCount => 0;

        public void Write(TelemetryCategory category, string eventName, IReadOnlyDictionary<string, object?>? data = null, TelemetryLevel level = TelemetryLevel.Info)
            => Data = data;
    }
}
