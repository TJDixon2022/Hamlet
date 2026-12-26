using Hamlet.RadioEngine.Capture;
using Xunit;

namespace Hamlet.RadioEngine.Tests.Capture;

/// <summary>
/// **WHAT A NIGHT KEEPS REACHES THE LIBRARY BY ITSELF, AND NOTHING ELSE DOES** (work instruction 608, task 1, HM-DEC-314), with this PC's git and a repository
/// on its own disk. No radio, no network, and never the real library.
/// </summary>
public sealed class TheNightReachesTheLibraryTests : LibraryFolder
{
    private const string Night = "2026-12-24-020000";

    private static string At(string name) => $"recordings/{Night}/{name}";

    private string[] Recordings() => Held().Where(p => p.StartsWith("recordings/", StringComparison.Ordinal) && p.EndsWith(".wav", StringComparison.Ordinal)).ToArray();

    /// <summary>The kept stretches go with their sheets and letters. The checks in <c>quiet</c>, a whole piece, the record and the diary stay here.</summary>
    [Fact]
    public void OnlyTheKeptStretchesGo()
    {
        MakeRemote();

        var path = Keep(Night, "kept-0001-070", "CQ DE W1AW K");

        Keep(Night, "kept-0002-010", "TEST");
        Keep(Path.Combine(Night, "quiet"), "quiet-0001-215", "E");
        Keep(Night, "piece-03", "E");
        File.WriteAllText(Path.Combine(Parked, Night, "diary.txt"), "a diary");
        ParkFiles.Save(Path.Combine(Parked, Night, ParkSession.FileName), new ParkSession([new ParkSorted(3, Now, null, 300, 0, 0, 0, "could not be read", [])]));

        var before = Directory.GetFiles(Parked, "*", SearchOption.AllDirectories);
        using var library = Library();

        library.SendNow();

        string[] each = [".draft.txt", ".json", ".txt", ".wav"];

        Assert.Equal([.. each.Select(e => At("kept-0001-070" + e)), .. each.Select(e => At("kept-0002-010" + e))],
            Held().Where(p => p.StartsWith("recordings/", StringComparison.Ordinal)));
        Assert.StartsWith("A DRAFT, AND NOT KNOWN TO BE WHAT WAS SENT.", Text(At("kept-0001-070.draft.txt")), StringComparison.Ordinal);
        Assert.DoesNotContain(Held(), p => p.Contains("quiet", StringComparison.Ordinal) || p.Contains("piece", StringComparison.Ordinal) || p.Contains("session", StringComparison.Ordinal) || p.Contains("diary", StringComparison.Ordinal));

        // The very bytes, whatever git on this PC does to line ends.
        Assert.Equal(Hash(path + ".wav"), Git("rev-parse", "main:" + At("kept-0001-070.wav")).Trim());
        Assert.Equal(Hash(path + ".json"), Git("rev-parse", "main:" + At("kept-0001-070.json")).Trim());

        // Everything on the PC is still here, and no second copy of it.
        Assert.All(before, f => Assert.True(File.Exists(f), f));
        Assert.False(Directory.Exists(Path.Combine(Captures, "library-work")));
        Assert.Equal(("sent", "all", 0), (library.State.Doing, library.State.Reason, library.State.Waiting));
        Assert.Matches("^2 recordings were sent .+, [0-9:]+ [AP]M.$", library.Line);
    }

    // What git calls a file's contents: its own name for them, worked out here and not by git.
    private static string Hash(string path)
    {
        var bytes = File.ReadAllBytes(path);
        var named = System.Text.Encoding.ASCII.GetBytes($"blob {bytes.Length}\0").Concat(bytes).ToArray();

#pragma warning disable CA5350 // Git's own hash, compared with git's own answer.
        return Convert.ToHexString(System.Security.Cryptography.SHA1.HashData(named)).ToLowerInvariant();
#pragma warning restore CA5350
    }

