using System.Globalization;
using Hamlet.RadioEngine.Audio;
using Hamlet.RadioEngine.Cw;
using Hamlet.RadioEngine.Training;
using Xunit;

namespace Hamlet.RadioEngine.Tests.Cw;

/// <summary>
/// **THE PORT OF DEEPCW AGAINST ITS VECTORS** (work instruction 604, HM-DEC-308): the engine computes what DeepCW's own example computes. Until
/// the first three pass nothing downstream is judged.
/// </summary>
public sealed class TheDeepReaderTests
{
    private const int Classes = CwDeepReader.ClassCount;

    private static string Vector(string file) => Path.Combine(CwFixtures.Folder, "..", "deepcw", file);

    private static float[] VectorAudio() => WavAudio.Read(Vector("deepcw-vector.wav")).Samples;

    private static (float[] Rows, int Frames) FirstWindow() => CwDeepReader.Spectrogram(VectorAudio().AsSpan(0, 12 * CwDeepReader.NetRate));

    /// <remarks>Every cell of the first twelve seconds within 1e-3, and a failure names the first that differs.</remarks>
    [Fact]
    public void TheSpectrogramMatchesTheVector()
    {
        var (rows, frames) = FirstWindow();
        var lines = File.ReadAllLines(Vector("deepcw-vector-spectrogram.csv")).Where(l => l.Length > 0).ToList();

        Assert.Equal(lines.Count, frames);

        for (var row = 0; row < frames; row++)
        {
            var cells = lines[row].Split(',');

            Assert.Equal(CwDeepReader.BinCount, cells.Length);

            for (var column = 0; column < cells.Length; column++)
            {
                var want = double.Parse(cells[column], CultureInfo.InvariantCulture);
                var have = rows[(row * cells.Length) + column];

                Assert.True(Math.Abs(want - have) <= 1e-3, string.Create(CultureInfo.InvariantCulture, $"row {row}, column {column}: the engine has {have}, the vector {want}"));
            }
        }
    }

    /// <remarks>The highest index of each output frame of that window: at least 399 of the 401.</remarks>
    [Fact]
    public void TheNetMatchesTheVector()
    {
        var (rows, frames) = FirstWindow();
        var (scores, outputs) = CwDeepReader.Scores(rows, frames);
        var want = File.ReadAllText(Vector("deepcw-vector-ids.txt")).Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToArray();

        Assert.Equal(401, want.Length);
        Assert.Equal(want.Length, outputs);
        Assert.InRange(want.Where((w, f) => CwDeepReader.Best(scores.AsSpan(f * Classes, Classes)) == w).Count(), 399, 401);
    }

    /// <remarks>The whole vector, streamed: the text exactly, and each letter where and as surely as the reference has it.</remarks>
    [Fact]
    public void ReadsTheVector()
    {
        var reader = new CwDeepReader(CwDeepReader.NetRate);

        Array.ForEach(VectorAudio(), reader.Push);
        reader.Finish();

        Assert.Equal(File.ReadAllText(Vector("deepcw-vector-text.txt")).Trim(), Text(reader.Committed.Select(l => l.Text)));

        var want = File.ReadAllLines(Vector("deepcw-vector-letters.csv")).Skip(1).Select(l => l.Split(',')).Where(c => c[0] != "\" \"").ToList();
        var have = reader.Committed.Where(l => !l.IsSpace).ToList();

        Assert.Equal(want.Count, have.Count);
        Assert.All(want.Zip(have), pair =>
        {
            Assert.Equal(pair.First[0].Trim('"'), pair.Second.Text);
            Assert.Equal(double.Parse(pair.First[1], CultureInfo.InvariantCulture), pair.Second.Seconds, 0.031);
            Assert.Equal(double.Parse(pair.First[2], CultureInfo.InvariantCulture), pair.Second.Probability, 0.02);
        });
    }

    /// <remarks>Any rate the learned reader takes reads the same clean call, at the pitch it was sent at.</remarks>
    [Theory]
    [InlineData(3200)]
    [InlineData(8000)]
    [InlineData(11025)]
    [InlineData(16000)]
    [InlineData(44100)]
    [InlineData(48000)]
    public void AnyRateReadsTheSame(int rate)
    {
        var reader = new CwDeepReader(rate, originSeconds: 100);

        Array.ForEach(Call(rate), reader.Push);
        reader.Finish();

        Assert.Equal("CQ CQ DE W1AW W1AW K", Text(reader.Committed.Select(l => l.Text)));
        Assert.All(reader.Committed.Where(l => !l.IsSpace), l => Assert.InRange(l.PitchHz, 640, 660));
        Assert.All(reader.Committed, l => Assert.InRange(l.Seconds, 100, 130));
    }

