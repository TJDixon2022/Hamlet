namespace Hamlet.RadioEngine.Cw;

/// <summary>
/// **EVERY LETTER ON THE TERMINAL IS DEEPCW'S** (work instruction 604, HM-DEC-308): the port, the two rules, and the letters as the lookup
/// table takes them. The learned reader hears the same audio and gives the prosigns' names, the panel's pitch and speed, and the light.
/// With <see cref="CwRules.CheckReadings"/> on, a letter the rules let through waits for its answer, in order, and dims where nothing backs it
/// (work instruction 605, HM-DEC-309): nothing printed can change by it.
/// </summary>
/// <remarks>Not thread safe: the detector's gate holds it, as it holds the learned reader.</remarks>
internal sealed class CwDeepPrinter
{
    /// <summary>The lowest CW pitch DeepCW prints at where the sound is not moved (<see cref="CwRules.PitchMove"/>): it hears nothing under 400 Hz.</summary>
    public const double LeastPitchHz = 450;

    private static readonly Dictionary<string, string> PatternOfText = MorseAlphabet.All.ToDictionary(p => p.Value, p => p.Key, StringComparer.Ordinal);

    private readonly int _sampleRate;
    private readonly CwPitchMove _move;
    private readonly CwDeepReader _reader;
    private readonly CwDeepRules _rules = new();
    private readonly CwCheckReadings? _checks;

    // What the rules let through and when, waiting for its answer; and how much has been heard.
    private readonly Queue<(CwDeepLetter Letter, long Since)> _waiting = new();
    private long _heard;
    private long _unchecked;
    private bool _letterSinceSpace;

    /// <summary>Creates the printer.</summary>
    /// <param name="sampleRate">The rate of the sound it will be pushed.</param>
    /// <param name="originSeconds">When the first sample it hears was heard, on the clock its letters are to be stamped with.</param>
    /// <param name="pitchHz">The radio's CW pitch.</param>
    public CwDeepPrinter(int sampleRate, double originSeconds, double pitchHz = CwPitchMove.UnknownPitchHz)
    {
        _sampleRate = sampleRate;
        _move = new CwPitchMove(sampleRate, originSeconds, pitchHz);
        _reader = new CwDeepReader(_move.Rate, originSeconds);
        _checks = CwRules.On(CwRules.CheckReadings) ? new CwCheckReadings(_move.Rate, originSeconds) : null;
    }

    /// <summary>The CW pitch has been turned: the letters go on, none lost and none twice.</summary>
    /// <param name="pitchHz">The radio's CW pitch now.</param>
    public void Turn(double pitchHz) => _move.Turn(pitchHz);

    /// <summary>Hear one sample, as it arrives.</summary>
    /// <param name="sample">The sample.</param>
    public void Push(float sample)
    {
        _move.Push(sample);
        HearMoved();
        _heard++;
    }

    private void HearMoved()
    {
        while (_move.TryTake(out var moved))
        {
            _reader.Push(moved);
            _checks?.Push(moved);
        }
    }

    /// <summary>The check readings, or null where their switch was off.</summary>
    internal CwCheckReadings? Checks => _checks;

    /// <summary>Letters printed by the old line because their answer did not come in time.</summary>
    internal long LettersUnchecked => Interlocked.Read(ref _unchecked);

    /// <summary>What dims a letter now.</summary>
    public CwDimming Dimming => _checks is null ? CwDimming.ChecksOff : _checks.Stopped switch
    {
        null => CwDimming.Checks,
        CwDimming.Failed => CwDimming.ChecksFailed,
        _ => CwDimming.ChecksBehind,
    };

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
            _move.Finish();
            HearMoved();
            _reader.Finish();
        }

        _reader.Committed.ForEach(_rules.Hear);
        _reader.Committed.Clear();

        var symbols = new List<CwSymbol>();

        foreach (var letter in _rules.Take(_reader.FinalToSeconds, final ? double.PositiveInfinity : learnedOriginSeconds + learned.FinalToSeconds))
        {
            _waiting.Enqueue((letter, _heard));
        }

        if (final)
        {
            _checks?.Finish();
        }

        while (_waiting.TryPeek(out var next))
        {
            var backed = next.Letter.IsSpace ? null : _checks?.Backed(next.Letter);

            if (backed is null && !final && WorthWaitingFor(next.Letter, next.Since))
            {
                break;
            }

            if (_checks is not null && !next.Letter.IsSpace && backed is null)
            {
                Interlocked.Increment(ref _unchecked);
            }

            _waiting.Dequeue();
            Print(_move.OnAir(next.Letter), backed, symbols);
        }

        return symbols;
    }

    // Whether the check readings are still to answer about a letter waiting since this sample, and it has not waited too long.
    private bool WorthWaitingFor(CwDeepLetter letter, long since)
        => !letter.IsSpace && _checks?.WillAnswer(letter) == true && _heard - since < CwCheckReadings.LongestWaitSeconds * _sampleRate;

    private void Print(CwDeepLetter letter, bool? backed, List<CwSymbol> symbols)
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

        // Dimmed where the check readings do not have it (HM-DEC-309); with no answer from them, under one half (HM-DEC-305).
        var dimmed = backed is { } known ? !known : letter.Probability < 0.5;

        symbols.AddRange(pattern.Select(element => new CwSymbol(element == '-' ? CwSymbolKind.Dash : CwSymbolKind.Dot)));
        symbols.Add(new CwSymbol(CwSymbolKind.LetterEnd)
        {
            Reading = new CwCharacter(MorseAlphabet.Unreadable, dimmed ? CwConfidence.Low : CwConfidence.High, letter.Probability, pattern, letter.LevelDb, 0, at)
            {
                Stage = CwReadingStage.Settled,
                NetProbability = letter.Probability,
                DimmedBy = !dimmed ? null : backed is null ? CwDimming.UnderHalf : CwDimming.Unbacked,
            },
            Marks = [new CwMark(0, letter.FromSeconds, letter.EndSeconds, letter.PitchHz, letter.LevelDb, letter.LevelDb) { Keyed = true, Stood = true }],
        });
        _letterSinceSpace = true;
    }
}
