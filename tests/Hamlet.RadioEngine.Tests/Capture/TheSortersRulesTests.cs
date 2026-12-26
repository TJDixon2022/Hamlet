using Hamlet.RadioEngine.Audio;
using Hamlet.RadioEngine.Capture;
using Hamlet.RadioEngine.Cw;
using Xunit;

namespace Hamlet.RadioEngine.Tests.Capture;

/// <summary>
/// **WHAT IS KEPT, WHAT IS DELETED AND WHAT IS SAID OF IT** (work instruction 607, task 2, HM-DEC-313), with a stand-in for the reader so that every edge can be
/// tried at once: a loud sample is a backed letter and a softer one a doubted letter. The real reader is in <c>TheMorseIsKeptAndTheRestIsNotTests</c>.
/// </summary>
public sealed class TheSortersRulesTests : ParkPieces
{
    // Nothing but these letters, one a second from each start: so many backed, or doubted where the count is below nought.
    private static float[] Letters(int seconds, params (int At, int Count)[] runs)
    {
        var sound = new float[seconds * Rate];

        foreach (var (at, count) in runs)
        {
            for (var i = 0; i < Math.Abs(count); i++)
            {
                sound[(at + i) * Rate] = count > 0 ? 0.5f : 0.25f;
            }
        }

        return sound;
    }

    private ParkSorter Quick(IEnumerable<ParkPiece> pieces, Func<bool>? mayRead = null, bool end = true)
    {
        var sorter = new ParkSorter(Parked, mayRead) { MakeReader = rate => new Laid(rate) };

        foreach (var piece in pieces)
        {
            sorter.Add(piece);
        }

        if (end)
        {
            sorter.End(Session);
        }

        sorter.SortAll();

        return sorter;
    }

    private ParkSorted Of(int piece) => ParkSorter.SessionOf(Session).Pieces.Single(p => p.Number == piece);

    /// <summary>Five backed letters are kept with thirty seconds before and sixty after the first of them; four, or five doubted, are not.</summary>
    [Fact]
    public void FiveBackedLettersAreKeptAndFourAreNot()
    {
        var sorter = Quick(Lay(Letters(600, (100, 5), (300, 4), (400, -20)), 300, 300));

        Assert.Equal(["kept-0001-070.draft.txt", "kept-0001-070.json", "kept-0001-070.txt", "kept-0001-070.wav"], Files("kept-*"));

        var kept = Kept("kept-0001-070");

        Assert.Equal((90.0, 5, Now.AddSeconds(70), 7_055_000L, "CW", 500.0, (string?)null), (kept.Seconds, kept.BackedLetters, kept.StartUtc, kept.FrequencyHz, kept.Mode, kept.FilterHz, kept.FollowsOn));
        Assert.Equal([30.0, 31.0, 32.0, 33.0, 34.0], kept.Letters.Select(l => l.At));
        Assert.All(kept.Letters, l => Assert.Equal(("A", true, 600.0), (l.T, l.Backed, l.Hz)));
        Assert.Equal((300.0, 90.0, 30.0, 180.0), (Of(1).HeardSeconds, Of(1).KeptSeconds, Of(1).QuietSeconds, Of(1).DeletedSeconds));
        Assert.Equal((300.0, 0.0, 0.0, 300.0), (Of(2).HeardSeconds, Of(2).KeptSeconds, Of(2).QuietSeconds, Of(2).DeletedSeconds));
        Assert.Equal((1, 0), (sorter.KeptFrom(Session), sorter.Left));
        Assert.Empty(Files("piece-*"));
    }

