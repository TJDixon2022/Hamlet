using System.Globalization;
using System.Text;

namespace Hamlet.RadioEngine.Capture;

/// <summary>One stretch in the library's index (work instruction 608, task 3). What is not known is null, and an empty cell.</summary>
/// <param name="Recording">Its session and its name.</param>
/// <param name="Files">Its files' names, in order.</param>
/// <param name="StartUtc">When.</param>
/// <param name="Seconds">How long.</param>
/// <param name="FrequencyHz">The dial.</param>
/// <param name="StrengthDb">How strong it was (<see cref="ParkStrength"/>).</param>
/// <param name="WordsPerMinute">About how fast.</param>
/// <param name="Callsigns">The callsigns HM-DEC-073's rule claims.</param>
/// <param name="Agreed">How many letters every voting reading has.</param>
/// <param name="Letters">How many letters there are.</param>
internal sealed record IndexRow(
    string Recording, string Files, DateTime StartUtc, double Seconds, long? FrequencyHz, double? StrengthDb, int? WordsPerMinute, IReadOnlyList<string> Callsigns, int Agreed, int Letters);

/// <summary>
/// **THE LIBRARY'S INDEX, AND NO OPERATOR ON BOTH SIDES OF IT** (work instruction 608, task 3, HM-DEC-314). A reader trained on a hand has heard that hand, so whoever
/// is in <c>train</c> is never in <c>test</c>. A stretch with no callsign claimed, or with operators from both sides, is <c>unknown</c> and used for neither.
/// </summary>
/// <remarks>
/// **WHAT A PERSON WROTE STAYS.** Rows are added at the end and in the order of the columns they find. The one cell ever changed is the side of a row that somebody
/// has put a callsign to. A side a person chose is followed from then on.
/// </remarks>
internal static class ParkIndex
{
    /// <summary>Its name in the library.</summary>
    public const string FileName = "index.csv";

    private const string Train = "train";
    private const string Test = "test";
    private const string Unknown = "unknown";

    private static readonly string[] Columns =
        ["recording", "files", "started_utc", "seconds", "frequency_hz", "strength_db", "speed_wpm", "callsigns", "letters_agreed", "letters", "agreed_share", "split", "checked_by"];

    /// <summary>Add stretches that are not in it.</summary>
    /// <param name="index">The index as the library has it, or empty.</param>
    /// <param name="rows">The stretches.</param>
    /// <returns>The index with them.</returns>
    public static string Add(string index, IEnumerable<IndexRow> rows)
    {
        var end = index.Contains("\r\n", StringComparison.Ordinal) ? "\r\n" : "\n";
        var lines = Records(index);
        var columns = lines.Count > 0 ? Cells(lines[0].TrimStart('\uFEFF')).Select(Plain).ToList() : [];

        if (!columns.Contains("recording"))
        {
            // Not an index Hamlet knows. It is left as it is, and one is begun beneath it.
            var before = index.Length > 0 && !index.EndsWith('\n') ? index + end : index;

            return before + Add(string.Join(',', Columns) + end, rows);
        }

        var sides = new Sides();
        var held = lines.Skip(1).Select(Cells).ToList();

        string Cell(List<string> row, string column) => columns.IndexOf(column) is var at and >= 0 && at < row.Count ? Plain(row[at]) : string.Empty;
        IEnumerable<string> Calls(List<string> row) => Cell(row, "callsigns").Split(' ', StringSplitOptions.RemoveEmptyEntries);

        held.ForEach(row => sides.Learn(Calls(row), Cell(row, "split")));

        for (var i = 0; i < held.Count; i++)
        {
            if (Cell(held[i], "split") == Unknown && sides.Choose(Calls(held[i])) is var side and not Unknown)
            {
                held[i][columns.IndexOf("split")] = side;
                lines[i + 1] = string.Join(',', held[i]);
            }
        }

        var names = held.Select(row => Cell(row, "recording")).ToHashSet(StringComparer.Ordinal);

        lines.AddRange(rows.Where(r => names.Add(r.Recording)).Select(r => string.Join(',', columns.Select(c => Value(r, c, sides)))));

        return string.Concat(lines.Select(l => l + end));
    }

