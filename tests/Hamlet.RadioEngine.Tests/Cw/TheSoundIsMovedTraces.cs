using System.Collections.Concurrent;
using System.Globalization;
using Hamlet.RadioEngine.Audio;
using Hamlet.RadioEngine.Cw;
using Xunit;
using Xunit.Abstractions;

namespace Hamlet.RadioEngine.Tests.Cw;

/// <summary>
/// **UNIT 609'S GATE**: letters read with the sound moved and not, at twenty pitches, on October's recordings and on noise. Each asserts nothing and none is
/// on a line. The parts share nothing, so they can be run side by side.
/// </summary>
[Trait("Category", "Survey")]
public sealed class TheSoundIsMovedTraces(ITestOutputHelper output)
{
    private const int Rate = 8000;
    private const string Sent = "CQ CQ DE W1AW/0 W1AW/0 K KD2EPM 5NN NE TU W1AW/0 NE";

    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    private static readonly int[] Pitches = [350, 375, 400, 425, 450, 475, 500, 550, 600, 650, 700, 750, 800, 825, 850, 875, 900, 925, 950, 1000];

    private static IDisposable Rule(bool moved) => moved ? CwRules.Choose(CwRules.PitchMove) : CwRules.Off(CwRules.PitchMove);

    // Noise as a radio's filter lets it through: many tones at random between its edges, so many decibels under a tone of 0.3 in 500 Hz.
    private static float[] Hiss(double seconds, double lowHz, double highHz, double decibels, int seed)
    {
        var random = new Random(seed);
        var count = (int)(seconds * Rate);
        var white = Enumerable.Range(0, count).Select(_ => Math.Sqrt(-2 * Math.Log(1 - random.NextDouble())) * Math.Cos(2 * Math.PI * random.NextDouble())).ToArray();
        const int Half = 400;
        var taps = Enumerable.Range(-Half, (2 * Half) + 1).Select(n =>
        {
            var ideal = n == 0 ? 2 * (highHz - lowHz) / Rate : (Math.Sin(2 * Math.PI * highHz * n / Rate) - Math.Sin(2 * Math.PI * lowHz * n / Rate)) / (Math.PI * n);

            return ideal * (0.54 + (0.46 * Math.Cos(Math.PI * n / Half)));
        }).ToArray();

        // White noise of size one holds 500 / (Rate / 2) of its power in 500 Hz.
        var size = Math.Sqrt(0.3 * 0.3 / 2 / Math.Pow(10, decibels / 10) * (Rate / 2.0) / 500);

        return Enumerable.Range(0, count).Select(i =>
        {
            var sum = 0.0;

            for (var t = Math.Max(0, i + Half - count + 1); t < taps.Length && i + Half - t >= 0; t++)
            {
                sum += taps[t] * white[i + Half - t];
            }

            return (float)(size * sum);
        }).ToArray();
    }

    // The three readings alone, as the sorter has them: what is right, how many letters there are, and how many the check readings back.
    private static (int Right, int Read, int Backed) Read(float[] sound, bool moved)
    {
        using var rule = Rule(moved);
        var reader = new CwBackedReader(Rate);

        reader.Push(sound);
        reader.Finish();

        var letters = reader.Decided.Where(d => !d.Letter.IsSpace).ToList();

        return (TheRecordingsScoreboardTests.Right(string.Concat(letters.Select(d => d.Letter.Text)), TheRecordingsScoreboardTests.Letters(Sent)), letters.Count, letters.Count(d => d.Backed));
    }

    /// <remarks>
    /// Made keying at twenty pitches, clean and at 6 dB in 500 Hz over two seeds, at a CW pitch of 600: through a 500 Hz filter where the tone is inside one,
    /// and through 1000 Hz where it is not.
    /// </remarks>
    /// <param name="first">The first of the pitches.</param>
    [Theory]
    [InlineData(0)]
    [InlineData(5)]
    [InlineData(10)]
    [InlineData(15)]
    public void ByPitch(int first)
    {
        var pitches = Pitches.Skip(first).Take(5).ToList();
        var jobs = pitches.SelectMany(p => new[] { 0, 1, 2 }.SelectMany(seed => new[] { false, true }.Select(moved => (Pitch: p, Seed: seed, Moved: moved)))).ToList();
        var found = new ConcurrentDictionary<(int, int, bool), (int Right, int Read, int Backed)>();

        Parallel.ForEach(jobs, new ParallelOptions { MaxDegreeOfParallelism = 6 }, job =>
        {
            var half = Math.Abs(job.Pitch - 600) <= 250 ? 250 : 500;
            var call = TheDeepReaderTests.Call(Rate, Sent, job.Pitch, 0);
            var hiss = Hiss(call.Length / (double)Rate, 600 - half, 600 + half, job.Seed == 0 ? 40 : 6, 609 + job.Seed);

            found[job] = Read(call.Zip(hiss, (c, h) => c + h).ToArray(), job.Moved);
        });

        output.WriteLine($"of {TheRecordingsScoreboardTests.Letters(Sent).Length} letters: right (read, backed), as it was -> moved; clean, then 6 dB twice");

        foreach (var pitch in pitches)
        {
            output.WriteLine($"{pitch} Hz: " + string.Join("; ", new[] { 0, 1, 2 }.Select(s => $"{found[(pitch, s, false)].Right} ({found[(pitch, s, false)].Read}, {found[(pitch, s, false)].Backed}) -> {found[(pitch, s, true)].Right} ({found[(pitch, s, true)].Read}, {found[(pitch, s, true)].Backed})")));
        }
    }

