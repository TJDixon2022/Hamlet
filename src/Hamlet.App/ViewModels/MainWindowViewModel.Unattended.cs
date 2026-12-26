using Avalonia.Threading;
using Hamlet.App.Settings;
using Hamlet.App.Startup;
using Hamlet.App.Telemetry;
using Hamlet.RadioEngine.Capture;
using Hamlet.RadioEngine.Rig;
using Hamlet.RadioEngine.Transport;

namespace Hamlet.App.ViewModels;

/// <summary>
/// **HE TURNS THE RADIO ON, AND THAT IS ALL** (work instruction 610, HM-DEC-316). Tim, 2026-12-25: *"the key here is totally unattended running. I turn the radio on,
/// that is all."*
/// </summary>
/// <remarks>
/// <para>Hamlet opens at sign-in, turns Park and record on, and looks for the radio until it answers, however long that takes. When the radio goes it looks
/// again, and the same session goes on.</para>
/// <para>**NOTHING IS WRITTEN TO A RADIO FOUND THIS WAY.** Finding it is one read of its frequency; the tab's mode and receive settings wait until he changes tab.</para>
/// </remarks>
public sealed partial class MainWindowViewModel
{
    // How long after a limit or another Hamlet refused a recording it is tried again.
    private static readonly TimeSpan RecordAgainAfter = TimeSpan.FromMinutes(10);

    // How often a radio nobody is watching is asked whether it is still there.
    private static readonly TimeSpan AskAfter = TimeSpan.FromSeconds(10);

    private readonly DispatcherTimer _radioTimer;
    private readonly HashSet<string> _hungPorts = new(StringComparer.OrdinalIgnoreCase);
    private RadioWait? _radioWait;
    private Task? _radioTry;
    private bool _looking;
    private bool _radioLetGo;
    private bool _unattendedClosed;
    private long _radioSaid;
    private DateTime _askedRadio;
    private DateTime _recordAgainAt;
    private RadioTry _lastTry = RadioTry.Silent;
    private (string Doing, string Reason)? _waitSaid;

    /// <summary>What it reaches outside Hamlet, given by the app; null in a test that does not give its own, and then none of this runs.</summary>
    internal UnattendedParts? Unattended { get; init; }

    private bool RunsUnattended => Unattended is not null && _settings.RecordsUnattended == true;

    private bool OnTheRadio => IsConnected && _rig is { IsSimulated: false };

    private bool OnTheTrainingRadio => IsConnected && _rig is { IsSimulated: true };

    // Why there is nothing to record from, for the line; null where that is not for this to say.
    private string? NoRadioWords
        => !RunsUnattended || IsConnected ? null
            : _radioLetGo ? ParkStation.DisconnectedWords
            : _lastTry == RadioTry.Refused ? ParkStation.PortBusyWords
            : ParkStation.RadioOffWords;

    // On by itself where Park and record has been used, and off for a new user.
    private bool DecideUnattended()
    {
        if (Unattended is null)
        {
            return false;
        }

        if (_settings.RecordsUnattended is null)
        {
            _settings.RecordsUnattended = _settings.ParkAndRecord || _settings.ParkedDevice.Length > 0 || _settings.LibraryAddress.Length > 0 || _settings.CaughtSeenUtc is not null;
            SettingsStore.Save(_settings);
        }

        return RunsUnattended;
    }

    private void OpenUnattended()
    {
        if (Unattended is not { } parts)
        {
            return;
        }

        // An older Hamlet kept only the last port chosen, which may be the training radio.
        if (_settings.RadioPort.Length == 0 && _settings.LastPort is { Length: > 0 } last && last != TrainingRadio)
        {
            _settings.RadioPort = last;
        }

        _radioWait = new RadioWait(parts.Clock(), parts.AtSignIn);
        KeepTheSignInEntry(parts);
        StartLooking();
    }

    /// <summary>The setting was switched: it holds at once.</summary>
    internal void UnattendedSwitched()
    {
        if (Unattended is not { } parts)
        {
            return;
        }

        KeepTheSignInEntry(parts);
        StartLooking();
    }

    private void KeepTheSignInEntry(UnattendedParts parts)
    {
        var on = RunsUnattended;

        if (!parts.SignIn.Set(on))
        {
            AppEvents.RadioWaited(_telemetry, on ? "waiting" : "off", "sign_in_entry_not_changed");
            StatusText = on ? "Windows would not have Hamlet open at sign-in, so open it yourself after a restart" : "Windows would not take Hamlet out of what opens at sign-in";
        }
    }

