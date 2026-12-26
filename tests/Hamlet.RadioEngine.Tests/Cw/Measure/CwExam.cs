using System.Diagnostics;
using System.Globalization;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace Hamlet.RadioEngine.Tests.Cw.Measure;

/// <summary>
/// **EXAM: RECORDINGS NOBODY HAS WORKED WITH** (work instruction 610, task 4). They and their keys are in a folder outside every repository. The tree holds a
/// fingerprint of each and what came of each opening, and nothing else about them.
/// </summary>
/// <param name="listPath">The tree's list, <c>tests/fixtures/cw/EXAM.md</c>.</param>
internal sealed partial class CwExam(string listPath)
{
    /// <summary>The file that marks a folder as an exam's.</summary>
    public const string Marker = "THIS-IS-EXAM.txt";

    /// <summary>The words that open it.</summary>
    public const string Opens = "--open-the-exam";

    /// <summary>Where an exam key may come from: never a reader Hamlet has.</summary>
    public static readonly IReadOnlyList<string> KeysFrom = ["published text", "the second method", "by ear"];

    /// <summary>How many letters in a row two texts of one sender may share before they are the same text.</summary>
    private const int SameText = 20;

    private const string Openings = "## Openings";

    /// <summary>The tree's own.</summary>
    public static CwExam OfTheTree() => new(Path.Combine(CwFixtures.Folder, "EXAM.md"));

    /// <summary>A list with nothing in it.</summary>
    public static string Empty { get; } = string.Join('\n',
    [
        "# EXAM",
        string.Empty,
        "Recordings no unit has scored or tuned on, from operators not in PRACTICE (work instruction 610). They and their keys are in a folder outside every",
        "repository, and nothing about them is here but a fingerprint of each, SHA-256, so that a changed key shows. Each opening is written below before it is",
        "scored. Written by `dotnet run --project tools/Hamlet.CwMeasure -- exam`.",
        string.Empty,
        "| the recording | its key |",
        "|---|---|",
        string.Empty,
        Openings,
        string.Empty,
        "| when, UTC | commit | read by | right less invented, of the letters sent |",
        "|---|---|---|---|",
        string.Empty,
    ]);

    /// <summary>The fingerprints in the tree: each recording's, and its key's.</summary>
    public IReadOnlyDictionary<string, string> Sealed()
        => Row().Matches(Text()).ToDictionary(m => m.Groups[1].Value, m => m.Groups[2].Value, StringComparer.Ordinal);

    /// <summary>Whether a folder is an exam's: by its marker, or by any file in it the tree has the fingerprint of.</summary>
    /// <param name="folder">The folder.</param>
    public bool Holds(string folder)
    {
        for (var at = new DirectoryInfo(folder); at is not null; at = at.Parent)
        {
            if (File.Exists(Path.Combine(at.FullName, Marker)))
            {
                return true;
            }
        }

        var known = Sealed().SelectMany(s => new[] { s.Key, s.Value }).ToHashSet(StringComparer.Ordinal);

        return known.Count > 0 && Directory.Exists(folder) && Directory.EnumerateFiles(folder).Any(f => known.Contains(Fingerprint(f)));
    }

    /// <summary>Refuses an exam to the ordinary command.</summary>
    /// <param name="folder">The folder.</param>
    public void Refuse(string folder)
    {
        if (Holds(folder))
        {
            throw new ArgumentException($"that folder is EXAM: it is opened by `exam open <folder> {Opens}` and no other way, and each opening is written in the tree");
        }
    }

