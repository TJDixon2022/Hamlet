using System.Collections.Concurrent;
using System.Globalization;
using System.Text;
using Hamlet.RadioEngine.Audio;
using Hamlet.RadioEngine.Cw;
using LetterIs = Hamlet.RadioEngine.Tests.Cw.CwWildHands.LetterIs;
using Printed = Hamlet.RadioEngine.Tests.Cw.TheRecordingsScoreboardTests.Printed;

namespace Hamlet.RadioEngine.Tests.Cw.Measure;

/// <summary>What one sender sent in one stretch of one sound.</summary>
internal sealed record CwKeyedStretch
{
    /// <summary>Creates a stretch.</summary>
    /// <param name="sender">Who sent it: a sender's stretches are one line.</param>
    /// <param name="kind">One of <see cref="CwSenderKind"/>.</param>
    /// <param name="group">What it is subtotalled with, inside its kind.</param>
    /// <param name="sound">The sound's name.</param>
    /// <param name="text">What was sent.</param>
    /// <param name="from">When it begins, in seconds.</param>
    /// <param name="to">When it ends.</param>
    /// <param name="pitchHz">Its pitch where another station may be sending beside it, or null to take every pitch.</param>
    /// <param name="whole">Whether the key holds everything this sender sent, so that anything more is invented.</param>
    /// <param name="keyFrom">Where the key comes from.</param>
    /// <param name="slack">How far outside the stretch a letter may end and still be its own, as the boards have it.</param>
    public CwKeyedStretch(string sender, string kind, string group, string sound, CwKeyText text, double from, double to, double? pitchHz, bool whole, string keyFrom, double slack = 0)
    {
        if (!CwSenderKind.All.Contains(kind))
        {
            throw new ArgumentException($"`{kind}` is not a kind of sender: {string.Join(", ", CwSenderKind.All)}", nameof(kind));
        }

        (Sender, Kind, Group, Sound, Text, From, To, PitchHz, Whole, KeyFrom, Slack) = (sender, kind, group, sound, text, from, to, pitchHz, whole, keyFrom, slack);
    }

    public string Sender { get; }

    public string Kind { get; }

    public string Group { get; }

    public string Sound { get; }

    public CwKeyText Text { get; }

    public double From { get; init; }

    public double To { get; init; }

    public double? PitchHz { get; init; }

    public bool Whole { get; }

    public string KeyFrom { get; }

    public double Slack { get; }

    /// <summary>Whether a printed letter may be this stretch's.</summary>
    public bool Takes(Printed l) => l.Seconds >= From - Slack && l.Seconds < To + Slack && (PitchHz is not { } hz || Math.Abs(l.PitchHz - hz) <= 60);
}

/// <summary>One line of the measure: one sender's letters, or several senders' of one kind.</summary>
/// <remarks><c>Sent</c> is <c>Right</c>, <c>Wrong</c>, <c>Missed</c> and <c>Doubtful</c> together, always.</remarks>
internal sealed record CwSenderCount(
    string Sender, string Kind, string Group, string KeyFrom, int Sent, int Right, int Wrong, int Missed, int Doubtful, int DoubtfulAgreed, int Invented,
    int SpacesRight, int SpacesSent, int SpacesAdded, int Unread)
{
    /// <summary>The share with every doubtful letter wrong: right less invented, out of the letters sent.</summary>
    public double Low => Sent == 0 ? double.NaN : (Right - Invented) / (double)Sent;

    /// <summary>The share with every doubtful letter right.</summary>
    public double High => Sent == 0 ? double.NaN : (Right + Doubtful - Invented) / (double)Sent;

    /// <summary>The percentage, a range where the key holds a doubtful letter.</summary>
    public string Percentage => Sent == 0
        ? "nothing sent"
        : Doubtful == 0
            ? string.Create(CultureInfo.InvariantCulture, $"{100 * Low:0.#}%")
            : string.Create(CultureInfo.InvariantCulture, $"{100 * Low:0.#} to {100 * High:0.#}%");
}

