using System.Numerics;
using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;

namespace Hamlet.RadioEngine.Cw;

/// <summary>One letter or word space DeepCW is sure of: its text, when it starts, how probable the net held it, and where it was heard.</summary>
/// <param name="Text">The letter, a prosign as <c>&lt;BT&gt;</c> once joined, or a space.</param>
/// <param name="Seconds">When it starts, in seconds of the audio the reader was pushed.</param>
/// <param name="Probability">The net's highest probability for it over its frames.</param>
/// <param name="EndSeconds">When its last frame starts.</param>
/// <param name="FromSeconds">Where the span its pitch was measured over begins, never before the letter ahead of it.</param>
/// <param name="PitchHz">The strongest pitch while it was sent; NaN on a space.</param>
/// <param name="LevelDb">How far that pitch stands over the window's noise, in dB; 0 on a space.</param>
internal readonly record struct CwDeepLetter(string Text, double Seconds, double Probability, double EndSeconds, double FromSeconds, double PitchHz = double.NaN, double LevelDb = 0)
{
    /// <summary>Whether this is a word space.</summary>
    public bool IsSpace => Text == MorseAlphabet.WordGap;

    /// <summary>The two letters a joined prosign was read as and when each starts; null on any other.</summary>
    public IReadOnlyList<(string Text, double Seconds)>? Of { get; init; }
}

/// <summary>
/// **DEEPCW, READ AS ITS OWN EXAMPLE READS** (work instruction 604, HM-DEC-308): a port of <c>DEEPCW_SPEC.md</c> sections 1 and 2, the net
/// and its streaming and nothing of Hamlet's own. Where that text and <c>tools/prototype/deepcw-reader/decode_morse.py</c> differ the code
/// there wins. The model is DeepCW's, by e04, under the MIT license beside it.
/// </summary>
/// <remarks>
/// <para>Once two seconds are in, the net reads the last twelve or fewer each second; overlapping windows are averaged, each weighted
/// down toward its edges, and a letter is committed once it lies two seconds behind the newest audio.</para>
/// <para>Not thread safe: one thread pushes and takes.</para>
/// </remarks>
internal sealed class CwDeepReader
{
    /// <summary>The rate the net hears, in samples a second.</summary>
    internal const int NetRate = 3200;

    /// <summary>Frequency bins the net sees: 400 to 1200 Hz in steps of 12.5.</summary>
    internal const int BinCount = 65;

    /// <summary>The net's outputs a frame: forty letters and marks, the space, the blank.</summary>
    internal const int ClassCount = 42;

    /// <summary>One output frame, in seconds.</summary>
    internal const double FrameSeconds = SamplesPerFrame / (double)NetRate;

    /// <summary>The blank frames between two letters that make a word space, when the net names none.</summary>
    internal const int WordBoundaryFrames = 67;

    private const string Characters = ",./0123456789?ABCDEFGHIJKLMNOPQRSTUVWXYZ ";
    private const int SpaceIndex = 40;
    private const int BlankIndex = 41;
    private const int FftLength = 256;
    private const int HopLength = 48;
    private const int FirstBin = 32;
    private const double HzPerBin = NetRate / (double)FftLength;

    /// <summary>The lowest pitch the net is shown.</summary>
    internal const double LowestHz = FirstBin * HzPerBin;

    /// <summary>The highest pitch the net is shown.</summary>
    internal const double HighestHz = (FirstBin + BinCount - 1) * HzPerBin;

    private const int SamplesPerFrame = 96;
    private const double FramesPerSecond = NetRate / (double)SamplesPerFrame;
    private const int WindowSamples = 12 * NetRate;
    private const int FirstRunSamples = 2 * NetRate;
    private const int RunEverySamples = NetRate;
    private const int LeftContextFrames = 133;
    private const int FreezeGuardFrames = 67;
    private const double LeftRampSeconds = 2;
    private const double RightRampSeconds = 1;
    private const float LeastWeight = 1e-3f;
    private const float UncoveredScore = -30f;

    // The span a letter's pitch is measured over reaches this far back from its first frame, never past the letter before.
    private const double PitchBackSeconds = 0.6;

    private static readonly float[][] Cosines = Kernel(Math.Cos);
    private static readonly float[][] Sines = Kernel(phase => -Math.Sin(phase));

    private static readonly Lazy<InferenceSession> Net = new(() =>
    {
        // One thread, so a reading costs one core and comes out the same every time.
        using var options = new SessionOptions { IntraOpNumThreads = 1, InterOpNumThreads = 1, ExecutionMode = ExecutionMode.ORT_SEQUENTIAL };

        return new InferenceSession(Path.Combine(AppContext.BaseDirectory, "Cw", "Model", "deepcw.onnx"), options);
    });

