using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Hamlet.RadioEngine.Capture;

namespace Hamlet.App.ViewModels;

/// <summary>One recording in the morning list (work instruction 607, HM-DEC-313).</summary>
public sealed partial class CaughtRow : ObservableObject
{
    // As much of the text as shows what it is.
    private const int LettersShown = 160;

    private readonly Action<string> _open;

    /// <summary>A row.</summary>
    /// <param name="caught">The recording.</param>
    /// <param name="open">Opens a folder.</param>
    public CaughtRow(ParkCatch caught, Action<string> open)
    {
        Caught = caught ?? throw new ArgumentNullException(nameof(caught));
        _open = open;

        var calls = caught.Callsigns;
        var letters = caught.Letters.SkipWhile(l => l.T == " ").ToList();

        When = caught.StartUtc.ToLocalTime().ToString("ddd MMM d, h:mm tt", CultureInfo.InvariantCulture);
        Facts = string.Join(" · ", new[]
        {
            caught.FrequencyHz is { } hz ? ParkStation.Megahertz(hz) : "frequency not known",
            LengthOf(caught.Seconds),
            caught.WordsPerMinute is { } speed ? $"about {speed} WPM" : "speed not known",
            $"{caught.BackedLetters} backed letters",
        });
        Callsigns = calls.Count > 0 ? string.Join(", ", calls) : "no callsign heard clearly";
        Letters = letters.Take(LettersShown).ToList();
        GoesOn = letters.Count > LettersShown;
    }

    /// <summary>The recording.</summary>
    public ParkCatch Caught { get; }

    /// <summary>When it was heard, in his own time.</summary>
    public string When { get; }

    /// <summary>Where, how long, how fast and how many letters are backed.</summary>
    public string Facts { get; }

    /// <summary>The callsigns HM-DEC-073's rule claims, or that there are none.</summary>
    public string Callsigns { get; }

    /// <summary>The start of its text.</summary>
    public IReadOnlyList<ParkLetter> Letters { get; }

    /// <summary>Whether there is more text than is shown.</summary>
    public bool GoesOn { get; }

    /// <summary>Whether he has deleted it: its files go when the list closes.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DeleteLabel), nameof(Fade))]
    private bool _isDeleted;

    /// <summary>The delete button's words.</summary>
    public string DeleteLabel => IsDeleted ? "Undo" : "Delete";

    /// <summary>A deleted row is faint until the list closes.</summary>
    public double Fade => IsDeleted ? 0.4 : 1;

    [RelayCommand]
    private void OpenFolder() => _open(Caught.Folder);

    [RelayCommand]
    private void DeleteOrUndo() => IsDeleted = !IsDeleted;

    private static string LengthOf(double seconds)
        => seconds < 60 ? $"{seconds:0} s" : $"{(int)(seconds / 60)} min {(int)seconds % 60} s";
}

/// <summary>What Park and record caught, newest first (work instruction 607, task 4, HM-DEC-313).</summary>
/// <remarks>Hamlet plays no sound of its own: a row opens its folder, and whatever plays a WAV on his PC plays it.</remarks>
public sealed class CaughtViewModel : ObservableObject
{
    private readonly string _folder;

    /// <summary>An empty list, for the designer and the word count.</summary>
    public CaughtViewModel()
        : this(string.Empty, new ParkCatches([], new ParkSession([]), null), 0, _ => { })
    {
    }

    /// <summary>The list.</summary>
    /// <param name="parkedFolder">The parked folder.</param>
    /// <param name="read">What it holds.</param>
    /// <param name="left">How many pieces are still to be sorted.</param>
    /// <param name="open">Opens a folder.</param>
    public CaughtViewModel(string parkedFolder, ParkCatches read, int left, Action<string> open)
    {
        ArgumentNullException.ThrowIfNull(read);

        _folder = parkedFolder;
        Rows = new ObservableCollection<CaughtRow>(read.Catches.Select(c => new CaughtRow(c, open)));
        Counts = CountsOf(read, left);
    }

    /// <summary>The recordings, newest first.</summary>
    public ObservableCollection<CaughtRow> Rows { get; }

    /// <summary>What was heard, kept and deleted, or that nothing it could call Morse was.</summary>
    public string Counts { get; }

    /// <summary>The list has closed: what he deleted and did not take back goes now.</summary>
    /// <returns>How many recordings were deleted.</returns>
    public int Close() => Rows.Where(r => r.IsDeleted).ToList().Count(r => ParkCatches.Delete(_folder, r.Caught));

    private static string CountsOf(ParkCatches read, int left)
    {
        var night = read.Night;
        var sorting = left == 0 ? string.Empty : left == 1 ? " One piece is still being sorted." : $" {left} pieces are still being sorted.";

        if (read.NightUtc is not { } began)
        {
            return left > 0 ? "Nothing has been sorted yet." + sorting : "Nothing has been recorded yet. Press Park & record on the CW tab to start.";
        }

        var where = night.Pieces.Select(p => p.FrequencyHz).Distinct().Select(hz => hz is { } known ? ParkStation.Megahertz(known) : "a frequency the radio did not say").ToList();
        var places = where.Count <= 3 ? string.Join(" and ", where) : $"{where.Count} frequencies";
        var from = began.ToLocalTime().ToString("ddd MMM d, h:mm tt", CultureInfo.InvariantCulture);
        var whole = night.KeptWholeSeconds > 0 ? $" {ParkStation.Length(TimeSpan.FromSeconds(night.KeptWholeSeconds))} could not be read back and is kept as it is." : string.Empty;

        if (night.Pieces.All(p => p.Kept.Count == 0))
        {
            return $"Hamlet listened for {ParkStation.Length(TimeSpan.FromSeconds(night.HeardSeconds))} on {places}, from {from}, and heard nothing it could call Morse.{whole}{sorting}";
        }

        return $"From {from}, on {places}: heard {ParkStation.Length(TimeSpan.FromSeconds(night.HeardSeconds))}, "
            + $"kept {ParkStation.Length(TimeSpan.FromSeconds(night.KeptSeconds))}, deleted {ParkStation.Length(TimeSpan.FromSeconds(night.DeletedSeconds))}.{whole}{sorting}";
    }
}
