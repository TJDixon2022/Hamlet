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

    /// <remarks>The sheet says which part of the filter DeepCW does not hear, and nothing where it hears it all (work instruction 609).</remarks>
    [Fact]
    public void TheSheetNamesWhatIsNotHeard()
    {
        Assert.Contains("350 to 400 Hz of the filter", MainWindowViewModel.ReaderSheetLine(Detector(true, 600)), StringComparison.Ordinal);
        Assert.DoesNotContain("of the filter", MainWindowViewModel.ReaderSheetLine(Detector(true, 700)), StringComparison.Ordinal);
    }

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
    [InlineData(600.0, "deepcw", "deepcw_on", "350 to 400 Hz")]
    [InlineData(700.0, "deepcw", "deepcw_on", null)]
    [InlineData(440.0, "learned", "pitch_under_450_hz", null)]
    public void TheListenRowNamesIt(double pitch, string token, string reason, string? notRead)
    {
        var rows = new Rows();

        AppEvents.CwListen(rows, new CwListenSample(0, 0, 0, 0, [], 3, "reading", null), reader: Detector(true, pitch).ReaderInForce);

        Assert.Equal(token, rows.Data!["reader"]);
        Assert.Equal(reason, rows.Data["readerReason"]);
        Assert.Equal(notRead, rows.Data["filterNotRead"]);
    }

    /// <remarks>
    /// **HOW MANY LETTERS WERE DIMMED, AND BY WHICH RULE** (work instruction 605, §8.1): the sheet's `dimmed` line, with the rule in force now.
    /// </remarks>
    [Theory]
    [InlineData(true, 600.0, "where the same sound read at 0.90 and 1.25 times the speed does not give the same letter")]
    [InlineData(false, 600.0, "where the network's probability is under one half  (the check readings are switched off)")]
    [InlineData(true, 440.0, "where the reader's probability is under one half  (the check readings are DeepCW's, and it is not reading)")]
    public void TheSheetCountsTheDimmed(bool checks, double pitch, string rule)
    {
        var shape = CwShapeSideReading.Nothing with { LettersPrinted = 41, LettersUnbacked = 3, LettersUnderHalf = 1 };

        Assert.Equal(
            "dimmed     4 of 41 letters since listening started, 3 by the check readings and 1 by probability; a letter dims now " + rule,
            MainWindowViewModel.DimmedSheetLine(shape, Checked(checks, pitch)));
        Assert.Equal("dimmed     not counted  (nothing is listening)", MainWindowViewModel.DimmedSheetLine(shape, null));
    }

    /// <remarks>The row counts the ten seconds' own letters, not the session's, and names the rule and its reason.</remarks>
    [Theory]
    [InlineData(true, "check_readings", "check_readings_on")]
    [InlineData(false, "probability_under_half", "check_readings_off")]
    public void TheListenRowCountsTheDimmed(bool checks, string token, string reason)
    {
        var rows = new Rows();
        var sampler = new CwListenSampler();
        var clock = new DateTime(2026, 12, 22, 12, 0, 0, DateTimeKind.Utc);

        sampler.Sample(clock, AudioContinuity.None, CwShapeSideReading.Nothing with { LettersPrinted = 9, LettersUnbacked = 2 }, "reading", null);

        var sample = sampler.Sample(clock.AddSeconds(10), AudioContinuity.None, CwShapeSideReading.Nothing with { LettersPrinted = 20, LettersUnbacked = 5, LettersUnderHalf = 1 }, "reading", null)!;

        AppEvents.CwListen(rows, sample, dimming: Checked(checks, 600).DimmingInForce);

        Assert.Equal((11L, 4L, 3L, 1L), (rows.Data!["lettersPrinted10s"], rows.Data["lettersDimmed10s"], rows.Data["dimmedByCheckReadings10s"], rows.Data["dimmedByProbability10s"]));
        Assert.Equal((token, reason), (rows.Data["dimming"], rows.Data["dimmingReason"]));
    }

    /// <remarks>A reading that fell behind is a warning with a stable reason; one that keeps up says nothing.</remarks>
    [Fact]
    public void FallingBehindHasAReason()
    {
        var rows = new Rows();

        Assert.Null(Look(new CwChecksWatch(), Checked(true, 600)));
        Assert.Null(Look(new CwChecksWatch(), Checked(false, 600)));

        AppEvents.CwCheckReadings(rows, CwDimming.Behind, 7, CwDimming.ChecksBehind, 1, true);

        Assert.Equal(("degraded", "check_readings_behind", "probability_under_half"), (rows.Data!["outcome"], rows.Data["reason"], rows.Data["dimming"]));
        Assert.Equal(TelemetryLevel.Warn, rows.Level);

        var why = Assert.IsType<Dictionary<string, object?>>(rows.Data["determinedBy"]);

        Assert.Equal((7L, false, 1, true), (why["lettersUnchecked"], why["stillReading"], why["restarts"], why["willStartAgain"]));
    }

    /// <summary>And their return is news of its own, with a reason of its own, and no warning (work instruction 606).</summary>
    [Fact]
    public void ComingBackHasAReason()
    {
        var rows = new Rows();

        AppEvents.CwCheckReadings(rows, CwDimming.CaughtUp, 7, CwDimming.Checks, 1, false);

        Assert.Equal(("proceeded", "check_readings_caught_up", "check_readings"), (rows.Data!["outcome"], rows.Data["reason"], rows.Data["dimming"]));
        Assert.Equal(TelemetryLevel.Info, rows.Level);
    }

    /// <summary>Every stop and every return is recorded once, and the operator is told of the first stop and of no other (work instruction 606).</summary>
    [Fact]
    public void EveryStopAndReturnIsRecordedAndHeIsToldOnce()
    {
        var watch = new CwChecksWatch();
        var evening = new object();

        Assert.Null(watch.Look(evening, CwDimming.Checks, 0));
        Assert.Equal(new CwChecksWatch.Change("check_readings_behind", true), watch.Look(evening, CwDimming.ChecksBehind, 0));
        Assert.Null(watch.Look(evening, CwDimming.ChecksBehind, 4));

        // The dial went where DeepCW does not read: neither a stop nor a return.
        Assert.Null(watch.Look(evening, CwDimming.NotDeepCw, 4));
        Assert.Equal(new CwChecksWatch.Change("check_readings_caught_up", false), watch.Look(evening, CwDimming.Checks, 9));
        Assert.Null(watch.Look(evening, CwDimming.Checks, 9));
        Assert.Equal(new CwChecksWatch.Change("check_readings_behind", false), watch.Look(evening, CwDimming.ChecksBehind, 9));

        // Another listening session starts from nothing.
        Assert.Equal(new CwChecksWatch.Change("check_readings_behind", true), watch.Look(new object(), CwDimming.ChecksBehind, 0));
    }

    /// <summary>Letters that went without an answer while the readings ran are recorded once and not told; a failure is recorded with its own reason.</summary>
    [Fact]
    public void ALateAnswerAndAFailureAreRecordedAndNotTold()
    {
        var late = new CwChecksWatch();
        var broken = new CwChecksWatch();

        Assert.Equal(new CwChecksWatch.Change("check_readings_behind", false), late.Look(this, CwDimming.Checks, 1));
        Assert.Null(late.Look(this, CwDimming.Checks, 2));
        Assert.Equal(new CwChecksWatch.Change("check_readings_failed", false), broken.Look(this, CwDimming.ChecksFailed, 0));
        Assert.Null(broken.Look(this, CwDimming.ChecksFailed, 3));
    }

    /// <summary>
    /// **AND THE WINDOW SAYS IT** (work instruction 606): a detector whose check readings fall behind puts the words on the status line and a row in the
    /// record, both once; when they come back there is a second row and nothing more on the line.
    /// </summary>
    [Fact]
    public void TheOperatorIsToldOnTheStatusLine()
    {
        const int Slow = 4000;
        var folder = Directory.CreateTempSubdirectory("hamlet-checks-").FullName;
        using var hold = new ManualResetEventSlim();
        var detector = Listening(Slow);
        var checks = detector.Checks!;

        checks.InBackground = true;
        checks.SlowForTests = hold.Wait;

        void Hear(int seconds)
        {
            for (var i = 0; i < seconds * Slow; i++)
            {
                checks.Push(0);
            }
        }

        using (var telemetry = new JsonlTelemetry(folder, "606", _ => true))
        {
            var window = new MainWindowViewModel(new Hamlet.App.Settings.AppSettings { ReconnectOnStartup = false }, telemetry);

            window.WatchTheChecks(detector);
            Assert.NotEqual(CwChecksWatch.FellBehindWords, window.StatusText);

            Hear(11);
            window.WatchTheChecks(detector);
            Assert.Equal(CwChecksWatch.FellBehindWords, window.StatusText);

            window.NarrateForTests("something else", "");
            window.WatchTheChecks(detector);
            hold.Set();
            checks.CatchUpForTests();
            Hear(31);
            window.WatchTheChecks(detector);
            Assert.Equal("something else", window.StatusText);
        }

        var rows = Directory.GetFiles(folder, "*.jsonl").SelectMany(File.ReadAllLines).Where(l => l.Contains("\"cw_check_readings\"", StringComparison.Ordinal)).ToList();

        Directory.Delete(folder, true);

        Assert.Equal(2, rows.Count);
        Assert.Contains("\"check_readings_behind\"", rows[0], StringComparison.Ordinal);
        Assert.Contains("\"restarts\":0,\"willStartAgain\":true", rows[0], StringComparison.Ordinal);
        Assert.Contains("\"check_readings_caught_up\"", rows[1], StringComparison.Ordinal);
        Assert.Contains("\"restarts\":1,\"willStartAgain\":false", rows[1], StringComparison.Ordinal);
    }

    private static CwEnvelopeDetector Listening(int sampleRate)
    {
        using var deep = CwRules.Choose(CwRules.DeepCw);
        using var on = CwRules.Choose(CwRules.CheckReadings);
        var detector = new CwEnvelopeDetector(sampleRate);

        detector.SetPassband(600, 500);

        return detector;
    }

    private static CwChecksWatch.Change? Look(CwChecksWatch watch, CwEnvelopeDetector detector)
        => watch.Look(detector, detector.DimmingInForce, detector.LettersUnchecked);

    private static CwEnvelopeDetector Checked(bool checks, double pitch)
    {
        using var rule = checks ? CwRules.Choose(CwRules.CheckReadings) : CwRules.Off(CwRules.CheckReadings);

        return Detector(true, pitch);
    }

    /// <summary>Keeps the last row written.</summary>
    private sealed class Rows : ITelemetry
    {
        public IReadOnlyDictionary<string, object?>? Data { get; private set; }

        public TelemetryLevel Level { get; private set; }

        public long DroppedEventCount => 0;

        public void Write(TelemetryCategory category, string eventName, IReadOnlyDictionary<string, object?>? data = null, TelemetryLevel level = TelemetryLevel.Info)
            => (Data, Level) = (data, level);
    }
}
