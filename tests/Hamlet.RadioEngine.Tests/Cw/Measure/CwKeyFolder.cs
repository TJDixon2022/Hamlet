using System.Globalization;
using Hamlet.RadioEngine.Audio;

namespace Hamlet.RadioEngine.Tests.Cw.Measure;

/// <summary>
/// Any folder of recordings with their answer keys (work instruction 610, task 3): beside <c>x.wav</c>, <c>x.key.txt</c>, and where somebody has listened
/// to its doubtful letters, <c>x.heard.txt</c>.
/// </summary>
/// <remarks>
/// A key is lines of a name and a value, a sender to a block and a blank line between blocks: <c>sender</c>, <c>kind</c>, <c>text</c>, and where they are
/// known <c>group</c>, <c>key</c> (where it comes from), <c>pitch</c>, <c>from</c>, <c>to</c>, <c>cwpitch</c>, <c>filter</c>, and <c>whole yes</c> where
/// the key holds all he sent. The text is marked as <see cref="CwKeyText"/> has it. What was heard is a line a letter: its number, counted from 1 over the
/// file's doubtful letters, and the letter, or <c>-</c> where nothing was sent there. A letter two people heard differently is as doubtful as before.
/// </remarks>
internal static partial class CwKeyFolder
{
    /// <summary>The recordings of a folder that have keys.</summary>
    /// <param name="folder">The folder.</param>
    public static IReadOnlyList<CwKeyedSound> Read(string folder)
        => Directory.GetFiles(folder, "*.wav").Order(StringComparer.Ordinal)
            .Where(w => File.Exists(Path.ChangeExtension(w, ".key.txt")))
            .Select(w =>
            {
                var heard = Path.ChangeExtension(w, ".heard.txt");
                var (keys, pitch, width) = Parse(Path.GetFileNameWithoutExtension(w), File.ReadAllText(Path.ChangeExtension(w, ".key.txt")), File.Exists(heard) ? File.ReadAllText(heard) : string.Empty);

                return new CwKeyedSound(Path.GetFileNameWithoutExtension(w), () => WavAudio.Read(w), pitch, width, keys);
            }).ToList();

    /// <summary>Reads a key.</summary>
    /// <param name="sound">The sound's name.</param>
    /// <param name="key">The key.</param>
    /// <param name="heard">What was heard, or nothing.</param>
    public static (IReadOnlyList<CwKeyedStretch> Keys, double PitchHz, double WidthHz) Parse(string sound, string key, string heard = "")
    {
        var answers = Heard(heard);
        var keys = new List<CwKeyedStretch>();
        var number = 0;
        double pitch = 600, width = 500;

        foreach (var block in key.ReplaceLineEndings("\n").Split("\n\n", StringSplitOptions.RemoveEmptyEntries))
        {
            var fields = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            foreach (var line in block.Split('\n').Select(l => l.Trim()).Where(l => l.Length > 0 && l[0] != '#'))
            {
                var parts = line.Split([' ', '\t'], 2, StringSplitOptions.RemoveEmptyEntries);

                fields[parts[0]] = parts.Length > 1 ? parts[1].Trim() : string.Empty;
            }

            double? Number(string name) => fields.TryGetValue(name, out var v) ? double.Parse(v, CultureInfo.InvariantCulture) : null;

            pitch = Number("cwpitch") ?? pitch;
            width = Number("filter") ?? width;

            if (!fields.TryGetValue("text", out var text))
            {
                continue;
            }

            keys.Add(new CwKeyedStretch(
                fields.GetValueOrDefault("sender", sound), fields.GetValueOrDefault("kind", CwSenderKind.Unknown), fields.GetValueOrDefault("group", "off the air"), sound,
                CwKeyText.Parse(Narrow(text, answers, ref number)), Number("from") ?? 0, Number("to") ?? double.MaxValue, Number("pitch"),
                fields.GetValueOrDefault("whole") == "yes", fields.GetValueOrDefault("key", "its key file"), Number("pitch") is null ? 0 : 1));
        }

        return (keys, pitch, width);
    }

    // What everybody who heard a letter agrees it was, by its number.
    private static Dictionary<int, string> Heard(string text)
        => text.ReplaceLineEndings("\n").Split('\n')
            .Select(l => l.Split([' ', '\t'], StringSplitOptions.RemoveEmptyEntries))
            .Where(p => p.Length >= 2 && int.TryParse(p[0], NumberStyles.None, CultureInfo.InvariantCulture, out _))
            .GroupBy(p => int.Parse(p[0], CultureInfo.InvariantCulture), p => p[1].ToUpperInvariant())
            .Where(g => g.Distinct(StringComparer.Ordinal).Count() == 1)
            .ToDictionary(g => g.Key, g => g.First());

    // The key's text with each doubtful letter somebody heard made what it was.
    private static string Narrow(string text, Dictionary<int, string> heard, ref int number)
    {
        var n = number;
        var narrowed = Mark().Replace(text, m => heard.TryGetValue(++n, out var was) ? (was == "-" ? string.Empty : was) : m.Value);

        number = n;

        return narrowed;
    }

    [System.Text.RegularExpressions.GeneratedRegex(@"\{[^}]*\}")]
    private static partial System.Text.RegularExpressions.Regex Mark();
}
