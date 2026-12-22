namespace Hamlet.RadioEngine.Cw;

/// <summary>
/// **A LETTER SENT WHILE DECODING STOOD DOWN IS NEVER PRINTED LATER** (work instruction 604, HM-DEC-147). DeepCW prints a letter seconds after it was
/// sent, by when the transmitter may have dropped, so what the operator sent himself is told by when it was sent and not by when it prints.
/// </summary>
internal sealed class CwOwnSending
{
    // Longer than any letter waits to be printed.
    private const double KeptSeconds = 60;

    private readonly List<(double From, double To)> _stretches = [];

    /// <summary>Decoding stood down over this stretch of the audio.</summary>
    /// <param name="fromSeconds">Its start on the audio's clock.</param>
    /// <param name="toSeconds">Its end.</param>
    public void Add(double fromSeconds, double toSeconds)
    {
        _stretches.RemoveAll(s => s.To < toSeconds - KeptSeconds);

        if (_stretches.Count > 0 && _stretches[^1].To >= fromSeconds - 1e-6)
        {
            _stretches[^1] = (_stretches[^1].From, toSeconds);
            return;
        }

        _stretches.Add((fromSeconds, toSeconds));
    }

    /// <summary>The symbols less every letter and space whose time falls in such a stretch.</summary>
    /// <param name="symbols">Dots, dashes, letter ends and word ends.</param>
    /// <returns>What may print.</returns>
    public IReadOnlyList<CwSymbol> Without(IReadOnlyList<CwSymbol> symbols)
    {
        if (_stretches.Count == 0)
        {
            return symbols;
        }

        var kept = new List<CwSymbol>();
        var letter = new List<CwSymbol>();

        foreach (var symbol in symbols)
        {
            letter.Add(symbol);

            if (symbol.Reading is not { } reading)
            {
                continue;
            }

            if (!_stretches.Exists(s => reading.At.TotalSeconds >= s.From && reading.At.TotalSeconds <= s.To))
            {
                kept.AddRange(letter);
            }

            letter.Clear();
        }

        return kept;
    }
}