    /// <remarks>One thread's own time for a second of sound at 48 kHz: the move alone, one reading, the learned reader, and the printer with everything.</remarks>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void TheCost(bool moved)
    {
        using var rule = Rule(moved);
        var sound = TheDeepReaderTests.Call(48000, noise: 0.05);
        var seconds = sound.Length / 48000.0;

        double Time(Action<float> push)
        {
            var clock = System.Diagnostics.Stopwatch.StartNew();

            Array.ForEach(sound, push);

            return clock.Elapsed.TotalSeconds / seconds;
        }

        for (var round = 0; round < 2; round++)
        {
            var move = new CwPitchMove(48000, 0, 600);
            var one = new CwDeepReader(48000);
            var learned = new CwLearnedReader(48000);
            var all = new CwDeepPrinter(48000, 0);
            var alone = Time(s =>
            {
                move.Push(s);

                while (move.TryTake(out _))
                {
                }
            });

            output.WriteLine(string.Create(Inv, $"MOVED {moved}: COST a second of sound: the move {alone:0.0000} s, one reading {Time(one.Push):0.0000} s, the learned reader {Time(learned.Push):0.0000} s, the printer {Time(all.Push):0.0000} s"));
        }
    }

    /// <remarks>The twelve-plus-three, with what is dimmed.</remarks>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void TheHandSent(bool moved)
    {
        using var rule = Rule(moved);
        var board = TheRecordingsScoreboardTests.Score(limits: false);

        output.WriteLine(string.Create(Inv, $"MOVED {moved}: {board.Total} of {board.OutOf}, {board.Wrong} wrong, {board.Invented} invented; spaces {board.SpacesRight} of {board.SpacesOutOf}, {board.SpacesAdded} added; first `{board.FirstReads}`; silences {board.SilencePrints.Count}; noise printed {board.Noise.Count(n => n.Reads.Length > 0)} of {board.Noise.Count}"));

        foreach (var (recording, quiet, l) in board.SilencePrints)
        {
            output.WriteLine(string.Create(Inv, $"  SILENCE {recording} {quiet.From:0.0}-{quiet.To:0.0} s: `{l.Text}` {l.From:0.00}-{l.Seconds:0.00} s, {l.PitchHz:0} Hz, dimmed {l.Dimmed}"));
        }

        foreach (var s in board.Stretches)
        {
            output.WriteLine(string.Create(Inv, $"  {s.Stretch.Recording} {s.Stretch.From:0.#}-{s.Stretch.To:0.#} @{s.Stretch.PitchHz:0}: {s.Right} of {s.ReferenceLetters}, {s.Wrong} wrong, {s.Invented} invented, {s.Letters!.Count(l => l.Dimmed)} dimmed `{s.PrintedText}`"));
        }
    }

    /// <remarks>Ken and Bryan, by the draft truth.</remarks>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void KenAndBryan(bool moved)
    {
        using var rule = Rule(moved);
        var hands = WavAudio.Read(TheOwnersRecordingReadsTests.Wav(CwWildHands.Recording));
        var (pitch, width) = TheRecordingsScoreboardTests.RadioState(CwWildHands.Recording);
        var (letters, _) = CwWildHands.Read(hands.Samples, hands.SampleRate, pitch, width, []);
        var map = TheKeyingMapTests.Read(CwWildHands.Recording, hands.Samples, hands.SampleRate);

        foreach (var s in CwWildHands.Truths().Select(t => CwWildHands.ScoreOf(t, letters, map)))
        {
            output.WriteLine($"MOVED {moved}, CW pitch {pitch:0}: {s.Truth.Name} {s.Right} of {s.OutOf}, {s.Wrong} wrong, {s.Invented} invented");
        }
    }

    /// <remarks>W1AW's four pieces, each its own part.</remarks>
    [Theory]
    [InlineData(false, 1)]
    [InlineData(false, 2)]
    [InlineData(false, 3)]
    [InlineData(false, 4)]
    [InlineData(true, 1)]
    [InlineData(true, 2)]
    [InlineData(true, 3)]
    [InlineData(true, 4)]
    public void W1aw(bool moved, int piece)
    {
        using var rule = Rule(moved);
        var w1aw = TheW1awTableTests.Score($"w1aw-2026-10-07/piece-{piece:00}");

        output.WriteLine($"MOVED {moved}: W1AW piece {piece} {w1aw.Right} of {w1aw.OutOf}, {w1aw.Wrong} wrong, {w1aw.Invented} invented, {w1aw.Stretches.Sum(s => s.Letters!.Count(l => l.Dimmed))} dimmed");
    }

