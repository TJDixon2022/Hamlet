using Hamlet.RadioEngine.Audio;
using Hamlet.RadioEngine.Capture;
using Hamlet.RadioEngine.Tests.Cw;
using Xunit;
using Xunit.Abstractions;

namespace Hamlet.RadioEngine.Tests.Capture;

/// <summary>**HOW STRONG A STATION WAS, MEASURED FROM ITS RECORDING** (work instruction 608, task 3): made calls over made noise, whose strength is known.</summary>
public sealed class HowStrongItWasTests(ITestOutputHelper output) : ParkPieces
{
    // Letters laid every half second on tones of a tenth of a second at 600 Hz, over noise that makes them this strong in 75 Hz.
    private string Made(double decibels, double noise = 0.02, double besideHz = 0)
    {
        var random = new Random(608);
        var tone = Math.Sqrt(2 * noise * noise * 75 / (Rate / 2.0) * Math.Pow(10, decibels / 10));
        var sound = Enumerable.Range(0, 60 * Rate).Select(i =>
        {
            var hiss = noise * Math.Sqrt(-2 * Math.Log(1 - random.NextDouble())) * Math.Cos(2 * Math.PI * random.NextDouble());

            return (float)(hiss + (besideHz > 0 ? 0.2 * Math.Sin(2 * Math.PI * besideHz * i / Rate) : 0) + (i % (Rate / 2) < Rate / 10 && i > 20 * Rate && i < 40 * Rate ? tone * Math.Sin(2 * Math.PI * 600 * i / Rate) : 0));
        }).ToArray();
        var path = Path.Combine(Captures, $"made-{decibels}-{noise}-{besideHz}.wav");

        Directory.CreateDirectory(Captures);
        WavAudio.Write(path, new MonoAudio(Rate, sound));

        return path;
    }

    private static List<ParkLetter> Letters(bool backed = true) => Enumerable.Range(0, 40).Select(i => new ParkLetter("E", 20 + (i * 0.5), backed, 600)).ToList();

    [Theory]
    [InlineData(10)]
    [InlineData(20)]
    [InlineData(30)]
    public void AKnownStrengthIsMeasured(double decibels)
    {
        var found = ParkStrength.Of(Made(decibels), Letters(), 500, 600);

        output.WriteLine($"made at {decibels}, measured at {found:0.0}");
        Assert.InRange(found!.Value, decibels - 1.5, decibels + 1.5);
    }

    /// <summary>A station that never stops, beside this one, is not taken for the noise: that is heard on the other side.</summary>
    /// <param name="besideHz">Where it is.</param>
    [Theory]
    [InlineData(450)]
    [InlineData(750)]
    public void AStationBesideItIsNotTheNoise(double besideHz)
    {
        var found = ParkStrength.Of(Made(25, besideHz: besideHz), Letters(), 500, 600);

        output.WriteLine($"made at 25 beside {besideHz} Hz, measured at {found:0.0}");
        Assert.InRange(found!.Value, 23, 27);
    }

    /// <summary>Through a narrow filter the noise is heard inside it: past its edges there is none, and a station would seem far stronger than it was.</summary>
    [Fact]
    public void ANarrowFilterDoesNotMakeItStronger()
    {
        const double noise = 0.02;
        var random = new Random(608);
        var hiss = Enumerable.Range(0, 250).Select(_ => (Turn: 2 * Math.PI * (475 + (250 * random.NextDouble())) / Rate, From: 2 * Math.PI * random.NextDouble())).ToArray();
        var each = Math.Sqrt(2 * noise * noise * 250 / (Rate / 2.0) / hiss.Length);
        var tone = Math.Sqrt(2 * noise * noise * 75 / (Rate / 2.0) * 100);
        var sound = Enumerable.Range(0, 60 * Rate).AsParallel().AsOrdered().Select(i => (float)((each * hiss.Sum(h => Math.Sin((h.Turn * i) + h.From)))
            + (i % (Rate / 2) < Rate / 10 && i > 20 * Rate && i < 40 * Rate ? tone * Math.Sin(2 * Math.PI * 600 * i / Rate) : 0))).ToArray();
        var path = Path.Combine(Captures, "narrow.wav");

        Directory.CreateDirectory(Captures);
        WavAudio.Write(path, new MonoAudio(Rate, sound));

        var found = ParkStrength.Of(path, Letters(), 250, 600);

        output.WriteLine($"made at 20 through 250 Hz, measured at {found:0.0}");
        Assert.InRange(found!.Value, 18, 22);
    }

