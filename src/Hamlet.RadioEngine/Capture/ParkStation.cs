using System.Globalization;
using Hamlet.RadioEngine.Audio;

namespace Hamlet.RadioEngine.Capture;

/// <summary>What Park and record is doing now, in tokens for the app's own record (work instruction 607, §8.1): never where, and never what was heard.</summary>
/// <param name="Doing"><c>recording</c>, <c>waiting</c>, <c>stopped</c> or <c>off</c>.</param>
/// <param name="Reason">Why, a stable token.</param>
public sealed record ParkState(string Doing, string Reason);

/// <summary>
/// **ONE PRESS ON, ONE PRESS OFF** (work instruction 607, HM-DEC-313): the recorder, the sorter behind it, the PC held awake and the line that says so.
/// Tim, 2026-12-23: *"Yes, and make it easy for me to turn on and off."*
/// </summary>
/// <remarks>
/// <para>**IT ONLY LISTENS.** Nothing here tunes, changes a setting, keys or writes to the radio.</para>
/// <para>Everything but the sound itself comes in on one thread, the screen's: Windows keeps the request to stay awake per thread.</para>
/// </remarks>
public sealed class ParkStation : IDisposable
{
    /// <summary>What it says where another Hamlet has the folder.</summary>
    public const string TakenWords = "another Hamlet on this PC is already recording";

    /// <summary>What it waits for on the training radio, whose sound was never on the air.</summary>
    public const string TrainingWords = "the training radio is not on the air";

    /// <summary>What it waits for while the radio does not answer (work instruction 610).</summary>
    public const string RadioOffWords = "the radio is off or not answering, trying again every ten seconds";

    /// <summary>What it waits for while another program holds the radio's port.</summary>
    public const string PortBusyWords = "another program has the radio's port, trying again every ten seconds";

    /// <summary>What it waits for after he disconnected the radio himself.</summary>
    public const string DisconnectedWords = "you disconnected the radio, press Connect to go on";

    // A session begins anew at five past noon: the clock's minutes begin on the hour and half hour, and none is cut in two by it.
    private static readonly TimeSpan NewDayAt = new(12, 5, 0);

    /// <summary>How long without sound before it is said to be gone.</summary>
    public static readonly TimeSpan SilentAfter = TimeSpan.FromSeconds(3);

    /// <summary>How often a sound card that went away is tried again.</summary>
    public static readonly TimeSpan TryEvery = TimeSpan.FromMinutes(1);

    private readonly string _root;
    private readonly Func<DateTime> _clock;
    private readonly KeepAwake _awake;
    private readonly ParkRecorder _recorder;
    private readonly ParkSorter _sorter;

    private FileStream? _hold;
    private IAudioSource? _source;
    private bool _wanted;
    private bool _training;
    private string? _noRadio;
    private DateTime _began;
    private string? _stopped;
    private DateTime _tried;
    private long _heardAt;
    private long? _hz;
    private string? _said;

    /// <summary>A station.</summary>
    /// <param name="parkedFolder">The parked folder: <c>captures\parked</c>.</param>
    /// <param name="clock">The clock, in UTC.</param>
    /// <param name="mayRead">Whether the sorter may read now: false while the live reading needs the computer.</param>
    /// <param name="disk">The folder's limit; its own where null.</param>
    /// <param name="awake">What holds the PC awake; Windows where null.</param>
    /// <param name="threaded">False only for tests that read the files straight after.</param>
    /// <param name="library">What sends the kept Morse to his own library; made here where null.</param>
    public ParkStation(string parkedFolder, Func<DateTime> clock, Func<bool>? mayRead = null, ParkDisk? disk = null, KeepAwake? awake = null, bool threaded = true, ParkLibrary? library = null)
    {
        _root = parkedFolder ?? throw new ArgumentNullException(nameof(parkedFolder));
        _clock = clock ?? throw new ArgumentNullException(nameof(clock));
        _awake = awake ?? new KeepAwake();
        Library = library ?? new ParkLibrary(parkedFolder, clock);
        _sorter = new ParkSorter(parkedFolder, mayRead) { Sorted = Library.Wake };
        _recorder = new ParkRecorder(parkedFolder, clock, disk ?? new ParkDisk(parkedFolder), threaded)
        {
            PieceClosed = _sorter.Add,
            SessionEnded = _sorter.End,
        };
    }

    /// <summary>Whether it is on: until he turns it off, or a limit does.</summary>
    public bool On => _wanted;

    /// <summary>What sends the kept Morse to his own library, where he has set one up (work instruction 608, HM-DEC-314).</summary>
    public ParkLibrary Library { get; }

    /// <summary>How many pieces are still to be sorted.</summary>
    public int Left => _sorter.Left;