    /// <remarks>A tone in the band passes whole and one past the band is gone, at a rate that is no multiple of the net's.</remarks>
    [Theory]
    [InlineData(1200, 0.98, 1.02)]
    [InlineData(400, 0.98, 1.02)]
    [InlineData(1650, 0, 0.003)]
    [InlineData(2600, 0, 0.003)]
    public void TheResamplerDoesNotFold(double hz, double least, double most)
    {
        const int Rate = 8000;
        var resampler = new CwRationalResampler(Rate, CwDeepReader.NetRate, 1200, 1600);
        var heard = new List<float>();

        for (var i = 0; i < 2 * Rate; i++)
        {
            resampler.Push((float)Math.Sin(2 * Math.PI * hz * i / Rate));

            while (resampler.TryTake(out var sample))
            {
                heard.Add(sample);
            }
        }

        resampler.Finish();

        while (resampler.TryTake(out var sample))
        {
            heard.Add(sample);
        }

        Assert.Equal(2 * CwDeepReader.NetRate, heard.Count);
        Assert.InRange(heard.Skip(1000).Take(4400).Max(), least, most);
    }

    /// <remarks>
    /// With the switch off nothing of DeepCW is built and the learned reader prints what it printed before DeepCW came, its missing last
    /// space included, which DeepCW reads: so this one line brings the old text back.
    /// </remarks>
    [Fact]
    public void TheSwitchOffIsSilent()
    {
        using var off = CwRules.Off(CwRules.DeepCw);
        var (text, chain) = Read(600);

        Assert.False(chain.Detector.DeepReads);
        Assert.Equal(CwReaderInForce.Learned, chain.Detector.ReaderInForce);
        Assert.Equal("CQ CQ DE W1AW W1AWK", text);
    }

    /// <remarks>DeepCW is on by default, the owner's ruling of 2026-12-22, and nothing is chosen here.</remarks>
    [Fact]
    public void ItShipsOn() => Assert.True(CwRules.On(CwRules.DeepCw), "DeepCW is not on by default");

    /// <remarks>
    /// **THE SWITCH BACK IS ONE LINE** (work instruction 604, task 4): with it the owner's first recording reads what it read under HM-DEC-304.
    /// </remarks>
    [Fact]
    public void TheSwitchBackBringsTheOldTextBack()
    {
        using var back = CwRules.Off(CwRules.DeepCw);

        Assert.Equal("FER CHAT<BT> BEST 7V 73 <SK> KC4ZP DE WA", TheRecordingsScoreboardTests.TheFirst());
    }

    /// <remarks>On, through the chain: every letter carries its elements, its time, its pitch and the net's probability.</remarks>
    [Fact]
    public void OnItPrintsThroughTheChain()
    {
        using var on = CwRules.Choose(CwRules.DeepCw);
        var letters = TheRecordingsScoreboardTests.ReadLive(Call(48000), 48000).Letters;
        var (text, chain) = Read(600);

        Assert.True(chain.Detector.DeepReads);
        Assert.Equal(CwReaderInForce.DeepCw with { NotRead = "350 to 400 Hz" }, chain.Detector.ReaderInForce);
        Assert.Equal("CQ CQ DE W1AW W1AW K", text);
        Assert.Equal("CQCQDEW1AWW1AWK", string.Concat(letters.Select(l => l.Text)));
        Assert.All(letters, l => Assert.True(l.Probability is > 0.5 and <= 1 && l.PitchHz is > 640 and < 660 && l.Seconds >= l.From));
    }

    /// <remarks>
    /// DeepCW hears nothing under 400 Hz. Moved, it prints at every pitch the radio has; not moved, the learned reader prints under a CW pitch
    /// of 450, and the record says why.
    /// </remarks>
    [Theory]
    [InlineData(true, 300, "deepcw", "deepcw_on")]
    [InlineData(true, 900, "deepcw", "deepcw_on")]
    [InlineData(false, 445, "learned", "pitch_under_450_hz")]
    [InlineData(false, 450, "deepcw", "deepcw_on")]
    public void UnderItsBandTheLearnedReaderPrints(bool moved, double pitch, string token, string reason)
    {
        using var rule = moved ? CwRules.Choose(CwRules.PitchMove) : CwRules.Off(CwRules.PitchMove);
        using var chain = new CwChain(48000);

        chain.Detector.SetPassband(pitch, 500);

        Assert.Equal((token, reason), (chain.Detector.ReaderInForce.Token, chain.Detector.ReaderInForce.Reason));
    }

