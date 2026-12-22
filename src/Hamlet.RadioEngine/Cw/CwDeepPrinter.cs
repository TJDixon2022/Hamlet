namespace Hamlet.RadioEngine.Cw;

/// <summary>
/// **EVERY LETTER ON THE TERMINAL IS DEEPCW'S** (work instruction 604, HM-DEC-308): the port, the two rules, and the letters as the lookup
/// table takes them. The learned reader hears the same audio and gives the prosigns' names, the panel's pitch and speed, and the light.
/// </summary>
/// <remarks>Not thread safe: the detector's gate holds it, as it holds the learned reader.</remarks>
internal sealed class CwDeepPrinter(int sampleRate, double originSeconds)
{
    /// <summary>The lowest CW pitch DeepCW prints at: it hears nothing under 400 Hz, and under this the learned reader prints instead.</summary>
    public const double LeastPitchHz = 450;

    private static readonly Dictionary<string, string> PatternOfText = MorseAlphabet.All.ToDictionary(p => p.Value, p => p.Key, StringComparer.Ordinal);

    private readonly CwDeepReader _reader = new(sampleRate, originSeconds);
    private readonly CwDeepRules _rules = new();
    private bool _letterSinceSpace;

    /// <summary>Hear one sample, as it arrives.</summary>
    /// <param name="sample">The sample.</param>
    public void Push(float sample) => _reader.Push(sample);

    /// <summary>What may print now.</summary>
    /// <param name="learned">The learned reader, which heard the same audio.</param>
    /// <param name="learnedOriginSeconds">When the learned reader's first sample was heard, on this reader's clock.</param>
    /// <param name="final">True where the audio is over and everything is committed.</param>
    /// <returns>Dots, dashes, letter ends and word ends.</returns>
    public IReadOnlyList<CwSymbol> Take(CwLearnedReader learned, double learnedOriginSeconds, bool final)
    {
        foreach (var symbol in learned.Take(final))
        {
            if (symbol.Reading is { } named && symbol.Marks is { Count: > 0 } marks && MorseAlphabet.Lookup(named.Pattern) is ['<', ..] prosign)
            {
                _rules.HearProsign(prosign, learnedOriginSeconds + marks[0].ToSeconds - CwLearnedReader.SpanOnSeconds);
            }
        }

        if (final)
        {
            _reader.Finish();
        }

        _reader.Committed.ForEach(_rules.Hear);
        _reader.Committed.Clear();

        var symbols = new List<CwSymbol>();

        foreach (var letter in _rules.Take(_reader.FinalToSeconds, final ? double.PositiveInfinity : learnedOriginSeconds + learned.FinalToSeconds))
        {
            Print(letter, symbols);
        }

        return symbols;
    }

    private void Print(CwDeepLetter letter, List<CwSymbol> symbols)
    {
        var at = TimeSpan.FromSeconds(letter.EndSeconds);

        if (letter.IsSpace)
        {
            // One space is enough for the terminal, and none opens it.
            if (_letterSinceSpace)
            {
                symbols.Add(new CwSymbol(CwSymbolKind.WordEnd)
                {
                    Reading = new CwCharacter(MorseAlphabet.WordGap, CwConfidence.High, 1, string.Empty, double.NaN, 0, at) { Stage = CwReadingStage.Settled },
                });
            }

            _letterSinceSpace = false;
            return;
        }

        var pattern = PatternOfText[letter.Text];

        symbols.AddRange(pattern.Select(element => new CwSymbol(element == '-' ? CwSymbolKind.Dash : CwSymbolKind.Dot)));
        symbols.Add(new CwSymbol(CwSymbolKind.LetterEnd)
        {
            // The dimming line as the learned reader has it: under one half is dimmed (HM-DEC-305).
            Reading = new CwCharacter(MorseAlphabet.Unreadable, letter.Probability >= 0.5 ? CwConfidence.High : CwConfidence.Low, letter.Probability, pattern, letter.LevelDb, 0, at)
            {
                Stage = CwReadingStage.Settled,
                NetProbability = letter.Probability,
            },
            Marks = [new CwMark(0, letter.FromSeconds, letter.EndSeconds, letter.PitchHz, letter.LevelDb, letter.LevelDb) { Keyed = true, Stood = true }],
        });
        _letterSinceSpace = true;
    }
}
