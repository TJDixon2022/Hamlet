namespace Hamlet.RadioEngine.Cw;

/// <summary>
/// **ANY RATE TO THE NET'S, WITHOUT FOLDING** (work instruction 604): a windowed-sinc low-pass evaluated exactly at each output sample's own
/// place among the input samples, so a rate that is no multiple of the output's is not joined by straight lines.
/// </summary>
/// <remarks>Output sample <c>k</c> stands at <c>k / outputRate</c> seconds of the input: the filter's delay costs latency and never moves a time.</remarks>
internal sealed class CwRationalResampler
{
    // Half the length of a Blackman-windowed sinc, times its transition over the rate.
    private const double BlackmanHalfWidth = 2.75;

    private readonly int _up;
    private readonly int _down;
    private readonly int _half;

    // One filter per place an output sample can take between two input samples; null at the output's own rate.
    private readonly float[][]? _phases;

    // The newest input, written twice, so the stretch under the filter is always contiguous.
    private readonly float[] _history;
    private int _at;
    private long _heard;
    private long _given;
    private long _limit = long.MaxValue;

    /// <summary>Creates the resampler.</summary>
    /// <param name="inputRate">The rate of the samples pushed.</param>
    /// <param name="outputRate">The rate of the samples taken.</param>
    /// <param name="passHz">The highest frequency passed whole.</param>
    /// <param name="stopHz">The lowest frequency stopped.</param>
    public CwRationalResampler(int inputRate, int outputRate, double passHz, double stopHz)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(inputRate, outputRate);

        var common = GreatestCommonDivisor(inputRate, outputRate);

        _up = outputRate / common;
        _down = inputRate / common;

        if (inputRate == outputRate)
        {
            _history = new float[2];
            return;
        }

        _half = (int)Math.Ceiling(BlackmanHalfWidth * inputRate / (stopHz - passHz));

        var cutoff = (passHz + stopHz) / 2 / inputRate;

        _phases = Enumerable.Range(0, _up).Select(p => Filter(p / (double)_up, cutoff)).ToArray();
        _history = new float[2 * Length];
    }

    private int Length => (2 * _half) + 1;

    /// <summary>Hear one input sample.</summary>
    /// <param name="sample">The sample.</param>
    public void Push(float sample)
    {
        var length = Length;

        _history[_at] = sample;
        _history[_at + length] = sample;
        _at = (_at + 1) % length;
        _heard++;
    }

    /// <summary>The audio is over: what is still owed comes out with silence after it.</summary>
    /// <remarks>Call <see cref="TryTake"/> until it gives none, before and after.</remarks>
    public void Finish() => _limit = ((_heard * _up) + _down - 1) / _down;

    /// <summary>The next output sample, where the input for it has been heard.</summary>
    /// <param name="sample">The sample.</param>
    /// <returns>Whether there was one.</returns>
    public bool TryTake(out float sample)
    {
        sample = 0;

        if (_given >= _limit)
        {
            return false;
        }

        // The input sample this output stands on or just after, and how far after.
        var center = _given * _down / _up;
        var phase = (int)(_given * _down % _up);

        while (_heard <= center + _half)
        {
            if (_limit == long.MaxValue)
            {
                return false;
            }

            Push(0);
        }

        _given++;

        if (_phases is null)
        {
            sample = _history[0];
            return true;
        }

        var taps = _phases[phase];

        for (var i = 0; i < taps.Length; i++)
        {
            sample += taps[i] * _history[_at + i];
        }

        return true;
    }

    // The filter for an output standing `offset` of an input sample after the middle tap, its sum one.
    private float[] Filter(double offset, double cutoff)
    {
        var taps = new double[Length];

        for (var i = 0; i < taps.Length; i++)
        {
            var n = i - _half - offset;
            var sinc = Math.Abs(n) < 1e-12 ? 2 * cutoff : Math.Sin(2 * Math.PI * cutoff * n) / (Math.PI * n);
            var place = Math.Clamp(n / (_half + 1), -1, 1);

            taps[i] = sinc * (0.42 + (0.5 * Math.Cos(Math.PI * place)) + (0.08 * Math.Cos(2 * Math.PI * place)));
        }

        var sum = taps.Sum();

        return taps.Select(t => (float)(t / sum)).ToArray();
    }

    private static int GreatestCommonDivisor(int a, int b) => b == 0 ? a : GreatestCommonDivisor(b, a % b);
}