    /// <remarks>Without the learned reader there is no DeepCW either: the sequence reader reads, as before.</remarks>
    [Fact]
    public void ItNeedsTheLearnedReader()
    {
        using var on = CwRules.Choose(CwRules.DeepCw);
        using var off = CwRules.Off(CwRules.LearnedReader);
        using var chain = new CwChain(48000);

        Assert.Equal(CwReaderInForce.Grid, chain.Detector.ReaderInForce);
        chain.Detector.SetPassband(600, 500);
        Assert.False(chain.Detector.DeepReads);
        Assert.NotNull(chain.Detector.Sequence);
        Assert.Equal(CwReaderInForce.Sequence, chain.Detector.ReaderInForce);
    }

    /// <remarks>
    /// **THE OPERATOR'S OWN SENDING IS NEVER RELEASED LATER** (HM-DEC-147): the transmitter keyed over the call's first half and dropped while
    /// DeepCW still holds its letters; not one sent before decoding resumed prints, and what came after does.
    /// </remarks>
    [Fact]
    public void WhatWasSentWhileTransmittingIsNotPrintedLater()
    {
        using var on = CwRules.Choose(CwRules.DeepCw);
        using var chain = new CwChain(48000);
        var audio = Call(48000);
        var clock = new DateTime(2026, 12, 22, 12, 0, 0, DateTimeKind.Utc);
        var printed = new List<CwCharacter>();

        chain.Decoder.CharacterSettled += printed.Add;
        chain.Detector.SetPassband(600, 500);

        for (var at = 0; at + 480 <= audio.Length; at += 480)
        {
            var seconds = at / 48000.0;

            chain.Decoder.RadioIsTransmitting(seconds < 6, clock + TimeSpan.FromSeconds(seconds));
            chain.Process(new AudioChunk(at, 48000, audio.AsSpan(at, 480)));
        }

        chain.Decoder.Flush();

        var letters = printed.Where(c => !c.IsWordGap).ToList();

        Assert.NotEmpty(letters);
        Assert.All(letters, c => Assert.True(c.At.TotalSeconds > 6.4, $"`{c.Text}` sent at {c.At.TotalSeconds:0.0} s printed"));
        Assert.EndsWith("W1AWK", string.Concat(letters.Select(c => c.Text)), StringComparison.Ordinal);
    }

    private static (string Text, CwChain Chain) Read(double pitch)
    {
        var chain = new CwChain(48000);
        var audio = Call(48000);
        var text = new List<string>();

        chain.Decoder.CharacterSettled += c => text.Add(c.Text);
        chain.Detector.SetPassband(pitch, 500);

        for (var at = 0; at + 4800 <= audio.Length; at += 4800)
        {
            chain.Process(new AudioChunk(at, 48000, audio.AsSpan(at, 4800)));
        }

        chain.Decoder.Flush();

        return (Text(text), chain);
    }

    private static string Text(IEnumerable<string> letters)
        => string.Join(' ', string.Concat(letters).Split(' ', StringSplitOptions.RemoveEmptyEntries));

    // A call at 18 words a minute, at 650 Hz over quiet noise where no other is given, with a second before it and two after.
    internal static float[] Call(int rate, string text = "CQ CQ DE W1AW W1AW K", double pitchHz = 650, double noise = 0.004)
    {
        const double Dit = 1.2 / 18;
        var random = new Random(604);
        var samples = Enumerable.Repeat(0f, rate).ToList();
        var pattern = MorseAlphabet.All.GroupBy(p => p.Value).ToDictionary(g => g.Key, g => g.First().Key);

        void Key(double dits, bool down)
        {
            var count = (int)(dits * Dit * rate);
            var edge = 0.005 * rate;

            for (var i = 0; i < count; i++)
            {
                var shape = down ? Math.Min(1, Math.Min(i, count - i) / edge) : 0;

                samples.Add((float)(0.3 * shape * Math.Sin(2 * Math.PI * pitchHz * samples.Count / rate)));
            }
        }

        foreach (var letter in text)
        {
            if (letter == ' ')
            {
                Key(4, false);
                continue;
            }

            foreach (var element in pattern[letter.ToString()])
            {
                Key(element == '-' ? 3 : 1, true);
                Key(1, false);
            }

            Key(2, false);
        }

        samples.AddRange(new float[2 * rate]);

        return samples.Select(s => s + (float)(noise * (random.NextDouble() - 0.5))).ToArray();
    }
}