    /// <summary>A second run sends nothing twice, even where this PC forgot what it had sent; and the next night is added beside the first.</summary>
    [Fact]
    public void NothingIsSentTwice()
    {
        MakeRemote();
        Keep(Night, "kept-0001-070", "CQ DE W1AW K");

        using var library = Library();

        library.SendNow();
        library.SendNow();
        Assert.Equal(1, Commits());

        File.Delete(Path.Combine(Parked, ParkLibrary.LedgerName));

        using var forgetful = Library();

        forgetful.SendNow();
        Assert.Equal((1, 0), (Commits(), forgetful.State.Waiting));

        Now = Now.AddDays(1);
        Keep("2026-12-25-020000", "kept-0001-010", "CQ DE K1ABC K");
        forgetful.SendNow();
        Assert.Equal(["recordings/2026-12-24-020000/kept-0001-070.wav", "recordings/2026-12-25-020000/kept-0001-010.wav"], Recordings());
        Assert.Equal(2, Commits());
    }

    /// <summary>With the library out of reach everything waits and nothing is called sent; when it is back, it goes.</summary>
    [Fact]
    public void WithTheNetworkGoneItWaits()
    {
        Keep(Night, "kept-0001-070", "CQ DE W1AW K");

        using var library = Library();

        library.SendNow();
        Assert.Equal(("waiting", "no_answer", 1), (library.State.Doing, library.State.Reason, library.State.Waiting));
        Assert.Equal("1 recording waits to be sent, because the library did not answer. Hamlet tries again every 15 minutes.", library.Line);
        Assert.False(File.Exists(Path.Combine(Parked, ParkLibrary.LedgerName)));
        Answers = LibraryAnswer.NoAnswer;
        library.SendNow();
        Assert.Equal(("waiting", "no_answer"), (library.State.Doing, library.State.Reason));

        MakeRemote();
        Answers = LibraryAnswer.Private;
        library.SendNow();
        Assert.Equal([At("kept-0001-070.wav")], Recordings());
        Assert.Equal("sent", library.State.Doing);
    }

    /// <summary>**A PUBLIC REPOSITORY GETS NOTHING**, and it is asked again before every push, since a repository can be made public between two.</summary>
    [Fact]
    public void APublicLibraryIsRefused()
    {
        MakeRemote();
        Keep(Night, "kept-0001-070", "CQ DE W1AW K");
        Answers = LibraryAnswer.Public;

        using var library = Library();

        library.SendNow();
        Assert.Equal((0, "refused", "public"), (Commits(), library.State.Doing, library.State.Reason));
        Assert.StartsWith("Nothing was sent, because anybody can open that address without signing in.", library.Line, StringComparison.Ordinal);

        Answers = LibraryAnswer.Private;
        library.BeforeAsking = () => Answers = Asked == 2 ? LibraryAnswer.Public : Answers;
        library.SendNow();
        Assert.Equal((3, 0, "refused"), (Asked, Commits(), library.State.Doing));
    }

    /// <summary>**WHAT HE DELETED BEFORE IT WAS SENT IS NEVER SENT**: from the press, before the list has closed, and while the sending is under way.</summary>
    [Fact]
    public void WhatHeDeletedIsNeverSent()
    {
        MakeRemote();
        Keep(Night, "kept-0001-070", "CQ DE W1AW K");
        Keep(Night, "kept-0002-010", "TEST TEST");
        Keep(Night, "kept-0003-010", "CQ CQ CQ");

        var caught = ParkCatches.Read(Parked, null).Catches.ToDictionary(c => c.Parts[0].Name);
        using var library = Library();

        // Pressed, the list still open; and another deleted after its bytes were read, before they were pushed.
        library.Hold(caught["kept-0001-070"], true);
        library.BeforeAsking = () =>
        {
            if (Asked == 1)
            {
                ParkCatches.Delete(Parked, caught["kept-0002-010"]);
            }
        };
        library.SendNow();
        Assert.Equal([At("kept-0003-010.wav")], Recordings());
        Assert.DoesNotContain("kept-0002", Git("log", "--all", "--name-only", "--format=%B"), StringComparison.Ordinal);

        // Taken back, it goes. And one deleted afterwards stays in the library.
        library.Hold(caught["kept-0001-070"], false);
        ParkCatches.Delete(Parked, caught["kept-0003-010"]);
        library.SendNow();
        Assert.Equal([At("kept-0001-070.wav"), At("kept-0003-010.wav")], Recordings());
    }

