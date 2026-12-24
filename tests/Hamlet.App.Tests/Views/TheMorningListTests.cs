using System.Text.Json;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Headless.XUnit;
using Avalonia.VisualTree;
using Hamlet.App.Controls;
using Hamlet.App.Settings;
using Hamlet.App.ViewModels;
using Hamlet.App.Views;
using Hamlet.RadioEngine.Capture;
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
    [AvaloniaFact]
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

    [AvaloniaFact]
    public void AnEmptyNightSaysWhatItHeardAndForHowLong()
    {
        Assert.Equal("Nothing has been recorded yet. Press Park & record on the CW tab to start.", List().Counts);
        Make();
        Assert.Matches("^Hamlet listened for 3 h 0 min on 7.055, from .+, and heard nothing it could call Morse. 2 pieces are still being sorted.$", List(left: 2).Counts);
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
}