    /// <summary>The session's folder, or null before the first.</summary>
    public string? Folder => _recorder.Folder;

    /// <summary>How much this session has recorded.</summary>
    public TimeSpan Recorded => _recorder.Recorded;

    /// <summary>How many recordings this session has kept.</summary>
    public int Kept => _recorder.Folder is { } folder ? _sorter.KeptFrom(folder) : 0;

    /// <summary>How many of the clock's untouched minutes have been kept since Hamlet opened (work instruction 610).</summary>
    public int Minutes => _sorter.Minutes;

    /// <summary>Whether Windows is holding the PC awake for it.</summary>
    public bool HoldsAwake => _awake.Holding;

    /// <summary>What it is doing, for the app's record.</summary>
    public ParkState State => _stopped is { } stopped ? new ParkState("stopped", TokenOf(stopped))
        : !_wanted ? new ParkState("off", _sorter.Left > 0 ? "sorting" : "not_asked")
        : Waits is { } waits ? new ParkState("waiting", TokenOf(waits))
        : new ParkState("recording", "asked");

    /// <summary>
    /// The line under the terminal's header: <c>recording · 7.055 · 3 h 12 min · 14 kept</c>, what it waits for, why it stopped, or what is left to
    /// sort; empty where there is nothing to say. Every figure is measured: the time is sound written, not time gone by.
    /// </summary>
    public string Line
    {
        get
        {
            var sorting = _sorter.Left > 0 ? $"sorting · {_sorter.Left} left" : string.Empty;

            if (!_wanted)
            {
                return _stopped is null ? sorting : $"recording stopped · {_stopped}" + (sorting.Length > 0 ? " · " + sorting : string.Empty);
            }

            var awake = _awake.Holding ? string.Empty : " · this PC may still go to sleep";
            var where = Waits is { } waits ? $"recording waits · {waits}" : _hz is { } hz ? $"recording · {Megahertz(hz)}" : "recording · the radio has not said where";

            return $"{where} · {Length(_recorder.Recorded)} · {Kept} kept{awake}";
        }
    }

    private string? Waits => _noRadio ?? (_training ? TrainingWords
        : Silent ? ParkRecorder.NoSoundWords + ", trying again every minute"
        : _recorder.Waiting);

    private bool Silent => _clock().Ticks - Interlocked.Read(ref _heardAt) > SilentAfter.Ticks;

    /// <summary>A frequency as the line shows it: 7.055, or 7.0551 where the dial is finer.</summary>
    /// <param name="hz">The dial.</param>
    /// <returns>Megahertz.</returns>
    public static string Megahertz(long hz) => (hz / 1e6).ToString("0.000###", CultureInfo.InvariantCulture);

    /// <summary>A length of time as the line shows it: 3 h 12 min, 12 min, or 40 s under a minute.</summary>
    /// <param name="length">The length.</param>
    /// <returns>The words.</returns>
    public static string Length(TimeSpan length)
        => length.TotalHours >= 1 ? $"{(int)length.TotalHours} h {length.Minutes} min"
            : length.TotalMinutes >= 1 ? $"{length.Minutes} min"
            : $"{length.Seconds} s";

    /// <summary>Hamlet has opened: sort what the last one left behind, unless another Hamlet has the folder.</summary>
    public void Open()
    {
        if (Directory.Exists(_root))
        {
            Take();
        }
    }

    /// <summary>Send what is kept to this address from now on, or nowhere where it is empty.</summary>
    /// <param name="address">The address.</param>
    /// <returns>Whether it can be used, and so may be kept in the settings.</returns>
    public bool UseLibrary(string address)
    {
        var usable = Library.Use(address);

        if (Library.HasAddress && !Take())
        {
            Library.LeaveToAnother();
        }

        return usable;
    }

    /// <summary>Turn it on.</summary>
    /// <returns>Null, or why it cannot be on.</returns>
    public string? TurnOn()
    {
        if (_wanted)
        {
            return null;
        }

        _stopped = Take() ? _recorder.Start() : TakenWords;

        if (_stopped is not null)
        {
            return _stopped;
        }

        _wanted = true;
        _noRadio = null;
        _began = _clock();
        _said = null;
        _tried = _clock();
        Interlocked.Exchange(ref _heardAt, _clock().Ticks);
        _awake.Hold();

        return null;
    }

    /// <summary>Turn it off: at once, the sorting finishing behind it.</summary>
    /// <param name="why">Why, for the last sheet.</param>
    public void TurnOff(string why)
    {
        _wanted = false;
        _stopped = null;
        _awake.Release();
        _recorder.Stop(why);
        Say($"off: {why}");
    }

