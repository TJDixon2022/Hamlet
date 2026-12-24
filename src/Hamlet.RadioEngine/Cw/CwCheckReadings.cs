namespace Hamlet.RadioEngine.Cw;

/// <summary>What one check reading said where a letter stands (work instruction 608).</summary>
/// <param name="Speed">How many times as fast as it was the sound was played to it.</param>
/// <param name="Votes">Whether it can hear the letter's pitch, and so counts (HM-DEC-310).</param>
/// <param name="Text">What it had there, or null where it had nothing.</param>
internal sealed record CwReadingSaid(double Speed, bool Votes, string? Text);

/// <summary>
/// **WHICH LETTERS TO DOUBT** (work instruction 605, HM-DEC-309): the same sound read twice more by the same net, played 0.90 and 1.25 times
/// as fast, as <c>DEEPCW_SPEC.md</c> section 5 has it. A letter is backed where every reading that can hear its pitch has it too, within
/// <see cref="NearSeconds"/> (work instruction 606, HM-DEC-310).
/// </summary>
/// <remarks>
/// <para>They print nothing and change nothing printed: they answer one question about a letter already decided on.</para>
/// <para>**IN STEP, OR ON THEIR OWN WORK.** In step, each sample is read as it is pushed, so the same audio gives the same answers.
/// With <see cref="InBackground"/> set, as the app sets it, the pushing thread only copies samples and thread-pool work reads them,
/// so a slow computer costs the answers and never the letters.</para>
/// <para>**FALLEN BEHIND, THEY START AGAIN** (HM-DEC-310) once the work has caught up and a wait has passed, three times at most.</para>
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

    // A letter that began sooner than this after a new start may have been cut by it, so nobody asks about it: the net's own first look is two seconds.
    private const double SettleSeconds = 2;

    // How long after each stop the readings may start again, in seconds of audio: a build or a virus scan passes in one of these, and a
    // computer that is simply too slow has stopped three times and stays stopped within a quarter of an hour.
    private static readonly double[] WaitsSeconds = [30, 120, 480];

    private const double BatchSeconds = 0.25;
    private const double KeptSeconds = 60;

    // How long the end of the audio may be held up for the last answers.
    private static readonly TimeSpan LastWait = TimeSpan.FromSeconds(1);

    private readonly int _sampleRate;
    private readonly double _originSeconds;
    private readonly float[] _batch;
    private readonly object _gate = new();
    private Reading[] _readings;
    private int _batched;
    private long _heard;
    private long _stoppedAt;
    private double _answersFrom = double.NegativeInfinity;
    private int _restarts;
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
        _originSeconds = originSeconds;
        _readings = Fresh(originSeconds);
        _batch = new float[Math.Max(1, (int)(BatchSeconds * sampleRate))];
    }

    /// <summary>Whether the readings are done on work of their own; once set it stays set.</summary>
    public bool InBackground
    {
        get => _background;
        set => _background |= value;
    }

    /// <summary>Why the readings are stopped, a stable token for the record, or null while they run.</summary>
    public string? Stopped => _stopped;

    /// <summary>How many times they have fallen behind and started again.</summary>
    public int Restarts => Volatile.Read(ref _restarts);

    /// <summary>Whether they are stopped now and will start again once the work has caught up.</summary>
    public bool WillStartAgain => _stopped == CwDimming.Behind && Restarts < WaitsSeconds.Length;

    /// <summary>Run on the background work before each batch: for the tests.</summary>
    internal Action? SlowForTests { get; set; }

    /// <summary>Wait for the background work handed over so far: for the tests, which push audio far faster than a radio does.</summary>
    internal void CatchUpForTests() => _work.Wait();

    /// <summary>Whether a reading at a speed hears a letter: its pitch moves with the speed, and DeepCW hears nothing outside its own band.</summary>
    /// <param name="pitchHz">The letter's pitch as DeepCW measured it over the letter itself; every reading hears one with none.</param>
    /// <param name="times">The speed, its upper number.</param>
    /// <param name="over">The speed, its lower number.</param>
    /// <returns>Whether its answer counts; at least one of the two always does.</returns>
    internal static bool CanHear(double pitchHz, int times, int over)
        => double.IsNaN(pitchHz) || (pitchHz * times >= CwDeepReader.LowestHz * over && pitchHz * times <= CwDeepReader.HighestHz * over);

    /// <summary>Hear one sample, as it arrives.</summary>
    /// <param name="sample">The sample.</param>
    public void Push(float sample)
    {
        var idle = _stopped is not null && !StartedAgain();

        _heard++;

        if (idle)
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

    /// <summary>Whether an answer about this letter is still coming: not while the readings are stopped, nor for one sent before they last started.</summary>
    /// <param name="letter">The letter.</param>
    /// <returns>Whether it is worth waiting for.</returns>
    public bool WillAnswer(CwDeepLetter letter) => _stopped is null && letter.Seconds >= _answersFrom;

    /// <summary>Whether every check reading that can hear this letter has it, or null while they cannot say.</summary>
    /// <param name="letter">The letter; a joined prosign is backed where both its letters are.</param>
    /// <returns>The answer.</returns>
    public bool? Backed(CwDeepLetter letter)
    {
        if (letter.Seconds < _answersFrom)
        {
            return null;
        }

        lock (_gate)
        {
            bool? all = true;

            foreach (var (text, seconds) in letter.Of ?? [(letter.Text, letter.Seconds)])
            {
                foreach (var reading in _readings.Where(r => r.Hears(letter.PitchHz)))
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

    /// <summary>What each reading said where a letter stands: the letter itself where it has it, or else the nearest that is not a neighbor's.</summary>
    /// <param name="letter">The letter, already answered for by <see cref="Backed"/>.</param>
    /// <param name="before">When the letter before it starts, or minus infinity.</param>
    /// <param name="after">When the one after it starts, or infinity.</param>
    /// <returns>One for each reading, the slower first.</returns>
    public IReadOnlyList<CwReadingSaid> Said(CwDeepLetter letter, double before, double after)
    {
        lock (_gate)
        {
            return _readings.Select(r => new CwReadingSaid(r.Speed, r.Hears(letter.PitchHz), r.At(letter.Seconds, letter.Text, before, after))).ToList();
        }
    }

    /// <summary>Every place both readings have a letter, whatever it is, in a stretch.</summary>
    /// <param name="after">After this second.</param>
    /// <param name="upTo">Up to this one, or as far as both have read where that is less.</param>
    /// <returns>Where it starts in the slower reading, and what each has; and how far both had read.</returns>
    public (List<(double Seconds, IReadOnlyList<CwReadingSaid> Said)> Both, double To) Together(double after, double upTo)
    {
        lock (_gate)
        {
            var to = Math.Min(upTo, _readings.Min(r => r.FinalToSeconds)) - NearSeconds;
            var both = _readings[0].Letters.Where(l => l.Seconds > after && l.Seconds <= to)
                .Select(l => (l.Seconds, l.Text, Other: _readings[1].At(l.Seconds, l.Text, double.NegativeInfinity, double.PositiveInfinity)))
                .Where(l => l.Other is not null)
                .Select(l => (l.Seconds, (IReadOnlyList<CwReadingSaid>)[new CwReadingSaid(_readings[0].Speed, true, l.Text), new CwReadingSaid(_readings[1].Speed, true, l.Other)]))
                .ToList();

            return (both, to);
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

    // Both readings from nothing, hearing their first sample at this second.
    private Reading[] Fresh(double fromSeconds) => [new Reading(_sampleRate, fromSeconds, 9, 10), new Reading(_sampleRate, fromSeconds, 5, 4)];

    // Whether readings that fell behind start again with the sample now arriving: caught up, the wait over, and starts left.
    private bool StartedAgain()
    {
        if (!WillStartAgain || _heard - _stoppedAt < WaitsSeconds[_restarts] * _sampleRate || !_work.IsCompleted)
        {
            return false;
        }

        var now = _originSeconds + (_heard / (double)_sampleRate);

        Interlocked.Increment(ref _restarts);
        _owed = 0;
        _batched = 0;
        _answersFrom = now + SettleSeconds;
        _readings = Fresh(now);
        _stopped = null;

        return true;
    }

    // Copies what was heard to the background work; stops where too much already waits.
    private void Hand(bool finish)
    {
        var samples = _batch.AsSpan(0, _batched).ToArray();

        _batched = 0;

        if (Interlocked.Add(ref _owed, samples.Length) > GiveUpSeconds * _sampleRate)
        {
            _stopped ??= CwDimming.Behind;
            _stoppedAt = _heard;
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

        public double Speed => times / (double)over;

        public bool Hears(double pitchHz) => CanHear(pitchHz, times, over);

        // What it has at a second: this very letter, or else the nearest that lies nearer to it than to the letters either side.
        public string? At(double seconds, string text, double before, double after)
        {
            var near = Letters.Where(l => Math.Abs(l.Seconds - seconds) <= NearSeconds).ToList();

            return near.Exists(l => l.Text == text) ? text
                : near.Where(l => Math.Abs(l.Seconds - seconds) <= Math.Min(Math.Abs(l.Seconds - before), Math.Abs(l.Seconds - after)))
                    .OrderBy(l => Math.Abs(l.Seconds - seconds)).Select(l => l.Text).FirstOrDefault();
        }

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
