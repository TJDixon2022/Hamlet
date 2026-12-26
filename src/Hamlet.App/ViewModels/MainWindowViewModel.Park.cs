using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Hamlet.App.Settings;
using Hamlet.App.Telemetry;
using Hamlet.App.Controls;
using Hamlet.RadioEngine.Audio;
using Hamlet.RadioEngine.Capture;
using Hamlet.RadioEngine.Civ;
using Hamlet.RadioEngine.Cw;
using Hamlet.RadioEngine.Rig;

namespace Hamlet.App.ViewModels;

/// <summary>
/// **PARK AND RECORD, ON THE CW TAB** (work instruction 607, HM-DEC-313). Tim, 2026-12-23: *"I wanted a mode where I'd sit on a site that is known for
/// activity and then stuff would record automatically for me."* And of the plan: *"Yes, and make it easy for me to turn on and off."*
/// </summary>
/// <remarks>
/// <para>The engine records and sorts (<see cref="ParkStation"/>); this gives it the sound and what the radio says, four times a second, and shows its
/// line where the W1AW capture's stands.</para>
/// <para>**IT ONLY LISTENS.** Nothing here tunes, changes a setting on the radio, keys or transmits.</para>
/// </remarks>
public sealed partial class MainWindowViewModel
{
    /// <summary>The button's hover.</summary>
    public const string ParkTip =
        "Park on a busy spot in the CW part of a band, press this, and walk away. Hamlet records everything it hears until you press it again, "
        + "overnight if you like, then goes back over it and keeps the stretches with Morse in them, and one untouched minute every half hour, whatever is in it. It hears no more than the radio's "
        + "filter lets through, so what is outside the filter is missed. It never moves the dial and never transmits, and it keeps this PC from going to "
        + "sleep while it is on, though the screen may go dark.";

    /// <summary>The list button's hover.</summary>
    public const string CaughtTip =
        "Opens the list of what Park & record caught, newest first, with when, where, how fast and how it starts. The number is how many were "
        + "kept since you last looked.";

    // How long a refusal stands in the line's place before the line comes back.
    private static readonly TimeSpan RefusalStands = TimeSpan.FromSeconds(8);

    private readonly DispatcherTimer _parkTimer;
    private ParkStation? _park;
    private ParkState? _parkSaid;
    private volatile bool _liveIsBehind;
    private (string Line, string Tip) _autoSays = (string.Empty, string.Empty);
    private string _parkRefusal = string.Empty;
    private DateTime _parkRefusalUntil;

    /// <summary>Whether it is on.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ParkLabel))]
    private bool _parkIsOn;

    /// <summary>How many recordings were kept since he last closed the list.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CaughtLabel))]
    private int _caughtNew;

    private (int Kept, int Left)? _caughtCounted;

    /// <summary>The list button's words.</summary>
    public string CaughtLabel => CaughtNew > 0 ? $"Caught · {CaughtNew} new" : "Caught";

    /// <summary>The button's words.</summary>
    public string ParkLabel => ParkIsOn ? "Stop recording" : "Park & record";

    /// <summary>Where parked recordings go: <c>captures\parked</c>, a folder with a limit of its own.</summary>
    internal static string ParkedFolder => Path.Combine(CaptureFolder, "parked");

    /// <summary>Makes the station; a test gives its own disk, clock or Windows.</summary>
    internal Func<Func<bool>, ParkStation> MakePark { get; set; } = mayRead => new ParkStation(ParkedFolder, () => DateTime.UtcNow, mayRead);

    /// <summary>The sound cards there are now; a test names its own.</summary>
    internal Func<IReadOnlyList<AudioDevice>> SoundCards { get; set; } = () => new WasapiAudioDevices().List();

    /// <summary>The station, for the tests.</summary>
    internal ParkStation Park => _park ??= OpenStation();

    private ParkStation OpenStation()
    {
        var park = MakePark(() => !_liveIsBehind);

        park.Library.Changed += () => AppEvents.CwLibrary(_telemetry, park.Library.State);

        return park;
    }

    /// <summary>One press on, one press off.</summary>
    [RelayCommand]
    private async Task ToggleParkAsync()
    {
        if (ParkIsOn)
        {
            HoldRecording();
            TurnParkOff();
            return;
        }

        if (IsCatchScanning)
        {
            Narrate("Park & record was not started, because the scan is moving the dial and this records one spot. Stop the scan and press it again.");
            return;
        }

        // **IF HAMLET IS NOT LISTENING, THE PRESS STARTS LISTENING TOO**: the same connection the Connect button makes.
        if (!IsConnected && !string.IsNullOrWhiteSpace(SelectedPort))
        {
            await ConnectToAsync(SelectedPort);
        }

        if (!IsConnected && WaitsInstead())
        {
            return;
        }

        if (!IsConnected)
        {
            RefuseInTheLine("recording not started · no radio answered");
            return;
        }

        if (!IsDecoding)
        {
            StartDecoding();
        }

        // Turned on with the training radio, it takes the first real sound card he connects.
        _settings.ParkedDevice = _audioInput is { IsSimulated: false } card ? card.DeviceName : string.Empty;
        TurnParkOn();
        UsedPark();
    }