    private enum Last
    {
        Nothing,
        Letter,
        Space,
    }

    private readonly record struct Span(int Index, int Start, int End);

    private readonly CwRationalResampler _resampler;
    private readonly double _originSeconds;

    // The audio still needed, at the net's rate; _audioFrom is the stream index of its first sample.
    private readonly List<float> _audio = [];
    private long _audioFrom;
    private long _now;
    private long _nextRun = FirstRunSamples;
    private bool _over;

    // The stitcher: the weighted sums per output frame not yet committed, _rowBase the frame the first belongs to.
    private readonly List<float[]> _sums = [];
    private readonly List<float> _weights = [];
    private int _rowBase;
    private int _coveredEnd;
    private int _frozenEnd;
    private int _committedEnd;
    private Last _last;
    private int _blankFrames;
    private bool _anyCommitted;
    private double _lastLetterSeconds = double.NegativeInfinity;

    /// <summary>Creates the reader.</summary>
    /// <param name="sampleRate">The rate of the audio it will be pushed.</param>
    /// <param name="originSeconds">When the first sample it hears was heard, on the clock its letters are to be stamped with.</param>
    public CwDeepReader(int sampleRate, double originSeconds = 0)
    {
        _resampler = new CwRationalResampler(sampleRate, NetRate, passHz: 1200, stopHz: 1600);
        _originSeconds = originSeconds;
    }

    /// <summary>Creates a reader that hears its audio played <paramref name="times"/> / <paramref name="over"/> as fast, its clock running with it from nought.</summary>
    /// <param name="sampleRate">The rate of the audio it will be pushed.</param>
    /// <param name="times">The speed, its upper number.</param>
    /// <param name="over">The speed, its lower number.</param>
    public CwDeepReader(int sampleRate, int times, int over)
        // Both rates and both edges times the lower number, so a rate the speed does not divide stays whole.
        => _resampler = new CwRationalResampler(sampleRate * times, NetRate * over, passHz: 1200.0 * over, stopHz: 1600.0 * over);

    /// <summary>The letters and spaces committed and not yet taken, oldest first.</summary>
    public List<CwDeepLetter> Committed { get; } = [];

    /// <summary>No letter still to come starts before this second.</summary>
    public double FinalToSeconds => _over ? double.PositiveInfinity : _originSeconds + (_committedEnd * FrameSeconds);

    /// <summary>Hear one sample, as it arrives.</summary>
    /// <param name="sample">The sample.</param>
    public void Push(float sample)
    {
        _resampler.Push(sample);

        while (_resampler.TryTake(out var resampled))
        {
            Add(resampled);
        }
    }

    /// <summary>The audio is over: read what is left and commit everything.</summary>
    public void Finish()
    {
        if (_over)
        {
            return;
        }

        _resampler.Finish();

        while (_resampler.TryTake(out var resampled))
        {
            Add(resampled);
        }

        while (true)
        {
            var start = ContextStartFrame;
            var end = Math.Min(_now, ((long)start * SamplesPerFrame) + WindowSamples);
            var last = end >= _now;

            // Under one transform's length there is nothing to look at, and nothing can have been sent.
            if (end - ((long)start * SamplesPerFrame) < FftLength)
            {
                break;
            }

            Run(start, end, last);

            if (last)
            {
                break;
            }
        }

        _over = true;
    }

    /// <summary>What the net is shown of a window: how far each bin stands over the window's noise, on a log scale, row after row.</summary>
    /// <param name="x">The window at the net's rate, at least <see cref="FftLength"/> samples.</param>
    /// <returns>The rows and how many there are.</returns>
    internal static (float[] Rows, int Frames) Spectrogram(ReadOnlySpan<float> x)
    {
        const int Pad = FftLength / 2;
        var padded = new float[x.Length + (2 * Pad)];

        x.CopyTo(padded.AsSpan(Pad));

        // Mirrored about the first and the last sample, neither repeated.
        for (var i = 1; i <= Pad; i++)
        {
            padded[Pad - i] = x[i];
            padded[Pad + x.Length - 1 + i] = x[x.Length - 1 - i];
        }

        var frames = 1 + ((padded.Length - FftLength) / HopLength);
        var rows = new float[frames * BinCount];

        for (var t = 0; t < frames; t++)
        {
            var frame = padded.AsSpan(t * HopLength, FftLength);

            for (var b = 0; b < BinCount; b++)
            {
                var re = Dot(Cosines[b], frame);
                var im = Dot(Sines[b], frame);

                rows[(t * BinCount) + b] = MathF.Sqrt((re * re) + (im * im));
            }
        }

        var sorted = (float[])rows.Clone();

        Array.Sort(sorted);

        // The noise by its 90th percentile, as a Rayleigh's; never under a thousandth of the loudest cell.
        var noise = (float)Math.Max(Math.Max(sorted[(int)Math.Floor(0.9 * (sorted.Length - 1))] / Math.Sqrt(-2 * Math.Log(1 - 0.9)), sorted[^1] * 1e-3), 1e-5);

        for (var i = 0; i < rows.Length; i++)
        {
            rows[i] = MathF.Log(1 + (rows[i] / noise));
        }

        return (rows, frames);
    }