/// <summary>What came of one sound: a line a sender, and what was printed that is nobody's.</summary>
/// <param name="Senders">The lines.</param>
/// <param name="NobodySending">Every letter printed where nobody was sending.</param>
/// <param name="NobodySendingInALine">How many of those stand among a sender's letters and are in a line's count too.</param>
/// <param name="OutsideTheKeys">Letters printed over somebody's sending that no key holds: not scored.</param>
internal sealed record CwSoundCount(IReadOnlyList<CwSenderCount> Senders, int NobodySending, int NobodySendingInALine, int OutsideTheKeys);

/// <summary>Which of Hamlet's readers prints.</summary>
internal enum CwPrinting
{
    /// <summary>DeepCW, as shipped.</summary>
    DeepCw,

    /// <summary>The learned reader.</summary>
    Learned,

    /// <summary>The sequence reader.</summary>
    Sequence,
}

/// <summary>How a sound is read: the reader, and whether unit 609's pitch move is on.</summary>
internal readonly record struct CwSetting(CwPrinting Reader, bool Moved)
{
    /// <inheritdoc/>
    public override string ToString() => $"{(Reader == CwPrinting.DeepCw ? "DeepCW" : Reader == CwPrinting.Learned ? "the learned reader" : "the sequence reader")}, the move {(Moved ? "on" : "off")}";
}

/// <summary>A sound to be read: its name, what makes or opens it, the radio's CW pitch and filter, its keys, and where somebody is sending in it.</summary>
/// <param name="Name">Its name.</param>
/// <param name="Audio">Opens or makes it.</param>
/// <param name="PitchHz">The radio's CW pitch.</param>
/// <param name="WidthHz">Its filter.</param>
/// <param name="Keys">What was sent in it.</param>
/// <param name="Sending">Whether anybody is sending over a letter's text, from and to; read off the sound's own keying map where null.</param>
internal sealed record CwKeyedSound(
    string Name, Func<MonoAudio> Audio, double PitchHz, double WidthHz, IReadOnlyList<CwKeyedStretch> Keys, Func<MonoAudio, Func<Printed, bool>>? Sending = null);

/// <summary>
/// **THE MEASURE** (work instruction 610): how much of the Morse Hamlet was given it wrote down right, a line a sender, by the scorer the boards use, read
/// through <see cref="CwChain"/> as the app reads. The percentage is right less invented, out of the letters sent.
/// </summary>
internal static class CwMeasure
{
    /// <summary>Counts one sound's printed letters against its keys.</summary>
    /// <param name="keys">What was sent.</param>
    /// <param name="printed">What was printed.</param>
    /// <param name="sending">Whether anybody was sending over a letter, given its text, when it began and when it ended.</param>
    public static CwSoundCount Count(IReadOnlyList<CwKeyedStretch> keys, IReadOnlyList<Printed> printed, Func<string, double, double, bool> sending)
        => Count(keys, printed, l => sending(l.Text, l.From, l.Seconds));

    /// <summary>Counts one sound's printed letters against its keys.</summary>
    /// <param name="keys">What was sent.</param>
    /// <param name="printed">What was printed.</param>
    /// <param name="sending">Whether anybody was sending over a letter.</param>
    public static CwSoundCount Count(IReadOnlyList<CwKeyedStretch> keys, IReadOnlyList<Printed> printed, Func<Printed, bool> sending)
    {
        var by = keys.ToDictionary(k => k, _ => new List<Printed>());
        var outside = 0;
        var nobody = 0;
        var inALine = 0;

        void Unscored(Printed l)
        {
            if (sending(l))
            {
                outside++;
            }
            else
            {
                nobody++;
            }
        }

        foreach (var l in printed.OrderBy(l => l.Seconds))
        {
            // The nearest in pitch, as the board gives a letter its home.
            if (keys.Where(k => k.Takes(l)).OrderBy(k => k.PitchHz is { } hz ? Math.Abs(hz - l.PitchHz) : 0).FirstOrDefault() is { } home)
            {
                by[home].Add(l);
            }
            else
            {
                Unscored(l);
            }
        }

        var lines = new List<CwSenderCount>();

        foreach (var key in keys)
        {
            var mine = by[key];

            if (key.Whole)
            {
                // Before he began and after he stopped, what is printed with nobody sending is not his.
                while (mine.Count > 0 && !sending(mine[0]))
                {
                    Unscored(mine[0]);
                    mine.RemoveAt(0);
                }

                while (mine.Count > 0 && !sending(mine[^1]))
                {
                    Unscored(mine[^1]);
                    mine.RemoveAt(mine.Count - 1);
                }
            }

            var (line, free) = Line(key, mine);

            lines.Add(line);

            for (var i = 0; i < mine.Count; i++)
            {
                if (free.Contains(i))
                {
                    Unscored(mine[i]);
                }
                else if (!sending(mine[i]))
                {
                    nobody++;
                    inALine++;
                }
            }
        }

        return new CwSoundCount(BySender(lines), nobody, inALine, outside);
    }

