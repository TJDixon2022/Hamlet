using Hamlet.RadioEngine.Audio;
using Hamlet.RadioEngine.Cw;
using Xunit;

namespace Hamlet.RadioEngine.Tests.Cw;

/// <summary>
/// **THE SOUND IS MOVED TO WHERE DEEPCW HEARS**, behind its switch (work instruction 609): where a tone lands, that nothing folds back and no time moves, what the
/// readers then print and at which pitch, and what a turned CW pitch does while listening.
/// </summary>
public sealed class TheSoundIsMovedTests : IDisposable
{
    private const int Rate = 8000;

    private readonly IDisposable _moved = CwRules.Choose(CwRules.PitchMove);

    /// <inheritdoc/>
    public void Dispose() => _moved.Dispose();

    private static List<float> Moved(IEnumerable<float> sound, int rate, double pitchHz, out CwPitchMove move)
    {
        var moved = new List<float>();

        move = new CwPitchMove(rate, 0, pitchHz);

        void Take(CwPitchMove from)
        {
            while (from.TryTake(out var sample))
            {
                moved.Add(sample);
            }
        }

        foreach (var sample in sound)
        {
            move.Push(sample);
            Take(move);
        }

        move.Finish();
        Take(move);

        return moved;
    }

    private static IEnumerable<float> Tone(double hz, int rate, double seconds = 2)
        => Enumerable.Range(0, (int)(seconds * rate)).Select(i => (float)Math.Sin((2 * Math.PI * hz * i / rate) + 0.3));

    // How strong one pitch is in the middle second, one for a whole tone.
    private static double At(List<float> sound, double hz, int rate = CwPitchMove.MovedRate)
    {
        var (re, im) = (0.0, 0.0);

        for (var i = 0; i < rate; i++)
        {
            var (sin, cos) = Math.SinCos(2 * Math.PI * hz * i / rate);
            var window = 1 - Math.Cos(2 * Math.PI * i / rate);

            re += window * sound[(rate / 2) + i] * cos;
            im += window * sound[(rate / 2) + i] * sin;
        }

        return 2 * Math.Sqrt((re * re) + (im * im)) / rate;
    }

    /// <summary>
    /// A tone lands as far from 700 as it was from the CW pitch, whole, and nothing else is there: not at its old pitch, and not at the place the other half
    /// of the spectrum would fold to. Looked for from 320 Hz, the lowest any of the three readings hears. Any rate a sound card has gives the same.
    /// </summary>
    [Theory]
    [InlineData(8000, 600, 390, 490)]
    [InlineData(8000, 600, 850, 950)]
    [InlineData(8000, 300, 300, 700)]
    [InlineData(8000, 300, 500, 900)]
    [InlineData(8000, 900, 1150, 950)]
    [InlineData(8000, 700, 650, 650)]
    [InlineData(48000, 450, 260, 510)]
    [InlineData(44100, 600, 390, 490)]
    [InlineData(11025, 600, 390, 490)]
    public void AToneLandsWholeAndNothingFolds(int rate, double pitchHz, double toneHz, double landsHz)
    {
        var sound = Moved(Tone(toneHz, rate), rate, pitchHz, out var move);

        Assert.Equal(CwPitchMove.MovedRate, move.Rate);
        Assert.Equal(2 * CwPitchMove.MovedRate, sound.Count);
        Assert.InRange(At(sound, landsHz), 0.98, 1.02);

        for (var hz = 320; hz < 3200; hz += 20)
        {
            Assert.True(Math.Abs(hz - landsHz) < 5 || At(sound, hz) < 0.003, $"{hz} Hz holds {At(sound, hz):0.0000}");
        }
    }

    /// <summary>Moved and not played faster: a tone keyed at one second and let up a tenth later does both when it did.</summary>
    [Fact]
    public void NoTimeMoves()
    {
        var sound = Moved(Tone(500, Rate).Select((s, i) => i is >= Rate and < Rate + (Rate / 10) ? s : 0), Rate, 600, out _);

        // Half its level at each edge, by the size of the sound over two milliseconds either side.
        double Size(double seconds) => Enumerable.Range((int)((seconds - 0.005) * CwPitchMove.MovedRate), CwPitchMove.MovedRate / 100).Max(i => Math.Abs(sound[i]));

        Assert.InRange(Size(0.985), 0, 0.05);
        Assert.InRange(Size(1.015), 0.9, 1.15);
        Assert.InRange(Size(1.085), 0.9, 1.15);
        Assert.InRange(Size(1.115), 0, 0.05);
    }