    /// <summary>Hamlet has opened: sort what the last one left, and go on recording if it was recording when it closed.</summary>
    internal void OpenPark()
    {
        Park.Open();

        if (_settings.LibraryAddress.Length > 0)
        {
            Park.UseLibrary(_settings.LibraryAddress);
        }

        if (_settings.ParkAndRecord && TurnParkOn())
        {
            Narrate("Park & record was on when Hamlet closed, so it is on again.");
        }

        _parkTimer.Start();
        OpenUnattended();
    }

    private bool TurnParkOn()
    {
        var on = Park.TurnOn() is null;

        KeepPark(on);

        if (on)
        {
            // The scan's last words stand in the same place, and it cannot start while this is on.
            CatchScanLine = string.Empty;
            ParkHears(_audioInput);
        }

        _parkTimer.Start();
        TickPark();

        return on;
    }

    private void TurnParkOff()
    {
        Park.TurnOff("he turned it off");
        Park.Listen(null);
        KeepPark(false);
        TickPark();
    }

    private void KeepPark(bool on)
    {
        ParkIsOn = on;

        // A hidden window's radio is not asked anything, except while this needs to know where the dial is.
        if (_rigMonitor is not null)
        {
            _rigMonitor.IsWatching = _windowVisible || on;
        }

        _settings.ParkAndRecord = on;
        SettingsStore.Save(_settings);
    }

    /// <summary>Give it the sound, where it is on and the sound is from the card he turned it on with.</summary>
    /// <param name="source">What Hamlet is listening to, or null.</param>
    internal void ParkHears(IAudioSource? source)
    {
        if (!ParkIsOn)
        {
            return;
        }

        if (source is { IsSimulated: false } && _settings.ParkedDevice.Length == 0)
        {
            _settings.ParkedDevice = source.DeviceName;
        }

        Park.Listen(source is { IsSimulated: false } && source.DeviceName != _settings.ParkedDevice ? null : source);
    }

    /// <summary>Four times a second while it is on or sorting.</summary>
    internal void TickPark()
    {
        if (_park is not { } park)
        {
            return;
        }

        _liveIsBehind = _envelope?.DimmingInForce == CwDimming.ChecksBehind;

        if (park.Tick(ParkConditionsNow()))
        {
            OpenTheSoundCardAgain();
        }

        if (ParkIsOn && !park.On)
        {
            // A limit ended it, and the line says which. It is not on again by itself after a restart.
            park.Listen(null);
            KeepPark(false);
            TryRecordingLater();
        }

        if (park.State != _parkSaid)
        {
            _parkSaid = park.State;
            AppEvents.CwPark(_telemetry, _parkSaid, park.Recorded.TotalMinutes, park.Kept, park.Left, park.HoldsAwake, park.Minutes);
        }

        ShowHeaderLine(_autoSays.Line, _autoSays.Tip);

        if (_caughtCounted != (park.Kept, park.Left))
        {
            _caughtCounted = (park.Kept, park.Left);
            _ = CountCaughtAsync();
        }

        if (!park.On && park.Left == 0)
        {
            _parkTimer.Stop();
        }
    }

    /// <summary>Count what is new, off the screen's thread: a season of nights is many small files.</summary>
    internal async Task CountCaughtAsync()
    {
        var (folder, seen) = (ParkedFolder, _settings.CaughtSeenUtc);

        try
        {
            CaughtNew = await Task.Run(() => ParkCatches.CountNew(folder, seen)).ConfigureAwait(true);
        }
        catch (Exception)
        {
            // Never-throw (§8): a folder that will not be read leaves the count as it was, and the list says what there is.
        }
    }

    /// <summary>Open the list of what was caught.</summary>
    [RelayCommand]
    private async Task OpenCaughtAsync()
    {
        var owner = (Avalonia.Application.Current?.ApplicationLifetime as Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime)?.MainWindow;

        if (owner is null)
        {
            return;
        }

        var opened = DateTime.UtcNow;
        var caught = await MakeCaughtAsync();

        await new Views.CaughtWindow { DataContext = caught }.ShowDialog(owner);
        CaughtClosed(caught, opened);
    }

