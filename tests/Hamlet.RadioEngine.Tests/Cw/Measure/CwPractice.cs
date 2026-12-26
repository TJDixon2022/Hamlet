using System.Text.RegularExpressions;
using Hamlet.RadioEngine.Audio;
using Hamlet.RadioEngine.Cw;
using Hamlet.RadioEngine.Tests.Cw.Fixtures;
using Confidence = Hamlet.RadioEngine.Tests.Cw.TheRecordingsScoreboardTests.Confidence;
using Printed = Hamlet.RadioEngine.Tests.Cw.TheRecordingsScoreboardTests.Printed;

namespace Hamlet.RadioEngine.Tests.Cw.Measure;

/// <summary>
/// **PRACTICE** (work instruction 610, task 4): every recording and made hand used so far, and what was sent in each that has a key. The boards'
/// references are taken from the boards, so a reference has one home.
/// </summary>
internal static partial class CwPractice
{
    private const string W1aw = "W1AW";
    private const string OffTheAir = "off the air";
    private const string Machine = "made, a machine's timing";

    /// <summary>The library's first two recordings, which unit 609 was planned from: PRACTICE for good, and never scored here.</summary>
    public static readonly IReadOnlyList<string> Library = ["the library, 2026-12-25 20:26:37 UTC", "the library, 2026-12-25 20:29:57 UTC"];

    /// <summary>
    /// Who sent each of the board's stretches, by the recording and pitch: one station heard in several recordings of one evening is one sender. All are
    /// hands: <c>docs/unit605-references.md</c> names every one of these but W1AW's a hand's.
    /// </summary>
    private static readonly (string Sender, (string Recording, double PitchHz)[] Stretches)[] Hands =
    [
        ("KC4ZGP, 2 October", [("cw-2026-10-02-200157", 662.8)]),
        ("3 October 14:39, 500 Hz", [("cw-2026-10-03-143951", 499.5), ("cw-2026-10-03-144020", 499.5)]),
        ("KG8V, 3 October", [("cw-2026-10-03-144020", 599.9), ("cw-2026-10-03-144045", 599.9)]),
        ("3 October 22:15, 492 Hz", [("cw-2026-10-03-221502", 491.5), ("cw-2026-10-03-221530", 491.5), ("cw-2026-10-03-221548", 498.0)]),
        ("3 October 22:15, 598 Hz", [("cw-2026-10-03-221530", 598.4), ("cw-2026-10-03-221548", 597.7)]),
        ("3 October 22:17, 502 Hz", [("cw-2026-10-03-221745", 501.7)]),
        ("3 October 22:18, 601 Hz", [("cw-2026-10-03-221805", 601.3), ("cw-2026-10-03-221828", 601.3), ("cw-2026-10-03-221851", 601.3)]),
        ("KM3STU, 8 October", [("cw-2026-10-08-121324", 800), ("cw-2026-10-08-121357", 800), ("cw-2026-10-08-121414", 800)]),
    ];

    /// <summary>
    /// The letters of the board's references that unit 605 measured against the sound and could not settle: the board's own words with those letters marked.
    /// </summary>
    internal static readonly IReadOnlyDictionary<(string Recording, double PitchHz), string> CannotTell = new Dictionary<(string, double), string>
    {
        [("cw-2026-10-03-144020", 599.9)] = "WX IN NETAG{I}T IAN TEMP E",
        [("cw-2026-10-03-221745", 501.7)] = "E E LAND ON 40M TONITE . EURO E{E} HARD TOO",
        [("cw-2026-10-03-221805", 601.3)] = "ET ON 40M {S} THESE DAYS . TNX FER ANOTHER FT",
        [("cw-2026-10-03-221828", 601.3)] = "FER ANOTHER FB QSO ES HOPE U HAVE AGN ED ES BEST {7}3 <AR> W",
    };