    /// <summary>Off, not a sample is touched and no pitch is.</summary>
    [Fact]
    public void OffItGoesThroughAsItIs()
    {
        using var off = CwRules.Off(CwRules.PitchMove);
        var sound = Tone(500, Rate).ToList();

        Assert.Equal(sound, Moved(sound, Rate, 300, out var move));
        Assert.Equal(Rate, move.Rate);
        Assert.Equal(500, move.OnAir(new CwDeepLetter("E", 1, 1, 1, 1, 500)).PitchHz);
        move.Turn(450);
        Assert.Equal(500, move.OnAir(new CwDeepLetter("E", 3, 1, 3, 3, 500)).PitchHz);
        Assert.Equal("400 to 1200", $"{CwDeepReader.LowestHz:0} to {CwDeepReader.HighestHz:0}");
        Assert.Equal("350 to 400 Hz", CwPitchMove.NotRead(600, 500));
    }

    /// <summary>It ships off: with it, Hamlet printed more in silences (work instruction 609's gate).</summary>
    [Fact]
    public void ItShipsOff() => Assert.Contains(CwRules.PitchMove, CwRules.OffByDefault);

    /// <summary>What DeepCW cannot hear is said: nothing at 500 Hz, and the ends of a wider filter as they are on the air.</summary>
    [Theory]
    [InlineData(600, 500, null)]
    [InlineData(300, 600, null)]
    [InlineData(600, 600, null)]
    [InlineData(600, 602, "299 to 300 Hz")]
    [InlineData(600, 1000, "100 to 300 Hz")]
    [InlineData(600, 1200, "0 to 300 Hz and 1100 to 1200 Hz")]
    [InlineData(900, 3600, "0 to 600 Hz and 1400 to 2700 Hz")]
    public void WhatIsNotReadIsSaid(double pitchHz, double filterHz, string? parts) => Assert.Equal(parts, CwPitchMove.NotRead(pitchHz, filterHz));

    /// <summary>
    /// **ANYWHERE IN THE FILTER** and at any CW pitch the radio has: the live reader prints the call whole, none of it dimmed, and says the pitch it had on
    /// the air. Before the move the first two were read badly or not at all.
    /// </summary>
    [Theory]
    [InlineData(600, 360)]
    [InlineData(300, 250)]
    [InlineData(600, 840)]
    [InlineData(900, 1100)]
    public void ACallAnywhereInTheFilterIsRead(double pitchHz, double toneHz)
    {
        using var chain = new CwChain(Rate);
        var printed = Print(chain, TheDeepReaderTests.Call(Rate, pitchHz: toneHz), _ => pitchHz);

        Assert.Equal("CQCQDEW1AWW1AWK", string.Concat(printed.Select(l => l.Text)));
        Assert.All(printed, l => Assert.InRange(l.PitchHz, toneHz - 10, toneHz + 10));
        Assert.All(printed, l => Assert.False(l.Dimmed));
        Assert.Equal((CwReaderInForce.DeepCw, CwDimming.Checks), (chain.Detector.ReaderInForce, chain.Detector.DimmingInForce));
    }