    /// <summary>What is kept is the sound itself, sample for sample, and its sheet says where it came from.</summary>
    [Fact]
    public void WhatIsKeptIsTheSoundAndTheSheetSaysWhereItCameFrom()
    {
        var sound = Letters(300, (100, 5), (110, -1));

        Quick(Lay(sound, 300));

        var kept = WavAudio.Read(Path.Combine(Session, "kept-0001-070.wav"));
        var sheet = File.ReadAllText(Path.Combine(Session, "kept-0001-070.txt"));

        Assert.Equal((Rate, 90 * Rate), (kept.SampleRate, kept.Samples.Length));
        Assert.Equal(sound.Skip(70 * Rate).Take(90 * Rate).Select(s => MathF.Round(s, 3)), kept.Samples.Select(s => MathF.Round(s, 3)));
        Assert.Contains("letters    6, 5 of them backed", sheet, StringComparison.Ordinal);
        Assert.Contains("seconds    90.0", sheet, StringComparison.Ordinal);
        Assert.Contains("text       AAAAAB", sheet, StringComparison.Ordinal);
        Assert.Contains("cut from   piece 1, whose own sheet follows", sheet, StringComparison.Ordinal);
        Assert.EndsWith("the sheet of piece 1", sheet, StringComparison.Ordinal);
    }

    /// <summary>A call at the cut is one recording in two parts, the second naming the first; where the dial moved between, it is not.</summary>
    [Theory]
    [InlineData(7_055_000, 0, "kept-0001-268", 1)]
    [InlineData(7_055_100, 0, "kept-0001-268", 1)]
    [InlineData(7_055_101, 0, null, 0)]
    [InlineData(7_055_000, 1, null, 0)]
    public void ACallAcrossTheCut(long next, int missing, string? followsOn, int count)
    {
        var pieces = Lay(Letters(600, (298, 5)), 300, 300);

        pieces[1] = pieces[1] with { Radio = At7055 with { FrequencyHz = next }, FirstSample = pieces[1].FirstSample + missing };

        var sorter = Quick(pieces);

        Assert.Equal(count, sorter.KeptFrom(Session));
        Assert.Equal(count == 0 ? [] : ["kept-0001-268.wav", "kept-0002-000.wav"], Files("kept-*.wav"));

        if (followsOn is not null)
        {
            Assert.Equal((followsOn, 58.0, 32.0), (Kept("kept-0002-000").FollowsOn, Kept("kept-0002-000").Seconds, Kept(followsOn).Seconds));
        }
    }

    /// <summary>
    /// **EACH PIECE IS READ AT ITS OWN CW PITCH** (work instruction 609): a call goes on across a turned one, one from before the pitch was written down is
    /// read as at 600, and what is kept says the pitch and what of the filter was not read.
    /// </summary>
    [Fact]
    public void EachPieceIsReadAtItsOwnPitch()
    {
        using var moved = CwRules.Choose(CwRules.PitchMove);
        var pieces = Lay(Letters(900, (298, 5), (700, 5)), 300, 300, 300);
        var reader = new Laid(Rate);

        pieces[1] = pieces[1] with { Radio = At7055 with { PitchHz = 450, FilterHz = 1200 } };
        pieces[2] = pieces[2] with { Radio = At7055 with { PitchHz = 700, FilterHz = null } };

        using var sorter = new ParkSorter(Parked) { MakeReader = _ => reader };

        pieces.ForEach(sorter.Add);
        sorter.End(Session);
        sorter.SortAll();

        Assert.Equal([(0.0, 600.0), (300.0, 450.0), (600.0, 700.0)], reader.Turned);
        Assert.Equal((600.0, 450.0, 700.0), (Kept("kept-0001-268").PitchHz, Kept("kept-0002-000").PitchHz, Kept("kept-0003-070").PitchHz));
        Assert.Equal("kept-0001-268", Kept("kept-0002-000").FollowsOn);
        Assert.Contains("not read   nothing: DeepCW hears all of the filter", File.ReadAllText(Path.Combine(Session, "kept-0001-268.txt")), StringComparison.Ordinal);
        Assert.Contains("not read   0 to 150 Hz and 950 to 1050 Hz of the filter, where DeepCW does not hear", File.ReadAllText(Path.Combine(Session, "kept-0002-000.txt")), StringComparison.Ordinal);
        Assert.Contains("not read   not known, because the radio had not said its filter's width", File.ReadAllText(Path.Combine(Session, "kept-0003-070.txt")), StringComparison.Ordinal);
    }

