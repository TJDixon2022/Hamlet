using System.Reflection;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.VisualTree;
using Hamlet.App.Settings;
using Hamlet.App.ViewModels;
using Hamlet.App.Views;
using Hamlet.RadioEngine.Audio;
using Hamlet.RadioEngine.Capture;
using Hamlet.RadioEngine.Rig;
using Xunit;

namespace Hamlet.App.Tests.Views;

/// <summary>
/// **ONE PRESS ON, ONE PRESS OFF** (work instruction 607, task 3, HM-DEC-313), on the real window with the training radio and a made sound card.
/// </summary>
public sealed class ParkAndRecordIsOnePressTests : IDisposable
{
    private readonly string _was = MainWindowViewModel.CaptureFolder;
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "hamlet-607-app-" + Guid.NewGuid().ToString("N")[..8]);
    private readonly AppSettings _settings = TheControlsTimCanPress.Fixture();

    private long _free = 100L << 30;
    private DateTime _now = new(2026, 12, 24, 3, 0, 0, DateTimeKind.Utc);

    public ParkAndRecordIsOnePressTests() => MainWindowViewModel.CaptureFolder = _folder;

    public void Dispose()
    {
        MainWindowViewModel.CaptureFolder = _was;

        if (Directory.Exists(_folder))
        {
            Directory.Delete(_folder, recursive: true);
        }
    }

    private (Window Window, MainWindowViewModel Panel) Open(int width = 1600, int height = 900)
    {
        var panel = new MainWindowViewModel(_settings, null) { OperatingMode = "CW" };

        panel.MakePark = _ => new ParkStation(
            MainWindowViewModel.ParkedFolder, () => _now, () => false,
            new ParkDisk(MainWindowViewModel.ParkedFolder, () => _free), new KeepAwake(_ => 0x80000001), threaded: false);

        var window = new MainWindow { DataContext = panel, Width = width, Height = height };

        window.Show();
        TheControlsTimCanPress.Settle(window);

        return (window, panel);
    }

    private static async Task Close(Window window, MainWindowViewModel panel)
    {
        await TheControlsTimCanPress.DisconnectAsync(window, panel);
        panel.ShutDownTraining();
        window.Close();
    }

    private static T Named<T>(Window window, string name)
        where T : Control
        => window.GetVisualDescendants().OfType<T>().Single(c => c.Name == name);

    private static Rect At(Window window, Control control)
        => new(control.TranslatePoint(default, window)!.Value, control.Bounds.Size);

    // Sound from a made card, with the tick the app gives it.
    private void Hear(MainWindowViewModel panel, Source source, int seconds)
    {
        for (var i = 0; i < seconds * 4; i++)
        {
            _now += TimeSpan.FromMilliseconds(250);
            source.Deliver(2000);
            panel.TickPark();
        }
    }

    /// <summary>The press connects, listens and records; the next turns it off, and what is left to sort is said.</summary>
    [AvaloniaTheory]
    [InlineData(1600, 900)]
    [InlineData(1100, 800)]
    public async Task OnePressOnAndOnePressOff(int width, int height)
    {
        var (window, panel) = Open(width, height);

        try
        {
            var button = Named<Button>(window, "ParkButton");
            var copy = window.GetVisualDescendants().OfType<Button>().First(b => b.Content as string == "Copy" && b.IsEffectivelyVisible);
            Assert.Equal(("Park & record", false), (button.Content as string, button.Classes.Contains("hm-on")));
            Assert.True(new Rect(window.ClientSize).Contains(At(window, button)), "the button lies outside the window");

            panel.SelectedPort = MainWindowViewModel.TrainingRadio;
            await panel.ToggleParkCommand.ExecuteAsync(null);
            Assert.True(panel.IsConnected && panel.IsDecoding && panel.ParkIsOn && _settings.ParkAndRecord);
            Assert.StartsWith("recording waits · the training radio is not on the air", panel.AutoCaptureLine, StringComparison.Ordinal);
            TheControlsTimCanPress.Settle(window);

            var rest = At(window, copy);


            var source = new Source();

            panel.Park.Listen(source);
            Hear(panel, source, 65);
            TheControlsTimCanPress.Settle(window);
            Assert.Equal(("Stop recording", true), (button.Content as string, button.Classes.Contains("hm-on")));
            Assert.Matches(@"^recording · \d+\.\d{3,6} · 1 min · 0 kept$", panel.AutoCaptureLine);
            Assert.True(Named<TextBlock>(window, "AutoCaptureLine").IsEffectivelyVisible);
            Assert.Equal(rest, At(window, copy));

            await panel.ToggleParkCommand.ExecuteAsync(null);
            TheControlsTimCanPress.Settle(window);
            Assert.False(panel.ParkIsOn || _settings.ParkAndRecord);
            Assert.True(panel.IsDecoding, "turning it off stopped the listening");
            Assert.Equal(("Park & record", false), (button.Content as string, button.Classes.Contains("hm-on")));
            Assert.Equal("sorting · 1 left", panel.AutoCaptureLine);
        }
        finally
        {
            await Close(window, panel);
        }
    }

    /// <summary>Nothing in the terminal moves when the line comes and goes.</summary>
    [AvaloniaFact]
    public async Task NothingMovesWhenTheLineAppears()
    {
        var (window, panel) = Open();

        try
        {
            await TheControlsTimCanPress.ConnectAsync(window, panel);

            var line = Named<TextBlock>(window, "AutoCaptureLine");
            var below = ((Control)line.GetVisualParent()!.GetVisualParent()!).GetVisualChildren().OfType<Control>().Where(c => c.IsVisible).ToList();
            var was = below.ConvertAll(c => At(window, c));

            await panel.ToggleParkCommand.ExecuteAsync(null);
            TheControlsTimCanPress.Settle(window);
            Assert.True(line.IsEffectivelyVisible);
            Assert.Equal(was, below.ConvertAll(c => At(window, c)));
        }
        finally
        {
            await Close(window, panel);
        }
    }

    /// <summary>The scan and this cannot run together, and each says why.</summary>
    [AvaloniaFact]
    public async Task TheScanAndThisRefuseEachOther()
    {
        var (window, panel) = Open();

        try
        {
            await TheControlsTimCanPress.ConnectAsync(window, panel);
            await panel.ToggleParkCommand.ExecuteAsync(null);
            panel.ToggleCatchScanCommand.Execute(null);
            Assert.False(panel.IsCatchScanning);
            Assert.Equal("scan not started · Park & record is on, and a scan would move the dial", panel.AutoCaptureLine);

            await panel.ToggleParkCommand.ExecuteAsync(null);
            panel.IsCatchScanning = true;
            await panel.ToggleParkCommand.ExecuteAsync(null);
            Assert.False(panel.ParkIsOn);
            Assert.StartsWith("Park & record was not started, because the scan is moving the dial", panel.StatusText, StringComparison.Ordinal);
            panel.IsCatchScanning = false;
        }
        finally
        {
            await Close(window, panel);
        }
    }

    /// <summary>On when Hamlet closed is on when it opens, said once; off stays off.</summary>
    [AvaloniaTheory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ARestartGoesOnAsItWas(bool on)
    {
        _settings.ParkAndRecord = on;

        var (window, panel) = Open();

        try
        {
            panel.OpenPark();
            Assert.Equal(on, panel.ParkIsOn);
            Assert.Equal(on, panel.StatusText == "Park & record was on when Hamlet closed, so it is on again.");
            await TheControlsTimCanPress.ConnectAsync(window, panel);
        }
        finally
        {
            await Close(window, panel);
        }

        Assert.Equal(on, _settings.ParkAndRecord);
    }

    /// <summary>
    /// Turned on with the training radio, it records the first real sound card and no other after it: with the radio's gone, Windows offers a microphone.
    /// </summary>
    [AvaloniaFact]
    public async Task OnlyTheCardItWasTurnedOnWithIsRecorded()
    {
        var (window, panel) = Open();

        try
        {
            await TheControlsTimCanPress.ConnectAsync(window, panel);
            await panel.ToggleParkCommand.ExecuteAsync(null);
            Assert.Equal(string.Empty, _settings.ParkedDevice);

            var radio = new Source();

            panel.ParkHears(radio);
            Assert.Equal("made", _settings.ParkedDevice);
            Hear(panel, radio, 5);
            Assert.InRange(panel.Park.Recorded.TotalSeconds, 3, 5);

            var microphone = new Source { DeviceName = "a microphone" };

            panel.ParkHears(microphone);
            Hear(panel, microphone, 5);
            Assert.InRange(panel.Park.Recorded.TotalSeconds, 3, 5);
            Assert.StartsWith("recording waits · no sound is reaching Hamlet", panel.AutoCaptureLine, StringComparison.Ordinal);
        }
        finally
        {
            await Close(window, panel);
        }
    }

    /// <summary>
    /// A sound card that went away is opened again once a minute where it is there, and only it; what the terminal has printed stays (HM-DEC-192).
    /// </summary>
    [AvaloniaFact]
    public async Task ALostSoundCardIsOpenedAgainAndNoOther()
    {
        var (window, panel) = Open();
        var cards = new List<AudioDevice> { new("1", "a microphone") };
        var asked = 0;

        panel.SoundCards = () =>
        {
            asked++;
            return cards;
        };

        object Opened() => typeof(MainWindowViewModel).GetField("_audioInput", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(panel)!;

        try
        {
            await TheControlsTimCanPress.ConnectAsync(window, panel);
            await panel.ToggleParkCommand.ExecuteAsync(null);
            panel.ParkHears(new Source());

            var was = Opened();

            Quiet(panel, 65);
            Assert.Equal(1, asked);
            Assert.Same(was, Opened());

            cards.Add(new AudioDevice("2", "made"));
            Quiet(panel, 60);
            Assert.Equal(2, asked);
            Assert.NotSame(was, Opened());
            Assert.True(panel.IsDecoding && panel.ParkIsOn);
        }
        finally
        {
            await Close(window, panel);
        }
    }

    /// <summary>At the disk's limit it turns off by itself, the button and the setting with it, and the line says why.</summary>
    [AvaloniaFact]
    public async Task AtTheDisksLimitItTurnsOffAndSaysWhy()
    {
        var (window, panel) = Open();

        try
        {
            await TheControlsTimCanPress.ConnectAsync(window, panel);
            await panel.ToggleParkCommand.ExecuteAsync(null);

            var source = new Source();

            panel.ParkHears(source);
            Hear(panel, source, 5);
            _free = 0;
            Hear(panel, source, 305);

            Assert.False(panel.ParkIsOn || _settings.ParkAndRecord);
            Assert.StartsWith("recording stopped · the disk has under 20 GB free", panel.AutoCaptureLine, StringComparison.Ordinal);
        }
        finally
        {
            await Close(window, panel);
        }
    }

    /// <summary>A hidden window still asks the radio where it is while this is on, and stops asking when it is off.</summary>
    [AvaloniaFact]
    public async Task AHiddenWindowStillAsksTheRadioWhileItIsOn()
    {
        var (window, panel) = Open();

        bool Watching() => ((RigStateMonitor)typeof(MainWindowViewModel).GetField("_rigMonitor", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(panel)!).IsWatching;

        try
        {
            await TheControlsTimCanPress.ConnectAsync(window, panel);
            await panel.ToggleParkCommand.ExecuteAsync(null);
            panel.SetWindowVisible(false);
            Assert.True(Watching());
            await panel.ToggleParkCommand.ExecuteAsync(null);
            Assert.False(Watching());
            panel.SetWindowVisible(true);
            Assert.True(Watching());
            await panel.ToggleParkCommand.ExecuteAsync(null);
            await panel.ToggleParkCommand.ExecuteAsync(null);
            Assert.True(Watching(), "turning it off in a window on show stopped the radio being asked");
        }
        finally
        {
            await Close(window, panel);
        }
    }

    /// <summary>The radio's own sending is not recorded, and nothing else is captured while this is on.</summary>
    [AvaloniaFact]
    public async Task HisOwnSendingIsNotRecordedAndNothingElseCaptures()
    {
        var (window, panel) = Open();

        try
        {
            await TheControlsTimCanPress.ConnectAsync(window, panel);
            Assert.False(panel.AutoConditionsNow().Parked);
            await panel.ToggleParkCommand.ExecuteAsync(null);
            Assert.True(panel.AutoConditionsNow() is { Parked: true, Listening: true, MayBegin: false });

            var source = new Source();

            panel.ParkHears(source);
            Hear(panel, source, 20);
            panel.DecodingIsSuspended = true;
            panel.TickPark();
            Hear(panel, source, 60);
            Assert.DoesNotContain("1 min", panel.AutoCaptureLine, StringComparison.Ordinal);
            panel.DecodingIsSuspended = false;
            Hear(panel, source, 60);
            Assert.Contains("1 min", panel.AutoCaptureLine, StringComparison.Ordinal);
        }
        finally
        {
            await Close(window, panel);
        }
    }

    // Ticks with no sound.
    private void Quiet(MainWindowViewModel panel, int seconds)
    {
        for (var i = 0; i < seconds * 4; i++)
        {
            _now += TimeSpan.FromMilliseconds(250);
            panel.TickPark();
        }
    }

    /// <summary>With nothing answering the press says so in its line, and is not on.</summary>
    [AvaloniaFact]
    public async Task WithNoRadioItSaysSo()
    {
        var (window, panel) = Open();

        try
        {
            panel.SelectedPort = string.Empty;
            await panel.ToggleParkCommand.ExecuteAsync(null);
            Assert.False(panel.ParkIsOn);
            Assert.Equal("recording not started · no radio answered", panel.AutoCaptureLine);
        }
        finally
        {
            await Close(window, panel);
        }
    }

    private sealed class Source : IAudioSource
    {
        private long _at;

        public event AudioChunkHandler? SamplesReady;

        public string DeviceName { get; init; } = "made";

        public int SampleRate => 8000;

        public bool IsSimulated => false;

        public bool IsRunning => true;

        public void Start()
        {
        }

        public void Stop()
        {
        }

        public void Dispose()
        {
        }

        public void Deliver(int samples)
        {
            var chunk = new AudioChunk(_at, SampleRate, new float[samples]);

            _at += samples;
            SamplesReady?.Invoke(in chunk);
        }
    }
}
