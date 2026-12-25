using System.Text.Json;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.VisualTree;
using Hamlet.App.Settings;
using Hamlet.App.Telemetry;
using Hamlet.App.ViewModels;
using Hamlet.App.Views;
using Hamlet.RadioEngine.Capture;
using Hamlet.RadioEngine.Telemetry;
using Xunit;

namespace Hamlet.App.Tests.Views;

/// <summary>
/// **ONE ADDRESS, PASTED ONCE, AND ONE LINE THAT SAYS WHAT WAS SENT** (work instruction 608, task 1, HM-DEC-314), in the headless window. Nothing here goes near a
/// library: the address is asked by the test, which answers that it is down.
/// </summary>
public sealed class TheLibraryInTheListTests : IDisposable
{
    private const string Address = "https://example.org/me/library";

    private readonly string _was = MainWindowViewModel.CaptureFolder;
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "hamlet-608-list-" + Guid.NewGuid().ToString("N")[..8]);
    private readonly List<string> _kept = [];

    public TheLibraryInTheListTests() => MainWindowViewModel.CaptureFolder = _folder;

    private static string Parked => MainWindowViewModel.ParkedFolder;

    public void Dispose()
    {
        MainWindowViewModel.CaptureFolder = _was;

        if (Directory.Exists(_folder))
        {
            Directory.Delete(_folder, recursive: true);
        }
    }

    private static string Make(string name)
    {
        var path = Path.Combine(Parked, "2026-12-24-030000", name);

        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path + ".json", JsonSerializer.Serialize(new ParkKept(name, DateTime.UnixEpoch, 60, 7_055_000, "CW", 500, null, 1, [new ParkLetter("E", 0, true, 600)])));
        File.WriteAllText(path + ".wav", "made");
        File.WriteAllText(path + ".txt", "made");

        return path;
    }

    private static ParkLibrary Sending() => new(Parked, () => DateTime.UtcNow) { Ask = (_, _) => LibraryAnswer.NoAnswer };

    private CaughtViewModel List(ParkLibrary sending, string address = "") => new(Parked, ParkCatches.Read(Parked, null), 0, _ => { }, new CaughtLibrary(sending, address, a =>
    {
        _kept.Add(a);
        sending.Use(a);
    }));

    /// <summary>Typed, it waits for Enter, for him to leave the box or for the list to close; pasted or cleared, it is taken at once; and unchanged it is not asked twice.</summary>
    [AvaloniaFact]
    public void PastedOnceAndItIsUsed()
    {
        using var sending = Sending();
        var list = List(sending);
        var window = new CaughtWindow { DataContext = list };

        window.Show();
        TheControlsTimCanPress.Settle(window);

        try
        {
            var box = window.GetVisualDescendants().OfType<TextBox>().Single(b => b.Name == "LibraryBox");
            var line = window.GetVisualDescendants().OfType<TextBlock>().Single(b => b.Name == "LibraryLine");

            Assert.Equal(ParkLibrary.OffWords, line.Text);
            box.Text = Address;
            Assert.Equal([Address], _kept);
            TheControlsTimCanPress.Settle(window);
            Assert.Equal("Asking that address whether it is private.", line.Text);

            box.Focus();
            box.Text = Address + "2";
            Assert.Single(_kept);
            window.KeyPressQwerty(PhysicalKey.Enter, RawInputModifiers.None);
            Assert.Equal([Address, Address + "2"], _kept);

            box.Text = Address + "23";
            window.GetVisualDescendants().OfType<Button>().Single(b => b.Content as string == "Close").Focus();
            Assert.Equal(Address + "23", _kept[^1]);
            box.Text = Address + "234";
            list.Close();
            Assert.Equal((4, Address + "234"), (_kept.Count, _kept[^1]));

            box.Text = string.Empty;
            TheControlsTimCanPress.Settle(window);
            Assert.Equal((string.Empty, ParkLibrary.OffWords), (_kept[^1], line.Text));
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>The line follows the sending while the list is open.</summary>
    [AvaloniaFact]
    public void TheLineFollowsTheSending()
    {
        Make("kept-0001-100");

        using var sending = Sending();

        sending.Use(Address);

        var list = List(sending, Address);

        sending.SendNow();
        Avalonia.Threading.Dispatcher.UIThread.RunJobs();
        Assert.Equal("1 recording waits to be sent, because the library did not answer. Hamlet tries again every 15 minutes.", list.LibraryLine);
        list.Close();
        Assert.Empty(_kept);
    }

    /// <summary>
    /// **DELETE HOLDS IT BACK FROM THE PRESS.** One whose files would not go, because something is playing it, is not sent after a restart either, until he takes
    /// that back.
    /// </summary>
    [AvaloniaFact]
    public void DeleteHoldsItBack()
    {
        var path = Make("kept-0001-100");

        Make("kept-0001-200");

        using var sending = Sending();

        sending.Use(Address);

        var list = List(sending, Address);
        var row = list.Rows.Single(r => r.Caught.Parts[0].Name == "kept-0001-100");

        int Waiting(ParkLibrary of)
        {
            of.SendNow();

            return of.State.Waiting;
        }

        Assert.Equal(2, Waiting(sending));
        row.DeleteOrUndoCommand.Execute(null);
        Assert.Equal(1, Waiting(sending));
        row.DeleteOrUndoCommand.Execute(null);
        Assert.Equal(2, Waiting(sending));
        row.DeleteOrUndoCommand.Execute(null);

        using (new FileStream(path + ".wav", FileMode.Open, FileAccess.Read, FileShare.Read))
        {
            Assert.Equal(0, list.Close());
        }

        using var restarted = Sending();

        restarted.Use(Address);
        Assert.Equal(1, Waiting(restarted));

        var again = List(restarted, Address).Rows.Single(r => r.Caught.Parts[0].Name == "kept-0001-100");

        again.DeleteOrUndoCommand.Execute(null);
        again.DeleteOrUndoCommand.Execute(null);
        Assert.Equal(2, Waiting(restarted));
    }

    /// <summary>The address is empty until he sets it, is kept once he does, and one with a key in it is neither used nor kept.</summary>
    [AvaloniaFact]
    public async Task TheAddressIsASettingAndAKeyIsNotKept()
    {
        var settings = new AppSettings();
        var record = Path.Combine(_folder, "record");
        var telemetry = new JsonlTelemetry(record, "608", _ => true);
        var panel = new MainWindowViewModel(settings, telemetry)
        {
            MakePark = _ => new ParkStation(Parked, () => DateTime.UtcNow, library: Sending()),
        };

        Assert.Equal(string.Empty, settings.LibraryAddress);

        var list = await panel.MakeCaughtAsync();

        Assert.Equal(ParkLibrary.OffWords, list.LibraryLine);
        list.LibraryAddress = "https://me:secret@example.org/me/library";
        Assert.Equal((string.Empty, "Hamlet cannot use that address. It starts with https:// and has no name or key in it."), (settings.LibraryAddress, list.LibraryLine));
        Assert.False(Directory.Exists(Parked));

        list.LibraryAddress = " " + Address + " ";
        Assert.Equal(Address, settings.LibraryAddress);
        Assert.True(File.Exists(Path.Combine(Parked, "in-use")), "the Hamlet that sends has to be the one that has the folder");
        Assert.True(SpinWait.SpinUntil(() => panel.Park.Library.State.Doing == "waiting", TimeSpan.FromSeconds(30)), panel.Park.Library.Line);

        // Another Hamlet on this PC has the folder, and does the sending.
        using (var second = new ParkStation(Parked, () => DateTime.UtcNow, library: Sending()))
        {
            Assert.True(second.UseLibrary(Address));
            Assert.Equal("Another Hamlet on this PC has the recordings, and does the sending.", second.Library.Line);
        }

        panel.ShutDownTraining();
        panel.Park.Dispose();
        telemetry.Dispose();

        var written = string.Concat(Directory.GetFiles(record).Select(File.ReadAllText));

        Assert.Contains("cw_library", written, StringComparison.Ordinal);
        Assert.DoesNotContain("example", written, StringComparison.Ordinal);
    }

    /// <summary>A kept address is used again when Hamlet opens; with none, nobody has a library.</summary>
    /// <param name="address">What was kept.</param>
    [AvaloniaTheory]
    [InlineData(Address)]
    [InlineData("")]
    public void AKeptAddressIsUsedAgain(string address)
    {
        var panel = new MainWindowViewModel(new AppSettings { LibraryAddress = address }, null)
        {
            MakePark = _ => new ParkStation(Parked, () => DateTime.UtcNow, library: Sending()),
        };

        panel.OpenPark();
        Assert.Equal(address.Length > 0, panel.Park.Library.HasAddress);
        panel.ShutDownTraining();
        panel.Park.Dispose();
    }

    /// <summary>The record says what and why, warns where nothing goes, and has no place for an address.</summary>
    [Fact]
    public void TheRecordHasNoAddress()
    {
        var rows = new Rows();

        AppEvents.CwLibrary(rows, new LibraryState("sent", "day_full", 3, 1));
        AppEvents.CwLibrary(rows, new LibraryState("refused", "public", 14));
        AppEvents.CwLibrary(rows, new LibraryState("waiting", "no_git", 2));
        AppEvents.CwLibrary(null, new LibraryState("off", "no_address"));

        Assert.Equal([TelemetryLevel.Info, TelemetryLevel.Warn, TelemetryLevel.Warn], rows.Written.Select(r => r.Level));
        Assert.All(rows.Written, r => Assert.Equal("cw_library", r.Name));
        Assert.Equal("""{"outcome":"sent","reason":"day_full","determinedBy":{"waiting":3,"staying":1}}""", JsonSerializer.Serialize(rows.Written[0].Data));
    }

    private sealed class Rows : ITelemetry
    {
        private readonly List<(string Name, TelemetryLevel Level, IReadOnlyDictionary<string, object?>? Data)> _written = [];

        public List<(string Name, TelemetryLevel Level, IReadOnlyDictionary<string, object?>? Data)> Written
        {
            get
            {
                lock (_written)
                {
                    return [.. _written];
                }
            }
        }

        public long DroppedEventCount => 0;

        public void Write(TelemetryCategory category, string eventName, IReadOnlyDictionary<string, object?>? data = null, TelemetryLevel level = TelemetryLevel.Info)
        {
            lock (_written)
            {
                _written.Add((eventName, level, data));
            }
        }
    }
}
