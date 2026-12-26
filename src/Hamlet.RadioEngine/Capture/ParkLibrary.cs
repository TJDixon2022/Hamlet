using System.Globalization;

namespace Hamlet.RadioEngine.Capture;

/// <summary>What the sending is doing (work instruction 608, §8.1), in tokens for the app's own record: never the address, and never what was heard.</summary>
/// <param name="Doing"><c>off</c>, <c>ready</c>, <c>sending</c>, <c>sent</c>, <c>waiting</c> or <c>refused</c>.</param>
/// <param name="Reason">Why, a stable token.</param>
/// <param name="Waiting">How many recordings are still to be sent.</param>
/// <param name="Staying">How many cannot be.</param>
public sealed record LibraryState(string Doing, string Reason, int Waiting = 0, int Staying = 0);

/// <summary>One file set the library has.</summary>
/// <param name="Name">Its session and its name.</param>
/// <param name="AtUtc">When the run that sent it began.</param>
/// <param name="Bytes">How much was sent.</param>
/// <param name="GoesOn">Whether it goes on from another, and is not a recording by itself.</param>
/// <param name="To">Which library, by a mark made from its address: another library has not got what this one has.</param>
internal sealed record LibrarySent(string Name, DateTime AtUtc, long Bytes, bool GoesOn, string To);

/// <summary>
/// **WHAT A NIGHT KEEPS REACHES THE OWNER'S OWN LIBRARY BY ITSELF** (work instruction 608, HM-DEC-314). A session's kept stretches, with their sheets and
/// letters and nothing else, once an hour while it records and as soon as it is sorted (work instruction 609), are added to a private git repository whose address he pasted once. Tim's yes of 2026-12-24 covers that and no more.
/// </summary>
/// <remarks>
/// <para>**FOR ANYBODY WHO HAS NOT SET IT UP IT DOES NOT EXIST**: with no address nothing is asked and nothing is sent.</para>
/// <para>**A PUBLIC REPOSITORY GETS NOTHING** (<see cref="LibraryGate"/>): asked with no login, before anything else and again before every push.</para>
/// <para>**SENT IS WHAT THE LIBRARY SAYS IT HAS.** A file is marked only once the push was taken and the library, asked again, stands at it. What it has
/// already is not sent again, whatever this PC remembers.</para>
/// <para>**THE CLOCK'S MINUTES GO FIRST** (<see cref="ParkClock"/>, work instruction 610, HM-DEC-315), with nothing Hamlet read: were they held back by the day's
/// limit while the best read went, it would again be Hamlet's choice what arrives.</para>
/// <para>**EACH WITH ITS DRAFT** (<see cref="ParkDraft"/>), made from its letters, so a recording kept before there were drafts has one there too.</para>
/// <para>**NEITHER A SECOND COPY NOR THE WHOLE LIBRARY.** The library's list of files is fetched and none of their contents, the night is added on top, and the
/// folder it was done in is deleted.</para>
/// <para>**NOTHING HERE DELETES A RECORDING**, and what he deleted before it was sent is never sent.</para>
/// </remarks>
public sealed class ParkLibrary : IDisposable
{
    /// <summary>The most that goes in a day.</summary>
    public const long DayBytes = 200_000_000;

    /// <summary>The largest file that goes.</summary>
    public const long FileBytes = 50_000_000;

    /// <summary>The record of what was sent, in the parked folder.</summary>
    public const string LedgerName = "sent.json";

    /// <summary>The recordings he deleted that could not be deleted, because something had them open: they are never sent.</summary>
    public const string NeverName = "never-sent.json";

    /// <summary>The library's file with a line for each session (<see cref="ParkAgreement"/>).</summary>
    internal const string NightsName = "nights.txt";

    /// <summary>What it says where there is no address.</summary>
    public const string OffWords = "Nothing is sent anywhere. Paste the address of a private repository of your own, and what is kept, the untouched minutes too, goes there by itself, once an hour while it records.";

    /// <summary>How often it tries again.</summary>
    public static readonly TimeSpan TryEvery = TimeSpan.FromMinutes(15);

    /// <summary>How often what a session has kept so far goes while it is still recording (work instruction 609).</summary>
    public static readonly TimeSpan WhileRecordingEvery = TimeSpan.FromHours(1);