    /// <summary>
    /// **THE PITCH IS TURNED WHILE LISTENING**: the sound turns with it at once and Hamlet hears of it up to a second later. Every letter prints, once and in
    /// order, at the pitch it had when it was sent, across the 450 Hz where another reader used to take over.
    /// </summary>
    [Theory]
    [InlineData(700, 300, 0)]
    [InlineData(600, 400, 0)]
    [InlineData(600, 400, 1)]
    [InlineData(400, 800, 0.5)]
    public void TurningThePitchLosesNothing(double before, double after, double late)
    {
        const double Turned = 7;
        using var chain = new CwChain(Rate);
        var still = TheDeepReaderTests.Call(Rate, pitchHz: before);
        var turned = TheDeepReaderTests.Call(Rate, pitchHz: after);
        var sound = still.Take((int)(Turned * Rate)).Concat(turned.Skip((int)(Turned * Rate))).ToArray();
        var printed = Print(chain, sound, seconds => seconds < Turned + late ? before : after);

        Assert.Equal("CQCQDEW1AWW1AWK", string.Concat(printed.Select(l => l.Text)));

        // By the move in force when a letter was sent, whatever it was when it printed seconds after; the second Hamlet had not heard of it aside.
        Assert.All(printed.Where(l => l.Seconds < Turned - 0.5), l => Assert.InRange(l.PitchHz, before - 10, before + 10));
        Assert.All(printed.Where(l => l.From > Turned + late + 0.1), l => Assert.InRange(l.PitchHz, after - 10, after + 10));
        Assert.Contains(printed, l => l.Seconds < Turned - 0.5);
        Assert.Contains(printed, l => l.From > Turned + late + 0.1);
    }

    /// <summary>The sorter's reader the same: a call low in the filter whole and backed, at the pitch on the air, across a turned pitch.</summary>
    [Fact]
    public void TheSortersReaderIsMovedToo()
    {
        const double Turned = 7;
        var sound = TheDeepReaderTests.Call(Rate, pitchHz: 360).Take((int)(Turned * Rate)).Concat(TheDeepReaderTests.Call(Rate, pitchHz: 260).Skip((int)(Turned * Rate))).ToArray();
        var reader = new CwBackedReader(Rate);

        reader.Turn(600);
        reader.Push(sound.AsSpan(0, (int)(Turned * Rate)));
        reader.Turn(500);
        reader.Push(sound.AsSpan((int)(Turned * Rate)));
        reader.Finish();

        var letters = reader.Decided.Where(d => !d.Letter.IsSpace).ToList();

        Assert.Equal("CQCQDEW1AWW1AWK", string.Concat(letters.Where(d => d.Backed).Select(d => d.Letter.Text)));
        Assert.All(letters.Where(d => d.Letter.EndSeconds < Turned - 0.5), d => Assert.InRange(d.Letter.PitchHz, 350, 370));
        Assert.All(letters.Where(d => d.Letter.FromSeconds > Turned + 0.1), d => Assert.InRange(d.Letter.PitchHz, 250, 270));
        Assert.Empty(reader.Missed);
    }

    /// <summary>A pitch that has not moved starts nothing, and one turned long ago is let go only once no letter can ask for it.</summary>
    [Fact]
    public void AMoveIsRememberedAsLongAsALetterCanAskForIt()
    {
        var move = new CwPitchMove(1000 * 8, 10, 600);

        CwDeepLetter Sent(double seconds) => new("E", seconds, 1, seconds, seconds, 700);

        void Hear(int seconds)
        {
            for (var i = 0; i < seconds * 8000; i++)
            {
                move.Push(0);

                while (move.TryTake(out _))
                {
                }
            }
        }

        move.Turn(600);
        Hear(10);
        move.Turn(500);
        Hear(100);
        move.Turn(800);
        Assert.Equal([600.0, 600.0, 500.0, 500.0, 800.0], new[] { 0, 19.9, 20, 119.9, 120 }.Select(s => move.OnAir(Sent(s)).PitchHz));
        Hear(121);
        move.Turn(700);
        Assert.Equal([800.0, 800.0, 700.0], new[] { 121, 240.9, 241 }.Select(s => move.OnAir(Sent(s)).PitchHz));
    }

    private sealed record Letter(string Text, double PitchHz, double From, double Seconds, bool Dimmed);

    private static List<Letter> Print(CwChain chain, float[] sound, Func<double, double> pitchAt)
    {
        var printed = new List<Letter>();
        const int Chunk = Rate / 20;

        chain.Decoder.Runs.RunRead += (c, run) => printed.Add(new Letter(c.Text, run.Average(m => m.PitchHz), run[0].FromSeconds, run[^1].ToSeconds, c.Confidence != CwConfidence.High));

        for (var at = 0; at + Chunk <= sound.Length; at += Chunk)
        {
            chain.Detector.SetPassband(pitchAt(at / (double)Rate), 500);
            chain.Process(new AudioChunk(at, Rate, sound.AsSpan(at, Chunk)));
        }

        chain.Decoder.Flush();

        return printed;
    }
}