    /// <summary>A recording from inside a later piece has its own time and its own sound, and goes on from nothing.</summary>
    [Fact]
    public void ALaterPieceHasItsOwnTime()
    {
        var sound = Letters(600, (100, 5), (420, 5));

        Quick(Lay(sound, 300, 300));

        var later = Kept("kept-0002-090");

        Assert.Equal((Now.AddSeconds(390), (string?)null, 90.0), (later.StartUtc, later.FollowsOn, later.Seconds));
        Assert.Equal([30.0, 31.0, 32.0, 33.0, 34.0], later.Letters.Select(l => l.At));
        Assert.Equal(0.5f, WavAudio.Read(Path.Combine(Session, "kept-0002-090.wav")).Samples[30 * Rate], 3);
    }

    /// <summary>
    /// **THE CHECK A DELETE RESTS ON.** A copy with one sample wrong, wherever it is, is not the sound, and neither is one that is a sample short or long.
    /// </summary>
    [Fact]
    public void ACopyThatIsNotTheSoundIsFound()
    {
        var sound = Enumerable.Range(0, 3 * Rate).Select(i => (i % 1000) / 2000f).ToArray();
        var from = Path.Combine(Captures, "from.wav");
        var copy = Path.Combine(Captures, "copy.wav");

        bool Same(Action<float[]>? spoil = null, int count = 20_000)
        {
            var samples = sound.AsSpan(1_000, count).ToArray();

            spoil?.Invoke(samples);
            WavAudio.Write(copy, new MonoAudio(Rate, samples));

            return ParkFiles.ReadsBack(from, 1_000, 20_000, copy);
        }

        Directory.CreateDirectory(Captures);
        WavAudio.Write(from, new MonoAudio(Rate, sound));
        Assert.True(Same());
        Assert.All([0, 7_999, 8_000, 15_999, 16_000, 19_999], at => Assert.False(Same(s => s[at] += 0.1f), $"sample {at}"));
        Assert.False(Same(s => (s[0], s[9_000]) = (0.9f, 0.9f)));
        Assert.False(Same(count: 19_999));
        Assert.False(Same(count: 20_001));
    }

    /// <summary>A file with any one thing in its header that Hamlet does not write is not read as a recording of Hamlet's.</summary>
    /// <param name="at">The byte.</param>
    /// <param name="value">What it is made.</param>
    [Theory]
    [InlineData(0, 'X')]
    [InlineData(36, 'X')]
    [InlineData(22, 2)]
    [InlineData(34, 8)]
    [InlineData(24, 0)]
    public void AHeaderThatIsNotOursIsNotRead(int at, int value)
    {
        var path = Lay(Letters(1), 1)[0].WavPath;
        var bytes = File.ReadAllBytes(path);

        ParkFiles.OpenWav(path).Stream.Dispose();
        bytes[at] = (byte)value;

        if (at == 24)
        {
            bytes.AsSpan(24, 4).Clear();
        }

        File.WriteAllBytes(path, bytes);
        Assert.Throws<InvalidDataException>(() => ParkFiles.OpenWav(path));
    }

    /// <summary>One stretch an hour of what is deleted is kept, from the middle of the longest, and never what was kept as Morse.</summary>
    [Fact]
    public void OneQuietStretchAnHour()
    {
        Quick(Lay(Letters(4200, (100, 5)), Enumerable.Repeat(300, 14).ToArray()));

        Assert.Equal(["quiet-0001-215.wav", "quiet-0013-135.wav"], Files("quiet-*"));
        Assert.Equal(30 * Rate, WavAudio.Read(Path.Combine(Session, "quiet", "quiet-0001-215.wav")).Samples.Length);
    }