    /// <summary>The net's scores per output frame for a spectrogram, row after row of <see cref="ClassCount"/>.</summary>
    /// <param name="rows">The spectrogram.</param>
    /// <param name="frames">Its rows.</param>
    /// <returns>The scores and how many output frames there are.</returns>
    internal static (float[] Scores, int Frames) Scores(float[] rows, int frames)
    {
        var input = new DenseTensor<float>(rows, [1, 1, frames, BinCount]);

        using var results = Net.Value.Run([NamedOnnxValue.CreateFromTensor("spectrogram", input)]);

        var scores = results.First(r => r.Name == "log_probs").AsTensor<float>();

        return (scores.ToArray(), scores.Dimensions[1]);
    }

    /// <summary>The highest of a row's values, the first where two tie.</summary>
    /// <param name="row">The row.</param>
    /// <returns>Its index.</returns>
    internal static int Best(ReadOnlySpan<float> row)
    {
        var best = 0;

        for (var i = 1; i < row.Length; i++)
        {
            if (row[i] > row[best])
            {
                best = i;
            }
        }

        return best;
    }

    private int ContextStartFrame => Math.Max(0, _frozenEnd - LeftContextFrames);

    private void Add(float sample)
    {
        // A second is read when the next sample proves it is not the end of the audio, which Finish reads instead.
        if (_now == _nextRun)
        {
            var start = Math.Max(ContextStartFrame, (int)Math.Ceiling((_now - WindowSamples) / (double)SamplesPerFrame));

            Run(start, _now, final: false);
            _nextRun += RunEverySamples;
            Trim();
        }

        _audio.Add(sample);
        _now++;
    }

    // Audio before the next window's start is never read again.
    private void Trim()
    {
        var drop = (int)(((long)ContextStartFrame * SamplesPerFrame) - _audioFrom);

        if (drop > 0)
        {
            _audio.RemoveRange(0, drop);
            _audioFrom += drop;
        }
    }

    private void Run(int startFrame, long end, bool final)
    {
        var start = (long)startFrame * SamplesPerFrame;
        var window = System.Runtime.InteropServices.CollectionsMarshal.AsSpan(_audio).Slice((int)(start - _audioFrom), (int)(end - start));
        var (rows, frames) = Spectrogram(window);
        var (scores, outputs) = Scores(rows, frames);

        AddWindow(startFrame, scores, outputs, final);
        Take(final, rows, frames, startFrame);
    }

    // One window's scores into the average, softened by a frame either side and weighted down toward the window's edges.
    private void AddWindow(int startFrame, float[] scores, int frames, bool final)
    {
        var end = startFrame + frames;

        while (_rowBase + _sums.Count < end)
        {
            _sums.Add(new float[ClassCount]);
            _weights.Add(0);
        }

        var spread = Dilated(scores, frames);

        for (var f = Math.Max(0, _frozenEnd - startFrame); f < frames; f++)
        {
            var left = startFrame == 0 ? 1 : Smooth(f / FramesPerSecond / LeftRampSeconds);
            var right = final ? 1 : Smooth((frames - 1 - f) / FramesPerSecond / RightRampSeconds);
            var weight = Math.Max(LeastWeight, (float)(left * right));
            var row = _sums[startFrame + f - _rowBase];

            for (var c = 0; c < ClassCount; c++)
            {
                row[c] += weight * spread[(f * ClassCount) + c];
            }

            _weights[startFrame + f - _rowBase] += weight;
        }

        _coveredEnd = Math.Max(_coveredEnd, end);
        _frozenEnd = final ? _coveredEnd : Math.Max(_frozenEnd, end - FreezeGuardFrames);
    }

