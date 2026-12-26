using System.Text.Json;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Headless.XUnit;
using Avalonia.VisualTree;
using Hamlet.App.Controls;
using Hamlet.App.Settings;
using Hamlet.App.Telemetry;
using Hamlet.App.ViewModels;
using Hamlet.App.Views;
using Hamlet.RadioEngine.Capture;
using Hamlet.RadioEngine.Telemetry;
using Xunit;

namespace Hamlet.App.Tests.Views;

/// <summary>**THE MORNING LIST ON THE SCREEN** (work instruction 607, task 4, HM-DEC-313), from made files. No window but a headless one, and no folder is opened.</summary>
public sealed class TheMorningListTests : IDisposable
{
    private static readonly DateTime Night = new(2026, 12, 24, 3, 0, 0, DateTimeKind.Utc);

    private readonly string _was = MainWindowViewModel.CaptureFolder;
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "hamlet-607-list-" + Guid.NewGuid().ToString("N")[..8]);
    private readonly List<string> _opened = [];

    public TheMorningListTests() => MainWindowViewModel.CaptureFolder = _folder;

    private static string Parked => MainWindowViewModel.ParkedFolder;

    public void Dispose()
    {
        MainWindowViewModel.CaptureFolder = _was;

        if (Directory.Exists(_folder))
        {
            Directory.Delete(_folder, recursive: true);
        }
    }

    // One session of three hours with these recordings: a letter in lower case is doubted.
    private static void Make(params string[] texts)
    {
        var folder = Path.Combine(Parked, "2026-12-24-030000");
        var names = texts.Select((_, i) => $"kept-{i + 1:0000}-100").ToList();

        Directory.CreateDirectory(folder);

        for (var i = 0; i < texts.Length; i++)
        {
            var letters = texts[i].Select((c, n) => new ParkLetter(char.ToUpperInvariant(c).ToString(), n * 0.4, char.IsUpper(c) || char.IsDigit(c), 600)).ToList();
            var kept = new ParkKept(names[i], Night.AddMinutes(5 * i), 75, 7_055_000, "CW", 500, null, letters.Count(l => l.Backed), letters);

            File.WriteAllText(Path.Combine(folder, names[i] + ".json"), JsonSerializer.Serialize(kept));
            File.WriteAllText(Path.Combine(folder, names[i] + ".wav"), "made");
            File.WriteAllText(Path.Combine(folder, names[i] + ".txt"), "made");
        }

        var session = new ParkSession([new ParkSorted(1, Night, 7_055_000, 10800, texts.Length * 75, 15, 10785 - (texts.Length * 75), null, names)]);

        File.WriteAllText(Path.Combine(folder, ParkSession.FileName), JsonSerializer.Serialize(session));
    }

    private CaughtViewModel List(int left = 0) => new(Parked, ParkCatches.Read(Parked, null), left, _opened.Add);

    [AvaloniaFact]
    public void ARowSaysWhatWasCaughtAndDimsWhatIsDoubted()
    {
        Make("CQ CQ DE W1AW W1AW K", "TuU 73 dE K1ABc K");

        var list = List();
        var window = new CaughtWindow { DataContext = list };

        window.Show();
        TheControlsTimCanPress.Settle(window);

        try
        {
            Assert.Equal(["no callsign heard clearly", "W1AW"], list.Rows.Select(r => r.Callsigns));
            Assert.Matches(@"^7\.055 · 1 min 15 s · about \d+ WPM · 15 backed letters$", list.Rows[1].Facts);
            Assert.Matches("^From .+, on 7.055: heard 3 h 0 min, kept 2 min, deleted 2 h 57 min.$", list.Counts);

            // All three readings of one network may be wrong alike, so the line may not read as a mark for right letters.
            var agreement = window.GetVisualDescendants().OfType<TextBlock>().Single(t => t.Name == "Agreement");

            Assert.True(agreement.IsVisible);
            Assert.StartsWith("Agreement between readings, not letters right: 25 of 28 letters (89%).", agreement.Text, StringComparison.Ordinal);

            var runs = window.GetVisualDescendants().OfType<CaughtText>().First().Inlines!.OfType<Run>().ToList();

            Assert.Equal(["T", "U", "U 73 ", "D", "E K1AB", "C ", "K"], runs.Select(r => r.Text));
            Assert.All(runs.Where((_, i) => i % 2 == 1), r => Assert.Same(InstrumentPalette.UncertainBrush, r.Foreground));
            Assert.All(runs.Where((_, i) => i % 2 == 0), r => Assert.NotSame(InstrumentPalette.UncertainBrush, r.Foreground));

            list.Rows[0].OpenFolderCommand.Execute(null);
            Assert.Equal([Path.Combine(Parked, "2026-12-24-030000")], _opened);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Delete can be taken back until the list closes, and only then do files go.</summary>
    [Fact]
    public void DeleteCanBeTakenBackUntilTheListCloses()
    {
        Make("CQ CQ DE W1AW W1AW K", "TEST DE K1ABC K");

        var list = List();

        list.Rows[0].DeleteOrUndoCommand.Execute(null);
        list.Rows[1].DeleteOrUndoCommand.Execute(null);
        Assert.Equal("Undo", list.Rows[1].DeleteLabel);
        list.Rows[1].DeleteOrUndoCommand.Execute(null);
        Assert.Equal(6, Directory.GetFiles(Parked, "kept-*", SearchOption.AllDirectories).Length);

        Assert.Equal(1, list.Close());
        Assert.Equal(["kept-0001-100.json", "kept-0001-100.txt", "kept-0001-100.wav"], Directory.GetFiles(Parked, "kept-*", SearchOption.AllDirectories).Select(f => Path.GetFileName(f)).Order());
    }

    [Fact]
    public void AnEmptyNightSaysWhatItHeardAndForHowLong()
    {
        Assert.Equal("Nothing has been recorded yet. Press Park & record on the CW tab to start.", List().Counts);
        Make();
        Assert.Matches("^Hamlet listened for 3 h 0 min on 7.055, from .+, and heard nothing it could call Morse. 2 pieces are still being sorted.$", List(left: 2).Counts);
    }

    /// <summary>Each fact in a row, at the edges where its words change.</summary>
    [Fact]
    public void ARowsWords()
    {
        static CaughtRow Row(double seconds, long? hz, string text) => new(new ParkCatch("night", [new ParkKept("kept-0001-100", Night, seconds, hz, "CW", 500, null, text.Count(char.IsUpper),
            text.Select((c, i) => new ParkLetter(c.ToString(), i, char.IsUpper(c), 600)).ToList())]), _ => { });

        Assert.Equal("7.055 · 59 s · speed not known · 2 backed letters", Row(59, 7_055_000, "AB").Facts);
        Assert.Equal("frequency not known · 1 min 0 s · speed not known · 1 backed letters", Row(60, null, "A").Facts);
        Assert.Equal("7.055 · 2 min 5 s · speed not known · 0 backed letters", Row(125, 7_055_000, string.Empty).Facts);
        Assert.Equal(Night.ToLocalTime().ToString("ddd MMM d, h:mm tt", System.Globalization.CultureInfo.InvariantCulture), Row(59, null, "A").When);
        Assert.Equal("A B", string.Concat(Row(59, null, "  A B").Letters.Select(l => l.T)));
        Assert.Equal((160, false), (Row(59, null, new string('A', 160)).Letters.Count, Row(59, null, new string('A', 160)).GoesOn));
        Assert.Equal((160, true), (Row(59, null, new string('A', 161)).Letters.Count, Row(59, null, new string('A', 161)).GoesOn));

        var row = Row(59, null, "A");

        Assert.Equal(("Delete", 1.0), (row.DeleteLabel, row.Fade));
        row.DeleteOrUndoCommand.Execute(null);
        Assert.Equal(("Undo", 0.4), (row.DeleteLabel, row.Fade));
    }

    /// <summary>The words on top, for each kind of night.</summary>
    [Fact]
    public void TheCountsWords()
    {
        static ParkSorted Piece(int number, long? hz, double heard, double kept, string? whole = null)
            => new(number, Night.AddMinutes(number * 5), hz, heard, kept, 0, whole is null ? heard - kept : 0, whole, kept > 0 ? ["kept-0001-100"] : []);
        static string Words(int left, params ParkSorted[] pieces) => new CaughtViewModel(string.Empty, new ParkCatches([], new ParkSession(pieces), pieces.Length == 0 ? null : Night), left, _ => { }).Counts;

        var from = Night.ToLocalTime().ToString("ddd MMM d, h:mm tt", System.Globalization.CultureInfo.InvariantCulture);

        Assert.Equal("Nothing has been recorded yet. Press Park & record on the CW tab to start.", new CaughtViewModel().Counts);
        Assert.Equal("Nothing has been sorted yet. One piece is still being sorted.", Words(1));
        Assert.Equal("Nothing has been sorted yet. 2 pieces are still being sorted.", Words(2));
        Assert.Equal($"From {from}, on 7.055: heard 5 min, kept 1 min, deleted 4 min.", Words(0, Piece(1, 7_055_000, 300, 60)));
        Assert.Equal($"From {from}, on 7.055 and 7.030 and a frequency the radio did not say: heard 15 min, kept 1 min, deleted 14 min.",
            Words(0, Piece(1, 7_055_000, 300, 60), Piece(2, 7_030_000, 300, 0), Piece(3, null, 300, 0)));
        Assert.Equal($"Hamlet listened for 20 min on 4 frequencies, from {from}, and heard nothing it could call Morse. 5 min could not be read back and is kept as it is. One piece is still being sorted.",
            Words(1, Piece(1, 1_000_000, 300, 0), Piece(2, 2_000_000, 300, 0), Piece(3, 3_000_000, 300, 0), Piece(4, 4_000_000, 300, 0, "why")));
    }

    /// <summary>The record of what it does says what and why, warns where a limit stopped it, and says nothing of where or what was heard (HM-DEC-018).</summary>
    [Fact]
    public void TheRecordSaysWhatAndWhyAndNothingHeard()
    {
        var rows = new Rows();

        AppEvents.CwPark(rows, new ParkState("recording", "asked"), 12.34, 3, 2, true, 4);
        AppEvents.CwPark(rows, new ParkState("stopped", "disk_low"), 0, 0, 0, false);
        AppEvents.CwPark(null, new ParkState("off", "not_asked"), 0, 0, 0, false);

        Assert.Equal([("cw_park", TelemetryLevel.Info), ("cw_park", TelemetryLevel.Warn)], rows.Written.Select(r => (r.Name, r.Level)));

        var data = rows.Written[0].Data!;
        var by = (Dictionary<string, object?>)data["determinedBy"]!;

        Assert.Equal(["determinedBy", "outcome", "reason"], data.Keys.Order(StringComparer.Ordinal));
        Assert.Equal(("recording", "asked"), (data["outcome"], data["reason"]));
        Assert.Equal(["holdsAwake", "kept", "left", "recordedMinutes", "untouchedMinutes"], by.Keys.Order(StringComparer.Ordinal));
        Assert.Equal((12.3, 3, 2, true, 4), (by["recordedMinutes"], by["kept"], by["left"], by["holdsAwake"], by["untouchedMinutes"]));
    }

    /// <summary>Text that goes on says so.</summary>
    [AvaloniaFact]
    public void TextThatGoesOnSaysSo()
    {
        var text = new CaughtText { Letters = [new ParkLetter("A", 0, true, 600)], GoesOn = true };

        Assert.Equal(["A", " …"], text.Inlines!.OfType<Run>().Select(r => r.Text));
    }

    /// <summary>The button counts what is new since he last closed the list.</summary>
    [AvaloniaFact]
    public async Task TheButtonCountsWhatIsNew()
    {
        Make("CQ CQ DE W1AW W1AW K", "TEST DE K1ABC K");

        var settings = new AppSettings();
        var panel = new MainWindowViewModel(settings, null);

        Assert.Equal("Caught", panel.CaughtLabel);
        await panel.CountCaughtAsync();
        Assert.Equal("Caught · 2 new", panel.CaughtLabel);

        var list = await panel.MakeCaughtAsync();

        Assert.Equal(2, list.Rows.Count);
        panel.CaughtClosed(list, DateTime.UtcNow.AddSeconds(5));
        await panel.CountCaughtAsync();
        Assert.Equal("Caught", panel.CaughtLabel);
        panel.ShutDownTraining();
    }

    private sealed class Rows : ITelemetry
    {
        public List<(string Name, TelemetryLevel Level, IReadOnlyDictionary<string, object?>? Data)> Written { get; } = [];

        public long DroppedEventCount => 0;

        public void Write(TelemetryCategory category, string eventName, IReadOnlyDictionary<string, object?>? data = null, TelemetryLevel level = TelemetryLevel.Info)
            => Written.Add((eventName, level, data));
    }
}