    /// <summary>Hear the audio a source delivers, or nothing where it is null. The training radio's is never recorded.</summary>
    /// <param name="source">The source, or null.</param>
    public void Listen(IAudioSource? source)
    {
        if (_source is not null)
        {
            _source.SamplesReady -= OnSamples;
        }

        _training = source?.IsSimulated == true;
        _source = _training ? null : source;
        _recorder.Listen(_source);

        if (_source is not null)
        {
            _source.SamplesReady += OnSamples;
        }
    }

    /// <summary>Four times a second: what the app knows now.</summary>
    /// <param name="now">What it knows.</param>
    /// <returns>Whether the sound has gone and the sound card is to be opened again now: once a minute at most.</returns>
    public bool Tick(ParkConditions now)
    {
        ArgumentNullException.ThrowIfNull(now);

        if (!_wanted)
        {
            return false;
        }

        _hz = now.Radio.FrequencyHz ?? _hz;
        _noRadio = now.NoRadio;
        BeginTheDay();
        _recorder.Tick(now);

        if (!_recorder.On)
        {
            // The disk ended it. What was kept stays, and the line says why until he presses again.
            _wanted = false;
            _stopped = _recorder.StoppedBy ?? ParkDisk.UnreadWords;
            _awake.Release();
            Say($"stopped: {_stopped}");
            return false;
        }

        Say(Waits is { } waits ? $"waits: {waits}" : $"recording at {(_hz is { } hz ? Megahertz(hz) : "a frequency the radio has not said")}");

        if (_noRadio is not null || _training || !Silent || _clock() - _tried < TryEvery)
        {
            return false;
        }

        _tried = _clock();
        Say("opening the sound card again");

        return true;
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        Listen(null);

        if (_wanted)
        {
            TurnOff("Hamlet closed");
        }

        _sorter.Dispose();
        Library.Dispose();
        _hold?.Dispose();
        _hold = null;
    }

    /// <summary>The sorter's priority, before it starts: for the long run.</summary>
    internal ThreadPriority SortingPriority
    {
        set => _sorter.Priority = value;
    }

    /// <summary>Wait until everything handed over has been written: for the tests.</summary>
    /// <param name="timeout">How long to wait.</param>
    /// <returns>Whether it was written in time.</returns>
    internal bool WaitUntilWritten(TimeSpan timeout) => _recorder.WaitUntilWritten(timeout);

    /// <summary>The token of a reason, for the record.</summary>
    /// <param name="words">The words the line says.</param>
    /// <returns>A stable token.</returns>
    internal static string TokenOf(string words) => words switch
    {
        TakenWords => "another_hamlet",
        TrainingWords => "training_radio",
        ParkDisk.FullWords => "parked_folder_full",
        ParkDisk.LowWords => "disk_low",
        ParkDisk.UnreadWords => "disk_unread",
        ParkRecorder.NoModeWords => "mode_not_read",
        RadioOffWords => "radio_not_answering",
        PortBusyWords => "port_busy",
        DisconnectedWords => "disconnected_by_hand",
        _ when words.StartsWith(ParkRecorder.NoSoundWords, StringComparison.Ordinal) => "no_sound",
        _ => "not_in_cw",
    };

    private void OnSamples(in AudioChunk chunk) => Interlocked.Exchange(ref _heardAt, _clock().Ticks);

    // **A SESSION IS A DAY AT MOST** (work instruction 610): left on for weeks it would be one night in the list and in the library, with one count.
    private void BeginTheDay()
    {
        var now = _clock();
        var noon = now.ToLocalTime().Date + NewDayAt;

        if (_began.ToLocalTime() >= noon || now.ToLocalTime() < noon)
        {
            return;
        }

        _began = now;
        _said = null;
        _recorder.Stop("a new day began");
        _recorder.Start();
    }

    // **ONE HAMLET AT A TIME HAS THE FOLDER**: a second would sort, and delete, pieces the first is still writing.
    private bool Take()
    {
        if (_hold is not null)
        {
            return true;
        }

        try
        {
            Directory.CreateDirectory(_root);
            _hold = new FileStream(Path.Combine(_root, "in-use"), FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None, 1, FileOptions.DeleteOnClose);
        }
        catch (Exception)
        {
            return false;
        }

        _sorter.Recover();
        _sorter.Start();
        Library.Start();

        return true;
    }

    // The session's own diary, a line for each change: what the sound was doing while nobody was there.
    private void Say(string line)
    {
        if (_said == line || _recorder.Folder is not { } folder)
        {
            return;
        }

        _said = line;

        try
        {
            Directory.CreateDirectory(folder);
            File.AppendAllText(Path.Combine(folder, "diary.txt"), $"{_clock():yyyy-MM-dd HH:mm:ss} UTC  {line}{Environment.NewLine}");
        }
        catch (Exception)
        {
            // Never-throw (§8): a diary that cannot be written loses a line, and the recording goes on.
        }
    }
}