    // One stretch: its line, and which of its printed letters lie outside a key that is only a part.
    private static (CwSenderCount Line, IReadOnlySet<int> Free) Line(CwKeyedStretch key, IReadOnlyList<Printed> mine)
    {
        var sent = key.Text.Letters;
        var decode = string.Concat(mine.Select(l => TheRecordingsScoreboardTests.Letters(l.Text)));
        var of = mine.SelectMany((l, i) => Enumerable.Repeat(i, TheRecordingsScoreboardTests.Letters(l.Text).Length)).ToArray();
        var (kinds, at) = Align(decode, key);
        var free = Enumerable.Range(0, decode.Length).Where(d => kinds[d] == LetterIs.Outside).Select(d => of[d]).ToHashSet();

        int right = 0, wrong = 0, missed = 0, doubtful = 0, agreed = 0;

        for (var k = 0; k < sent.Length; k++)
        {
            var same = at[k] is { } d && decode[d] == sent[k];

            if (key.Text.Doubtful[k])
            {
                doubtful++;
                agreed += same ? 1 : 0;
            }
            else if (same)
            {
                right++;
            }
            else if (at[k] is null)
            {
                missed++;
            }
            else
            {
                wrong++;
            }
        }

        var (spacesRight, spacesAdded) = Spaces(key.Text, at, d => of[d] > 0 && d > 0 && of[d] != of[d - 1] && mine[of[d]].SpaceBefore);

        return (new CwSenderCount(
            key.Sender, key.Kind, key.Group, key.KeyFrom, sent.Length, right, wrong, missed, doubtful, agreed, kinds.Count(k => k == LetterIs.Added),
            spacesRight, key.Text.SpaceAfter.Take(Math.Max(0, sent.Length - 1)).Count(s => s), spacesAdded, key.Text.Unread.Count), free);
    }

    // The boards' alignment: `CwScorer`, or where a stretch of the key is unread the one the two wild hands are scored by, which is it with free places.
    private static (LetterIs[] Kinds, int?[] At) Align(string decode, CwKeyedStretch key)
    {
        var sent = key.Text.Letters;

        if (decode.Length == 0 || sent.Length == 0)
        {
            return (Enumerable.Repeat(key.Whole ? LetterIs.Added : LetterIs.Outside, decode.Length).ToArray(), new int?[sent.Length]);
        }

        if (key.Text.Unread.Count > 0)
        {
            var (found, places, _, _) = CwWildHands.Align(decode, sent, key.Text.Unread);

            return (key.Whole ? found.Select(k => k == LetterIs.Outside ? LetterIs.Added : k).ToArray() : found, places);
        }

        var score = key.Whole ? CwScorer.Whole(decode, sent, CwKeyKind.Exact) : CwScorer.Within(decode, sent, CwKeyKind.Exact);
        var kinds = new LetterIs[decode.Length];
        var at = new int?[sent.Length];
        var k = 0;
        var d = score.Start;

        foreach (var step in score.Steps)
        {
            switch (step.Edit)
            {
                case CwEdit.Same:
                case CwEdit.Wrong:
                    kinds[d] = step.Edit == CwEdit.Same ? LetterIs.Same : LetterIs.Wrong;
                    at[k++] = d++;
                    break;

                case CwEdit.Missing:
                    k++;
                    break;

                default:
                    kinds[d++] = LetterIs.Added;
                    break;
            }
        }

        return (kinds, at);
    }

