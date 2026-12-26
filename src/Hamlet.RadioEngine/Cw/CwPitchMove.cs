using System.Globalization;

namespace Hamlet.RadioEngine.Cw;

/// <summary>
/// **THE SOUND IS MOVED TO WHERE DEEPCW HEARS** (work instruction 609): every pitch in it goes up or down by the same number of hertz, so
/// that the middle of the radio's filter, which is its CW pitch, lands at <see cref="MiddleHz"/>. DeepCW hears 400 to 1200 Hz, and its check readings 444
/// to 960 between them, so a station low in the filter was read badly, by one reading only, or not at all.
/// </summary>
/// <remarks>
/// <para>**MOVED, NOT PLAYED FASTER**: a letter starts when it started and lasts as long. The sound is turned down to nought about the middle of what
/// DeepCW hears, low-passed there as two halves, and turned up again, so neither half of the spectrum folds back onto the signal.</para>
/// <para>**THE PITCHES IT IS TOLD OF ARE THE ONES ON THE AIR**: <see cref="OnAir"/> takes the move off again, by what it was when the letter was sent.</para>
/// <para>With <see cref="CwRules.PitchMove"/> off the sound goes through as it is. Not thread safe: one thread pushes and takes.</para>
/// </remarks>
internal sealed class CwPitchMove
{
    /// <summary>Where the middle of the filter lands: a 500 Hz filter is then 450 to 950, which all three readings hear.</summary>
    public const double MiddleHz = 700;

    /// <summary>The CW pitch taken where neither the radio nor the operator's setting is known.</summary>
    public const double UnknownPitchHz = 600;

    /// <summary>The rate of the moved sound: twice the net's, and under every rate a sound card or a recording has.</summary>
    internal const int MovedRate = 2 * CwDeepReader.NetRate;

    // The middle of what DeepCW hears, and how far either side of it the faster and the slower reading reach: 320 to 1333 Hz. At the lowest CW pitch, 300,
    // sound under 80 Hz is mirrored into that; no station is there.
    private const double CenterHz = (CwDeepReader.LowestHz + CwDeepReader.HighestHz) / 2;
    private const double PassHz = 535;
    private const double StopHz = 1000;

    // Longer than any letter waits for its answer.
    private const double KeptSeconds = 120;

    private readonly int _sampleRate;
    private readonly double _originSeconds;
    private readonly bool _moves;
    private readonly CwRationalResampler _inPhase;
    private readonly CwRationalResampler _quadrature;

    // When each move began, the oldest first; there is always one.
    private readonly List<(double FromSeconds, double ByHz)> _turns = [];

    private double _angle;
    private long _heard;
    private long _given;

    /// <summary>Creates the move.</summary>
    /// <param name="sampleRate">The rate of the sound it will be pushed.</param>
    /// <param name="originSeconds">When the first sample it hears was heard, on the clock of the letters it is asked about.</param>
    /// <param name="pitchHz">The radio's CW pitch.</param>
    public CwPitchMove(int sampleRate, double originSeconds, double pitchHz)
    {
        _sampleRate = sampleRate;
        _originSeconds = originSeconds;
        _moves = CwRules.On(CwRules.PitchMove);
        Rate = _moves ? MovedRate : sampleRate;
        _inPhase = Half();
        _quadrature = Half();
        _turns.Add((double.NegativeInfinity, By(pitchHz, _moves)));
    }

    /// <summary>The rate of what comes out.</summary>
    public int Rate { get; }

    /// <summary>The CW pitch has been turned: the sound from here on is moved for the new one, without a break.</summary>
    /// <param name="pitchHz">The radio's CW pitch now.</param>
    public void Turn(double pitchHz)
    {
        var by = By(pitchHz, _moves);

        if (by == _turns[^1].ByHz)
        {
            return;
        }

        var now = _originSeconds + (_heard / (double)_sampleRate);

        _turns.Add((now, by));

        while (_turns[1].FromSeconds < now - KeptSeconds)
        {
            _turns.RemoveAt(0);
        }
    }

    /// <summary>Hear one sample; <see cref="TryTake"/> until it gives none before the next.</summary>
    /// <param name="sample">The sample.</param>
    public void Push(float sample)
    {
        _heard++;

        if (!_moves)
        {
            _inPhase.Push(sample);
            return;
        }

        var (sin, cos) = Math.SinCos(_angle);

        _inPhase.Push((float)(sample * cos));
        _quadrature.Push((float)(-sample * sin));
        _angle = Math.IEEERemainder(_angle + (2 * Math.PI * (CenterHz - _turns[^1].ByHz) / _sampleRate), 2 * Math.PI);
    }

    /// <summary>The next moved sample, where the sound for it has been heard.</summary>
    /// <param name="sample">The sample.</param>
    /// <returns>Whether there was one.</returns>
    public bool TryTake(out float sample)
    {
        if (!_inPhase.TryTake(out sample))
        {
            return false;
        }

        if (_moves)
        {
            _quadrature.TryTake(out var other);

            var (sin, cos) = Math.SinCos(2 * Math.PI * CenterHz * (_given % MovedRate) / MovedRate);

            sample = (float)(2 * ((sample * cos) - (other * sin)));
        }

        _given++;

        return true;
    }

    /// <summary>The sound is over: what is still owed comes out with silence after it.</summary>
    public void Finish()
    {
        _inPhase.Finish();
        _quadrature.Finish();
    }

    /// <summary>The pitch a letter had on the air.</summary>
    /// <param name="letter">The letter, at the pitch DeepCW heard it.</param>
    /// <returns>It, with the move in force when it was sent taken off.</returns>
    public CwDeepLetter OnAir(CwDeepLetter letter)
        => letter with { PitchHz = letter.PitchHz - _turns.FindLast(t => t.FromSeconds <= letter.Seconds).ByHz };

    /// <summary>The parts of the radio's filter DeepCW cannot hear once the sound is moved: none at 500 Hz, and the ends of a wide one.</summary>
    /// <param name="pitchHz">The radio's CW pitch.</param>
    /// <param name="filterHz">The filter's width.</param>
    /// <returns>In words, <c>0 to 300 Hz and 1100 to 1200 Hz</c>, or null where all of it is read.</returns>
    public static string? NotRead(double pitchHz, double filterHz)
    {
        var by = By(pitchHz, CwRules.On(CwRules.PitchMove));
        var (low, high) = (Math.Max(0, pitchHz - (filterHz / 2)), pitchHz + (filterHz / 2));
        var (from, to) = (CwDeepReader.LowestHz - by, CwDeepReader.HighestHz - by);
        var parts = new[] { (From: low, To: Math.Min(high, from)), (From: Math.Max(low, to), To: high) }
            .Where(p => p.To > p.From)
            .Select(p => string.Create(CultureInfo.InvariantCulture, $"{p.From:0} to {p.To:0} Hz"))
            .ToList();

        return parts.Count == 0 ? null : string.Join(" and ", parts);
    }

    private static double By(double pitchHz, bool moves) => moves ? MiddleHz - pitchHz : 0;

    private CwRationalResampler Half() => new(_sampleRate, Rate, PassHz, StopHz);
}