    // Commit every letter that ends before the frozen edge, then let go of the quiet after it.
    private void Take(bool final, float[] rows, int rowCount, int windowStartFrame)
    {
        var from = _committedEnd;
        var count = _coveredEnd - from;

        if (count <= 0)
        {
            return;
        }

        var scores = Averaged(from, count);
        var best = new int[count];

        for (var f = 0; f < count; f++)
        {
            best[f] = Best(scores.AsSpan(f * ClassCount, ClassCount));
        }

        var spans = Spans(best);
        var limit = final ? int.MaxValue : _frozenEnd - from;
        var committed = 0;

        for (var i = 0; i < spans.Count && spans[i].End + 1 < limit; i++)
        {
            if (spans[i].Index != SpaceIndex)
            {
                committed = i + 1;
            }
        }

        if (committed > 0)
        {
            if (_last == Last.Space && _anyCommitted)
            {
                Committed.Add(Space(from + spans[0].Start, from + spans[0].Start, 1));
            }

            foreach (var span in spans.Take(committed))
            {
                Commit(span, from, scores, rows, rowCount, windowStartFrame);
            }

            _anyCommitted = true;
            _committedEnd = from + spans[committed - 1].End + 1;
            _last = Last.Letter;
            _blankFrames = 0;
        }

        Release(final, from, best, spans.Skip(committed).Where(s => s.Index != SpaceIndex).Select(s => (int?)(from + s.Start)).FirstOrDefault());
    }

    private void Release(bool final, int from, int[] best, int? nextLetter)
    {
        var end = Math.Min(final ? _coveredEnd : _frozenEnd, nextLetter ?? int.MaxValue) - 1;

        if (end > _committedEnd)
        {
            for (var f = _committedEnd; f < end; f++)
            {
                if (best[f - from] == SpaceIndex)
                {
                    _last = Last.Space;
                    _blankFrames = 0;
                }
                else
                {
                    _blankFrames++;
                }
            }

            _committedEnd = end;
        }

        var drop = Math.Min(_committedEnd - _rowBase, _sums.Count);

        if (drop > 0)
        {
            _sums.RemoveRange(0, drop);
            _weights.RemoveRange(0, drop);
            _rowBase += drop;
        }
    }

    private float[] Averaged(int from, int count)
    {
        var scores = new float[count * ClassCount];

        for (var f = 0; f < count; f++)
        {
            var weight = _weights[from + f - _rowBase];
            var row = _sums[from + f - _rowBase];

            for (var c = 0; c < ClassCount; c++)
            {
                scores[(f * ClassCount) + c] = weight > 0 ? row[c] / weight : c == BlankIndex ? 0 : UncoveredScore;
            }
        }

        return scores;
    }

    // The greedy reading: a long blank between two letters is a space, and a run of one index is one letter.
    private List<Span> Spans(int[] best)
    {
        var indices = (int[])best.Clone();
        var before = _last switch { Last.Letter => -2, Last.Space => SpaceIndex, _ => -1 };

        for (var f = 0; f < indices.Length;)
        {
            if (indices[f] != BlankIndex)
            {
                before = indices[f++];
                continue;
            }

            var start = f;

            while (f < indices.Length && indices[f] == BlankIndex)
            {
                f++;
            }

            var length = f - start + (start == 0 ? _blankFrames : 0);

            if (length >= WordBoundaryFrames && before != -1 && before != SpaceIndex && f < indices.Length && indices[f] != SpaceIndex)
            {
                Array.Fill(indices, SpaceIndex, start, f - start);
            }
        }

        var spans = new List<Span>();
        var previous = -1;

        for (var f = 0; f < indices.Length; f++)
        {
            var index = indices[f];

            if (index == BlankIndex)
            {
                previous = -1;
            }
            else if (index == previous)
            {
                spans[^1] = spans[^1] with { End = f };
            }
            else
            {
                spans.Add(new Span(index, f, f));
                previous = index;
            }
        }

        return spans;
    }

    private void Commit(Span span, int from, float[] scores, float[] rows, int rowCount, int windowStartFrame)
    {
        var probability = 0.0;

        for (var f = span.Start; f <= span.End; f++)
        {
            probability = Math.Max(probability, Probability(scores.AsSpan(f * ClassCount, ClassCount), span.Index));
        }

        if (span.Index == SpaceIndex)
        {
            Committed.Add(Space(from + span.Start, from + span.End, probability));
            return;
        }

        var seconds = _originSeconds + ((from + span.Start) * FrameSeconds);
        var end = _originSeconds + ((from + span.End) * FrameSeconds);
        var back = Math.Max(Math.Max(0, seconds - PitchBackSeconds), _lastLetterSeconds);
        var windowStart = _originSeconds + (windowStartFrame * FrameSeconds);
        var (pitch, level) = Pitch(rows, rowCount, back - windowStart, end - windowStart);

        _lastLetterSeconds = seconds;
        Committed.Add(new CwDeepLetter(Characters[span.Index].ToString(), seconds, probability, end, back, pitch, level));
    }