    private void StartLooking()
    {
        if (RunsUnattended && _radioWait is not null)
        {
            _radioTimer.Start();
        }
        else
        {
            _radioTimer.Stop();
        }
    }

    private void CloseUnattended()
    {
        _unattendedClosed = true;
        _radioTimer.Stop();
    }

    // His first press is his using it.
    private void UsedPark()
    {
        if (Unattended is null || !ParkIsOn)
        {
            return;
        }

        _settings.RecordingHeld = false;

        if (_settings.RecordsUnattended is null)
        {
            _settings.RecordsUnattended = true;
            UnattendedSwitched();
        }

        SettingsStore.Save(_settings);
    }

    // Pressed with no radio there: it is on, and waits.
    private bool WaitsInstead()
    {
        if (!RunsUnattended)
        {
            return false;
        }

        _radioLetGo = false;
        TurnParkOn();
        UsedPark();

        return true;
    }

    // Stop holds until the radio has been off.
    private void HoldRecording() => _settings.RecordingHeld = RunsUnattended;

    private void TryRecordingLater()
    {
        if (Unattended is { } parts)
        {
            _recordAgainAt = parts.Clock() + RecordAgainAfter;
        }
    }

    private void RememberTheRadio(string port)
    {
        _radioLetGo = false;
        _radioSaid = 0;

        if (port != TrainingRadio)
        {
            _settings.RadioPort = port;
            _radioWait?.Answered(Unattended!.Clock());
        }
    }

    // As though the tab had been written already, so that neither the dial being read nor his turning it writes one: only his changing tab does.
    private void LeaveTheRadioAsItIs()
    {
        _tabWrittenFor = OperatingMode;
        _conditionsSetForTab = OperatingMode;
        LastReceiverSetup = [];
        _modeFollow = IsVoiceMode ? _modeFollow.SuspendedByOperator() : _modeFollow.Rearmed();
        ModeFollowSuspended = _modeFollow.Suspended;
    }

    // A press on Connect while a port is being asked: whether that found the radio.
    private async Task<bool> RadioFoundMeanwhileAsync()
    {
        if (_radioTry is { IsCompleted: false } trying && Unattended is { } parts)
        {
            await Task.WhenAny(trying, Task.Delay(parts.TryLimit));
        }

        return IsConnected;
    }

    /// <summary>Once a second: see whether the radio still answers, look for it where it does not, and record.</summary>
    /// <returns>A task that ends when this look has.</returns>
    internal async Task LookForTheRadioAsync()
    {
        if (_looking || _unattendedClosed || !RunsUnattended || Unattended is not { } parts || _radioWait is not { } wait)
        {
            return;
        }

        _looking = true;

        try
        {
            await LookAsync(parts, wait).ConfigureAwait(true);
        }
        catch (Exception)
        {
            // Never-throw (§8): this runs on a timer nobody awaits, and the next look is a second away.
        }
        finally
        {
            _looking = false;
        }

        SayTheWait();
    }

    private async Task LookAsync(UnattendedParts parts, RadioWait wait)
    {
        if (OnTheRadio)
        {
            HearTheRadio(parts, wait);
        }

        var looks = !_radioLetGo && !OnTheTrainingRadio;

        if (looks && wait.IsOff(parts.Clock()))
        {
            if (OnTheRadio)
            {
                await TearDownRigAsync().ConfigureAwait(true);
                wait.LookAgain(parts.Clock());
                _lastTry = RadioTry.Silent;
                StatusText = "The radio stopped answering, so Hamlet is waiting for it";
            }

            if (_settings.RecordingHeld)
            {
                _settings.RecordingHeld = false;
                SettingsStore.Save(_settings);
            }
        }

        // On the training radio too, where the line says that it is not the radio.
        if (!ParkIsOn && !_settings.RecordingHeld && !IsCatchScanning && parts.Clock() >= _recordAgainAt && !TurnParkOn())
        {
            TryRecordingLater();
        }

        if (!looks || IsConnected || wait.Next(parts.Clock(), _settings.RadioPort, parts.Ports(), _hungPorts) is not { } port)
        {
            return;
        }

        _radioTry = TryAsync(parts, wait, port);
        await _radioTry.ConfigureAwait(true);
    }

