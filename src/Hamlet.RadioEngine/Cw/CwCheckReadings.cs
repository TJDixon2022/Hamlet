namespace Hamlet.RadioEngine.Cw;

/// <summary>
/// **WHICH LETTERS TO DOUBT** (work instruction 605, HM-DEC-309): the same sound read twice more by the same net, played 0.90 and 1.25 times
/// as fast, as <c>DEEPCW_SPEC.md</c> section 5 has it. A letter is backed where both readings have it too, within <see cref="NearSeconds"/>.
/// </summary>
/// <remarks>
/// <para>They print nothing and change nothing printed: they answer one question about a letter already decided on.</para>
/// <para>**IN STEP, OR ON THEIR OWN WORK.** In step, each sample is read as it is pushed, so the same audio gives the same answers.
/// With <see cref="InBackground"/> set, as the app sets it, the pushing thread only copies samples and thread-pool work reads them,
/// so a slow computer costs the answers and never the letters.</para>
/// <para>One thread pushes, asks and finishes.</para>
/// </remarks>
internal sealed class CwCheckReadings
{
    /// <summary>How near a check reading's letter must start to this one, in seconds.</summary>
    public const double NearSeconds = 0.2;

    /// <summary>The longest a letter waits for its answer, in seconds of audio.</summary>
    public const double LongestWaitSeconds = 3;

    /// <summary>The audio waiting to be read past which the readings are given up: they will not catch up.</summary>
    internal const double GiveUpSeconds = 10;

    private const double BatchSeconds = 0.25;
    private const double KeptSeconds = 60;

    // How long the end of the audio may be held up for the last answers.
    private static readonly TimeSpan LastWait = TimeSpan.FromSeconds(1);

    private readonly int _sampleRate;
    private readonly Reading[] _readings;
    private readonly float[] _batch;
    private readonly object _gate = new();
    private int _batched;
    private long _owed;
    private Task _work = Task.CompletedTask;
    private volatile bool _background;
    private volatile string? _stopped;

    /// <summary>Creates the check readings.</summary>
    /// <param name="sampleRate">The rate of the audio they will be pushed.</param>
    /// <param name="originSeconds">When the first sample they hear was heard, on the clock of the letters they are asked about.</param>
    public CwCheckReadings(int sampleRate, double originSeconds)
    {
        _sampleRate = sampleRate;
        _readings = [new Reading(sampleRate, originSeconds, 9, 10), new Reading(sampleRate, originSeconds, 5, 4)];
        _batch = new float[Math.Max(1, (int)(BatchSeconds * sampleRate))];
    }

    /// <summary>Whether the readings are done on work of their own; once set it stays set.</summary>
    public bool InBackground
    {
        get => _background;
        set => _background |= value;
    }

    /// <summary>Why the readings were given up, a stable token for the record, or null while they run.</summary>
    public string? Stopped => _stopped;

    /// <summary>Run on the background work before each batch: for the tests.</summary>
    internal Action? SlowForTests { get; set; }

    /// <summary>Hear one sample, as it arrives.</summary>
    /// <param name="sample">The sample.</param>
    public void Push(float sample)
    {
        if (_stopped is not null)
        {
            return;
        }

        if (!_background)
        {
            foreach (var reading in _readings)
            {
                reading.Push(sample);
            }

            return;
        }

        _batch[_batched++] = sample;

        if (_batched == _batch.Length)
        {
            Hand(finish: false);
        }
    }

    /// <summary>Whether both check readings have this letter, or null while they cannot say yet.</summary>
    /// <param name="letter">The letter; a joined prosign is backed where both its letters are.</param>
    /// <returns>The answer.</returns>
    public bool? Backed(CwDeepLetter letter)
    {
        lock (_gate)
        {
            bool? all = true;

            foreach (var (text, seconds) in letter.Of ?? [(letter.Text, letter.Seconds)])
            {
                foreach (var reading in _readings)
                {
                    if (reading.Letters.Exists(l => l.Text == text && Math.Abs(l.Seconds - seconds) <= NearSeconds))
                    {
                        continue;
                    }

                    if (reading.FinalToSeconds > seconds + NearSeconds)
                    {
                        return false;
                    }

                    all = null;
                }
            }

            return all;
        }
    }

    /// <summary>The audio is over: read what is left, waiting for it no longer than a second.</summary>
    public void Finish()
    {
        if (_stopped is not null)
        {
            return;
        }

        if (!_background)
        {
            foreach (var reading in _readings)
            {
                reading.Finish();
            }

            return;
        }

        Hand(finish: true);

        if (!_work.Wait(LastWait))
        {
            _stopped ??= CwDimming.Behind;
        }
    }

    // Copies what was heard to the background work; gives up where too much already waits.
    private void Hand(bool finish)
    {
        var samples = _batch.AsSpan(0, _batched).ToArray();

        _batched = 0;

        if (Interlocked.Add(ref _owed, samples.Length) > GiveUpSeconds * _sampleRate)
        {
            _stopped ??= CwDimming.Behind;
            return;
        }

        _work = _work.ContinueWith(_ => Read(samples, finish), CancellationToken.None, TaskContinuationOptions.None, TaskScheduler.Default);
    }

    private void Read(float[] samples, bool finish)
    {
        if (_stopped is not null)
        {
            return;
        }

        try
        {
            SlowForTests?.Invoke();

            foreach (var reading in _readings)
            {
                reading.Read(samples, finish, _gate);
            }
        }
        catch
        {
            // Never-throw (§8): without the check readings a letter is dimmed as it was before them, and the record says so.
            _stopped ??= CwDimming.Failed;
        }

        Interlocked.Add(ref _owed, -samples.Length);
    }

    // One reading of the sound at another speed: a reader told its audio is slower or faster than it is, its times put back on the sound's own clock.
    private sealed class Reading(int sampleRate, double originSeconds, int times, int over)
    {
        private readonly CwDeepReader _reader = new(sampleRate, times, over);

        public List<(string Text, double Seconds)> Letters { get; } = [];

        public double FinalToSeconds { get; private set; } = double.NegativeInfinity;

        public void Push(float sample)
        {
            _reader.Push(sample);

            if (_reader.FinalToSeconds != _published)
            {
                Publish();
            }
        }

        public void Finish()
        {
            _reader.Finish();
            Publish();
        }

        // The net runs outside the lock, so asking about a letter never waits on it.
        public void Read(float[] samples, bool finish, object gate)
        {
            Array.ForEach(samples, _reader.Push);

            if (finish)
            {
                _reader.Finish();
            }

            lock (gate)
            {
                Publish();
            }
        }

        private double _published;

        private void Publish()
        {
            _published = _reader.FinalToSeconds;
            FinalToSeconds = OnTheSound(_published);
            Letters.AddRange(_reader.Committed.Where(l => !l.IsSpace).Select(l => (l.Text, OnTheSound(l.Seconds))));
            _reader.Committed.Clear();

            if (Letters.Count > 0)
            {
                var newest = Letters[^1].Seconds;

                Letters.RemoveAll(l => l.Seconds < newest - KeptSeconds);
            }
        }

        private double OnTheSound(double seconds) => originSeconds + (seconds * times / over);
    }
}