    /// <summary>Takes what is new in a folder into the exam: checks it may be there, and writes its fingerprints in the tree.</summary>
    /// <param name="folder">The folder.</param>
    /// <param name="practice">PRACTICE: the files it may not hold, and what was sent in them.</param>
    /// <returns>How many are new.</returns>
    public int Seal(string folder, (IReadOnlySet<string> Files, IReadOnlyList<string> Texts) practice)
    {
        Outside(folder);

        var before = Sealed();
        var rows = new List<string>();

        foreach (var (wav, key) in Pairs(folder))
        {
            var (sound, its) = (Fingerprint(wav), Fingerprint(key));

            if (before.TryGetValue(sound, out var was))
            {
                if (was != its)
                {
                    throw new ArgumentException("a key is not the one that was sealed: an exam's key is not changed");
                }

                continue;
            }

            if (practice.Files.Contains(sound))
            {
                throw new ArgumentException("a recording is in PRACTICE");
            }

            foreach (var stretch in CwKeyFolder.Parse("an exam's sound", File.ReadAllText(key)).Keys)
            {
                Check(stretch, practice.Texts);
            }

            rows.Add($"| {sound} | {its} |\n");
        }

        // In the order of the fingerprints, so that not even the order says which is which.
        rows.Sort(StringComparer.Ordinal);
        File.WriteAllText(Path.Combine(folder, Marker), "EXAM. Nothing Hamlet is worked on with may be scored on what is in here.\n");
        Write(Text().Replace($"\n\n{Openings}", $"\n{string.Concat(rows).TrimEnd('\n')}{(rows.Count > 0 ? "\n" : string.Empty)}\n{Openings}", StringComparison.Ordinal).Replace("|---|---|\n\n|", "|---|---|\n|", StringComparison.Ordinal));

        return rows.Count;
    }

    /// <summary>Opens the exam: writes that it was opened, and when it is read, what came of it.</summary>
    /// <param name="folder">The folder.</param>
    /// <param name="how">How it is read.</param>
    /// <param name="now">When.</param>
    /// <param name="commit">Which commit.</param>
    /// <param name="read">Reads it.</param>
    /// <returns>The table, naming nobody.</returns>
    public string Open(
        string folder, IReadOnlyList<CwSetting> how, DateTime now, string commit, Func<IReadOnlyList<CwKeyedSound>, IReadOnlyDictionary<CwSetting, IReadOnlyList<CwSoundCount>>> read)
    {
        Outside(folder);

        var known = Sealed();
        var pairs = Pairs(folder);

        if (pairs.Count == 0 || pairs.Count != known.Count || pairs.Any(p => !known.TryGetValue(Fingerprint(p.Wav), out var key) || key != Fingerprint(p.Key)))
        {
            throw new ArgumentException($"the folder is not the exam the tree has sealed: it holds {pairs.Count} recordings with keys, and the tree {known.Count}, or a key was changed");
        }

        var opening = string.Create(CultureInfo.InvariantCulture, $"| {now:yyyy-MM-dd HH:mm} | {commit} | {string.Join("; ", how)} | ");

        // Written before anything is read, so that an opening nobody finished is an opening still.
        Write($"{Text()}{opening}opened, no score |\n");

        var found = read(CwKeyFolder.Read(folder));
        var score = string.Join("; ", found.Select(f => $"{f.Key}: {string.Join(", ", CwMeasure.Subtotals(f.Value.SelectMany(c => c.Senders).ToList()).Select(s => $"{s.Kind} {s.Percentage} of {s.Sent}"))}"));

        Write(Text().Replace($"{opening}opened, no score |", $"{opening}{score} |", StringComparison.Ordinal));

        return CwMeasure.Table(found, names: false);
    }

    /// <summary>What the exam holds: senders and letters of each kind, and recordings with no key. It reads no sound.</summary>
    /// <param name="folder">The folder.</param>
    public static string Holding(string folder)
    {
        var keys = Directory.Exists(folder) ? CwKeyFolder.Read(folder).SelectMany(s => s.Keys).ToList() : [];
        var none = Directory.Exists(folder) ? Directory.GetFiles(folder, "*.wav").Count(w => !File.Exists(Path.ChangeExtension(w, ".key.txt"))) : 0;

        return string.Join('\n', CwSenderKind.All.Where(k => k != CwSenderKind.MadeHand).Select(k =>
        {
            var mine = keys.Where(s => s.Kind == k).ToList();

            return $"{k}: {mine.Select(s => s.Sender).Distinct(StringComparer.Ordinal).Count()} senders, {mine.Sum(s => s.Text.Letters.Length)} letters, {mine.Sum(s => s.Text.Doubtful.Count(d => d))} of them doubtful";
        }).Append($"recordings with no key: {none}"));
    }

    /// <summary>A file's fingerprint.</summary>
    /// <param name="path">The file.</param>
    public static string Fingerprint(string path)
    {
        using var file = File.OpenRead(path);

        return Convert.ToHexString(SHA256.HashData(file)).ToLowerInvariant();
    }