    // Two lengths written down to a tenth of a second, compared.
    private const double SameEndSeconds = 0.2;

    // One push's worth: a slow line gets through one of these in its limit, and what got through is not sent again.
    private const long PushBytes = 25_000_000;

    // Six pieces, half an hour: a spot busy all night is one stretch of many pieces, and has to fit a day.
    private const int PartsTogether = 6;

    // A recording's own files. Its draft is made for the library.
    private static readonly string[] Extensions = [".wav", ".txt", ".json"];

    private static readonly TimeSpan QuickLimit = TimeSpan.FromMinutes(1);
    private static readonly TimeSpan FetchLimit = TimeSpan.FromMinutes(5);
    private static readonly TimeSpan PushLimit = TimeSpan.FromMinutes(30);

    private readonly string _root;
    private readonly Func<DateTime> _clock;
    private readonly object _gate = new();
    private readonly HashSet<string> _held = new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<string> _never;
    private readonly CancellationTokenSource _closing = new();

    private Thread? _worker;
    private bool _woken = true;
    private bool _unasked;
    private string _address = string.Empty;
    private LibraryState _state = new("off", "no_address");
    private (int Count, DateTime AtUtc)? _last;

    /// <summary>The sending for one parked folder.</summary>
    /// <param name="parkedFolder">The parked folder.</param>
    /// <param name="clock">The clock, in UTC.</param>
    public ParkLibrary(string parkedFolder, Func<DateTime> clock)
    {
        _root = Path.TrimEndingDirectorySeparator(Path.GetFullPath(parkedFolder ?? throw new ArgumentNullException(nameof(parkedFolder))));
        _clock = clock ?? throw new ArgumentNullException(nameof(clock));
        _never = [.. ParkFiles.Load<List<string>>(Path.Combine(_root, NeverName)) ?? []];
        _held.UnionWith(_never);
    }

    // Some of a recording, as it goes: all of it, or half an hour of one that is longer.
    private sealed record Going(string Session, ParkCatch Whole, ParkCatch Part)
    {
        public IEnumerable<string> Keys => KeysOf(Part);

        // One of the clock's minutes: it has no letters, no draft and no part in what the readings agree on.
        public bool IsMinute { get; init; }
    }

    /// <summary>Told when what it is doing has changed, on the sending's thread.</summary>
    public event Action? Changed;

    /// <summary>What it is doing.</summary>
    public LibraryState State
    {
        get { lock (_gate) { return _state; } }
    }

    /// <summary>Whether there is an address to send to.</summary>
    public bool HasAddress
    {
        get { lock (_gate) { return _address.Length > 0; } }
    }

    /// <summary>What it is doing, for the operator: what was sent and when, or what is in the way.</summary>
    public string Line
    {
        get
        {
            lock (_gate)
            {
                return Words(_state, _last);
            }
        }
    }

    /// <summary>Asks an address with no login; a test answers for it.</summary>
    internal Func<string, CancellationToken, LibraryAnswer> Ask { get; set; } = LibraryGate.Ask;

    /// <summary>Told just before the address is asked: for the tests, which change things under way.</summary>
    internal Action? BeforeAsking { get; set; }

    /// <summary>Whether a folder on this PC will do for an address: for the tests and never the app.</summary>
    internal bool AnyAddress { get; init; }

    /// <summary>Git.</summary>
    internal string GitProgram { get; set; } = "git";

    /// <summary>The most in a day; smaller in a test.</summary>
    internal long DayLimit { get; set; } = DayBytes;

    /// <summary>The largest file; smaller in a test.</summary>
    internal long FileLimit { get; set; } = FileBytes;

    /// <summary>Where a night is made ready, and gone again after.</summary>
    internal string WorkFolder => Path.Combine(Path.GetDirectoryName(_root)!, "library-work");

    /// <summary>Send to this address from now on.</summary>
    /// <param name="address">The address, or empty to send nothing.</param>
    /// <returns>Whether it can be used.</returns>
    public bool Use(string address)
    {
        var usable = AnyAddress ? address : LibraryGate.Usable(address);

        lock (_gate)
        {
            if (usable is not null && usable == _address)
            {
                return true;
            }

            _address = usable ?? string.Empty;
            _unasked = _address.Length > 0;
        }

        Say(new LibraryState("off", string.IsNullOrWhiteSpace(address) ? "no_address" : usable is null ? "bad_address" : "not_asked_yet"));
        Wake();

        return usable is not null || string.IsNullOrWhiteSpace(address);
    }