    /// <summary>The quiet stretch is the sound at the second its name says, and not some other half minute that may have Morse in it.</summary>
    [Fact]
    public void AQuietStretchIsFromWhereItSays()
    {
        var sound = Letters(300, (100, 5));

        for (var i = 0; i < sound.Length; i++)
        {
            sound[i] += i / Rate / 10_000f;
        }

        Quick(Lay(sound, 300));

        var quiet = WavAudio.Read(Path.Combine(Session, "quiet", "quiet-0001-215.wav")).Samples;

        Assert.Equal((0.0215f, 0.0244f), (MathF.Round(quiet[0], 4), MathF.Round(quiet[^1], 4)));
    }

    /// <summary>A place where only the check readings had a letter is written once, in the recording it lies in, at its own second.</summary>
    [Fact]
    public void AMissedPlaceIsWrittenOnceWhereItIs()
    {
        var sound = Letters(600, (100, 5), (400, 5));

        foreach (var second in new[] { 20, 110, 310, 411 })
        {
            sound[second * Rate] = -0.5f;
        }

        Quick(Lay(sound, 300, 300));

        Assert.Equal(["kept-0001-070.wav", "kept-0002-070.wav"], Files("kept-*.wav"));
        Assert.Equal([40.0], ParkFiles.Load<ParkKept>(Path.Combine(Session, "kept-0001-070.json"))!.Missed!.Select(m => m.At));
        Assert.Equal([41.0], ParkFiles.Load<ParkKept>(Path.Combine(Session, "kept-0002-070.json"))!.Missed!.Select(m => m.At));
    }

    /// <summary>With less than half a minute left over there is nothing to keep as a check.</summary>
    [Fact]
    public void NoQuietStretchWhereNearlyAllWasKept()
    {
        Quick(Lay(Letters(119, (30, 5)), 119));

        Assert.Equal((90.0, 0.0, 29.0), (Of(1).KeptSeconds, Of(1).QuietSeconds, Of(1).DeletedSeconds));
        Assert.Empty(Files("quiet-*"));
    }

    /// <summary>A piece waits for the minute after it, and is still there until then.</summary>
    [Fact]
    public void APieceIsDecidedOnceTheMinuteAfterItIsRead()
    {
        var sorter = Quick(Lay(Letters(360), 300, 59), end: false);

        Assert.Equal(2, sorter.Left);
        Assert.Equal(2, Files("piece-*.wav").Length);
        sorter.End(Session);
        sorter.SortAll();
        Assert.Equal(0, sorter.Left);
        Assert.Empty(Files("piece-*.wav"));

        Directory.Delete(Session, true);
        Assert.Equal(1, Quick(Lay(Letters(360), 300, 60), end: false).Left);
        Assert.Equal(["piece-02.wav"], Files("piece-*.wav"));
    }

    /// <summary>A reader that fails leaves the sound whole and says why, and the pieces after it are sorted.</summary>
    [Fact]
    public void AReaderThatFailsKeepsThePieceWhole()
    {
        var pieces = Lay(Letters(600, (400, 5)), 300, 300);
        var made = 0;
        var sorter = new ParkSorter(Parked) { MakeReader = rate => made++ == 0 ? throw new InvalidOperationException("no reader") : new Laid(rate) };

        pieces.ForEach(sorter.Add);
        sorter.End(Session);
        sorter.SortAll();

        Assert.Equal(("no reader", 300.0, 0.0), (Of(1).KeptWhole, Of(1).HeardSeconds, Of(1).DeletedSeconds));
        Assert.Equal(["piece-01.wav"], Files("piece-*.wav"));
        Assert.Equal(["kept-0002-070.wav"], Files("kept-*.wav"));
        Assert.Equal(300, ParkSorter.SessionOf(Session).KeptWholeSeconds);
    }

