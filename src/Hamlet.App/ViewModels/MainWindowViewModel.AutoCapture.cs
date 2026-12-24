using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using Hamlet.RadioEngine.Audio;
using Hamlet.RadioEngine.Bands;
using Hamlet.RadioEngine.Capture;
using Hamlet.RadioEngine.Civ;
using Hamlet.RadioEngine.Cw;
using Hamlet.RadioEngine.Rig;
using Hamlet.App.Telemetry;

namespace Hamlet.App.ViewModels;

/// <summary>
/// **HAMLET CAPTURES FOR ITSELF** (work instruction 549, HM-DEC-253): the automatic capture, started and stopped with
/// listening, ticked once a second, and the line under the terminal header that says what it is doing.
/// </summary>
/// <remarks>
/// <para>**THE OWNER, 2026-10-07:** *"I think you can figure something out to allow this unattended. Perhaps auto capture
/// on your side."* The engine decides (<see cref="CwAutoCapture"/>); this hands it the audio and what the app knows, and
/// shows what it says.</para>
/// <para>**IT ONLY READS.** Nothing here tunes, changes a mode or a setting, keys or transmits.</para>
/// </remarks>
public sealed partial class MainWindowViewModel
{
    private CwAutoCapture? _autoCapture;
    private DateTime _lastAutoTickUtc = DateTime.MinValue;
    private string _autoSheetExtra = string.Empty;
    private CwListenSampler _listenSampler = new();
    private long _lastQualityLetters = -1;

    // The capture under way when the senders were last noted, and the senders held when it began (work instruction 555).
    private string? _captureNoted;
    private string _sendersAtCaptureStart = "no capture under way";

    /// <summary>Where automatic captures go: <c>captures\auto</c> under Hamlet's data folder, and nothing else is ever deleted.</summary>
    internal static string AutoCaptureFolder => Path.Combine(CaptureFolder, "auto");

    /// <summary>The line under the terminal header while an automatic capture runs or is paused; empty otherwise.</summary>
    [ObservableProperty]
    private string _autoCaptureLine = string.Empty;

    /// <summary>The line's hover: where the files go.</summary>
    [ObservableProperty]
    private string _autoCaptureTip = string.Empty;

    /// <summary>
    /// Whether the line shows: it shares the hint's cell under the terminal header with the scan's line, so the one layout
    /// holds and nothing moves when it appears; a scan's own line wins, since a scan moving the dial ends a W1AW capture.
    /// </summary>
    public bool ShowsAutoCaptureLine => AutoCaptureLine.Length > 0 && CatchScanLine.Length == 0;

    /// <summary>Whether the hint shows: neither the scan nor the capture has anything to say.</summary>
    public bool ShowsTerminalHint => AutoCaptureLine.Length == 0 && CatchScanLine.Length == 0;

    partial void OnAutoCaptureLineChanged(string value) => HeaderLinesChanged();

    partial void OnCatchScanLineChanged(string value) => HeaderLinesChanged();

    private void HeaderLinesChanged()
    {
        OnPropertyChanged(nameof(ShowsAutoCaptureLine));
        OnPropertyChanged(nameof(ShowsTerminalHint));
    }

    /// <summary>The automatic capture, for the tests.</summary>
    internal CwAutoCapture? AutoCapture => _autoCapture;

    /// <summary>Start the automatic capture beside the decoder, on the same audio.</summary>
    /// <param name="source">The audio.</param>
    private void StartAutoCapture(IAudioSource source)
    {
        _autoCapture?.Dispose();
        // **THE DISK IS KEPT** (task 4): 10 GB at most, the oldest first, nothing under 20 GB free, nothing outside auto.
        _autoCapture = new CwAutoCapture(
            AutoCaptureFolder, W1awMorseFrequencies.Default, () => DateTime.UtcNow, disk: new AutoCaptureDisk(AutoCaptureFolder))
        {
            SheetExtra = () => Volatile.Read(ref _autoSheetExtra),
        };
        _autoCapture.Listen(source);
        _listenSampler = new CwListenSampler();
        _lastAutoTickUtc = DateTime.MinValue;

        // **WHAT THE TERMINAL PRINTS**, for the stray-letter trigger (task 2), on the chain's thread.
        if (_decoder is not null)
        {
            _decoder.CharacterSettled += OnSettledForAutoCapture;
        }
    }

    private void OnSettledForAutoCapture(CwCharacter character) => _autoCapture?.Character(character);

    /// <summary>Stop it: a capture under way ends, saying listening stopped.</summary>
    private void StopAutoCapture()
    {
        if (_decoder is not null)
        {
            _decoder.CharacterSettled -= OnSettledForAutoCapture;
        }

        _autoCapture?.Dispose();
        _autoCapture = null;
        ShowHeaderLine(string.Empty, string.Empty);
    }

    private readonly CwChecksWatch _checksWatch = new();

    /// <summary>
    /// **THE CHECK READINGS STOPPING AND COMING BACK** is recorded each time, and the operator is told once (work instruction 606, HM-DEC-310).
    /// </summary>
    /// <param name="listening">The detector listening.</param>
    internal void WatchTheChecks(CwEnvelopeDetector listening)
    {
        if (_checksWatch.Look(listening, listening.DimmingInForce, listening.LettersUnchecked) is not { } change)
        {
            return;
        }

        AppEvents.CwCheckReadings(_telemetry, change.Reason, listening.LettersUnchecked, listening.DimmingInForce, listening.CheckRestarts, listening.ChecksWillStartAgain);

        if (change.TellTheOperator)
        {
            Narrate(CwChecksWatch.FellBehindWords);
        }
    }