    /// <summary>No more than the day's limit goes, the best agreed first, and the rest goes once a day has passed.</summary>
    [Fact]
    public void ADayHasALimitAndTheBestGoFirst()
    {
        MakeRemote();
        Keep(Night, "kept-0001-000", "CqDe", 10);
        Keep(Night, "kept-0002-000", "CQDE", 10);
        Keep(Night, "kept-0003-000", "CQDe", 10);

        using var library = Library();

        library.DayLimit = 350_000;
        library.SendNow();
        Assert.Equal([At("kept-0002-000.wav"), At("kept-0003-000.wav")], Recordings());
        Assert.Equal(("sent", "day_full", 1), (library.State.Doing, library.State.Reason, library.State.Waiting));
        Assert.EndsWith(" 1 more waits, because no more than 200 MB goes in a day.", library.Line, StringComparison.Ordinal);

        Now = Now.AddHours(23);
        library.SendNow();
        Assert.Equal(2, Recordings().Length);
        Now = Now.AddHours(2);
        library.SendNow();
        Assert.Equal(3, Recordings().Length);
        Assert.Equal((200_000_000L, 50_000_000L), (ParkLibrary.DayBytes, ParkLibrary.FileBytes));
    }

    /// <summary>A file over the limit for one stays on the PC and is said to, and so does one whose name the library uses for another recording.</summary>
    [Fact]
    public void WhatCannotGoStaysAndIsSaid()
    {
        MakeRemote();
        Keep(Night, "kept-0001-000", "CQDE", 10);
        Keep(Night, "kept-0002-000", "CQDE", 1);

        using var library = Library();

        library.FileLimit = 100_000;
        library.SendNow();
        Assert.Equal([At("kept-0002-000.wav")], Recordings());
        Assert.Equal((0, 1), (library.State.Waiting, library.State.Staying));
        Assert.EndsWith(" 1 stays on this PC only: it is over 50 MB, or the library has another recording by its name.", library.Line, StringComparison.Ordinal);

        // Another recording by the same name, and a PC that does not remember the first.
        var first = Git("rev-parse", "main:" + At("kept-0002-000.wav"));

        File.Delete(Path.Combine(Parked, ParkLibrary.LedgerName));
        File.WriteAllBytes(Path.Combine(Parked, Night, "kept-0002-000.wav"), new byte[500]);

        using var other = Library();

        other.FileLimit = 100_000;
        other.SendNow();
        Assert.Equal((first, 1, 2), (Git("rev-parse", "main:" + At("kept-0002-000.wav")), Commits(), other.State.Staying));
    }

    /// <summary>A session with a piece still to be sorted waits for it; one whose piece was decided, or kept whole, does not.</summary>
    [Fact]
    public void ASessionGoesOnceItsSortingIsDone()
    {
        MakeRemote();
        Keep(Night, "kept-0001-000", "CQ");
        Keep(Night, "piece-02", "E");

        using var library = Library();

        library.SendNow();
        Assert.Equal((0, 0), (Commits(), library.State.Waiting));
        ParkFiles.Save(Path.Combine(Parked, Night, ParkSession.FileName), new ParkSession([new ParkSorted(2, Now, null, 300, 0, 0, 300, null, [])]));
        library.SendNow();
        Assert.Equal([At("kept-0001-000.wav")], Recordings());
    }