    /// <summary>Another Hamlet on this PC has the recordings, so this one sends nothing.</summary>
    internal void LeaveToAnother() => Say(new LibraryState("off", "another_hamlet"));

    /// <summary>He deleted a recording and its files would not go: it is not sent, now or after a restart, until he takes that back.</summary>
    /// <param name="caught">The recording.</param>
    public void Never(ParkCatch caught)
    {
        Hold(caught, true);

        lock (_gate)
        {
            _never.UnionWith(KeysOf(caught));
            KeepNever();
        }
    }

    /// <summary>Leave a recording alone, because he pressed Delete on it, or stop leaving it alone, because he took that back.</summary>
    /// <param name="caught">The recording.</param>
    /// <param name="held">Whether to leave it.</param>
    public void Hold(ParkCatch caught, bool held)
    {
        ArgumentNullException.ThrowIfNull(caught);

        lock (_gate)
        {
            if (held)
            {
                _held.UnionWith(KeysOf(caught));
                return;
            }

            _held.ExceptWith(KeysOf(caught));

            if (_never.Overlaps(KeysOf(caught)))
            {
                _never.ExceptWith(KeysOf(caught));
                KeepNever();
            }
        }

        Wake();
    }

    private void KeepNever()
    {
        try
        {
            ParkFiles.Save(Path.Combine(_root, NeverName), _never.Order(StringComparer.Ordinal).ToList());
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            // It is held for as long as Hamlet is open, and is in the list for him to delete again.
        }
    }

    private static IEnumerable<string> KeysOf(ParkCatch caught) => caught.Parts.Select(p => $"{Path.GetFileName(caught.Folder)}/{p.Name}");

    /// <summary>Something was sorted, or he changed something: look again.</summary>
    public void Wake()
    {
        lock (_gate)
        {
            _woken = true;
            Monitor.PulseAll(_gate);
        }
    }

    /// <summary>Start sending on a thread of its own. Only the Hamlet that has the parked folder may.</summary>
    public void Start()
    {
        if (_worker is not null)
        {
            return;
        }

        _worker = new Thread(Work) { IsBackground = true, Name = "park-library", Priority = ThreadPriority.BelowNormal };
        _worker.Start();
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        _closing.Cancel();
        Wake();
        _worker?.Join(TimeSpan.FromSeconds(6));
    }

    /// <summary>Send what is to be sent, on the caller's thread: what the thread does each time, and the tests.</summary>
    internal void SendNow()
    {
        try
        {
            Send();
        }
        catch (OperationCanceledException)
        {
            // Hamlet is closing: what was not sent waits for the next time.
        }
        catch (Exception)
        {
            // Never-throw (§8): recording and sorting go on whatever this meets, and it is said and tried again.
            Say(State with { Doing = "waiting", Reason = "stopped_partway" });
        }
        finally
        {
            Clear();
        }
    }

    private void Work()
    {
        while (true)
        {
            lock (_gate)
            {
                if (!_woken)
                {
                    Monitor.Wait(_gate, TryEvery);
                }

                _woken = false;
            }

            if (_closing.IsCancellationRequested)
            {
                return;
            }

            SendNow();
        }
    }

    private void Send()
    {
        var (address, unasked) = Address();

        if (address.Length == 0)
        {
            return;
        }

        var ledger = Ledger();
        var (waiting, staying) = Waiting(ledger);
        var room = DayLimit - ledger.Where(s => s.AtUtc > _clock().AddDays(-1)).Sum(s => s.Bytes);
        var chosen = Choose(waiting, room);
        var trouble = State.Doing is "waiting" or "refused";

        if (!unasked && chosen.Count == 0 && !(trouble && waiting.Count > 0))
        {
            Settle(ledger, waiting, staying);
            return;
        }

        if (chosen.Count > 0)
        {
            Say(new LibraryState("sending", "sorted", Recordings(chosen), staying));
        }

        if (Closed(address) is { } closed)
        {
            Say(closed with { Waiting = Recordings(waiting), Staying = staying });
            return;
        }

        var fault = SendAll(address, chosen, ref staying);

        if (fault is not null)
        {
            // Taken back or changed while it was under way: whatever goes on is the next run's to say.
            if (Address().Address != address)
            {
                return;
            }

            Say(new LibraryState(fault == "public" ? "refused" : "waiting", fault, Recordings(Waiting(Ledger()).Waiting), staying));
            return;
        }

        lock (_gate)
        {
            _unasked = false;
        }

        ledger = Ledger();
        Settle(ledger, Waiting(ledger).Waiting.ExceptBy(_clashing, g => g.Keys.First()).ToList(), staying);
    }