    /// <summary>What the automatic capture is told.</summary>
    /// <returns>What the app knows now.</returns>
    internal AutoCaptureConditions AutoConditionsNow()
    {
        var state = RigState;

        return new AutoCaptureConditions(
            IsDecoding,
            state[RigField.Mode] is { IsKnown: true, Number: { } mode } && CivValues.IsCw((CivMode)(int)mode),
            IsCatchScanning,
            state[RigField.Frequency] is { IsKnown: true, Number: { } read } ? (long)read : null,
            state.FilterBandwidthHz,
            _decoder?.ShapeSide.HeldSenders.Count ?? 0,
            _liveFeed?.Continuity.LostMilliseconds ?? 0,
            ParkIsOn);
    }

    /// <summary>Once a second, from the decode tick: what the app knows, handed to the automatic capture.</summary>
    private void TickAutoCapture()
    {
        if (_autoCapture is not { } auto)
        {
            return;
        }

        var now = DateTime.UtcNow;

        if (now - _lastAutoTickUtc < TimeSpan.FromSeconds(1))
        {
            return;
        }

        _lastAutoTickUtc = now;

        // **THE SHEET'S OWN LINES ARE COMPOSED HERE, ON THE APP'S THREAD**, and handed to the capture's as one string.
        Volatile.Write(ref _autoSheetExtra, AutoSheetLines());

        auto.Tick(AutoConditionsNow());

        // **THE SENDERS HELD WHEN THE CAPTURE BEGAN** (work instruction 555, task 2), noted on the first tick it is under way.
        if (auto.CaptureUnderWay != _captureNoted)
        {
            _captureNoted = auto.CaptureUnderWay;
            _sendersAtCaptureStart = _captureNoted is null
                ? "no capture under way"
                : string.Create(CultureInfo.InvariantCulture, $"{SendersForTheRecord(_decoder?.ShapeSide ?? CwShapeSideReading.Nothing)}  (at {now:HH:mm:ss} UTC, when the capture began)");
        }

        ShowHeaderLine(auto.Line, auto.Tip);

        if (_envelope is { } listening)
        {
            WatchTheChecks(listening);
        }

        // **AND THE TELEMETRY SAYS WHAT IS HAPPENING, EVERY TEN SECONDS** (task 3).
        if (_liveFeed?.Continuity is { } audio
            && _listenSampler.Sample(now, audio, _decoder?.ShapeSide ?? CwShapeSideReading.Nothing, CwHearing.ShapeLightWords, auto.CaptureUnderWay) is { } sample)
        {
            var (agc, agcSetBy) = AgcForTheRecord();

            AppEvents.CwListen(_telemetry, sample, AboutViewModel.AppVersion, _envelope?.PassbandRebuilds, agc, agcSetBy, _envelope?.BankLine(), WeakStationsOn, _envelope?.ShadowsLine(), _envelope?.ReaderInForce, _envelope?.DimmingInForce);
        }
    }

    /// <summary>
    /// What a Record sheet says about the radio and the shape side, for an automatic capture's sheet: the frequency and band
    /// from the radio, the printed sender's pitch and speed, every sender held, the audio line and every rig field with its
    /// provenance. The figures that need the recording in hand - its peak, the tone over it, the duty - are a Record press's.
    /// </summary>
    private string AutoSheetLines()
    {
        var shape = _decoder?.ShapeSide ?? CwShapeSideReading.Nothing;
        var lines = new List<string>
        {
            $"frequency  {CapturedFrequency()}",
            $"band       {CapturedBand()}",
            $"pitch      {PitchForTheRecord(shape)}",
            $"speed      {SpeedForTheRecord(shape)}",
            $"clusters   {_decoder?.GapClustersLine ?? "nobody printed"}  (the printed sender's letter and word gap clusters and its word line, work instruction 565, and the dah over dit the gate measured, HM-DEC-285)",
            $"senders    {SendersForTheRecord(shape, _envelope)}",
            ReaderSheetLine(_envelope),
            DimmedSheetLine(shape, _envelope),
            $"at start   {_sendersAtCaptureStart}",
            $"version    {AboutViewModel.AppVersion}",
            $"rebuilds   {(_envelope is { } env ? string.Create(CultureInfo.InvariantCulture, $"{env.PassbandRebuilds}  (times the detector rebuilt its passband since listening started)") : "not counted  (nothing is listening)")}",
            $"audio      {(_liveFeed?.Continuity is { } audio ? audio.SheetLine + "  (since the decoder started listening)" : "not counted  (nothing is listening)")}",
            AgcSheetLine(),
            WeakStationsSheetLine(),
            $"bank       {_envelope?.BankLine() ?? "not running  (nothing is listening)"}  (the lane bank, work instruction 569)",
            string.Format(CultureInfo.InvariantCulture, "composed   {0:yyyy-MM-dd HH:mm:ss} UTC  (these lines, as the app last had them)", DateTime.UtcNow),
            string.Empty,
        };

        foreach (var value in RigState.All())
        {
            lines.Add($"{value.Field,-20} " + (value.IsKnown ? value.Text : value.State.ToString().ToLowerInvariant()));
        }

        return string.Join(Environment.NewLine, lines);
    }
}