    /// <summary>
    /// **IT GOES WHILE IT RECORDS, ONCE AN HOUR** (work instruction 609): two parts of a night sent while the third is still being recorded, and the rest as soon
    /// as it has stopped. A stretch that may go on in the next piece waits for it, one being written waits, what he deleted is never sent, a public address gets
    /// nothing, and nothing goes twice.
    /// </summary>
    [Fact]
    public void ItGoesWhileItRecords()
    {
        MakeRemote();

        var began = Now;
        var folder = Path.Combine(Parked, Night);

        void KeepAt(double seconds, string name, int length, string? followsOn = null)
        {
            Now = began.AddSeconds(seconds);
            Keep(Night, name, "CQ DE W1AW K", length, followsOn);
        }

        void Decided(params string[][] kept) => ParkFiles.Save(
            Path.Combine(folder, ParkSession.FileName),
            new ParkSession(kept.Select((names, i) => new ParkSorted(i + 1, began.AddSeconds(300 * i), 7_055_000, 300, 10, 0, 290, null, names)).ToList()));

        using var library = Library();

        void SendAt(double minutes)
        {
            Now = began.AddMinutes(minutes);
            library.SendNow();
        }

        KeepAt(70, "kept-0001-070", 10);
        KeepAt(290, "kept-0001-290", 10);
        KeepAt(330, "piece-02", 1);
        Decided(["kept-0001-070", "kept-0001-290"]);

        SendAt(59);
        Assert.Equal((0, 0, "ready"), (Commits(), library.State.Waiting, library.State.Doing));
        Answers = LibraryAnswer.Public;
        SendAt(60);
        Assert.Equal((0, 1, "refused"), (Commits(), library.State.Waiting, library.State.Doing));
        Answers = LibraryAnswer.Private;
        SendAt(61);
        Assert.Equal([At("kept-0001-070.wav")], Recordings());

        // The next piece is decided: the stretch went on into it and ended there. Another of it is deleted, and the third piece's is being written.
        KeepAt(300, "kept-0002-000", 10, "kept-0001-290");
        KeepAt(400, "kept-0002-100", 10);
        KeepAt(610, "kept-0003-010", 10);
        KeepAt(620, "piece-03", 1);
        File.Delete(Path.Combine(folder, "piece-02.wav"));
        Decided(["kept-0001-070", "kept-0001-290"], ["kept-0002-000", "kept-0002-100"]);
        Assert.True(ParkCatches.Delete(Parked, ParkCatches.InSession(folder).Single(c => c.Parts[0].Name == "kept-0002-100")));

        SendAt(120);
        Assert.Single(Recordings());
        SendAt(121);
        Assert.Equal([At("kept-0001-070.wav"), At("kept-0001-290.wav"), At("kept-0002-000.wav")], Recordings());
        Assert.Equal(2, Commits());

        // Stopped: the rest goes at once.
        File.Delete(Path.Combine(folder, "piece-03.wav"));
        Decided(["kept-0001-070", "kept-0001-290"], ["kept-0002-000", "kept-0002-100"], ["kept-0003-010"]);
        SendAt(122);
        library.SendNow();
        Assert.Equal([At("kept-0001-070.wav"), At("kept-0001-290.wav"), At("kept-0002-000.wav"), At("kept-0003-010.wav")], Recordings());
        Assert.Equal((3, 0, "sent"), (Commits(), library.State.Waiting, library.State.Doing));
        Assert.Single(Text("nights.txt").Split('\n', StringSplitOptions.RemoveEmptyEntries));
        Assert.DoesNotContain("kept-0002-100", Git("log", "--all", "--name-only", "--format=%B"), StringComparison.Ordinal);
    }

