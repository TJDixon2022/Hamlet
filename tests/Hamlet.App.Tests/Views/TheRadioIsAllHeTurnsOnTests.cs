using System.Collections.Concurrent;
using System.Threading.Channels;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.VisualTree;
using Hamlet.App.Settings;
using Hamlet.App.Startup;
using Hamlet.App.Tests.Startup;
using Hamlet.App.ViewModels;
using Hamlet.App.Views;
using Hamlet.RadioEngine.Audio;
using Hamlet.RadioEngine.Capture;
using Hamlet.RadioEngine.Civ;
using Hamlet.RadioEngine.Rig;
using Hamlet.RadioEngine.Transport;
using Xunit;

namespace Hamlet.App.Tests.Views;

/// <summary>
/// **HE TURNS THE RADIO ON, AND THAT IS ALL** (work instruction 610, task 2, HM-DEC-316), on the real window with a radio made here on made ports. No port of this PC is
/// opened, no sound card, and nothing is added to what opens at sign-in.
/// </summary>
public sealed class TheRadioIsAllHeTurnsOnTests : IDisposable
{
    private readonly string _was = MainWindowViewModel.CaptureFolder;
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "hamlet-610-app-" + Guid.NewGuid().ToString("N")[..8]);
    private readonly AppSettings _settings = TheControlsTimCanPress.Fixture();
    private readonly SignInEntryTests.MadeList _signIn = new();
    private readonly MadeRadio _radio = new();
    private uint _awake;
    private Card? _card;
    private long _free = 100L << 30;
    private DateTime _now = new(2026, 12, 26, 1, 0, 0, DateTimeKind.Utc);

    public TheRadioIsAllHeTurnsOnTests()
    {
        MainWindowViewModel.CaptureFolder = _folder;
        _settings.ParkedDevice = "made";
        _settings.RadioPort = "COM3";
        _settings.LastPort = MainWindowViewModel.TrainingRadio;
    }

    public void Dispose()
    {
        MainWindowViewModel.CaptureFolder = _was;

        if (Directory.Exists(_folder))
        {
            Directory.Delete(_folder, recursive: true);
        }
    }

    private async Task<(Window Window, MainWindowViewModel Panel)> Open(bool atSignIn = false, string tab = "CW")
    {
        var panel = new MainWindowViewModel(_settings, null)
        {
            OperatingMode = tab,
            Unattended = new UnattendedParts(() => _radio.Ports, _radio.Open, new SignInEntry(_signIn, @"C:\Hamlet\Hamlet.App.exe"), () => _now, atSignIn)
            {
                Sound = () => _card = new Card(),
                TryLimit = TimeSpan.FromSeconds(2),
            },
        };

        panel.MakePark = _ => new ParkStation(
            MainWindowViewModel.ParkedFolder, () => _now, () => false, new ParkDisk(MainWindowViewModel.ParkedFolder, () => _free),
            new KeepAwake(Awake), threaded: false);

        var window = new MainWindow { DataContext = panel, Width = 1600, Height = 900 };

        window.Show();
        TheControlsTimCanPress.Settle(window);
        await panel.ReconnectOnStartupAsync();

        return (window, panel);
    }

    // Windows, as it answers: with the request there was before.
    private uint Awake(uint asked)
    {
        var before = _awake;

        _awake = asked;

        return before == 0 ? 0x80000000 : before;
    }

    private static async Task Close(Window window, MainWindowViewModel panel)
    {
        await TheControlsTimCanPress.DisconnectAsync(window, panel);
        panel.ShutDownTraining();
        window.Close();
    }

    // So many seconds of the made clock, with the ticks the app gives and the sound the card would.
    private async Task Pass(Window window, MainWindowViewModel panel, int seconds)
    {
        for (var i = 0; i < seconds; i++)
        {
            _now += TimeSpan.FromSeconds(1);
            await panel.LookForTheRadioAsync();
            _card?.Deliver(8000);
            TheControlsTimCanPress.Settle(window);
            panel.TickPark();
        }
    }

    // Until something is so, while the made clock stands: the radio's answers come in real time.
    private static async Task Until(Window window, MainWindowViewModel panel, Func<bool> so)
    {
        for (var i = 0; i < 200 && !so(); i++)
        {
            await Task.Delay(50);
            TheControlsTimCanPress.Settle(window);
            panel.TickPark();
        }

        Assert.True(so(), panel.AutoCaptureLine);
    }

    private static bool Records(MainWindowViewModel panel) => panel.AutoCaptureLine.StartsWith("recording · ", StringComparison.Ordinal);

    /// <summary>
    /// **THE WHOLE EVENING WITHOUT A PRESS**: Hamlet opens with the radio off, waits awake, records when it comes on, waits again when it goes off in the night, and goes
    /// on in the same session when it is back, on another port. Nothing is written to the radio.
    /// </summary>
    [AvaloniaFact]
    public async Task OnAfterHamletOffInTheNightAndBackOnAnotherPort()
    {
        _radio.Ports = ["COM1", "COM3"];
        _radio.At = "COM3";
        _radio.On = false;

        var (window, panel) = await Open(atSignIn: true);

        try
        {
            Assert.Equal((true, "\"C:\\Hamlet\\Hamlet.App.exe\" --at-sign-in"), (_settings.RecordsUnattended, _signIn.Lines["Hamlet"]));
            await Pass(window, panel, 3);
            Assert.False(panel.IsConnected);
            Assert.True(panel.ParkIsOn);
            Assert.StartsWith("recording waits · the radio is off or not answering, trying again every ten seconds", panel.AutoCaptureLine, StringComparison.Ordinal);
            Assert.Equal(0x80000001, _awake);

            _radio.On = true;
            await Pass(window, panel, 10);
            Assert.True(panel.IsConnected);
            Assert.Equal("COM3", panel.SelectedPort);
            await Until(window, panel, () => Records(panel));
            await Pass(window, panel, 5);

            var session = panel.Park.Folder;
            var recorded = panel.Park.Recorded;

            Assert.InRange(recorded.TotalSeconds, 4, 8);

            // Off in the night, and Windows takes its port away.
            _radio.On = false;
            _radio.Ports = ["COM1"];
            await Pass(window, panel, 32);
            Assert.False(panel.IsConnected);
            Assert.StartsWith("recording waits · the radio is off", panel.AutoCaptureLine, StringComparison.Ordinal);

            _radio.At = "COM8";
            _radio.Ports = ["COM1", "COM8"];
            _radio.On = true;
            await Pass(window, panel, 3);
            Assert.True(panel.IsConnected);
            Assert.Equal(("COM8", "COM8"), (panel.SelectedPort, _settings.RadioPort));
            recorded = panel.Park.Recorded;
            await Until(window, panel, () => Records(panel));
            await Pass(window, panel, 5);
            Assert.True(panel.Park.Recorded > recorded);
            Assert.Equal(session, panel.Park.Folder);
            Assert.Empty(_radio.Writes);
        }
        finally
        {
            await Close(window, panel);
        }
    }

    /// <summary>Killed and opened again with the radio on, it goes on by itself, on the radio and not on the training radio it was last told of.</summary>
    [AvaloniaFact]
    public async Task KilledAndOpenedAgainItGoesOn()
    {
        _settings.ParkAndRecord = true;

        var (window, panel) = await Open();

        try
        {
            await Pass(window, panel, 1);
            Assert.True(panel is { IsConnected: true, IsDecoding: true, ParkIsOn: true });
            await Until(window, panel, () => Records(panel));
            Assert.Empty(_radio.Writes);
        }
        finally
        {
            await Close(window, panel);
        }
    }

    /// <summary>**STOP STILL STOPS**: through a restart of Hamlet with the radio on, and until the radio has been off. Then it records again.</summary>
    [AvaloniaFact]
    public async Task StopHoldsUntilTheRadioHasBeenOff()
    {
        var (window, panel) = await Open();

        try
        {
            await Pass(window, panel, 1);
            Assert.True(panel.ParkIsOn);
            await panel.ToggleParkCommand.ExecuteAsync(null);
            Assert.Equal((false, true, 0x80000000), (panel.ParkIsOn, _settings.RecordingHeld, _awake));
            await Until(window, panel, () => panel.RigState.Mode is not null);
            await Pass(window, panel, 20);
            Assert.False(panel.ParkIsOn);
        }
        finally
        {
            panel.ShutDownTraining();
            window.Close();
        }

        _now += TimeSpan.FromHours(5);
        (window, panel) = await Open();

        try
        {
            await Pass(window, panel, 5);
            Assert.True(panel.IsConnected);
            Assert.False(panel.ParkIsOn);

            _radio.On = false;
            await Pass(window, panel, 32);
            Assert.Equal((false, true, false), (panel.IsConnected, panel.ParkIsOn, _settings.RecordingHeld));
            _radio.On = true;
            await Pass(window, panel, 11);
            await Until(window, panel, () => Records(panel));
        }
        finally
        {
            await Close(window, panel);
        }
    }

    /// <summary>Stopped yesterday, and opened by signing in this morning: the radio has been off, so it records.</summary>
    [AvaloniaFact]
    public async Task ANewMorningIsNotHeld()
    {
        _settings.RecordingHeld = true;

        var (window, panel) = await Open(atSignIn: true);

        try
        {
            await Pass(window, panel, 1);
            Assert.True(panel.ParkIsOn && panel.IsConnected);
        }
        finally
        {
            await Close(window, panel);
        }
    }

    /// <summary>A radio not in CW is left as it is and the line says so; put in CW, it is recorded.</summary>
    [AvaloniaFact]
    public async Task ARadioNotInCwIsLeftAsItIs()
    {
        _radio.Mode = 0x01;

        var (window, panel) = await Open(tab: "Digital");

        try
        {
            await Pass(window, panel, 1);
            await Until(window, panel, () => panel.AutoCaptureLine.StartsWith("recording waits · the radio is in USB, not CW", StringComparison.Ordinal));
            _radio.Mode = 0x03;
            _radio.Say(CivConstants.CmdTransceiveMode, 0x03, 0x01);
            await Until(window, panel, () => Records(panel));
            Assert.Empty(_radio.Writes);
        }
        finally
        {
            await Close(window, panel);
        }
    }

    /// <summary>
    /// A port another program holds is refused and said, one that never comes back does not hold the window up and is asked once, and one where another device answers
    /// is not taken.
    /// </summary>
    [AvaloniaFact]
    public async Task WhatIsNotTheRadioIsNotTaken()
    {
        _radio.Ports = ["COM3", "COM4", "COM5"];
        _radio.At = "COM9";
        _radio.Held.Add("COM3");

        var (window, panel) = await Open();

        try
        {
            await Pass(window, panel, 3);
            Assert.StartsWith("recording waits · another program has the radio's port", panel.AutoCaptureLine, StringComparison.Ordinal);
            Assert.DoesNotContain("COM4", _radio.Opened);

            _radio.Ports = ["COM4", "COM5"];
            _radio.Stuck.Add("COM4");
            _radio.Others.Add("COM5");
            await Pass(window, panel, 40);
            Assert.False(panel.IsConnected);
            Assert.Equal(1, _radio.Opened.Count(p => p == "COM4"));
            Assert.Equal(1, _radio.Opened.Count(p => p == "COM5"));
        }
        finally
        {
            _radio.Free.SetResult();
            await Close(window, panel);
        }
    }

    /// <summary>The radio's own port hangs as it is asked. Once Windows lets go of it, it is asked again and the evening is recorded: nobody has to press anything.</summary>
    [AvaloniaFact]
    public async Task APortThatHungIsAskedAgainOnceItIsFree()
    {
        _radio.Stuck.Add("COM3");

        var (window, panel) = await Open();

        try
        {
            await Pass(window, panel, 30);
            Assert.False(panel.IsConnected);
            Assert.Single(_radio.Opened);

            _radio.Stuck.Clear();
            _radio.Free.SetResult();

            for (var i = 0; i < 60 && !panel.IsConnected; i++)
            {
                await Task.Delay(50);
                await Pass(window, panel, 1);
            }

            await Until(window, panel, () => Records(panel));
            Assert.Equal(2, _radio.Opened.Count);
        }
        finally
        {
            _radio.Free.TrySetResult();
            await Close(window, panel);
        }
    }

    /// <summary>The training radio is not the radio, and one he chose himself is not taken from him. A radio he disconnected himself stays disconnected.</summary>
    [AvaloniaFact]
    public async Task WhatHeChoseHimselfStays()
    {
        _radio.On = false;

        var (window, panel) = await Open();

        try
        {
            await TheControlsTimCanPress.ConnectAsync(window, panel);
            _radio.On = true;
            await Pass(window, panel, 40);
            Assert.Equal(MainWindowViewModel.TrainingRadio, panel.SelectedPort);
            Assert.StartsWith("recording waits · the training radio is not on the air", panel.AutoCaptureLine, StringComparison.Ordinal);

            await panel.ToggleConnectCommand.ExecuteAsync(null);
            await Pass(window, panel, 11);
            Assert.True(panel.IsConnected);
            Assert.Equal("COM3", panel.SelectedPort);

            await panel.ToggleConnectCommand.ExecuteAsync(null);
            await Pass(window, panel, 40);
            Assert.False(panel.IsConnected);
            Assert.StartsWith("recording waits · you disconnected the radio, press Connect to go on", panel.AutoCaptureLine, StringComparison.Ordinal);
        }
        finally
        {
            await Close(window, panel);
        }
    }

    /// <summary>What a limit stopped is tried again by itself.</summary>
    [AvaloniaFact]
    public async Task AFullDiskIsTriedAgain()
    {
        _free = 0;

        var (window, panel) = await Open();

        try
        {
            await Pass(window, panel, 5);
            Assert.False(panel.ParkIsOn);
            Assert.StartsWith("recording stopped · the disk has under 20 GB free", panel.AutoCaptureLine, StringComparison.Ordinal);
            _free = 100L << 30;
            await Pass(window, panel, 5);
            Assert.False(panel.ParkIsOn);
            _now += TimeSpan.FromMinutes(10);
            await Pass(window, panel, 1);
            Assert.True(panel.ParkIsOn);
        }
        finally
        {
            await Close(window, panel);
        }
    }

    /// <summary>For a new user it is off and adds nothing; his first press switches it on; switching it off takes away what it added and stops the looking.</summary>
    [AvaloniaFact]
    public async Task OffForANewUserAndOnWhereItIsUsed()
    {
        _settings.ParkedDevice = string.Empty;
        _settings.RadioPort = string.Empty;

        var (window, panel) = await Open();

        try
        {
            Assert.Equal(false, _settings.RecordsUnattended);
            Assert.Empty(_signIn.Lines);
            await Pass(window, panel, 12);
            Assert.Empty(_radio.Opened);
            Assert.False(panel.ParkIsOn);
            Assert.Equal(MainWindowViewModel.TrainingRadio, panel.SelectedPort);

            _settings.RecordsUnattended = null;
            await panel.ToggleParkCommand.ExecuteAsync(null);
            Assert.Equal((true, 1), (_settings.RecordsUnattended, _signIn.Lines.Count));

            var settings = new SettingsViewModel(_settings, null, new NoCards(), () => []) { RecordsUnattendedSwitched = panel.UnattendedSwitched };

            Assert.True(settings.RecordsUnattended);
            settings.RecordsUnattended = false;
            Assert.Equal((false, 0), (_settings.RecordsUnattended, _signIn.Lines.Count));
        }
        finally
        {
            await Close(window, panel);
        }
    }

    /// <summary>Pressed with the radio off, it is on and waits, a Stop from before is over, and it records when the radio comes on.</summary>
    [AvaloniaFact]
    public async Task PressedWithTheRadioOffItWaits()
    {
        _settings.RecordingHeld = true;
        _radio.On = false;

        var (window, panel) = await Open();

        try
        {
            await Pass(window, panel, 2);
            Assert.False(panel.ParkIsOn);

            // With no port chosen the press itself opens none of this PC's.
            panel.SelectedPort = string.Empty;
            await panel.ToggleParkCommand.ExecuteAsync(null);
            Assert.Equal((true, false), (panel.ParkIsOn, _settings.RecordingHeld));

            _radio.On = true;
            await Pass(window, panel, 11);
            await Until(window, panel, () => Records(panel));
        }
        finally
        {
            await Close(window, panel);
        }
    }

    /// <summary>Settings from an older Hamlet name the radio only as the last port, and Windows will not have the line at sign-in: that is said, and the radio is found all the same.</summary>
    [AvaloniaFact]
    public async Task AnOlderHamletsRadioIsFoundAndARefusedSignInIsSaid()
    {
        _settings.RadioPort = string.Empty;
        _settings.LastPort = "COM3";
        _radio.On = false;
        _signIn.Refuses = true;

        var (window, panel) = await Open();

        try
        {
            Assert.Equal("COM3", _settings.RadioPort);
            Assert.StartsWith("Windows would not have Hamlet open at sign-in", panel.StatusText, StringComparison.Ordinal);
            _radio.On = true;
            await Pass(window, panel, 11);
            Assert.True(panel.IsConnected);
        }
        finally
        {
            await Close(window, panel);
        }
    }

    /// <summary>Connect pressed while the port is being asked waits for that and opens no second one; and what answers after the setting was switched off is let go.</summary>
    [AvaloniaTheory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task WhatHeDoesWhileAPortIsAskedHolds(bool connects)
    {
        _radio.Stuck.Add("COM3");

        var (window, panel) = await Open();

        try
        {
            _now += TimeSpan.FromSeconds(1);

            var look = panel.LookForTheRadioAsync();

            Assert.False(look.IsCompleted);

            if (connects)
            {
                var press = panel.ToggleConnectCommand.ExecuteAsync(null);

                _radio.Free.SetResult();
                await press;
            }
            else
            {
                _settings.RecordsUnattended = false;
                _radio.Free.SetResult();
            }

            await look;
            Assert.Equal(connects, panel.IsConnected);
            Assert.Single(_radio.Opened);
            Assert.Equal(connects, _radio.HasALineOpen);
        }
        finally
        {
            _radio.Free.TrySetResult();
            await Close(window, panel);
        }
    }

    /// <summary>Stopped and off the screen nothing asks the radio anything, so it is asked now and then: a radio that is on is not taken for off, and one that is off is.</summary>
    [AvaloniaFact]
    public async Task AQuietRadioIsNotTakenForOff()
    {
        var (window, panel) = await Open();

        try
        {
            await Pass(window, panel, 1);
            await panel.ToggleParkCommand.ExecuteAsync(null);
            await Until(window, panel, () => panel.RigState.Mode is not null);
            panel.SetWindowVisible(false);
            await Quiet();
            Assert.Equal((true, true), (panel.IsConnected, _settings.RecordingHeld));

            _radio.On = false;
            await Quiet();
            Assert.Equal((false, false), (panel.IsConnected, _settings.RecordingHeld));
        }
        finally
        {
            await Close(window, panel);
        }

        // Ninety seconds of the made clock, with real time between for an answer.
        async Task Quiet()
        {
            for (var i = 0; i < 9; i++)
            {
                _now += TimeSpan.FromSeconds(9);
                await Pass(window, panel, 1);
                await Task.Delay(300);
            }
        }
    }

    private sealed class NoCards : IAudioDevices
    {
        public IReadOnlyList<AudioDevice> List() => [];
    }

    // The sound card in the radio.
    private sealed class Card : IAudioSource
    {
        private long _at;

        public event AudioChunkHandler? SamplesReady;

        public string DeviceName => "made";

        public int SampleRate => 8000;

        public bool IsSimulated => false;

        public bool IsRunning => true;

        public void Start()
        {
        }

        public void Stop()
        {
        }

        public void Dispose() => SamplesReady = null;

        public void Deliver(int samples)
        {
            var chunk = new AudioChunk(_at, SampleRate, new float[samples]);

            _at += samples;
            SamplesReady?.Invoke(in chunk);
        }
    }

    /// <summary>An IC-7300 that can be switched off, on whichever port it is put, and the PC's other ports beside it.</summary>
    private sealed class MadeRadio
    {
        private readonly ConcurrentDictionary<Line, bool> _lines = [];

        public IReadOnlyList<string> Ports { get; set; } = ["COM3"];

        public string At { get; set; } = "COM3";

        public bool On { get; set; } = true;

        public byte Mode { get; set; } = 0x03;

        public HashSet<string> Held { get; } = [];

        public HashSet<string> Stuck { get; } = [];

        public HashSet<string> Others { get; } = [];

        public TaskCompletionSource Free { get; } = new();

        public ConcurrentQueue<string> Opened { get; } = [];

        public bool HasALineOpen => _lines.Keys.Any(l => l.IsOpen);

        // Every frame sent to it that is not a read in the engine's own table, but for the stop: whatever was sending is stopped as a link is let go (0.2).
        public IEnumerable<string> Writes => _writes.Where(w => w is not ("FEFE94E017FFFD" or "FEFE94E01C0000FD"));

        private readonly ConcurrentQueue<string> _writes = [];

        public (IRig Rig, ISerialPort? Port) Open(string name)
        {
            Opened.Enqueue(name);

            var line = new Line(this, name);

            _lines[line] = true;

            return (new Ic7300Rig(line), line);
        }

        public void Say(byte command, params byte[] data)
        {
            foreach (var line in _lines.Keys.Where(l => l.IsOpen && l.PortName == At))
            {
                line.Hear(new CivFrame(0x00, 0x94, command, data));
            }
        }

        private void Asked(Line line, CivFrame frame)
        {
            // Another make of radio, which answers as itself.
            if (Others.Contains(line.PortName))
            {
                line.Hear(new CivFrame(frame.From, 0x70, frame.Command, [0, 0, 5, 7, 0]));
                return;
            }

            if (!On || line.PortName != At)
            {
                return;
            }

            if (!CivReads.All.Any(r => r.Command == frame.Command && r.SubCommand.SequenceEqual(frame.Data)))
            {
                _writes.Enqueue(Convert.ToHexString(frame.ToWireBytes()));
                line.Hear(new CivFrame(frame.From, 0x94, CivConstants.ResultOk, []));
                return;
            }

            byte[] says = frame.Command switch
            {
                0x03 => [0x00, 0x50, 0x05, 0x07, 0x00],
                0x04 => [Mode, 0x01],
                0x26 => [.. frame.Data, Mode, 0x00, 0x01],
                _ => [.. frame.Data, 0x00, 0x00],
            };

            line.Hear(new CivFrame(frame.From, 0x94, frame.Command, says));
        }

        private sealed class Line(MadeRadio radio, string name) : ISerialPort
        {
            private readonly Channel<byte[]> _heard = Channel.CreateUnbounded<byte[]>();
            private readonly CivFrameReader _reader = new();

            public bool IsOpen { get; private set; }

            public string PortName => name;

            public int BaudRate => 115_200;

            public void Hear(CivFrame frame) => _heard.Writer.TryWrite(frame.ToWireBytes());

            public void Open()
            {
                if (radio.Held.Contains(name) || !radio.Ports.Contains(name))
                {
                    throw new UnauthorizedAccessException();
                }

                if (radio.Stuck.Contains(name))
                {
                    radio.Free.Task.Wait();
                }

                IsOpen = true;
            }

            public void Close() => IsOpen = false;

            public async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken)
            {
                var some = await _heard.Reader.ReadAsync(cancellationToken).ConfigureAwait(false);

                some.CopyTo(buffer);

                return some.Length;
            }

            public ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken)
            {
                foreach (var frame in _reader.Feed(buffer.Span))
                {
                    radio.Asked(this, frame);
                }

                return ValueTask.CompletedTask;
            }

            public void Write(ReadOnlySpan<byte> buffer) => radio._writes.Enqueue(Convert.ToHexString(buffer));

            public void Dispose() => IsOpen = false;
        }
    }
}