    private CwDeepLetter Space(int start, int end, double probability)
        => new(MorseAlphabet.WordGap, _originSeconds + (start * FrameSeconds), probability, _originSeconds + (end * FrameSeconds), _originSeconds + (start * FrameSeconds));

    // The bin with the most power over a span of the window, between bins by the parabola through its neighbors in dB, and its height over the noise.
    private static (double PitchHz, double LevelDb) Pitch(float[] rows, int rowCount, double from, double to)
    {
        var first = Math.Clamp((int)(from * NetRate / HopLength), 0, rowCount - 1);
        var last = Math.Clamp((int)(to * NetRate / HopLength), first, rowCount - 1);
        var power = new double[BinCount];

        for (var t = first; t <= last; t++)
        {
            for (var b = 0; b < BinCount; b++)
            {
                var over = Math.Exp(rows[(t * BinCount) + b]) - 1;

                power[b] += over * over;
            }
        }

        var peak = Array.IndexOf(power, power.Max());
        var offset = 0.0;

        if (peak > 0 && peak < BinCount - 1)
        {
            var left = Math.Log(power[peak - 1] + 1e-10);
            var right = Math.Log(power[peak + 1] + 1e-10);
            var curve = left - (2 * Math.Log(power[peak] + 1e-10)) + right;

            offset = curve < 0 ? Math.Clamp(0.5 * (left - right) / curve, -0.5, 0.5) : 0;
        }

        return ((FirstBin + peak + offset) * HzPerBin, 10 * Math.Log10((power[peak] / (last - first + 1)) + 1e-10));
    }

    private static float[] Dilated(float[] scores, int frames)
    {
        var own = LogSoftmax(scores, frames);
        var spread = new float[own.Length];

        for (var f = 0; f < frames; f++)
        {
            for (var c = 0; c < ClassCount; c++)
            {
                var value = own[(f * ClassCount) + c];

                if (c != BlankIndex)
                {
                    value = f > 0 ? Math.Max(value, own[((f - 1) * ClassCount) + c]) : value;
                    value = f + 1 < frames ? Math.Max(value, own[((f + 1) * ClassCount) + c]) : value;
                }

                spread[(f * ClassCount) + c] = value;
            }
        }

        return LogSoftmax(spread, frames);
    }

    private static float[] LogSoftmax(float[] scores, int frames)
    {
        var result = new float[scores.Length];

        for (var f = 0; f < frames; f++)
        {
            var row = scores.AsSpan(f * ClassCount, ClassCount);
            var total = LogSum(row);

            for (var c = 0; c < ClassCount; c++)
            {
                result[(f * ClassCount) + c] = (float)(row[c] - total);
            }
        }

        return result;
    }

    private static double LogSum(ReadOnlySpan<float> row)
    {
        var peak = row[Best(row)];
        var sum = 0.0;

        foreach (var value in row)
        {
            sum += Math.Exp(value - peak);
        }

        return peak + Math.Log(sum);
    }

    private static double Probability(ReadOnlySpan<float> row, int index) => Math.Exp(row[index] - LogSum(row));

    private static double Smooth(double value)
    {
        var t = Math.Clamp(value, 0, 1);

        return t * t * (3 - (2 * t));
    }

    private static float Dot(float[] a, ReadOnlySpan<float> b)
    {
        var sum = Vector<float>.Zero;
        var i = 0;

        for (; i <= a.Length - Vector<float>.Count; i += Vector<float>.Count)
        {
            sum += new Vector<float>(a, i) * new Vector<float>(b[i..]);
        }

        var total = Vector.Sum(sum);

        for (; i < a.Length; i++)
        {
            total += a[i] * b[i];
        }

        return total;
    }

    private static float[][] Kernel(Func<double, double> wave)
        => Enumerable.Range(FirstBin, BinCount)
            .Select(bin => Enumerable.Range(0, FftLength)
                .Select(n => (float)((0.5 - (0.5 * Math.Cos(2 * Math.PI * n / FftLength))) * wave(2 * Math.PI * bin * n / FftLength)))
                .ToArray())
            .ToArray();
}
