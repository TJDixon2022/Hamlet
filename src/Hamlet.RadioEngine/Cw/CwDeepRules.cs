namespace Hamlet.RadioEngine.Cw;

/// <summary>
/// **HAMLET'S TWO RULES OVER DEEPCW'S LETTERS** (work instruction 604, HM-DEC-308), as <c>DEEPCW_SPEC.md</c> section 3 and
/// <c>tools/prototype/deepcw-reader/reference.py</c> have them, a letter at a time: the quiet rule, then the prosign join.
/// </summary>
/// <remarks>
/// <para>**THE QUIET RULE.** Letters no more than <see cref="GroupGapSeconds"/> apart, start to start, are a group. A group of fewer than
/// <see cref="GroupLetters"/> prints only where the mean of its probabilities is at least <see cref="Sure"/>, so a lone letter the net was
/// not sure of prints nothing between transmissions.</para>
/// <para>**THE PROSIGN JOIN.** DeepCW names no prosign and reads <c>BT</c> for a break. Where the learned reader names one and two neighboring
/// letters with no space between spell it, the second starting within <see cref="JoinSeconds"/> of it, the two are that prosign.</para>
/// <para>A letter waits only while what decides it can still come: a group until it holds three or its two seconds have passed, a possible
/// prosign pair until the learned reader is final half a second past its second letter.</para>
/// </remarks>
internal sealed class CwDeepRules
{
    /// <summary>The letters that make a group stand on its own.</summary>
    public const int GroupLetters = 3;

    /// <summary>How far apart two letters of one group may start, in seconds.</summary>
    public const double GroupGapSeconds = 2.0;

    /// <summary>The mean probability a smaller group needs to print.</summary>
    public const double Sure = 0.97;

    /// <summary>How near the learned reader's prosign the pair's second letter starts, in seconds.</summary>
    public const double JoinSeconds = 0.5;

    // After a letter's last frame, the silence past which any next letter has a space before it, so the two cannot be a pair.
    private const double PairSeconds = (CwDeepReader.WordBoundaryFrames + 1) * CwDeepReader.FrameSeconds;

    private static readonly Dictionary<string, string> ProsignOfPair = new(StringComparer.Ordinal)
    {
        ["BT"] = "<BT>",
        ["SK"] = "<SK>",
        ["AR"] = "<AR>",
        ["AS"] = "<AS>",
        ["KN"] = "<KN>",
    };

    private readonly List<CwDeepLetter> _waiting = [];
    private readonly List<CwDeepLetter> _cleared = [];
    private readonly List<(string Text, double Seconds)> _prosigns = [];

    // The last letter of the group that already prints, or minus infinity where none is open.
    private double _openSince = double.NegativeInfinity;

    /// <summary>One letter or space DeepCW committed, in order.</summary>
    /// <param name="letter">The letter.</param>
    public void Hear(CwDeepLetter letter) => _waiting.Add(letter);

    /// <summary>One prosign the learned reader named, in order.</summary>
    /// <param name="text">The prosign, <c>&lt;BT&gt;</c>.</param>
    /// <param name="seconds">When it named it.</param>
    public void HearProsign(string text, double seconds) => _prosigns.Add((text, seconds));

    /// <summary>Everything the rules have decided to print since the last call, in order.</summary>
    /// <param name="deepFinal">No letter still to come starts before this second.</param>
    /// <param name="learnedFinal">No prosign still to come is named before this second.</param>
    /// <returns>Letters, spaces and prosigns.</returns>
    public List<CwDeepLetter> Take(double deepFinal, double learnedFinal)
    {
        while (Quiet(deepFinal))
        {
        }

        var printed = new List<CwDeepLetter>();

        while (Join(printed, deepFinal, learnedFinal))
        {
        }

        _prosigns.RemoveAll(p => p.Seconds < Math.Min(deepFinal, learnedFinal) - 30);

        return printed;
    }

    // The quiet rule over what waits: true while something was decided.
    private bool Quiet(double final)
    {
        if (_waiting.Count == 0)
        {
            return false;
        }

        if (_waiting[0].IsSpace || _waiting[0].Seconds - _openSince <= GroupGapSeconds)
        {
            _openSince = _waiting[0].IsSpace ? _openSince : _waiting[0].Seconds;
            Clear(1);
            return true;
        }

        var group = new List<CwDeepLetter>();
        var length = 0;
        var closed = false;

        for (var i = 0; i < _waiting.Count && !closed && group.Count < GroupLetters; i++)
        {
            if (_waiting[i].IsSpace)
            {
                continue;
            }

            closed = group.Count > 0 && _waiting[i].Seconds - group[^1].Seconds > GroupGapSeconds;

            if (!closed)
            {
                group.Add(_waiting[i]);
                length = i + 1;
            }
        }

        if (group.Count < GroupLetters && !closed && final <= group[^1].Seconds + GroupGapSeconds)
        {
            return false;
        }

        if (group.Count >= GroupLetters || group.Average(l => l.Probability) >= Sure)
        {
            _openSince = group.Count >= GroupLetters ? group[^1].Seconds : double.NegativeInfinity;
            Clear(length);
            return true;
        }

        // Not sure of so few: the letters go and the spaces stay.
        _cleared.AddRange(_waiting.Take(length).Where(l => l.IsSpace));
        _waiting.RemoveRange(0, length);
        return true;
    }

    private void Clear(int count)
    {
        _cleared.AddRange(_waiting.Take(count));
        _waiting.RemoveRange(0, count);
    }

    // The prosign join over what the quiet rule let through: true while something was printed.
    private bool Join(List<CwDeepLetter> printed, double deepFinal, double learnedFinal)
    {
        if (_cleared.Count == 0)
        {
            return false;
        }

        var first = _cleared[0];

        if (!ProsignOfPair.Keys.Any(k => k[..1] == first.Text))
        {
            return Print(printed, first, 1);
        }

        if (_cleared.Count == 1)
        {
            return _waiting.Count == 0 && deepFinal > first.EndSeconds + PairSeconds && Print(printed, first, 1);
        }

        var second = _cleared[1];

        if (!ProsignOfPair.TryGetValue(first.Text + second.Text, out var prosign))
        {
            return Print(printed, first, 1);
        }

        var named = _prosigns.FindIndex(p => p.Text == prosign && Math.Abs(second.Seconds - p.Seconds) <= JoinSeconds);

        if (named >= 0)
        {
            _prosigns.RemoveAt(named);

            return Print(printed, first with { Text = prosign, Probability = Math.Min(first.Probability, second.Probability), EndSeconds = second.EndSeconds, Of = [(first.Text, first.Seconds), (second.Text, second.Seconds)] }, 2);
        }

        return learnedFinal > second.Seconds + JoinSeconds && Print(printed, first, 1);
    }

    private bool Print(List<CwDeepLetter> printed, CwDeepLetter letter, int of)
    {
        printed.Add(letter);
        _cleared.RemoveRange(0, of);

        return true;
    }
}