    /// <summary>The hour is from this session's own last sending to this library: not its first, not another session's, and not one to another library.</summary>
    [Fact]
    public void TheHourIsFromItsOwnLastSending()
    {
        MakeRemote();

        var began = Now;

        void KeepIn(int piece)
        {
            Now = began.AddSeconds(300 * (piece - 1));
            Keep(Night, $"kept-{piece:0000}-010", "CQ");
            Keep(Night, "piece-09", "E");
            ParkFiles.Save(Path.Combine(Parked, Night, ParkSession.FileName), new ParkSession(Enumerable.Range(1, piece)
                .Select(n => new ParkSorted(n, began.AddSeconds(300 * (n - 1)), null, 300, 0, 0, 300, null, [$"kept-{n:0000}-010"])).ToList()));
        }

        using var library = Library();

        int SentAt(double minutes)
        {
            Now = began.AddMinutes(minutes);
            library.SendNow();
            return Recordings().Count(r => r.Contains(Night, StringComparison.Ordinal));
        }

        KeepIn(1);
        KeepIn(2);
        Keep("2026-12-23-020000", "kept-0001-000", "TEST");
        ParkFiles.Save(Path.Combine(Parked, ParkLibrary.LedgerName), new List<LibrarySent> { new($"{Night}/kept-0001-010", began.AddMinutes(30), 1, false, "another library") });

        // Another session, all sorted, goes at once, and holds this one up by nothing.
        Assert.Equal(0, SentAt(55));
        Assert.Single(Recordings());
        Assert.Equal(2, SentAt(61));
        KeepIn(3);
        Assert.Equal(2, SentAt(120));
        Assert.Equal(3, SentAt(122));
        KeepIn(4);
        Assert.Equal(3, SentAt(181));
        Assert.Equal(4, SentAt(183));
    }

    /// <summary>A stretch that ran to the end of a piece is over once the next piece is decided without it.</summary>
    [Fact]
    public void AStretchToThePiecesEndGoesOnceTheNextIsDecided()
    {
        MakeRemote();

        var began = Now;

        Now = began.AddSeconds(290);
        Keep(Night, "kept-0001-290", "CQ", 10);
        Keep(Night, "piece-03", "E");

        ParkSorted Piece(int number, params string[] kept) => new(number, began.AddSeconds(300 * (number - 1)), null, 300, 0, 0, 300, null, kept);

        using var library = Library();

        Now = began.AddHours(2);
        ParkFiles.Save(Path.Combine(Parked, Night, ParkSession.FileName), new ParkSession([Piece(1, "kept-0001-290")]));
        library.SendNow();
        Assert.Equal(0, Commits());
        ParkFiles.Save(Path.Combine(Parked, Night, ParkSession.FileName), new ParkSession([Piece(1, "kept-0001-290"), Piece(2)]));
        library.SendNow();
        Assert.Equal([At("kept-0001-290.wav")], Recordings());
    }

    /// <summary>A night does not bring the library to this PC: what is there already is never fetched, only its list.</summary>
    [Fact]
    public void TheLibraryIsNotFetched()
    {
        MakeRemote();
        Keep(Night, "kept-0001-000", "CQ", 60);

        using var library = Library();

        library.SendNow();

        var held = 0L;

        Keep(Night, "kept-0002-000", "CQ", 1);
        library.BeforeAsking = () => held = Directory.Exists(library.WorkFolder)
            ? new DirectoryInfo(library.WorkFolder).EnumerateFiles("*", SearchOption.AllDirectories).Sum(f => f.Length) : held;
        library.SendNow();

        Assert.Equal(2, Recordings().Length);
        Assert.InRange(held, 10_000, 100_000);
    }

    /// <summary>Another PC's push in between is not undone: this one's is refused, waits, and is made again on top of it.</summary>
    [Fact]
    public void AnothersPushIsNotOverwritten()
    {
        MakeRemote();
        Keep(Night, "kept-0001-000", "CQ");

        using var library = Library();

        library.SendNow();
        Keep(Night, "kept-0002-000", "CQ");
        library.BeforeAsking = () =>
        {
            if (Directory.Exists(library.WorkFolder))
            {
                Git("update-ref", "refs/heads/main", Git("-c", "user.name=t", "-c", "user.email=t@t", "commit-tree", "-p", "main", "-m", "theirs", "main^{tree}").Trim());
            }
        };
        library.SendNow();
        Assert.Equal(("waiting", "stopped_partway", 1), (library.State.Doing, library.State.Reason, library.State.Waiting));
        Assert.Single(Recordings());

        library.BeforeAsking = null;
        library.SendNow();
        Assert.Equal((2, 3), (Recordings().Length, Commits()));
    }

