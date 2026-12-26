using Hamlet.RadioEngine.Cw;

namespace Hamlet.RadioEngine.Capture;

/// <summary>
/// **HOW STRONG A STATION WAS, FROM ITS RECORDING** (work instruction 608, task 3, HM-DEC-314): how far its tone stands over the noise beside it, in decibels, in
/// the 75 Hz one look takes in. Measured at the letters every reading has, so that it is a station's and not a click's.
/// </summary>
/// <remarks>**THE NOISE IS HEARD ONLY WHERE THE FILTER LETS IT THROUGH** (work instruction 609): with the tone near an edge, one side of it is outside, where
/// there is none, and a station seemed 30 dB stronger than it was. It is no signal report and the radio's meter was not asked: its gain control hides from a recording how loud the band itself was.</remarks>
internal static class ParkStrength
{
    // One look: 20 ms under a raised cosine, which takes in 75 Hz.
    private const double LookSeconds = 0.02;

    // Where the noise is heard: clear of the tone's own look, and so far inside the filter's edge that a look takes in no more than half of what it falls to.
    private const double BesideHz = 150;
    private const double NearestHz = 100;
    private const double InsideHz = 37.5;

    private const double LongestLetterSeconds = 1;

    /// <summary>Measure it.</summary>
    /// <param name="wavPath">The recording.</param>
    /// <param name="letters">What was read in it.</param>
    /// <param name="filterHz">The radio's filter, or null where it was not read.</param>
    /// <param name="pitchHz">The CW pitch it is centered on, or null where that was not written down, which is taken as 600.</param>
    /// <returns>Decibels, or null where it cannot be measured.</returns>
    public static double? Of(string wavPath, IReadOnlyList<ParkLetter> letters, double? filterHz, double? pitchHz)
    {
        var agreed = letters.Where(l => l is { Backed: true, Hz: not null }).ToList();

        // Too narrow a filter lets no noise through beside the tone to measure it against.
        if (agreed.Count == 0 || filterHz < 2 * NearestHz)
        {
            return null;
        }

        var middle = agreed.Select(l => l.Hz!.Value).Order().ElementAt(agreed.Count / 2);
        var places = Beside(middle, filterHz, pitchHz ?? CwPitchMove.UnknownPitchHz);

        try
        {
            var (sound, rate) = Read(wavPath);
            var look = new Look((int)(LookSeconds * rate), rate);
            var peaks = agreed.Select(l => Loudest(sound, rate, look, l, letters)).Order().ToList();

            // The quieter: a station beside this one is on one side and not the other.
            var noise = places.Min(hz => Noise(sound, rate, look, hz));

            return noise > 0 && peaks[peaks.Count / 2] > noise ? 10 * Math.Log10((peaks[peaks.Count / 2] / noise) - 1) : null;
        }
        catch (Exception error) when (error is IOException or InvalidDataException or UnauthorizedAccessException)
        {
            return null;
        }
    }

    // Where to listen for it: on each side that has room for it inside the filter. One always has, in a filter of 200 Hz or more.
    private static List<double> Beside(double toneHz, double? filterHz, double pitchHz)
    {
        if (filterHz is not { } width)
        {
            return [toneHz - BesideHz, toneHz + BesideHz];
        }

        var beside = Math.Clamp(0.4 * width, NearestHz, BesideHz);
        var reach = (width / 2) - Math.Clamp((width / 2) - NearestHz, 0, InsideHz);
        var below = Math.Max(toneHz - beside, pitchHz - reach);
        var above = Math.Min(toneHz + beside, pitchHz + reach);

        return new[] { below, above }.Where(hz => Math.Abs(hz - toneHz) >= NearestHz).ToList();
    }

    private static (float[] Sound, int Rate) Read(string path)
    {
        var (stream, rate, samples) = ParkFiles.OpenWav(path);

        using (stream)
        {
            var bytes = new byte[2 * samples];

            stream.ReadExactly(bytes);

            return (Enumerable.Range(0, (int)samples).Select(i => BitConverter.ToInt16(bytes, 2 * i) / 32768f).ToArray(), rate);
        }
    }

    // The loudest place in a letter, from where it starts to the next, a second at most. Three looks together, 40 ms, which is less than a dit at 25 words a
    // minute: the loudest single one of many is loud partly by luck, and near the noise that read 2.4 dB too strong.
    private static double Loudest(float[] sound, int rate, Look look, ParkLetter letter, IReadOnlyList<ParkLetter> letters)
    {
        var next = letters.Where(l => l.At > letter.At && l.T != " ").Select(l => l.At).DefaultIfEmpty(double.PositiveInfinity).Min();
        var to = (int)(Math.Min(next, letter.At + LongestLetterSeconds) * rate);
        var (loudest, one, two) = (0.0, 0.0, 0.0);

        for (var at = (int)(letter.At * rate); at < to && at + look.Length <= sound.Length; at += look.Length / 2)
        {
            var three = look.Power(sound, at, letter.Hz!.Value);

            loudest = Math.Max(loudest, (one + two + three) / 3);
            (one, two) = (two, three);
        }

        return loudest;
    }

    // The mean power of noise, from the middle of its looks: a station beside this one is not in most of them.
    private static double Noise(float[] sound, int rate, Look look, double hz)
    {
        var looks = new List<double>();

        for (var at = 0; at + look.Length <= sound.Length; at += rate / 10)
        {
            looks.Add(look.Power(sound, at, hz));
        }

        looks.Sort();

        return looks.Count == 0 ? 0 : looks[looks.Count / 2] / Math.Log(2);
    }

    private sealed class Look(int length, int rate)
    {
        private readonly double[] _window = Enumerable.Range(0, length).Select(i => 0.5 - (0.5 * Math.Cos(2 * Math.PI * (i + 0.5) / length))).ToArray();

        public int Length => length;

        public double Power(float[] sound, int at, double hz)
        {
            var (re, im) = (0.0, 0.0);

            for (var i = 0; i < length; i++)
            {
                var (sin, cos) = Math.SinCos(2 * Math.PI * hz * i / rate);

                re += _window[i] * sound[at + i] * cos;
                im += _window[i] * sound[at + i] * sin;
            }

            return (re * re) + (im * im);
        }
    }
}