    /// <summary>What cannot be measured is not known, and is never nought: no letter to measure at, no noise to measure against, a filter too narrow to hear any beside the tone, no file.</summary>
    [Fact]
    public void WhatCannotBeMeasuredIsNotKnown()
    {
        var path = Made(20);

        Assert.Null(ParkStrength.Of(path, Letters(backed: false), 500, 600));
        Assert.Null(ParkStrength.Of(path, [], 500, 600));
        Assert.Null(ParkStrength.Of(path, Letters(), 199, 600));
        Assert.NotNull(ParkStrength.Of(path, Letters(), 200, 600));
        Assert.NotNull(ParkStrength.Of(path, Letters(), null, 600));
        Assert.Null(ParkStrength.Of(Made(20, noise: 0), Letters(), 500, 600));
        Assert.Null(ParkStrength.Of(path + "x", Letters(), 500, 600));
    }

    /// <summary>
    /// **NEAR THE FILTER'S EDGE IT IS NO STRONGER** (work instruction 609): 500 Hz at a CW pitch of 600 lets through 350 to 850, and past that there is nothing to
    /// hear. A station at 400 or at 800, made 15 dB strong, is measured at that.
    /// </summary>
    /// <param name="toneHz">Where the station is.</param>
    /// <param name="pitchHz">The radio's CW pitch, or null where it was not written down.</param>
    [Theory]
    [InlineData(400, 600.0)]
    [InlineData(425, 600.0)]
    [InlineData(600, 600.0)]
    [InlineData(800, null)]
    [InlineData(700, 900.0)]
    [InlineData(500, 300.0)]
    public void NearTheFiltersEdgeItIsNoStronger(double toneHz, double? pitchHz)
    {
        const double noise = 0.02;
        var random = new Random(609);
        var hiss = Enumerable.Range(0, 250).Select(_ => (Turn: 2 * Math.PI * ((pitchHz ?? 600) - 250 + (500 * random.NextDouble())) / Rate, From: 2 * Math.PI * random.NextDouble())).ToArray();
        var each = Math.Sqrt(2 * noise * noise * 500 / (Rate / 2.0) / hiss.Length);
        var tone = Math.Sqrt(2 * noise * noise * 75 / (Rate / 2.0) * Math.Pow(10, 1.5));
        var sound = Enumerable.Range(0, 60 * Rate).AsParallel().AsOrdered().Select(i => (float)((each * hiss.Sum(h => Math.Sin((h.Turn * i) + h.From)))
            + (i % (Rate / 2) < Rate / 10 && i > 20 * Rate && i < 40 * Rate ? tone * Math.Sin(2 * Math.PI * toneHz * i / Rate) : 0))).ToArray();
        var path = Path.Combine(Captures, $"edge-{toneHz}-{pitchHz}.wav");
        var letters = Letters().Select(l => l with { Hz = toneHz }).ToList();

        Directory.CreateDirectory(Captures);
        WavAudio.Write(path, new MonoAudio(Rate, sound));

        var found = ParkStrength.Of(path, letters, 500, pitchHz);

        output.WriteLine($"made at 15 at {toneHz} Hz, measured at {found:0.0}");
        Assert.InRange(found!.Value, 12.5, 17.5);
    }

    /// <summary>The sorter measures it and keeps it beside the letters.</summary>
    [Fact]
    public void TheSorterKeepsIt()
    {
        using var sorter = Sort(Lay(Hiss(60, (10, "CQ CQ DE W1AW W1AW K")), 60));

        var kept = Kept("kept-0001-000");

        output.WriteLine($"{kept.StrengthDb:0.0} dB");
        Assert.InRange(kept.StrengthDb!.Value, 20, 45);
    }
}