    // Names the library uses for another recording, as this run found.
    private readonly HashSet<string> _clashing = new(StringComparer.Ordinal);

    private (string Address, bool Unasked) Address()
    {
        lock (_gate)
        {
            return (_address, _unasked);
        }
    }

    private void Settle(List<LibrarySent> ledger, List<Going> waiting, int staying)
        => Say(new LibraryState(ledger.Exists(s => s.To == MarkOf(Address().Address)) ? "sent" : "ready", waiting.Count > 0 ? "day_full" : "all", Recordings(waiting), staying));

    private static int Recordings(IEnumerable<Going> going) => going.Select(g => g.Session + g.Whole.Parts[0].Name).Distinct(StringComparer.Ordinal).Count();

    // Why nothing may be sent to it, or null where it is private and answers.
    private LibraryState? Closed(string address)
    {
        BeforeAsking?.Invoke();

        return Ask(address, _closing.Token) switch
        {
            LibraryAnswer.Private => null,
            LibraryAnswer.Public => new LibraryState("refused", "public"),
            _ => new LibraryState("waiting", "no_answer"),
        };
    }

    // What is kept, sorted, not sent and not deleted; and how many files are too large to go.
    private (List<Going> Waiting, int Staying) Waiting(List<LibrarySent> ledger)
    {
        var mark = MarkOf(Address().Address);
        var sent = ledger.Where(s => s.To == mark).Select(s => s.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var waiting = new List<Going>();
        var staying = 0;

        foreach (var folder in ParkCatches.Sessions(_root))
        {
            var session = Path.GetFileName(folder);
            var fresh = Directory.GetFiles(folder, "kept-*.wav").Concat(Directory.GetFiles(folder, ParkClock.Prefix + "*.wav")).Any(f => !sent.Contains($"{session}/{Path.GetFileNameWithoutExtension(f)}"));

            if (!fresh)
            {
                continue;
            }

            var all = ParkSorter.IsSorted(folder);
            var record = ParkSorter.SessionOf(folder);

            if (!all && !IsDue(ledger.FindAll(s => s.To == mark && s.Name.StartsWith(session + "/", StringComparison.OrdinalIgnoreCase)), record, _clock()))
            {
                continue;
            }

            foreach (var (whole, isMinute) in ParkCatches.InSession(folder).Where(c => all || IsOver(c, record)).Select(c => (c, false)).Concat(MinutesOf(folder).Select(m => (m, true))))
            {
                var parts = whole.Parts.Chunk(PartsTogether).Select(p => new Going(session, whole, new ParkCatch(folder, p)) { IsMinute = isMinute })
                    .Where(g => !g.Keys.All(sent.Contains) && Wanted(g)).ToList();
                var fit = parts.Where(g => FilesOf(g).All(f => new FileInfo(f).Length <= FileLimit)).ToList();

                staying += fit.Count < parts.Count ? 1 : 0;
                waiting.AddRange(fit);
            }
        }

        return (waiting, staying);
    }

    // A minute as the sending and the index take a recording: when, how long and where, and not one letter. Where the radio was moved in it, it is where it began.
    private static IEnumerable<ParkCatch> MinutesOf(string folder)
        => ParkClock.InSession(folder).Where(m => m.Parts.Count > 0).Select(m => new ParkCatch(
            folder, [new ParkKept(m.Name, m.Parts[0].StartUtc, m.Seconds, m.Parts[0].Radio.FrequencyHz, m.Parts[0].Radio.Mode, m.Parts[0].Radio.FilterHz, null, 0, [])]));

    // Whether an hour has passed since something of a session still recording went, or since it began.
    private static bool IsDue(List<LibrarySent> sent, ParkSession record, DateTime nowUtc)
        => sent.Select(s => s.AtUtc).DefaultIfEmpty(record.Pieces.Select(p => p.StartUtc).DefaultIfEmpty(nowUtc).Min()).Max() <= nowUtc - WhileRecordingEvery;

    // Whether a stretch is all there while the session goes on: every piece it is from is decided, and it ended inside the last or the next has nothing of it.
    private static bool IsOver(ParkCatch whole, ParkSession record)
    {
        var from = whole.Parts.Select(p => record.Pieces.FirstOrDefault(d => d.Kept.Contains(p.Name))).ToList();

        return from.TrueForAll(d => d is not null) && from[^1] is { } last
            && (whole.Parts[^1].StartUtc.AddSeconds(whole.Parts[^1].Seconds + SameEndSeconds) < last.StartUtc.AddSeconds(last.HeardSeconds)
                || record.Pieces.Any(d => d.Number == last.Number + 1));
    }

    private bool Wanted(Going going)
    {
        lock (_gate)
        {
            return !going.Keys.Any(_held.Contains) && FilesOf(going).All(File.Exists);
        }
    }

    private static IEnumerable<string> FilesOf(Going going)
        => going.Part.Parts.SelectMany(_ => Extensions, (p, extension) => Path.Combine(going.Part.Folder, p.Name + extension));

    // Its draft is made here rather than read, so that one kept before there were drafts has one.
    private List<(string Path, string File)> DraftsOf(Going going)
        => going.IsMinute ? [] : going.Part.Parts.Select(p =>
        {
            var file = Path.Combine(WorkFolder, $"{going.Session}-{p.Name}{ParkDraft.Extension}");

            File.WriteAllText(file, ParkDraft.Text(p));

            return (InLibrary(going, p.Name + ParkDraft.Extension), file);
        }).ToList();

    private static string InLibrary(Going going, string file) => $"recordings/{going.Session}/{file}";

    private static long BytesOf(Going going, ParkKept file)
        => Extensions.Sum(e => new FileInfo(Path.Combine(going.Part.Folder, file.Name + e)) is { Exists: true } f ? f.Length : 0)
            + (going.IsMinute ? 0 : System.Text.Encoding.UTF8.GetByteCount(ParkDraft.Text(file)));

    private static long BytesOf(Going going) => going.Part.Parts.Sum(p => BytesOf(going, p));

    // The clock's minutes, then the best agreed first, as far as the day has room.
    private static List<Going> Choose(List<Going> waiting, long room)
        => waiting.OrderByDescending(g => g.IsMinute).ThenByDescending(g => g.Part.AgreedShare).ThenBy(g => g.Part.StartUtc).TakeWhile(g => (room -= BytesOf(g)) >= 0).ToList();

    // Sends them a push at a time. Returns why it stopped, or null.
    private string? SendAll(string address, List<Going> chosen, ref int staying)
    {
        _clashing.Clear();
        Clear();
        Directory.CreateDirectory(WorkFolder);

        var git = new LibraryGit(GitProgram, WorkFolder, _closing.Token);
        var head = git.Run(QuickLimit, null, "ls-remote", "--symref", address, "HEAD");

        if (head.Fault != LibraryFault.None)
        {
            return TokenOf(head.Fault);
        }

        if (chosen.Count == 0)
        {
            return null;
        }

        // An empty library names no branch, and gets one.
        var branch = head.Out.Split('\n').FirstOrDefault(l => l.StartsWith("ref: ", StringComparison.Ordinal))?[5..].Split('\t')[0] ?? "refs/heads/main";
        var push = new Pushing(git, WorkFolder, address, branch);

        if (push.Open(head.Out.Contains("\tHEAD", StringComparison.Ordinal)) is { } unopened)
        {
            return unopened;
        }

        var began = _clock();

        foreach (var batch in Batches(chosen))
        {
            if (SendBatch(push, address, batch, began, ref staying) is { } fault)
            {
                return fault;
            }
        }

        return null;
    }

    private static IEnumerable<List<Going>> Batches(List<Going> chosen)
    {
        var batch = new List<Going>();
        var bytes = 0L;

        foreach (var going in chosen)
        {
            batch.Add(going);
            bytes += BytesOf(going);

            if (bytes >= PushBytes)
            {
                yield return batch;
                (batch, bytes) = ([], 0);
            }
        }

        if (batch.Count > 0)
        {
            yield return batch;
        }
    }

    private string? SendBatch(Pushing push, string address, List<Going> batch, DateTime began, ref int staying)
    {
        var sizes = batch.ToDictionary(g => g, g => g.Part.Parts.Select(p => BytesOf(g, p)).ToList());
        var stored = new List<(Going Going, List<(string Path, string Id)> Files)>();

        foreach (var going in batch.Where(Wanted))
        {
            if (push.Store([.. FilesOf(going).Select(f => (InLibrary(going, Path.GetFileName(f)), f)), .. DraftsOf(going)]) is not { } files)
            {
                return "stopped_partway";
            }

            stored.Add((going, files));
        }

        // Its sound is under that name already and is another recording's: neither is written over the other.
        var clashing = stored.Where(s => s.Files.Exists(f => f.Path.EndsWith(".wav", StringComparison.Ordinal) && push.IdOf(f.Path) is { } there && there != f.Id)).ToList();

        staying += clashing.Count;
        clashing.ForEach(c => _clashing.Add(c.Going.Keys.First()));

        if (Closed(address) is { } closed)
        {
            return closed.Reason;
        }

        if (Address().Address != address)
        {
            return "stopped_partway";
        }

        // **THE LAST LOOK BEFORE IT GOES**: what he has deleted since is left out, and its bytes with it.
        var wanted = stored.Except(clashing).Where(s => Wanted(s.Going)).ToList();
        var fresh = wanted.Where(s => s.Files.Exists(f => push.IdOf(f.Path) is null)).ToList();

        if (fresh.Count > 0)
        {
            var index = push.Rewrite(ParkIndex.FileName, before => ParkIndex.Add(before, fresh.Select(s => RowOf(s.Going)).OrderBy(r => r.StartUtc).ThenBy(r => r.Recording, StringComparer.Ordinal)));

            var nights = push.Rewrite(NightsName, before => WithNights(before, fresh.Where(s => !s.Going.IsMinute).Select(s => s.Going.Part.Folder)));

            if (index is not { } written || nights is not { } lines || !push.Send([.. fresh.SelectMany(s => s.Files), written, lines], $"{Recordings(fresh.Select(s => s.Going))} recordings"))
            {
                return "stopped_partway";
            }
        }

        var ledger = Ledger();

        ledger.AddRange(wanted.SelectMany(s => s.Going.Part.Parts.Zip(sizes[s.Going], s.Going.Keys), (_, p) => new LibrarySent(p.Third, began, p.Second, p.First.FollowsOn is not null, MarkOf(address))));
        ParkFiles.Save(Path.Combine(_root, LedgerName), ledger);

        return null;
    }

    // A line a session, over everything it kept, sent yet or not; what else stands in the file stays.
    private static string WithNights(string before, IEnumerable<string> folders)
    {
        var lines = before.Split('\n', StringSplitOptions.RemoveEmptyEntries).ToList();

        foreach (var folder in folders.Distinct(StringComparer.OrdinalIgnoreCase).Order(StringComparer.Ordinal))
        {
            var session = Path.GetFileName(folder) + "  ";
            var line = session + ParkAgreement.Line(ParkCatches.InSession(folder));
            var at = lines.FindIndex(l => l.StartsWith(session, StringComparison.Ordinal));

            if (at < 0)
            {
                lines.Add(line);
            }
            else
            {
                lines[at] = line;
            }
        }

        return string.Concat(lines.Select(l => l + "\n"));
    }

    private static IndexRow RowOf(Going going)
    {
        var part = going.Part;

        return new IndexRow(
            going.Keys.First(), string.Join(' ', part.Parts.Select(p => p.Name)), part.StartUtc, Math.Round(part.Seconds, 2), part.FrequencyHz, part.StrengthDb, part.WordsPerMinute,
            part.Callsigns, part.BackedLetters, part.Letters.Count(l => l.T != " "));
    }

    // The address itself is in the settings and nowhere else.
    private static string MarkOf(string address) => Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(address)))[..12];

    private List<LibrarySent> Ledger() => ParkFiles.Load<List<LibrarySent>>(Path.Combine(_root, LedgerName)) ?? [];

    private void Say(LibraryState state)
    {
        var mark = MarkOf(Address().Address);
        var ledger = Ledger().Where(s => s.To == mark).ToList();
        var last = ledger.Count == 0 ? ((int, DateTime)?)null : (ledger.Count(s => s.AtUtc == ledger[^1].AtUtc && !s.GoesOn), ledger[^1].AtUtc);

        lock (_gate)
        {
            // An address taken back while it was being asked is not spoken of.
            if (_address.Length == 0 && state.Doing != "off")
            {
                return;
            }

            if (_state == state && _last == last)
            {
                return;
            }

            (_state, _last) = (state, last);
        }

        Changed?.Invoke();
    }

    // Its own folder, by the name nothing else uses. Git marks what it stores read-only, and Windows will not delete that.
    private void Clear()
    {
        try
        {
            if (!Directory.Exists(WorkFolder))
            {
                return;
            }

            foreach (var file in Directory.GetFiles(WorkFolder, "*", SearchOption.AllDirectories))
            {
                File.SetAttributes(file, FileAttributes.Normal);
            }

            Directory.Delete(WorkFolder, recursive: true);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            // A virus scanner has a file of it open: it goes the next time.
        }
    }

    private static string TokenOf(LibraryFault fault) => fault switch
    {
        LibraryFault.NoGit => "no_git",
        LibraryFault.NotLetIn => "not_let_in",
        _ => "no_answer",
    };

    /// <summary>What a state is in words.</summary>
    /// <param name="state">The state.</param>
    /// <param name="last">How many were sent last and when, or null.</param>
    /// <returns>The words.</returns>
    internal static string Words(LibraryState state, (int Count, DateTime AtUtc)? last)
    {
        var sent = last is not { } l ? string.Empty
            : $"{Count(l.Count, "recording was", "recordings were")} sent {l.AtUtc.ToLocalTime().ToString("ddd MMM d, h:mm tt", CultureInfo.InvariantCulture)}.";
        var more = state.Waiting > 0 ? $" {state.Waiting} more {(state.Waiting == 1 ? "waits" : "wait")}, because no more than 200 MB goes in a day." : string.Empty;
        var stays = state.Staying > 0
            ? $" {Count(state.Staying, "stays", "stay")} on this PC only: {(state.Staying == 1 ? "it is" : "they are")} over 50 MB, or the library has another recording by {(state.Staying == 1 ? "its name" : "their names")}."
            : string.Empty;

        return state switch
        {
            { Doing: "off", Reason: "bad_address" } => "Hamlet cannot use that address. It starts with https:// and has no name or key in it.",
            { Doing: "off", Reason: "another_hamlet" } => "Another Hamlet on this PC has the recordings, and does the sending.",
            { Doing: "off", Reason: "not_asked_yet" } => "Asking that address whether it is private.",
            { Doing: "off" } => OffWords,
            { Doing: "refused" } => "Nothing was sent, because anybody can open that address without signing in. Make the repository private and Hamlet tries again by itself.",
            { Doing: "sending" } => $"Sending {Count(state.Waiting, "recording", "recordings")} to your library now.",
            { Doing: "waiting", Waiting: 0 } => $"Nothing can be sent just now, because {Why(state.Reason)} Hamlet tries again every 15 minutes.",
            { Doing: "waiting" } => $"{Count(state.Waiting, "recording waits", "recordings wait")} to be sent, because {Why(state.Reason)} Hamlet tries again every 15 minutes.",
            { Doing: "sent" } => sent + more + stays,
            _ => "What is kept, the untouched minutes too, goes to your library by itself, once an hour while it records. Nothing waits to be sent." + stays,
        };
    }

    private static string Why(string reason) => reason switch
    {
        "no_git" => "git is not on this PC.",
        "not_let_in" => "the library did not let this PC in. Sign in to it once with git on this PC.",
        "no_answer" => "the library did not answer.",
        _ => "the sending stopped partway.",
    };

    private static string Count(int count, string one, string many) => $"{count} {(count == 1 ? one : many)}";

    // One run's commits, made on the library's own last one without its contents.
    private sealed class Pushing(LibraryGit git, string folder, string address, string branch)
    {
        private readonly Dictionary<string, string> _there = new(StringComparer.OrdinalIgnoreCase);
        private string? _tip;

        /// <summary>What the library has under a path, by git's own name for it, or null.</summary>
        public string? IdOf(string path) => _there.GetValueOrDefault(path);

        // Fetches the library's list, and none of its contents. Returns why not, or null.
        public string? Open(bool hasAny)
        {
            var started = git.Run(QuickLimit, null, "init", "-q", "--bare", "--template=", ".").Fault == LibraryFault.None
                && git.Run(QuickLimit, null, "remote", "add", "origin", address).Fault == LibraryFault.None;

            if (!started)
            {
                return "stopped_partway";
            }

            if (!hasAny)
            {
                return null;
            }

            var fetched = git.Run(FetchLimit, null, "fetch", "-q", "--depth=1", "--filter=blob:none", "--no-tags", "origin", branch);

            if (fetched.Fault != LibraryFault.None)
            {
                return TokenOf(fetched.Fault);
            }

            var tip = git.Run(QuickLimit, null, "rev-parse", "FETCH_HEAD");
            var list = git.Run(QuickLimit, null, "ls-tree", "-r", "FETCH_HEAD");

            if (tip.Fault != LibraryFault.None || list.Fault != LibraryFault.None || git.Run(QuickLimit, null, "read-tree", "FETCH_HEAD").Fault != LibraryFault.None)
            {
                return "stopped_partway";
            }

            _tip = tip.Out.Trim();

            foreach (var line in list.Out.Split('\n', StringSplitOptions.RemoveEmptyEntries))
            {
                var halves = line.Split('\t', 2);

                _there[halves[1]] = halves[0].Split(' ')[2];
            }

            return null;
        }

        // Stores files' bytes as they are, and gives git's name for each; null where one could not be read.
        public List<(string Path, string Id)>? Store(List<(string Path, string File)> files)
        {
            var said = git.Run(FetchLimit, string.Concat(files.Select(f => f.File.Replace('\\', '/') + "\n")), "hash-object", "-w", "--no-filters", "--stdin-paths");
            var ids = said.Out.Split('\n', StringSplitOptions.RemoveEmptyEntries);

            return said.Fault == LibraryFault.None && ids.Length == files.Count ? files.Zip(ids, (f, id) => (f.Path, id.Trim())).ToList() : null;
        }

        // A text file of the library's own, changed: fetched alone, whatever else is there. Null where it could not be read or stored.
        public (string Path, string Id)? Rewrite(string path, Func<string, string> change)
        {
            var before = IdOf(path) is { } id ? git.Run(FetchLimit, null, "cat-file", "blob", id) : new LibrarySaid(LibraryFault.None, string.Empty);

            if (before.Fault != LibraryFault.None)
            {
                return null;
            }

            var file = Path.Combine(folder, "rewritten-" + Path.GetFileName(path));

            File.WriteAllText(file, change(before.Out));

            return Store([(path, file)])?[0];
        }

        // One commit with these on top of the library's last, pushed, and seen there. False where any of it was not so.
        public bool Send(List<(string Path, string Id)> files, string message)
        {
            if (git.Run(QuickLimit, string.Concat(files.Select(f => $"100644 blob {f.Id}\t{f.Path}\n")), "update-index", "--add", "--index-info").Fault != LibraryFault.None)
            {
                return false;
            }

            var tree = git.Run(QuickLimit, null, "write-tree", "--missing-ok");
            string[] parent = _tip is null ? [] : ["-p", _tip];
            var commit = tree.Fault != LibraryFault.None ? tree : git.Run(QuickLimit, null, ["commit-tree", .. parent, "-m", message, tree.Out.Trim()]);

            if (commit.Fault != LibraryFault.None)
            {
                return false;
            }

            var tip = commit.Out.Trim();

            if (git.Run(PushLimit, null, "push", "-q", "--no-thin", "origin", $"{tip}:{branch}").Fault != LibraryFault.None
                || !git.Run(QuickLimit, null, "ls-remote", "origin", branch).Out.StartsWith(tip, StringComparison.Ordinal))
            {
                return false;
            }

            _tip = tip;
            files.ForEach(f => _there[f.Path] = f.Id);

            return true;
        }
    }
}