    /// <summary>A stretch across pieces goes whole, up to half an hour of it at a time, and is counted as one.</summary>
    [Fact]
    public void AStretchAcrossPiecesGoesWhole()
    {
        MakeRemote();
        Keep(Night, "kept-0001-200", "CQ");

        for (var i = 2; i <= 8; i++)
        {
            Keep(Night, $"kept-{i:0000}-000", "cq", 1, $"kept-{i - 1:0000}-{(i == 2 ? "200" : "000")}");
        }

        using var library = Library();

        library.SendNow();
        Assert.Equal(8, Recordings().Length);
        Assert.StartsWith("1 recording was sent ", library.Line, StringComparison.Ordinal);
    }

    /// <summary>Without git it waits and says so, and recording and sorting know nothing of it.</summary>
    [Fact]
    public void WithoutGitItWaits()
    {
        MakeRemote();
        Keep(Night, "kept-0001-000", "CQ");

        using var library = Library();

        library.GitProgram = "no-such-git";
        library.SendNow();
        Assert.Equal(("waiting", "no_git"), (library.State.Doing, library.State.Reason));
        Assert.Contains("because git is not on this PC", library.Line, StringComparison.Ordinal);
    }

    /// <summary>With no address nothing is asked and nothing goes; an address with a name or a key in it, or one that is not https, is not used.</summary>
    [Fact]
    public void WithoutAnAddressThereIsNoLibrary()
    {
        Keep(Night, "kept-0001-000", "CQ");

        using var library = new ParkLibrary(Parked, () => Now) { Ask = (_, _) => throw new InvalidOperationException("it asked") };

        library.SendNow();
        Assert.Equal(("off", "no_address"), (library.State.Doing, library.State.Reason));
        Assert.StartsWith("Nothing is sent anywhere.", library.Line, StringComparison.Ordinal);

        foreach (var no in new[] { "http://example.org/a/b", "https://me:key@example.org/a/b", "https://me@example.org/a", "git@example.org:a/b.git", @"C:\library", "https://example.org/", "https://example.org/a?x=1", "library" })
        {
            Assert.False(library.Use(no), no);
            library.SendNow();
            Assert.Equal(("off", "bad_address"), (library.State.Doing, library.State.Reason));
        }

        Assert.StartsWith("Hamlet cannot use that address.", library.Line, StringComparison.Ordinal);
        Assert.Equal("https://example.org/a/b.git", LibraryGate.Usable("  https://example.org/a/b.git/ "));
        Assert.True(library.Use(string.Empty));
        Assert.Equal("no_address", library.State.Reason);
    }

    /// <summary>An address taken back while a sending is under way stops it before the push; and another library, which has none of it, gets all of it.</summary>
    [Fact]
    public void AnAddressTakenBackStopsItAndAnotherLibraryGetsAllOfIt()
    {
        MakeRemote();
        Keep(Night, "kept-0001-000", "CQ");

        using var library = Library();

        library.BeforeAsking = () => _ = Directory.Exists(library.WorkFolder) && library.Use(string.Empty);
        library.SendNow();
        Assert.Equal((0, "off", "no_address"), (Commits(), library.State.Doing, library.State.Reason));
        library.SendNow();
        Assert.Equal(0, Commits());

        library.BeforeAsking = null;
        library.Use(Remote);
        library.SendNow();
        Assert.Equal((1, "sent"), (Commits(), library.State.Doing));

        Directory.Move(Remote, Remote + "-first");
        MakeRemote();
        library.Use(Remote.Replace('\\', '/'));
        library.SendNow();
        Assert.Equal((1, "sent"), (Commits(), library.State.Doing));
        Assert.DoesNotContain("remote", File.ReadAllText(Path.Combine(Parked, ParkLibrary.LedgerName)), StringComparison.Ordinal);
    }