    /// <summary>PRACTICE as an exam is checked against it.</summary>
    public static (IReadOnlySet<string> Files, IReadOnlyList<string> Texts) Practice()
        => (Directory.GetFiles(CwFixtures.Folder, "*.wav", SearchOption.AllDirectories).Select(Fingerprint).ToHashSet(StringComparer.Ordinal),
            CwPractice.OffAir().SelectMany(s => s.Keys).Select(k => k.Sender + " " + Words(k)).ToList());

    /// <summary>The commit the tree is at, and whether anything in it is not committed.</summary>
    public static string Commit()
    {
        string Git(string arguments)
        {
            using var git = Process.Start(new ProcessStartInfo("git", arguments) { WorkingDirectory = CwFixtures.Folder, RedirectStandardOutput = true, UseShellExecute = false })!;
            var said = git.StandardOutput.ReadToEnd().Trim();

            return git.WaitForExit(10_000) && git.ExitCode == 0 ? said : throw new IOException($"git {arguments} did not answer");
        }

        return Git("rev-parse --short=8 HEAD") + (Git("status --porcelain").Length > 0 ? ", and work not committed" : string.Empty);
    }

    // May this sender be in it, and is his key one Hamlet had no hand in?
    private static void Check(CwKeyedStretch key, IReadOnlyList<string> practice)
    {
        if (!KeysFrom.Contains(key.KeyFrom))
        {
            throw new ArgumentException($"an exam key says where it comes from, `key` and one of: {string.Join(", ", KeysFrom)}. A reader of Hamlet's is not one of them");
        }

        if (key.Kind == CwSenderKind.MadeHand)
        {
            throw new ArgumentException("a made hand is PRACTICE");
        }

        var calls = Callsign().Matches($"{key.Sender} {Words(key)}").Select(m => m.Value).Distinct(StringComparer.Ordinal).ToList();

        // W1AW alone may be on both sides, as a computer, on text that is not in PRACTICE: its text is published.
        foreach (var call in calls.Where(c => key.Kind != CwSenderKind.Computer || c != "W1AW"))
        {
            if (practice.Any(p => Callsign().Matches(p).Any(m => m.Value == call)))
            {
                throw new ArgumentException("an operator in it is in PRACTICE");
            }
        }

        var letters = key.Text.Letters;
        var used = practice.Select(p => p.Replace(" ", string.Empty, StringComparison.Ordinal)).ToList();

        if (Enumerable.Range(0, Math.Max(0, letters.Length - SameText + 1)).Any(i => used.Any(u => u.Contains(letters.Substring(i, SameText), StringComparison.Ordinal))))
        {
            throw new ArgumentException("a text in it is in PRACTICE");
        }
    }

    private static string Words(CwKeyedStretch key)
        => string.Concat(key.Text.Letters.Select((c, i) => key.Text.SpaceAfter[i] ? $"{c} " : c.ToString()));

    // An exam is in no repository, this one or another.
    private static void Outside(string folder)
    {
        if (!Directory.Exists(folder))
        {
            throw new ArgumentException("there is no such folder");
        }

        for (var at = new DirectoryInfo(Path.GetFullPath(folder)); at is not null; at = at.Parent)
        {
            if (Path.Exists(Path.Combine(at.FullName, ".git")))
            {
                throw new ArgumentException("that folder is in a repository, and an exam is in none");
            }
        }
    }

    private static IReadOnlyList<(string Wav, string Key)> Pairs(string folder)
        => Directory.GetFiles(folder, "*.wav").Order(StringComparer.Ordinal).Select(w => (w, Path.ChangeExtension(w, ".key.txt"))).Where(p => File.Exists(p.Item2)).ToList();

    private string Text() => File.Exists(listPath) ? File.ReadAllText(listPath).ReplaceLineEndings("\n") : Empty;

    private void Write(string text) => File.WriteAllText(listPath, text);

    [GeneratedRegex(@"(?m)^\| ([0-9a-f]{64}) \| ([0-9a-f]{64}) \|$")]
    private static partial Regex Row();

    [GeneratedRegex(@"\b(?:[A-Z]{1,2}|[0-9][A-Z]|[A-Z][0-9])[0-9][A-Z]{1,4}\b")]
    private static partial Regex Callsign();
}