    // As the board reads them (work instruction 538): each boundary between two letters of the key, read between the letters aligned either side of it.
    private static (int Right, int Added) Spaces(CwKeyText key, int?[] at, Func<int, bool> spaceBefore)
    {
        var right = 0;
        var added = 0;

        for (var k = 0; k + 1 < key.Letters.Length; k++)
        {
            if (key.Unread.Contains(k + 1))
            {
                continue;
            }

            var left = at.Take(k + 1).LastOrDefault(d => d is not null);
            var next = at.Skip(k + 1).FirstOrDefault(d => d is not null);
            var space = left is { } l && next is { } r && r > l && Enumerable.Range(l + 1, r - l).Any(spaceBefore);

            if (key.SpaceAfter[k])
            {
                right += space ? 1 : 0;
            }
            else if (space && at[k] is { } a && at[k + 1] is { } b && b == a + 1)
            {
                added++;
            }
        }

        return (right, added);
    }

    /// <summary>Lines joined by sender, in the order they first come.</summary>
    /// <param name="lines">The lines.</param>
    public static IReadOnlyList<CwSenderCount> BySender(IEnumerable<CwSenderCount> lines)
        => lines.GroupBy(l => (l.Sender, l.Kind)).Select(g => Sum(g.Key.Sender, g.ToList())).ToList();

    /// <summary>A subtotal for each kind and none across two.</summary>
    /// <param name="lines">The lines.</param>
    public static IReadOnlyList<CwSenderCount> Subtotals(IReadOnlyList<CwSenderCount> lines)
        => CwSenderKind.All.Where(k => lines.Any(l => l.Kind == k)).Select(k => Sum($"every {k}", lines.Where(l => l.Kind == k).ToList())).ToList();

    /// <summary>Lines of one kind added up.</summary>
    /// <param name="name">What the sum is called.</param>
    /// <param name="lines">The lines.</param>
    /// <exception cref="ArgumentException">They are of two kinds.</exception>
    public static CwSenderCount Sum(string name, IReadOnlyList<CwSenderCount> lines)
    {
        if (lines.Select(l => l.Kind).Distinct().Count() != 1)
        {
            throw new ArgumentException("a figure never joins two kinds of sender", nameof(lines));
        }

        return new CwSenderCount(
            name, lines[0].Kind, string.Join(", ", lines.Select(l => l.Group).Distinct()), string.Join("; ", lines.Select(l => l.KeyFrom).Distinct()),
            lines.Sum(l => l.Sent), lines.Sum(l => l.Right), lines.Sum(l => l.Wrong), lines.Sum(l => l.Missed), lines.Sum(l => l.Doubtful), lines.Sum(l => l.DoubtfulAgreed),
            lines.Sum(l => l.Invented), lines.Sum(l => l.SpacesRight), lines.Sum(l => l.SpacesSent), lines.Sum(l => l.SpacesAdded), lines.Sum(l => l.Unread));
    }

    /// <summary>Sets this thread's reader and move until the result is disposed.</summary>
    /// <param name="setting">Which.</param>
    public static IDisposable Choose(CwSetting setting)
    {
        var before = CwRules.Use(CwRules.Current);

        _ = setting.Reader switch
        {
            CwPrinting.Sequence => CwRules.Off(CwRules.LearnedReader, CwRules.DeepCw),
            CwPrinting.Learned => CwRules.Off(CwRules.DeepCw),
            _ => null,
        };
        _ = setting.Moved ? CwRules.Choose(CwRules.PitchMove) : CwRules.Off(CwRules.PitchMove);

        return before;
    }

