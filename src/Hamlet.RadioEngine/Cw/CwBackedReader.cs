namespace Hamlet.RadioEngine.Cw;

/// <summary>What reads a recording back for the sorter: a test gives one whose letters it laid itself (work instruction 607).</summary>
internal interface IBackedReader
{
    /// <summary>The letters and spaces decided and not yet taken, oldest first, and whether each letter is backed.</summary>
    List<(CwDeepLetter Letter, bool Backed)> Decided { get; }

    /// <summary>No letter still to be decided starts before this second.</summary>
    double DecidedToSeconds { get; }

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
internal sealed class CwBackedReader(int sampleRate) : IBackedReader
{
    private readonly CwDeepReader _reader = new(sampleRate);
    private readonly CwCheckReadings _checks = new(sampleRate, 0);
    private readonly Queue<CwDeepLetter> _waiting = new();

    /// <inheritdoc/>
    public List<(CwDeepLetter Letter, bool Backed)> Decided { get; } = [];

    /// <inheritdoc/>
    public double DecidedToSeconds => _waiting.TryPeek(out var first) ? first.Seconds : _reader.FinalToSeconds;

    /// <inheritdoc/>
    public void Push(ReadOnlySpan<float> samples)
    {
        foreach (var sample in samples)
        {
            _reader.Push(sample);
            _checks.Push(sample);
        }

        Decide();
    }

    /// <inheritdoc/>
    public void Finish()
    {
        _reader.Finish();
        _checks.Finish();
        Decide();
    }

    private void Decide()
    {
        _reader.Committed.ForEach(_waiting.Enqueue);
        _reader.Committed.Clear();

        while (_waiting.TryPeek(out var next))
        {
            bool? backed = next.IsSpace ? false : _checks.Backed(next);

            if (backed is null)
            {
                return;
            }

            Decided.Add((_waiting.Dequeue(), backed.Value));
        }
    }
}