    private static string Value(IndexRow row, string column, Sides sides) => column switch
    {
        "recording" => row.Recording,
        "files" => row.Files,
        "started_utc" => row.StartUtc.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture),
        "seconds" => row.Seconds.ToString("0.##", CultureInfo.InvariantCulture),
        "frequency_hz" => row.FrequencyHz?.ToString(CultureInfo.InvariantCulture) ?? string.Empty,
        "strength_db" => row.StrengthDb?.ToString("0.0", CultureInfo.InvariantCulture) ?? string.Empty,
        "speed_wpm" => row.WordsPerMinute?.ToString(CultureInfo.InvariantCulture) ?? string.Empty,
        "callsigns" => string.Join(' ', row.Callsigns),
        "letters_agreed" => row.Agreed.ToString(CultureInfo.InvariantCulture),
        "letters" => row.Letters.ToString(CultureInfo.InvariantCulture),
        "agreed_share" => row.Letters > 0 ? (row.Agreed / (double)row.Letters).ToString("0.00", CultureInfo.InvariantCulture) : string.Empty,
        "split" => sides.Choose(row.Callsigns),

        // Nobody has listened to it; or a column of somebody's own.
        _ => string.Empty,
    };

    // The rows, a line break inside a quoted cell kept in it.
    private static List<string> Records(string text)
    {
        var records = new List<string>();
        var record = new StringBuilder();
        var quoted = false;

        foreach (var letter in text)
        {
            quoted ^= letter == '"';

            if (letter == '\n' && !quoted)
            {
                records.Add(record.ToString().TrimEnd('\r'));
                record.Clear();
            }
            else
            {
                record.Append(letter);
            }
        }

        if (record.Length > 0)
        {
            records.Add(record.ToString());
        }

        return records;
    }

    // A row's cells as they are written, quotes and all, so that joined again they are the row.
    private static List<string> Cells(string record)
    {
        var cells = new List<string>();
        var (from, quoted) = (0, false);

        for (var i = 0; i < record.Length; i++)
        {
            quoted ^= record[i] == '"';

            if (record[i] == ',' && !quoted)
            {
                cells.Add(record[from..i]);
                from = i + 1;
            }
        }

        cells.Add(record[from..]);

        return cells;
    }

    private static string Plain(string cell)
        => cell.Length > 1 && cell[0] == '"' && cell[^1] == '"' ? cell[1..^1].Replace("\"\"", "\"", StringComparison.Ordinal) : cell.Trim();

    // Which side each operator is on.
    private sealed class Sides
    {
        private readonly Dictionary<string, string> _of = new(StringComparer.Ordinal);

        // What a row says of its operators. One a person has put on both sides is on neither.
        public void Learn(IEnumerable<string> calls, string side)
        {
            if (side is not (Train or Test))
            {
                return;
            }

            foreach (var who in calls.Select(Operator))
            {
                _of[who] = _of.GetValueOrDefault(who, side) == side ? side : Unknown;
            }
        }

        // The side for a stretch, and for everybody in it from then on.
        public string Choose(IEnumerable<string> calls)
        {
            var who = calls.Select(Operator).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToList();
            var known = who.Where(_of.ContainsKey).Select(w => _of[w]).Distinct(StringComparer.Ordinal).ToList();

            if (who.Count == 0 || known.Count > 1)
            {
                return Unknown;
            }

            var side = known.Count == 1 ? known[0] : Fresh(who[0]);

            who.ForEach(w => _of[w] = side);

            return side;
        }

        // One new operator in five is a test, by the callsign alone, so that it is the same on any PC.
        private static string Fresh(string who) => who.Aggregate(2166136261u, (hash, letter) => (hash ^ letter) * 16777619u) % 5 == 0 ? Test : Train;

        // W1AW, W1AW/4 and DL/W1AW/P are one man: the longest part is his own.
        private static string Operator(string call) => call.ToUpperInvariant().Split('/').MaxBy(p => p.Length)!;
    }
}