    /// <summary>What an earlier Hamlet left is sorted at the next opening, and a piece it had recorded as sorted only loses its files.</summary>
    [Fact]
    public void WhatWasLeftIsSortedAndWhatWasSortedIsNotSortedTwice()
    {
        Lay(Letters(600, (400, 5)), 300, 300);
        ParkFiles.Save(Path.Combine(Session, ParkSession.FileName), new ParkSession([new ParkSorted(1, Now, 7_055_000, 300, 0, 30, 270, null, [])]));

        var sorter = new ParkSorter(Parked) { MakeReader = rate => new Laid(rate) };

        sorter.Recover();
        Assert.Equal(1, sorter.Left);
        Assert.Equal(["piece-02.wav"], Files("piece-*.wav"));
        sorter.SortAll();
        Assert.Equal(["kept-0002-070.wav"], Files("kept-*.wav"));
        Assert.Equal([1, 2], ParkSorter.SessionOf(Session).Pieces.Select(p => p.Number));
        Assert.Empty(Files("piece-*"));
    }

    /// <summary>In the app its thread gives way to everything; the tests that time it run it as any other, or a busy PC would fail them.</summary>
    [Fact]
    public void ItGivesWayToEverythingElse()
    {
        using var sorter = new ParkSorter(Parked);

        Assert.Equal(ThreadPriority.Lowest, sorter.Priority);
    }

    /// <summary>Its own thread sorts, tells of each, waits while the live reading needs the computer, and stops when Hamlet closes.</summary>
    [Fact]
    public void ItsThreadWaitsForTheLiveReading()
    {
        var may = false;
        var told = 0;
        var pieces = Lay(Letters(300, (100, 5)), 300);

        using (var sorter = new ParkSorter(Parked, () => Volatile.Read(ref may)) { MakeReader = rate => new Laid(rate), Sorted = () => Interlocked.Increment(ref told), Priority = ThreadPriority.Normal })
        {
            sorter.Start();
            pieces.ForEach(sorter.Add);
            sorter.End(Session);
            Assert.False(SpinWait.SpinUntil(() => sorter.Left == 0, 300), "it read while the live reading needed the computer");
            Volatile.Write(ref may, true);
            Assert.True(SpinWait.SpinUntil(() => Volatile.Read(ref told) == 2, TimeSpan.FromSeconds(20)), "it did not sort");
            Assert.Equal(1, sorter.KeptFrom(Session));
        }

        Assert.Empty(Files("piece-*"));
    }

    /// <summary>A reader that fails as the sound ends leaves every piece still undecided whole.</summary>
    [Fact]
    public void AReaderThatFailsAtTheEndKeepsWhatIsUndecided()
    {
        var sorter = new ParkSorter(Parked) { MakeReader = rate => new Laid(rate, fails: true) };

        Lay(Letters(100, (10, 5)), 50, 50).ForEach(sorter.Add);
        sorter.End(Session);
        sorter.SortAll();

        Assert.Equal(["the end failed", "the end failed"], ParkSorter.SessionOf(Session).Pieces.Select(p => p.KeptWhole));
        Assert.Equal(0, sorter.Left);
        Assert.Equal(2, Files("piece-*.wav").Length);
        Assert.Empty(Files("kept-*"));
    }

    /// <summary>A recording that cannot be written costs nothing: the piece it was to be cut from stays whole.</summary>
    [Fact]
    public void WhereTheMorseCannotBeWrittenThePieceStays()
    {
        var pieces = Lay(Letters(300, (100, 5)), 300);

        Directory.CreateDirectory(Path.Combine(Session, "kept-0001-070.wav.part"));

        var sorter = Quick(pieces);

        Assert.NotNull(Of(1).KeptWhole);
        Assert.Equal((300.0, 0.0), (Of(1).HeardSeconds, Of(1).DeletedSeconds));
        Assert.Equal(["piece-01.wav"], Files("piece-*.wav"));
        Assert.Equal(0, sorter.KeptFrom(Session));
    }

    /// <summary>What a sorting cut short by a crash had written is written afresh, not left beside the new.</summary>
    [Fact]
    public void WhatACutShortSortingWroteIsReplaced()
    {
        var pieces = Lay(Letters(300, (100, 5)), 300);

        File.WriteAllText(Path.Combine(Session, "kept-0001-042.wav"), "half");
        Quick(pieces);

        Assert.Equal(["kept-0001-070.wav"], Files("kept-*.wav"));
    }