    /// <summary>Why a recording with something of a key is not scored.</summary>
    private static readonly IReadOnlyDictionary<string, string> NotScored = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["cw-2026-08-17-013347"] = "only a callsign in it is settled",
        ["cw-2026-08-17-134712"] = "only a callsign in it is settled",
        ["cw-2026-09-23-173723"] = "its key was worked out from what Hamlet itself had read",
        ["cw-2026-10-03-143906"] = "on the board with no reference",
    };

    /// <summary>The scan catches with an offline read nobody has confirmed (`docs\cw-scoreboard.md`, Scans): every letter doubtful.</summary>
    private static readonly (string Name, double PitchHz, string Text)[] Catches =
    [
        ("catch-153810-7033367", 860, "THE MATRESS IS SOFT ES CANT FIND A SAFE SPOT WITHOUT PAIN HEE IVE NEVER HAD BACK PAIN SO THIS THURSDAY HAVE ROUTINE X EEE KK UW ESGG TO ASK FOR XRAY TO SEE WHAT I TWINTED HEE<BT> I REMEMBER AT AGE"),
        ("catch-154819-7050903", 470, "KS AND BTW, I AGGREIRIATE YOUR NICE KEYIE R"),
    ];

    /// <summary>Every sound of PRACTICE that has a key.</summary>
    public static IReadOnlyList<CwKeyedSound> Sounds() => [.. OffAir(), .. Fixtures(), .. Banks()];

    /// <summary>What was recorded off the air and has a key.</summary>
    public static IReadOnlyList<CwKeyedSound> OffAir()
    {
        var sounds = new List<CwKeyedSound>();

        // The board of the twelve-plus-three, and W1AW's bulletin on it.
        foreach (var recording in TheRecordingsScoreboardTests.Stretches.Where(s => s.Reference.Length > 0).GroupBy(s => s.Recording))
        {
            var (pitch, width) = TheRecordingsScoreboardTests.RadioState(recording.Key);

            sounds.Add(new CwKeyedSound(recording.Key, () => WavAudio.Read(Wav(recording.Key)), pitch, width, recording.Select(OnTheBoard).ToList()));
        }

        // W1AW's four pieces, its keying read as its own table reads it: nobody else keyed through the session.
        foreach (var piece in TheW1awTableTests.Stretches.GroupBy(s => s.Recording))
        {
            var (pitch, width) = TheRecordingsScoreboardTests.RadioState(piece.Key);

            sounds.Add(new CwKeyedSound(
                piece.Key, () => WavAudio.Read(Wav(piece.Key)), pitch, width,
                piece.Select(s => new CwKeyedStretch(
                    "W1AW, code practice of 7 October", CwSenderKind.Computer, OffTheAir, piece.Key, CwKeyText.Parse(s.Reference), s.From, s.To, null, false, "the `w1aw` table")).ToList(),
                audio =>
                {
                    var marks = TheW1awTableTests.OfflineMarks(audio.Samples, audio.SampleRate, pitch);

                    return l => marks.Any(m => m.From < l.Seconds + 0.02 && m.To > (double.IsNaN(l.From) ? l.Seconds : l.From) - 0.02);
                }));
        }

        // W1AW's bulletin of August, the words settled on 2026-08-25.
        foreach (var (name, text) in August())
        {
            var (pitch, width) = State("unadjudicated/" + name);

            sounds.Add(new CwKeyedSound(
                name, () => WavAudio.Read(Wav("unadjudicated/" + name)), pitch, width,
                [new CwKeyedStretch("W1AW, bulletin of 22 August", CwSenderKind.Computer, OffTheAir, name, CwKeyText.Parse(text), 0, 1000, 500, false, "settled 2026-08-25, in part")]));
        }

        // Ken and Bryan, by the draft.
        {
            var (pitch, width) = TheRecordingsScoreboardTests.RadioState(CwWildHands.Recording);

            sounds.Add(new CwKeyedSound(
                CwWildHands.Recording, () => WavAudio.Read(Wav(CwWildHands.Recording)), pitch, width,
                CwWildHands.Truths().Select(t => new CwKeyedStretch(t.Name, CwSenderKind.Hand, OffTheAir, CwWildHands.Recording, CwKeyText.Parse(t.Text), t.From, t.To, t.PitchHz, false, "a draft", 1)).ToList()));
        }

        foreach (var (name, hz, text) in Catches)
        {
            sounds.Add(new CwKeyedSound(
                name, () => WavAudio.Read(Wav("scans/" + name)), 600, 500,
                [new CwKeyedStretch($"scan catch, {hz:0} Hz", CwSenderKind.Unknown, OffTheAir, name, CwKeyText.Parse(text, allDoubtful: true), 0, 1000, hz, false, "nobody has confirmed it")]));
        }

        return sounds;
    }

    /// <summary>The wav files the generator made, sent with a machine's timing.</summary>
    public static IReadOnlyList<CwKeyedSound> Fixtures()
    {
        var sounds = new List<CwKeyedSound>();

        CwKeyedStretch Sent(string sender, string name, string text, double? pitch = null) => new(sender, CwSenderKind.Computer, Machine, name, CwKeyText.Parse(text), 0, 1000, pitch, true, "exact");

        foreach (var f in CwFixtures.All)
        {
            // Another station keys at 450 Hz in one of them.
            sounds.Add(new CwKeyedSound(f.Name, () => CwFixtures.Read(f), 600, 500, [Sent("the six first fixtures", f.Name, f.Sent, f.Request.InterferenceAmplitude > 0 ? f.Request.ToneHz : null)]));
        }

        foreach (var wav in Directory.GetFiles(Path.Combine(CwFixtures.Folder, "receiver"), "*.wav").Order(StringComparer.Ordinal))
        {
            var name = Path.GetFileNameWithoutExtension(wav);
            var sheet = File.ReadAllText(Path.ChangeExtension(wav, ".txt"));
            var sender = name.EndsWith("-easy", StringComparison.Ordinal) ? "receiver fixtures, easy" : name.EndsWith("-working", StringComparison.Ordinal) ? "receiver fixtures, working" : name.EndsWith("-edge", StringComparison.Ordinal) ? "receiver fixtures, edge" : "receiver fixtures, the rest";
            var two = TwoStations().Matches(sheet);

            sounds.Add(new CwKeyedSound(name, () => WavAudio.Read(wav), 600, 500, two.Count == 0
                ? [Sent(sender, name, SheetText().Match(sheet).Groups[1].Value.Trim())]
                : two.Select(m => Sent(sender, name, m.Groups[1].Value.Trim(), double.Parse(m.Groups[2].Value, System.Globalization.CultureInfo.InvariantCulture))).ToList()));
        }

        foreach (var wav in Directory.GetFiles(Path.Combine(CwFixtures.Folder, "synthetic-cq"), "*.wav").Order(StringComparer.Ordinal))
        {
            var name = Path.GetFileNameWithoutExtension(wav);

            sounds.Add(new CwKeyedSound(name, () => WavAudio.Read(wav), 600, 500, [Sent($"made CQs, {Level().Match(name).Groups[1].Value} dB", name, SheetText().Match(File.ReadAllText(Path.ChangeExtension(wav, ".txt"))).Groups[1].Value.Trim())]));
        }

        return sounds;
    }

    /// <summary>The two banks of made hands: 96 fists, and 48 hands from the spreads measured on real ones.</summary>
    public static IReadOnlyList<CwKeyedSound> Banks()
    {
        CwKeyedSound Hand(string sender, string group, string name, string text, Func<MonoAudio> audio, Func<double[]> edges) => new(
            name, audio, 600, 500, [new CwKeyedStretch(sender, CwSenderKind.MadeHand, group, name, CwKeyText.Parse(text), 0, 1000, null, true, "exact")],
            _ =>
            {
                var e = edges();
                var downs = Enumerable.Range(0, e.Length / 2).Select(i => (From: e[2 * i], To: e[(2 * i) + 1])).ToList();

                // As the survey has it for the banks (work instruction 580).
                return (Printed l) => Math.Abs(l.PitchHz - CwFistBank.ToneHz) <= CwEnvelopeDetector.HandoverHz && downs.Any(d => d.To > l.From - 0.05 && d.From < l.Seconds + 0.05);
            });

        return
        [
            .. CwWildBank.All.Select(h => Hand($"`{h.Recipe.Name}`", "the wild bank", h.Name, h.Text, h.Audio, h.Edges)),
            .. CwFistBank.All.Select(f => Hand(FormattableString.Invariant($"fists, a dah of {f.Ratio:0.0} dits"), "the fist bank", f.Name, CwFistBank.Text, () => CwFistBank.Audio(f), () => CwFistBank.Edges(f))),
        ];
    }

    /// <summary>Every recording of the tree, by its path under <c>tests/fixtures/cw</c>, and whether it is scored or why not.</summary>
    public static IReadOnlyList<(string Path, string Scored)> Recordings()
    {
        var scored = OffAir().Concat(Fixtures()).Select(s => s.Name[(s.Name.LastIndexOf('/') + 1)..]).ToHashSet(StringComparer.Ordinal);

        return Directory.GetFiles(CwFixtures.Folder, "*.wav", SearchOption.AllDirectories)
            .Select(f => Path.GetRelativePath(CwFixtures.Folder, f).Replace('\\', '/'))
            .Order(StringComparer.Ordinal)
            .Select(p => (p, Path.GetFileNameWithoutExtension(p) is var name && scored.Contains(name) ? "scored" : NotScored.TryGetValue(name, out var why) ? why : "no key"))
            .ToList();
    }

    /// <summary>The list as it stands in the tree, <c>tests/fixtures/cw/PRACTICE.md</c>.</summary>
    public static string Document()
        => string.Join('\n',
        [
            "# PRACTICE",
            string.Empty,
            "Every recording and made hand Hamlet's reading has been worked on with (work instruction 610). Nothing here is ever in EXAM, nor is",
            "another recording of an operator in it, W1AW excepted on text that is not here. Written by `dotnet run --project tools/Hamlet.CwMeasure -- practice --list`.",
            string.Empty,
            "| recording, under `tests/fixtures/cw` | |",
            "|---|---|",
            .. Recordings().Select(r => $"| `{r.Path}` | {r.Scored} |"),
            .. Library.Select(l => $"| {l} | listed, not in the tree and not scored |"),
            string.Empty,
            $"The made hands, generated from their recipes when they are read, all scored: the fist bank, {CwFistBank.All.Count} (`CwFistBank`), and the wild bank, {CwWildBank.All.Count} (`CwWildBank`).",
            string.Empty,
        ]);

    /// <summary>
    /// Writes the made hands and each of W1AW's stretches as a recording with its key, for a method that is not Hamlet's to be measured on.
    /// </summary>
    /// <param name="folder">Where.</param>
    /// <returns>How many.</returns>
    public static int Export(string folder)
    {
        Directory.CreateDirectory(folder);

        void Put(string name, MonoAudio audio, string text)
        {
            WavAudio.Write(Path.Combine(folder, name + ".wav"), audio);
            File.WriteAllText(Path.Combine(folder, name + ".key.txt"), $"text {text}\n");
        }

        foreach (var hand in CwWildBank.All)
        {
            Put(hand.Name, hand.Audio(), hand.Text);
        }

        foreach (var piece in TheW1awTableTests.Stretches.GroupBy(s => s.Recording))
        {
            var audio = WavAudio.Read(Wav(piece.Key));

            foreach (var (s, n) in piece.Select((s, n) => (s, n)))
            {
                var from = Math.Max(0, (int)(s.From * audio.SampleRate));

                Put($"w1aw-{piece.Key[^2..]}-{n:00}", new MonoAudio(audio.SampleRate, audio.Samples[from..Math.Min(audio.Samples.Length, (int)(s.To * audio.SampleRate))]), s.Reference);
            }
        }

        return Directory.GetFiles(folder, "*.wav").Length;
    }

    private static CwKeyedStretch OnTheBoard(TheRecordingsScoreboardTests.Stretch s)
    {
        var at = (s.Recording, s.PitchHz);
        var hand = Hands.FirstOrDefault(h => h.Stretches.Contains(at)).Sender;
        var low = s.Confidence == Confidence.Low;

        // The board's rule for whose a letter is: within 60 Hz, and a second either side.
        return new CwKeyedStretch(
            hand ?? "W1AW, bulletin of 6 October", hand is null ? CwSenderKind.Computer : CwSenderKind.Hand, OffTheAir, s.Recording,
            CwKeyText.Parse(CannotTell.TryGetValue(at, out var marked) ? marked : s.Reference, low), s.From, s.To, s.PitchHz, false,
            low ? "the board's, low" : "the board's", 1);
    }

    /// <summary>The seven captures of W1AW's August bulletin and the words settled in each, a span nobody settled a `?`.</summary>
    internal static IReadOnlyList<(string Name, string Text)> August()
        => File.ReadLines(Path.Combine(CwFixtures.Folder, "captured", "unadjudicated", "W1AW-ARLP034-PROPOSED-TRUTH.md"))
            .Select(l => AugustRow().Match(l)).Where(m => m.Success)
            .Select(m => (m.Groups[1].Value, string.Join(' ', m.Groups[2].Value.Trim('…', '—').Replace("…", " ? ", StringComparison.Ordinal).Split(' ', StringSplitOptions.RemoveEmptyEntries))))
            .ToList();

    // The boards' own finder takes its folder from the file that calls it, and this file is a folder deeper.
    private static string Wav(string name) => Path.Combine(CwFixtures.Folder, "captured", name + ".wav");

    // A capture's own sheet, or where it has not said, the radio's usual pitch and filter.
    private static (double PitchHz, double WidthHz) State(string recording)
    {
        try
        {
            return TheRecordingsScoreboardTests.RadioState(recording);
        }
        catch (Exception e) when (e is InvalidOperationException or FormatException)
        {
            return (600, 500);
        }
    }

    [GeneratedRegex(@"^\| `(cw-[\d-]+)` \| `(.+)` \|$")]
    private static partial Regex AugustRow();

    [GeneratedRegex(@"(?m)^text\s+(.+)$")]
    private static partial Regex SheetText();

    [GeneratedRegex(@"(?m)^(?:first|second) +(.+)\r?\n\s+toneHz\s+(\d+)")]
    private static partial Regex TwoStations();

    [GeneratedRegex(@"-(\d+)db")]
    private static partial Regex Level();
}
