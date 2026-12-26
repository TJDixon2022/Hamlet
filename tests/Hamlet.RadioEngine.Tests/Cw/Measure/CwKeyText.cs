using System.Text;

namespace Hamlet.RadioEngine.Tests.Cw.Measure;

/// <summary>Who sent: the four kinds, which no figure ever joins (work instruction 610, task 3).</summary>
internal static class CwSenderKind
{
    /// <summary>A computer or a keyer reading from text.</summary>
    public const string Computer = "computer";

    /// <summary>A person's hand, on a key, a bug or paddles.</summary>
    public const string Hand = "hand";

    /// <summary>A hand made by the generator from measured spreads.</summary>
    public const string MadeHand = "made hand";

    /// <summary>Nothing in the tree says.</summary>
    public const string Unknown = "unknown";

    /// <summary>The four, in the order a table gives them.</summary>
    public static readonly IReadOnlyList<string> All = [Computer, Hand, MadeHand, Unknown];
}

/// <summary>
/// An answer key's text, one character a letter as the boards have it: which letters are doubtful, and where a stretch nobody has read stands.
/// </summary>
/// <remarks>
/// <c>{R}</c> is a letter somebody read but is not sure of, <c>{?}</c> a letter that was sent and nobody can name, and a <c>?</c> standing alone a
/// stretch of unknown length nobody has read, which counts nothing either way (work instruction 592). A <c>?</c> in a word was sent.
/// </remarks>
/// <param name="Letters">The letters, a prosign one character.</param>
/// <param name="Doubtful">Whether each is doubtful.</param>
/// <param name="SpaceAfter">Whether a space follows each.</param>
/// <param name="Unread">The places of what nobody has read: how many letters stand before each.</param>
internal sealed record CwKeyText(string Letters, IReadOnlyList<bool> Doubtful, IReadOnlyList<bool> SpaceAfter, IReadOnlySet<int> Unread)
{
    /// <summary>The letter nobody can name: nothing a reader prints is equal to it.</summary>
    private const char Nameless = '\uF8FF';

    /// <summary>Reads a key's text.</summary>
    /// <param name="text">The text.</param>
    /// <param name="allDoubtful">Whether nobody is sure of any of it.</param>
    public static CwKeyText Parse(string text, bool allDoubtful = false)
    {
        var letters = new StringBuilder();
        var doubtful = new List<bool>();
        var after = new List<bool>();
        var unread = new HashSet<int>();

        foreach (var word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            if (word == "?")
            {
                unread.Add(letters.Length);
                continue;
            }

            // Whether a space stands beside what nobody read is unknown, so that boundary is left out.
            if (after.Count > 0 && !unread.Contains(letters.Length))
            {
                after[^1] = true;
            }

            for (var i = 0; i < word.Length;)
            {
                var sure = word[i] != '{';
                var end = sure ? word.IndexOf('{', i) is var next and > 0 ? next : word.Length : word.IndexOf('}', i);

                if (end < 0)
                {
                    throw new FormatException($"a doubtful letter is not closed in `{word}`");
                }

                var part = sure ? word[i..end] : word[(i + 1)..end];
                var read = !sure && part == "?" ? Nameless.ToString() : TheRecordingsScoreboardTests.Letters(part);

                if (!sure && read.Length != 1)
                {
                    throw new FormatException($"`{{{part}}}` in `{word}` is not one letter");
                }

                letters.Append(read);
                doubtful.AddRange(Enumerable.Repeat(allDoubtful || !sure, read.Length));
                after.AddRange(Enumerable.Repeat(false, read.Length));
                i = sure ? end : end + 1;
            }
        }

        return new CwKeyText(letters.ToString(), doubtful, after, unread);
    }

    /// <summary>A key's text without the marks of doubt.</summary>
    /// <param name="text">The text.</param>
    public static string Plain(string text) => text.Replace("{", string.Empty, StringComparison.Ordinal).Replace("}", string.Empty, StringComparison.Ordinal);
}