    /// <summary>Reads every sound under every setting and counts it.</summary>
    /// <param name="sounds">The sounds.</param>
    /// <param name="settings">The settings.</param>
    /// <param name="workers">How many are read at once.</param>
    /// <param name="done">Told each time one is done.</param>
    /// <returns>For each setting, each sound's count, in the order given.</returns>
    public static IReadOnlyDictionary<CwSetting, IReadOnlyList<CwSoundCount>> Read(
        IReadOnlyList<CwKeyedSound> sounds, IReadOnlyList<CwSetting> settings, int workers = 8, Action<string>? done = null)
    {
        var found = new ConcurrentDictionary<(CwSetting, int), CwSoundCount>();

        // Each reading is its own job, the longest first, so that nothing long is left to one worker at the end. A sound's keying is read off once.
        double Length(CwKeyedSound s) => s.Keys.Select(k => k.To).Where(to => to < 1000).DefaultIfEmpty(0).Max();
        var keying = sounds.Select(s => new Lazy<Func<Printed, bool>>(() => s.Audio() is var audio && s.Sending is { } known ? known(audio) : ByTheMap(s.Name, audio))).ToList();
        var jobs = Enumerable.Range(0, sounds.Count).OrderByDescending(i => Length(sounds[i])).SelectMany(i => settings.Select(s => (Sound: i, Setting: s))).ToList();

        OwnThreads.ForEach(jobs, job =>
        {
            var sound = sounds[job.Sound];
            var audio = sound.Audio();
            IReadOnlyList<Printed> letters;

            using (Choose(job.Setting))
            {
                letters = TheRecordingsScoreboardTests.ReadLive(audio.Samples, audio.SampleRate, sound.PitchHz, sound.WidthHz).Letters;
            }

            found[(job.Setting, job.Sound)] = Count(sound.Keys, letters, keying[job.Sound].Value);
            done?.Invoke($"{sound.Name}, {job.Setting}");
        }, workers);

        return settings.ToDictionary(s => s, s => (IReadOnlyList<CwSoundCount>)Enumerable.Range(0, sounds.Count).Select(i => found[(s, i)]).ToList());
    }

    // Whether anybody keys at a letter's pitch over it, by the boards' own keying map.
    private static Func<Printed, bool> ByTheMap(string name, MonoAudio audio)
    {
        var map = TheKeyingMapTests.Read(name, audio.Samples, audio.SampleRate);

        return l => map.Keyed(l.PitchHz, l.From, l.Seconds);
    }

    /// <summary>The table: a line a sender for each setting, a subtotal inside each kind, and what was printed with nobody sending.</summary>
    /// <param name="read">What was read.</param>
    /// <param name="names">Whether senders are named; an EXAM table names nobody.</param>
    public static string Table(IReadOnlyDictionary<CwSetting, IReadOnlyList<CwSoundCount>> read, bool names = true)
    {
        var sb = new StringBuilder();
        var by = read.ToDictionary(r => r.Key, r => BySender(r.Value.SelectMany(c => c.Senders)));
        var first = by.Values.First();

        sb.AppendLine("| sender | kind | key | sent | read by | right | wrong | missed | doubtful, agreeing | invented | **percentage** | spaces right, added |");
        sb.AppendLine("|---|---|---|---|---|---|---|---|---|---|---|---|");

        void Row(string sender, CwSenderCount c, CwSetting s)
            => sb.AppendLine(CultureInfo.InvariantCulture, $"| {sender} | {c.Kind} | {c.KeyFrom}{(c.Unread > 0 && c.KeyFrom.Length > 0 ? $", with {c.Unread} unread" : string.Empty)} | {c.Sent} | {s} | {c.Right} | {c.Wrong} | {c.Missed} | {(c.Doubtful == 0 ? "0" : $"{c.Doubtful}, {c.DoubtfulAgreed}")} | {c.Invented} | **{c.Percentage}** | {c.SpacesRight} of {c.SpacesSent}, {c.SpacesAdded} |");

        foreach (var kind in CwSenderKind.All)
        {
            var senders = first.Where(l => l.Kind == kind).ToList();

            for (var i = 0; names && i < senders.Count; i++)
            {
                foreach (var (setting, lines) in by)
                {
                    Row(senders[i].Sender, lines.Single(l => l.Sender == senders[i].Sender && l.Kind == kind), setting);
                }
            }

            foreach (var group in senders.GroupBy(s => s.Group).Where(g => g.Count() > 1 || !names))
            {
                foreach (var (setting, lines) in by)
                {
                    Row($"*{group.Key}, {group.Count()} senders*", Sum(group.Key, lines.Where(l => l.Kind == kind && l.Group == group.Key).ToList()) with { KeyFrom = string.Empty }, setting);
                }
            }
        }

        sb.AppendLine();

        foreach (var (setting, counts) in read)
        {
            sb.AppendLine(CultureInfo.InvariantCulture, $"Printed where nobody was sending, {setting}: **{counts.Sum(c => c.NobodySending)}** letters, {counts.Sum(c => c.NobodySendingInALine)} of them among a sender's letters and counted in that line too. Printed over sending no key holds, not scored: {counts.Sum(c => c.OutsideTheKeys)}.");
        }

        return sb.ToString();
    }
}