    /// <remarks>Twenty-four minutes of noise with nobody sending, half through a 500 Hz filter and half not: what the quiet rule lets through.</remarks>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Noise(bool moved)
    {
        var printed = new ConcurrentBag<string>();

        Parallel.For(0, 12, new ParallelOptions { MaxDegreeOfParallelism = 6 }, seed =>
        {
            using var rule = Rule(moved);
            var hiss = seed % 2 == 0 ? Hiss(120, 350, 850, 0, seed) : Hiss(120, 50, 1500, 0, seed);

            foreach (var (letter, at) in TheCheckReadingsTests.PrintAt(hiss, true, null, out _, Rate))
            {
                printed.Add(string.Create(Inv, $"seed {seed} `{MorseAlphabet.Lookup(letter.Pattern)}` at {at:0.0} s"));
            }
        });

        output.WriteLine($"MOVED {moved}: {printed.Count} letters in 24 minutes of noise {string.Join(", ", printed.Order(StringComparer.Ordinal))}");
    }

    /// <remarks>
    /// Forty-eight times ten seconds of noise and then a call at 700 Hz, 6 dB over it in 500 Hz: letters that end before the call starts. The quiet rule drops
    /// a stray letter alone; one a call follows it can take for the call's own.
    /// </remarks>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void NoiseBeforeACall(bool moved)
    {
        const double Lead = 10;
        var found = new ConcurrentBag<(int Seed, int Before, int BeforeBacked, int Right)>();

        Parallel.For(0, 48, new ParallelOptions { MaxDegreeOfParallelism = 6 }, seed =>
        {
            using var rule = Rule(moved);
            var call = TheDeepReaderTests.Call(Rate, "CQ DE W1AW K", 700, 0);
            var starts = Lead + (Array.FindIndex(call, s => Math.Abs(s) > 0.01) / (double)Rate);
            var sound = new float[(int)(Lead * Rate) + call.Length];

            call.CopyTo(sound, (int)(Lead * Rate));

            var hiss = Hiss(sound.Length / (double)Rate, 350, 850, 6, 6090 + seed);
            var reader = new CwBackedReader(Rate);

            reader.Push(sound.Zip(hiss, (c, h) => c + h).ToArray());
            reader.Finish();

            var letters = reader.Decided.Where(d => !d.Letter.IsSpace).ToList();
            var before = letters.Where(d => d.Letter.EndSeconds < starts).ToList();

            found.Add((seed, before.Count, before.Count(d => d.Backed), TheRecordingsScoreboardTests.Right(string.Concat(letters.Except(before).Select(d => d.Letter.Text)), "CQDEW1AWK")));
        });

        output.WriteLine($"MOVED {moved}: BEFORE A CALL {found.Sum(f => f.Before)} letters, {found.Sum(f => f.BeforeBacked)} of them backed, at {found.Count(f => f.Before > 0)} of {found.Count} seeds; the call {found.Sum(f => f.Right)} of {9 * found.Count} right");
    }

    /// <remarks>Recordings `Park &amp; record` kept, by the folder named in HAMLET_PARKED: read as the sorter reads them, and never written to.</remarks>
    [Fact]
    public void WhatWasKept()
    {
        if (Environment.GetEnvironmentVariable("HAMLET_PARKED") is not { Length: > 0 } folder)
        {
            return;
        }

        var files = Directory.GetFiles(folder, "kept-*.wav", SearchOption.AllDirectories).Order(StringComparer.Ordinal).ToList();
        var texts = new ConcurrentDictionary<(string, bool), string>();

        Parallel.ForEach(files.SelectMany(f => new[] { (File: f, Moved: false), (File: f, Moved: true) }), new ParallelOptions { MaxDegreeOfParallelism = 8 }, job =>
        {
            using var rule = Rule(job.Moved);
            var audio = WavAudio.Read(job.File);
            var reader = new CwBackedReader(audio.SampleRate);

            // A second at a time, as the sorter does: the check readings remember the last of what they read and no more.
            foreach (var second in audio.Samples.Chunk(audio.SampleRate))
            {
                reader.Push(second);
            }

            reader.Finish();

            var letters = reader.Decided.Where(d => !d.Letter.IsSpace).ToList();
            var pitch = letters.Count == 0 ? 0 : letters.Select(d => d.Letter.PitchHz).Order().ElementAt(letters.Count / 2);

            texts[job] = string.Create(Inv, $"{letters.Count(d => d.Backed)} of {letters.Count} backed, {pitch:0} Hz `{string.Concat(reader.Decided.Select(d => d.Backed || d.Letter.IsSpace ? d.Letter.Text : $"[{d.Letter.Text}]"))}`");
        });

        foreach (var file in files)
        {
            output.WriteLine($"{Path.GetFileName(Path.GetDirectoryName(file))}/{Path.GetFileName(file)}");
            output.WriteLine($"  as it was: {texts[(file, false)]}");
            output.WriteLine($"  moved:     {texts[(file, true)]}");
        }
    }
}