    /// <summary>A piece somebody has open cannot be deleted; it is not sorted twice, and goes when Hamlet next opens.</summary>
    [Fact]
    public void APieceHeldOpenIsDeletedAtTheNextOpening()
    {
        var pieces = Lay(Letters(300, (100, 5)), 300);

        using (new FileStream(pieces[0].WavPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
        {
            Quick(pieces);
            Assert.Null(Of(1).KeptWhole);
            Assert.Equal(["piece-01.wav"], Files("piece-*"));
        }

        var next = new ParkSorter(Parked);

        next.Recover();
        Assert.Equal(0, next.Left);
        Assert.Empty(Files("piece-*"));
        Assert.Equal(["kept-0001-070.wav"], Files("kept-*.wav"));
    }

    /// <summary>A piece whose folder is not directly under the parked one is read, and nothing of it is deleted.</summary>
    [Fact]
    public void NothingIsDeletedOutsideTheParkedFolder()
    {
        var elsewhere = Path.Combine(Captures, "auto");
        var piece = Lay(Letters(60), 60)[0];

        Directory.Move(Session, elsewhere);
        Quick([piece with { Folder = elsewhere }]);

        Assert.True(File.Exists(Path.Combine(elsewhere, "piece-01.wav")));
        Assert.True(File.Exists(Path.Combine(elsewhere, "piece-01.txt")));
    }

    /// <summary>A file that is not a recording is said to be one Hamlet did not write, and one that is gone is said to have held nothing.</summary>
    [Fact]
    public void AFileThatIsNoRecordingIsLeft()
    {
        var pieces = Lay(Letters(60), 60);

        File.WriteAllBytes(pieces[0].WavPath, new byte[100]);
        Quick([pieces[0], pieces[0] with { Number = 7 }]);

        Assert.Equal(("not a recording Hamlet wrote", 0.0), (Of(1).KeptWhole, Of(1).HeardSeconds));
        Assert.Equal(0, Of(7).HeardSeconds);
        Assert.Equal(["piece-01.wav"], Files("piece-*.wav"));
    }

    /// <summary>With nothing ever recorded there is nothing to sort, and starting twice is starting once.</summary>
    [Fact]
    public void NothingToRecoverAndStartingTwice()
    {
        using var sorter = new ParkSorter(Parked);

        sorter.Recover();
        sorter.Start();
        sorter.Start();
        Assert.Equal(0, sorter.Left);
    }

    // Reads the letters laid by Letters: a second at a time, everything decided as soon as it is heard.
    private sealed class Laid(int rate, bool fails = false) : IBackedReader
    {
        private long _heard;

        // The CW pitch it was told, each time, and after how many seconds of sound.
        public List<(double Seconds, double PitchHz)> Turned { get; } = [];

        public void Turn(double pitchHz) => Turned.Add((_heard / (double)rate, pitchHz));

        public List<CwDecided> Decided { get; } = [];

        public List<(double Seconds, IReadOnlyList<CwReadingSaid> Said)> Missed { get; } = [];

        public double DecidedToSeconds => _heard / (double)rate;

        public void Push(ReadOnlySpan<float> samples)
        {
            foreach (var sample in samples)
            {
                if (sample > 0.2f)
                {
                    Decided.Add(new CwDecided(new CwDeepLetter(sample > 0.4f ? "A" : "B", _heard / (double)rate, 1, _heard / (double)rate, _heard / (double)rate, 600), sample > 0.4f));
                }

                if (sample < -0.4f)
                {
                    Missed.Add((_heard / (double)rate, [new CwReadingSaid(0.9, true, "T"), new CwReadingSaid(1.25, true, "T")]));
                }

                _heard++;
            }
        }

        public void Finish()
        {
            if (fails)
            {
                throw new InvalidOperationException("the end failed");
            }
        }
    }
}