    /// <summary>The list as it stands now.</summary>
    /// <returns>The list.</returns>
    internal async Task<CaughtViewModel> MakeCaughtAsync()
    {
        var (folder, seen, left) = (ParkedFolder, _settings.CaughtSeenUtc, _park?.Left ?? 0);

        try
        {
            return new CaughtViewModel(folder, await Task.Run(() => ParkCatches.Read(folder, seen)).ConfigureAwait(true), left, SettingsStore.OpenFolder,
                new CaughtLibrary(Park.Library, _settings.LibraryAddress, KeepLibrary));
        }
        catch (Exception)
        {
            // Never-throw (§8): a folder that will not be read is an empty list, and the folder is still his to open.
            return new CaughtViewModel();
        }
    }

    /// <summary>The list has closed: what he deleted goes, and what was kept before he opened it is no longer new.</summary>
    /// <param name="caught">The list.</param>
    /// <param name="openedUtc">When it was opened.</param>
    internal void CaughtClosed(CaughtViewModel caught, DateTime openedUtc)
    {
        caught.Close();
        _settings.CaughtSeenUtc = openedUtc;
        SettingsStore.Save(_settings);
        _ = CountCaughtAsync();
    }

    // One that cannot be used is not kept: it may be one with a key in it.
    private void KeepLibrary(string address)
    {
        _settings.LibraryAddress = Park.UseLibrary(address) ? address.Trim() : string.Empty;
        SettingsStore.Save(_settings);
    }

    private ParkConditions ParkConditionsNow()
    {
        var state = RigState;
        var mode = state[RigField.Mode];
        var sending = state[RigField.TransmitStatus];

        return new ParkConditions(
            mode is { IsKnown: true, Number: { } number } ? CivValues.IsCw((CivMode)(int)number) : null,
            DecodingIsSuspended || sending is { IsKnown: true, Number: 1 },
            new ParkRadio(
                state[RigField.Frequency] is { IsKnown: true, Number: { } hz } ? (long)hz : null,
                mode.IsKnown ? mode.Text : string.Empty,
                state.FilterBandwidthHz,
                state[RigField.CwPitch] is { IsKnown: true, Number: > 0 and { } pitch } ? pitch : null),
            Volatile.Read(ref _autoSheetExtra),
            _settings.CwPitchHz,
            NoRadioWords);
    }

    // **THE SAME CARD OR NONE**: with the radio's gone Windows offers a microphone, and a room is not to be recorded.
    private void OpenTheSoundCardAgain()
    {
        // Where none was ever taken and none opened, there is no card to be true to yet.
        var first = _settings.ParkedDevice.Length == 0 && _audioInput is null;

        if (_rig is not { } rig || (!first && !SoundCards().Any(c => c.Name == _settings.ParkedDevice)))
        {
            return;
        }

        StartDecoding(keepTerminal: true);

        // Both hold the decoder they were given, and this is another.
        Scan.Attach(rig, _rigMonitor, _decoder, SpectrumSource);
        AutoCall.Attach(rig, _rigMonitor, _decoder);
    }

    private void RefuseTheScanForPark()
        => RefuseInTheLine("scan not started · Park & record is on, and a scan would move the dial");

    private void RefuseInTheLine(string words)
    {
        _parkRefusal = words;
        _parkRefusalUntil = DateTime.UtcNow + RefusalStands;
        UiTimers.PostAfter(RefusalStands, () => ShowHeaderLine(_autoSays.Line, _autoSays.Tip), DispatcherPriority.Background);
        ShowHeaderLine(_autoSays.Line, _autoSays.Tip);
    }

    /// <summary>The one line under the terminal's header: a refusal while it stands, then this, then the automatic capture's.</summary>
    /// <param name="auto">The automatic capture's line.</param>
    /// <param name="tip">Its hover.</param>
    private void ShowHeaderLine(string auto, string tip)
    {
        _autoSays = (auto, tip);

        var park = DateTime.UtcNow < _parkRefusalUntil ? _parkRefusal : _park?.Line ?? string.Empty;

        AutoCaptureLine = park.Length > 0 ? park : auto;
        AutoCaptureTip = park.Length > 0 ? $"What is kept goes in {_park?.Folder ?? ParkedFolder}, each stretch a .wav with a .txt and a .json beside it." : tip;
    }

    /// <summary>Hamlet is closing: the last piece is closed, and it is on again when Hamlet next opens if it was on.</summary>
    private void ClosePark()
    {
        _parkTimer.Stop();
        CloseUnattended();
        _park?.Dispose();
        _park = null;
    }
}