    /// <summary>What the operator is told, one and many.</summary>
    /// <param name="doing">What it is doing.</param>
    /// <param name="reason">Why.</param>
    /// <param name="waiting">How many wait.</param>
    /// <param name="staying">How many stay.</param>
    /// <param name="words">The words after the time of sending.</param>
    [Theory]
    [InlineData("sent", "day_full", 1, 0, " 1 more waits, because no more than 200 MB goes in a day.")]
    [InlineData("sent", "day_full", 2, 0, " 2 more wait, because no more than 200 MB goes in a day.")]
    [InlineData("sent", "all", 0, 1, " 1 stays on this PC only: it is over 50 MB, or the library has another recording by its name.")]
    [InlineData("sent", "all", 0, 2, " 2 stay on this PC only: they are over 50 MB, or the library has another recording by their names.")]
    [InlineData("sent", "all", 0, 0, "")]
    [InlineData("sending", "sorted", 1, 0, "Sending 1 recording to your library now.")]
    [InlineData("sending", "sorted", 2, 0, "Sending 2 recordings to your library now.")]
    [InlineData("ready", "all", 0, 0, "What is kept, the untouched minutes too, goes to your library by itself, once an hour while it records. Nothing waits to be sent.")]
    [InlineData("waiting", "not_let_in", 0, 0, "Nothing can be sent just now, because the library did not let this PC in. Sign in to it once with git on this PC. Hamlet tries again every 15 minutes.")]
    [InlineData("waiting", "stopped_partway", 1, 0, "1 recording waits to be sent, because the sending stopped partway. Hamlet tries again every 15 minutes.")]
    [InlineData("waiting", "no_git", 2, 0, "2 recordings wait to be sent, because git is not on this PC. Hamlet tries again every 15 minutes.")]
    public void WhatHeIsTold(string doing, string reason, int waiting, int staying, string words)
        => Assert.EndsWith((doing == "sent" ? "." : string.Empty) + words, ParkLibrary.Words(new LibraryState(doing, reason, waiting, staying), (3, Now)), StringComparison.Ordinal);

    /// <summary>A sending that fails in a way nobody foresaw is said, and thrown at nobody (§8).</summary>
    [Fact]
    public void AFaultIsSaidAndNotThrown()
    {
        Keep(Night, "kept-0001-000", "CQ");

        using var library = Library();

        library.Ask = (_, _) => throw new InvalidOperationException("a fault");
        library.SendNow();
        Assert.Equal(("waiting", "stopped_partway"), (library.State.Doing, library.State.Reason));
    }

    /// <summary>
    /// On its own thread it is woken by an address and by a sorted piece, tells of each change, and stops when Hamlet closes. No git is there, so that each answer
    /// comes at once: a real sending is a dozen programs, and a busy PC outlasted this test's minute with them.
    /// </summary>
    [Fact]
    public void ItsThreadIsWoken()
    {
        var told = 0;

        using (var library = Library())
        {
            library.GitProgram = "no-such-git";
            library.Changed += () => Interlocked.Increment(ref told);
            library.Start();
            library.Start();
            Assert.True(SpinWait.SpinUntil(() => library.State is { Doing: "waiting", Reason: "no_git", Waiting: 0 }, TimeSpan.FromSeconds(60)), library.Line);
            Keep(Night, "kept-0001-000", "CQ");
            library.Wake();
            Assert.True(SpinWait.SpinUntil(() => library.State is { Doing: "waiting", Reason: "no_git", Waiting: 1 }, TimeSpan.FromSeconds(60)), library.Line);
        }

        Assert.InRange(told, 2, 20);
    }
}