    // Whether it has said anything since the last look. Where nothing on screen asks it, it is asked for its frequency now and then.
    private void HearTheRadio(UnattendedParts parts, RadioWait wait)
    {
        if (_rig is not Ic7300Rig radio)
        {
            return;
        }

        var now = parts.Clock();

        if (radio.Link.InboundFromRadio is var said && said != _radioSaid)
        {
            _radioSaid = said;
            wait.Answered(now);
        }

        if (_rigMonitor is { IsWatching: false } monitor && now - _askedRadio >= AskAfter)
        {
            _askedRadio = now;
            _ = monitor.RefreshAsync(RigField.Frequency);
        }
    }

    // Off the screen's thread: opening a port can take seconds, and some never come back.
    private async Task TryAsync(UnattendedParts parts, RadioWait wait, string port)
    {
        var asking = Task.Run(() => AskAsync(parts, port));

        if (await Task.WhenAny(asking, Task.Delay(parts.TryLimit)).ConfigureAwait(true) != asking)
        {
            _hungPorts.Add(port);
            _ = LetGoWhenItComesBackAsync(asking, port);
            Came(RadioTry.Hung);
            return;
        }

        var (rig, rigPort, came) = await asking.ConfigureAwait(true);

        if (rig is null)
        {
            Came(came);
            return;
        }

        if (IsConnected || _unattendedClosed || !RunsUnattended)
        {
            await PutAwayAsync(rig).ConfigureAwait(true);
            return;
        }

        if (!AvailablePorts.Contains(port))
        {
            AvailablePorts.Add(port);
        }

        Came(came);
        await AttachAsync(rig, rigPort, port, remember: true, byWaiting: true).ConfigureAwait(true);

        void Came(RadioTry what)
        {
            wait.Tried(port, _settings.RadioPort, what, parts.Clock());

            // Another device's port says nothing of the radio's own.
            if (what == RadioTry.Answered || string.Equals(port, _settings.RadioPort, StringComparison.OrdinalIgnoreCase))
            {
                _lastTry = what;
            }
        }
    }

    private static async Task<(IRig? Rig, ISerialPort? Port, RadioTry Came)> AskAsync(UnattendedParts parts, string port)
    {
        var (rig, rigPort) = parts.Open(port);

        try
        {
            // **AS ITSELF**: a frame from the IC-7300's own address. The link takes an answer from any, and another make of radio on another port may give one.
            if (await rig.ConnectAsync().ConfigureAwait(false) && rig is not Ic7300Rig { Link.InboundFromRadio: 0 })
            {
                return (rig, rigPort, RadioTry.Answered);
            }
        }
        catch (Exception)
        {
            // A port that went while it was being asked. It is put away below like one where nothing answered.
        }

        var refused = rig is Ic7300Rig { PortRefused: true };

        await PutAwayAsync(rig).ConfigureAwait(false);

        return (null, null, refused ? RadioTry.Refused : RadioTry.Silent);
    }

    private static async Task PutAwayAsync(IRig rig)
    {
        try
        {
            await rig.DisconnectAsync().ConfigureAwait(false);
            (rig as IDisposable)?.Dispose();
        }
        catch (Exception)
        {
            // Never-throw (§8): a port that will not close is Windows's to clear up.
        }
    }

    private async Task LetGoWhenItComesBackAsync(Task<(IRig? Rig, ISerialPort? Port, RadioTry Came)> asking, string port)
    {
        try
        {
            if ((await asking.ConfigureAwait(true)).Rig is { } late)
            {
                await PutAwayAsync(late).ConfigureAwait(true);
            }
        }
        finally
        {
            _hungPorts.Remove(port);
        }
    }

    private void SayTheWait()
    {
        var says = OnTheTrainingRadio ? ("paused", "training_radio")
            : _radioLetGo ? ("paused", "disconnected_by_hand")
            : _settings.RecordingHeld ? ("held", "stopped_by_hand")
            : OnTheRadio ? ("connected", "answers")
            : ("waiting", _lastTry switch { RadioTry.Refused => "port_busy", RadioTry.Hung => "port_hung", _ => "no_answer" });

        if (_waitSaid != says)
        {
            _waitSaid = says;
            AppEvents.RadioWaited(_telemetry, says.Item1, says.Item2);
        }
    }
}
