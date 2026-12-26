namespace Hamlet.App.Startup;

/// <summary>What became of asking one port whether the radio is on it (work instruction 610).</summary>
public enum RadioTry
{
    /// <summary>An IC-7300 answered as itself.</summary>
    Answered,

    /// <summary>The port opened and nothing answered: the radio is off, or it is not on that port.</summary>
    Silent,

    /// <summary>Windows would not open it: another program has it.</summary>
    Refused,

    /// <summary>It did not come back in time. It is left alone until it does.</summary>
    Hung,
}

/// <summary>
/// **WHEN TO LOOK FOR THE RADIO, WHERE, AND WHETHER IT HAS BEEN OFF** (work instruction 610, HM-DEC-316). Tim, 2026-12-25: *"I turn the radio on, that is all."*
/// </summary>
/// <remarks>
/// <para>Values in and values out, with no port, window or clock of its own, so what happens in the night can be proved in a moment.</para>
/// <para>**THE PORT IT WAS LAST ON IS ASKED OFTEN, ANY OTHER RARELY.** Another port may be another device's: it is asked when it first appears where the radio's own is
/// gone, and otherwise once in five minutes. A port that another program holds is refused by Windows and is not disturbed.</para>
/// </remarks>
/// <param name="nowUtc">When Hamlet opened.</param>
/// <param name="atSignIn">Whether signing in to Windows opened it. The PC was off or nobody was at it, so the radio is taken to have been off too.</param>
public sealed class RadioWait(DateTime nowUtc, bool atSignIn)
{
    /// <summary>How often the radio's own port is asked.</summary>
    public static readonly TimeSpan TryEvery = TimeSpan.FromSeconds(10);

    /// <summary>How often any other port is.</summary>
    public static readonly TimeSpan OthersEvery = TimeSpan.FromMinutes(5);

    /// <summary>How long without an answer before the radio is taken to be off.</summary>
    public static readonly TimeSpan SilentAfter = TimeSpan.FromSeconds(30);

    private readonly Dictionary<string, DateTime> _tried = new(StringComparer.OrdinalIgnoreCase);
    private DateTime _began = nowUtc;
    private DateTime _answered = atSignIn ? DateTime.MinValue : nowUtc;

    /// <summary>Whether the radio has not answered for so long that it is taken to be off.</summary>
    /// <param name="nowUtc">Now.</param>
    /// <returns>Whether it is.</returns>
    public bool IsOff(DateTime nowUtc) => nowUtc - _answered >= SilentAfter;

    /// <summary>The radio said something.</summary>
    /// <param name="nowUtc">Now.</param>
    public void Answered(DateTime nowUtc) => _answered = nowUtc;

    /// <summary>The link is lost: look for it afresh, its own port at once.</summary>
    /// <param name="nowUtc">Now.</param>
    public void LookAgain(DateTime nowUtc)
    {
        _tried.Clear();
        _began = nowUtc;
    }

    /// <summary>What asking a port came to.</summary>
    /// <param name="port">The port.</param>
    /// <param name="remembered">The port the radio was last on.</param>
    /// <param name="came">What it came to.</param>
    /// <param name="nowUtc">Now.</param>
    public void Tried(string port, string remembered, RadioTry came, DateTime nowUtc)
    {
        // Held by another program, the radio may be on for all Hamlet knows, so it is not taken to be off.
        if (came is RadioTry.Answered || (came is RadioTry.Refused && Same(port, remembered) && _answered != DateTime.MinValue))
        {
            _answered = nowUtc;
        }
    }

    /// <summary>The port to ask now, or null.</summary>
    /// <param name="nowUtc">Now.</param>
    /// <param name="remembered">The port the radio was last on, or empty.</param>
    /// <param name="ports">The ports there are.</param>
    /// <param name="hung">Those that have not come back from the last asking.</param>
    /// <returns>The port, taken to be asked now.</returns>
    public string? Next(DateTime nowUtc, string remembered, IReadOnlyCollection<string> ports, IReadOnlyCollection<string> hung)
    {
        // One that went and comes back is new.
        foreach (var gone in _tried.Keys.Where(k => !ports.Any(p => Same(p, k))).ToList())
        {
            _tried.Remove(gone);
        }

        var there = ports.Any(p => Same(p, remembered));
        var next = ports.Where(p => !hung.Any(h => Same(h, p)))
            .Select(p => (Port: p, Own: Same(p, remembered), At: _tried.TryGetValue(p, out var at) ? at : (DateTime?)null))
            .Where(p => p.Own ? p.At is null || nowUtc - p.At >= TryEvery
                : p.At is { } last ? nowUtc - last >= OthersEvery
                : !there || nowUtc - _began >= OthersEvery)
            .OrderByDescending(p => p.Own).ThenBy(p => p.At ?? DateTime.MinValue).Select(p => p.Port).FirstOrDefault();

        if (next is not null)
        {
            _tried[next] = nowUtc;
        }

        return next;
    }

    private static bool Same(string a, string b) => string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
}
