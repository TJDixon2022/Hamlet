using System.Collections.ObjectModel;
using System.Globalization;
using Avalonia.Threading;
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

/// <summary>His own library, as the list shows it (work instruction 608, HM-DEC-314).</summary>
/// <param name="Sending">What sends to it.</param>
/// <param name="Address">The address kept in the settings, or empty.</param>
/// <param name="Keep">Keeps another, and sends there from now on.</param>
public sealed record CaughtLibrary(ParkLibrary Sending, string Address, Action<string> Keep);

/// <summary>What Park and record caught, newest first (work instruction 607, task 4, HM-DEC-313).</summary>
/// <remarks>Hamlet plays no sound of its own: a row opens its folder, and whatever plays a WAV on his PC plays it.</remarks>
public sealed partial class CaughtViewModel : ObservableObject
{
    private readonly string _folder;
    private readonly CaughtLibrary? _library;
    private string _kept;

    /// <summary>The library's address, as it stands in the box.</summary>
    [ObservableProperty]
    private string _libraryAddress;

    /// <summary>What was sent and when, or what is in the way.</summary>
    [ObservableProperty]
    private string _libraryLine;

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
    /// <param name="library">His own library, or null where there is nothing to send with.</param>
    public CaughtViewModel(string parkedFolder, ParkCatches read, int left, Action<string> open, CaughtLibrary? library = null)
    {
        ArgumentNullException.ThrowIfNull(read);

        _folder = parkedFolder;
        Rows = new ObservableCollection<CaughtRow>(read.Catches.Select(c => new CaughtRow(c, open)));
        Counts = CountsOf(read, left);
        Agreement = read.Agreement;
        _library = library;
        _kept = _libraryAddress = library?.Address ?? string.Empty;
        _libraryLine = library?.Sending.Line ?? ParkLibrary.OffWords;

        if (library is null)
        {
            return;
        }

        library.Sending.Changed += OnSendingChanged;

        // **FROM THE PRESS, NOT FROM THE CLOSING**: a recording he has pressed Delete on is not sent while the list is still open.
        foreach (var row in Rows)
        {
            row.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName == nameof(CaughtRow.IsDeleted))
                {
                    library.Sending.Hold(row.Caught, row.IsDeleted);
                }
            };
        }
    }

    /// <summary>The recordings, newest first.</summary>
    public ObservableCollection<CaughtRow> Rows { get; }

    /// <summary>What was heard, kept and deleted, or that nothing it could call Morse was.</summary>
    public string Counts { get; }

    /// <summary>How far the readings agree on that night's letters, or empty.</summary>
    public string Agreement { get; }

    /// <summary>The list has closed: what he deleted and did not take back goes now.</summary>
    /// <returns>How many recordings were deleted.</returns>
    public int Close()
    {
        UseAddress();

        if (_library is not null)
        {
            _library.Sending.Changed -= OnSendingChanged;
        }

        return Rows.Where(r => r.IsDeleted).ToList().Count(Delete);
    }

    /// <summary>What stands in the box is the library's address from now on: he left the box, pressed Enter, pasted, or closed the list.</summary>
    public void UseAddress()
    {
        if (_library is null || LibraryAddress.Trim() == _kept)
        {
            return;
        }

        _kept = LibraryAddress.Trim();
        _library.Keep(_kept);
        LibraryLine = _library.Sending.Line;
    }

    // Pasted, or cleared: more than one letter changed at once, so there is nothing more to wait for.
    partial void OnLibraryAddressChanged(string? oldValue, string newValue)
    {
        if (Math.Abs(newValue.Length - (oldValue?.Length ?? 0)) > 1)
        {
            UseAddress();
        }
    }

    private bool Delete(CaughtRow row)
    {
        var gone = ParkCatches.Delete(_folder, row.Caught);

        if (!gone)
        {
            _library?.Sending.Never(row.Caught);
        }

        return gone;
    }

    private void OnSendingChanged() => Dispatcher.UIThread.Post(() => LibraryLine = _library!.Sending.Line);

    private static string CountsOf(ParkCatches read, int left)
    {
        var night = read.Night;
        var sorting = left == 0 ? string.Empty : left == 1 ? " One piece is still being sorted." : $" {left} pieces are still being sorted.";

        var minutes = read.Minutes switch
        {
            0 => string.Empty,
            1 => " The clock kept 1 untouched minute as well.",
            var many => $" The clock kept {many} untouched minutes as well.",
        };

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
            return $"Hamlet listened for {ParkStation.Length(TimeSpan.FromSeconds(night.HeardSeconds))} on {places}, from {from}, and heard nothing it could call Morse.{minutes}{whole}{sorting}";
        }

        return $"From {from}, on {places}: heard {ParkStation.Length(TimeSpan.FromSeconds(night.HeardSeconds))}, "
            + $"kept {ParkStation.Length(TimeSpan.FromSeconds(night.KeptSeconds))}, deleted {ParkStation.Length(TimeSpan.FromSeconds(night.DeletedSeconds))}.{minutes}{whole}{sorting}";
    }
}
