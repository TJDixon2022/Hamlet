namespace Hamlet.RadioEngine.Cw;

/// <summary>A letter or space decided on (work instruction 608).</summary>
/// <param name="Letter">The letter.</param>
/// <param name="Backed">Whether every reading that can hear it has it too.</param>
/// <param name="Said">Where a letter is not backed, what each check reading said there; null otherwise.</param>
internal readonly record struct CwDecided(CwDeepLetter Letter, bool Backed, IReadOnlyList<CwReadingSaid>? Said = null);

/// <summary>What reads a recording back for the sorter: a test gives one whose letters it laid itself (work instruction 607).</summary>
internal interface IBackedReader
{
    /// <summary>The letters and spaces decided and not yet taken, oldest first, and whether each letter is backed.</summary>
    List<CwDecided> Decided { get; }

    /// <summary>The places both check readings have a letter and this one has nothing, not yet taken, oldest first.</summary>
    List<(double Seconds, IReadOnlyList<CwReadingSaid> Said)> Missed { get; }

    /// <summary>No letter still to be decided starts before this second.</summary>
    double DecidedToSeconds { get; }

    /// <summary>The radio's CW pitch for what is pushed from here on.</summary>
    /// <param name="pitchHz">The pitch.</param>
    void Turn(double pitchHz);

    /// <summary>Hear the next stretch.</summary>
    /// <param name="samples">The samples.</param>
    void Push(ReadOnlySpan<float> samples);

    /// <summary>The sound is over: everything is decided.</summary>
    void Finish();
}

/// <summary>
/// **A RECORDING READ BACK, NOT A RADIO LISTENED TO** (work instruction 607, HM-DEC-313): DeepCW and its two check readings over one stretch of sound,
/// each letter with whether they back it. Nothing here is live, so the readings are done in step and none can fall behind: a slow computer takes
/// longer and gives the same answer.
/// </summary>
/// <remarks>Not thread safe: one thread pushes and takes.</remarks>
internal sealed class CwBackedReader : IBackedReader
{
    // Longer than any letter waits for its answer.
    private const double KeptSeconds = 60;

    private readonly CwPitchMove _move;
    private readonly CwDeepReader _reader;
    private readonly CwCheckReadings _checks;
    private readonly Queue<CwDeepLetter> _waiting = new();

    // When its own letters started, as long as a check reading's could still be set beside them.
    private readonly List<double> _own = [];
    private double _missedTo = double.NegativeInfinity;

    /// <summary>Creates the reader.</summary>
    /// <param name="sampleRate">The rate of the sound it will be pushed.</param>
    /// <param name="pitchHz">The radio's CW pitch.</param>
    public CwBackedReader(int sampleRate, double pitchHz = CwPitchMove.UnknownPitchHz)
    {
        _move = new CwPitchMove(sampleRate, 0, pitchHz);
        _reader = new CwDeepReader(_move.Rate);
        _checks = new CwCheckReadings(_move.Rate, 0);
    }

    /// <inheritdoc/>
    public List<CwDecided> Decided { get; } = [];

    /// <inheritdoc/>
    public List<(double Seconds, IReadOnlyList<CwReadingSaid> Said)> Missed { get; } = [];

    /// <inheritdoc/>
    public double DecidedToSeconds => _waiting.TryPeek(out var first) ? first.Seconds : _reader.FinalToSeconds;

    /// <inheritdoc/>
    public void Turn(double pitchHz) => _move.Turn(pitchHz);

    /// <inheritdoc/>
    public void Push(ReadOnlySpan<float> samples)
    {
        foreach (var sample in samples)
        {
            _move.Push(sample);
            HearMoved();
        }

        Decide();
    }

    private void HearMoved()
    {
        while (_move.TryTake(out var moved))
        {
            _reader.Push(moved);
            _checks.Push(moved);
        }
    }

    /// <inheritdoc/>
    public void Finish()
    {
        _move.Finish();
        HearMoved();
        _reader.Finish();
        _checks.Finish();
        Decide();
    }

    private void Decide()
    {
        // Before the last look and never after it: the letters still waiting are described by their neighbors.
        _own.RemoveAll(s => s < _missedTo - KeptSeconds);
        _reader.Committed.ForEach(_waiting.Enqueue);
        _own.AddRange(_reader.Committed.Where(l => !l.IsSpace).Select(l => l.Seconds));
        _reader.Committed.Clear();
        Miss();

        while (_waiting.TryPeek(out var next))
        {
            bool? backed = next.IsSpace ? false : _checks.Backed(next);

            if (backed is null)
            {
                return;
            }

            _waiting.Dequeue();
            Decided.Add(new CwDecided(_move.OnAir(next), backed.Value, next.IsSpace || backed.Value ? null : Said(next)));
        }
    }

    private IReadOnlyList<CwReadingSaid> Said(CwDeepLetter letter)
    {
        var before = _own.FindLast(s => s < letter.Seconds) is var b and > 0 ? b : double.NegativeInfinity;
        var after = _own.Find(s => s > letter.Seconds) is var a and > 0 ? a : double.PositiveInfinity;

        return _checks.Said(letter, before, after);
    }

    // What both check readings have where this one has nothing, as far as all three have read.
    private void Miss()
    {
        var (both, to) = _checks.Together(_missedTo, _reader.FinalToSeconds);

        Missed.AddRange(both.Where(l => !_own.Exists(s => Math.Abs(s - l.Seconds) <= CwCheckReadings.NearSeconds)));
        _missedTo = Math.Max(_missedTo, to);
    }
}
