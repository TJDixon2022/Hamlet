using Hamlet.RadioEngine.Capture;
using Hamlet.RadioEngine.Cw;
using Hamlet.RadioEngine.Tests.Cw;
using Xunit;

namespace Hamlet.RadioEngine.Tests.Capture;

/// <summary>
/// **A DRAFT OF WHAT WAS SENT, AND CALLED ONE** (work instruction 608, task 2, HM-DEC-314): the letters every voting reading has, and each doubt with its time and
/// what each reading said, or that it had nothing.
/// </summary>
public sealed class TheDraftIsADraftTests : ParkPieces
{
    private static ParkLetter Agreed(string t, double at) => new(t, at, t != " ", t == " " ? null : 600);

    private static ParkKept Of(params ParkLetter[] letters)
        => new("kept-0001-070", new DateTime(2026, 12, 24, 2, 1, 10, DateTimeKind.Utc), 90, 7_055_000, "CW", 500, null, letters.Count(l => l.Backed), letters);

    /// <summary>The whole draft, word for word: it says what it is on its first line, and nowhere calls itself a truth.</summary>
    [Fact]
    public void ItSaysWhatEveryReadingHasAndWhatEachSaidWhereTheyDiffer()
    {
        var kept = Of(
            Agreed("D", 1), Agreed("E", 1.5), Agreed(" ", 1.8), Agreed("W", 2),
            new ParkLetter("A", 12.341, false, 600, [new ParkSaid(0.9, true, "E"), new ParkSaid(1.25, true, null)]),
            new ParkLetter("K", 13, false, 420, [new ParkSaid(0.9, false, null), new ParkSaid(1.25, true, "K<")])) with
        {
            Missed = [new ParkMissed(1.7, [new ParkSaid(0.9, true, "T"), new ParkSaid(1.25, true, "E")])],
        };

        Assert.Equal(
            """
            A DRAFT, AND NOT KNOWN TO BE WHAT WAS SENT. It is what Hamlet's readings made of this recording. Nobody has checked it by ear.

            recording  kept-0001-070
            started    2026-12-24 02:01:10 UTC
            readings   one network, three times: the sound as it was, and played at 0.90 and 1.25 times the speed
            agreed     3 of 5 letters, which is agreement between readings and not letters right
            text       DE(_) W(A)(K)
                       a letter in brackets is a doubt; (_) is where the sound as it was gave nothing and both others gave something

            doubts     seconds  as it was  at 0.90      at 1.25
                          1.70  nothing    T            E
                         12.34  A          E            nothing
                         13.00  K          cannot hear  K<

            """.ReplaceLineEndings(), ParkDraft.Text(kept));
        Assert.DoesNotContain("truth", ParkDraft.Text(kept), StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>A recording made before the readings' words were kept still has its draft, with what it has; and one with no doubt says so.</summary>
    [Fact]
    public void AnOldRecordingStillReads()
    {
        const string Old = """
            { "Name": "kept-0001-070", "StartUtc": "2026-12-24T02:01:10Z", "Seconds": 90, "FrequencyHz": 7055000, "Mode": "CW", "FilterHz": 500, "FollowsOn": null,
              "BackedLetters": 1, "Letters": [ { "T": "E", "At": 1.5, "Backed": true, "Hz": 600 }, { "T": "T", "At": 2.5, "Backed": false, "Hz": 600 } ] }
            """;

        Directory.CreateDirectory(Session);
        File.WriteAllText(Path.Combine(Session, "kept-0001-070.json"), Old);

        var text = ParkDraft.Text(Kept("kept-0001-070"));

        Assert.Contains("text       E(T)", text, StringComparison.Ordinal);
        Assert.Contains("             2.50  T          not kept     not kept", text, StringComparison.Ordinal);
        Assert.Contains("made before Hamlet kept what each reading said", text, StringComparison.Ordinal);
        Assert.EndsWith("doubts     none" + Environment.NewLine, ParkDraft.Text(Of(Agreed("E", 1))), StringComparison.Ordinal);
        Assert.DoesNotContain("made before", ParkDraft.Text(Of(Agreed("E", 1))), StringComparison.Ordinal);
    }

    /// <summary>Beside each stretch from the sorting on, and gone with it when he deletes it. What is kept, and what is backed, is as it was.</summary>
    [Fact]
    public void TheSorterWritesItBesideTheRecording()
    {
        using var sorter = Sort(Lay(Hiss(60, (10, "CQ CQ DE W1AW W1AW K")), 60));

        var kept = Kept("kept-0001-000");

        Assert.Equal(["kept-0001-000.draft.txt", "kept-0001-000.json", "kept-0001-000.txt", "kept-0001-000.wav"], Files("kept-*"));
        Assert.Equal(ParkDraft.Text(kept), File.ReadAllText(Path.Combine(Session, "kept-0001-000.draft.txt")));
        Assert.All(kept.Letters, l => Assert.Equal(!l.Backed && l.T != " ", l.Said is not null));
        Assert.All(kept.Letters.Where(l => l.Said is not null), l => Assert.Equal([0.9, 1.25], l.Said!.Select(s => s.Speed)));
        Assert.NotNull(kept.Missed);
        Assert.True(ParkCatches.Delete(Parked, ParkCatches.Read(Parked, null).Catches[0]));
        Assert.Empty(Files("kept-*"));
    }

    /// <summary>
    /// What the readings said is what they said: over a recording of a real hand each doubt has a voting reading that did not have the letter, each backed letter has
    /// none, and no reading is quoted for a letter that stands at another's place. Handed over a second at a time, as the sorter does, it is the same, and no place is
    /// said twice.
    /// </summary>
    [Fact]
    public void WhatEachReadingSaidAccountsForEveryDoubt()
    {
        var audio = Hamlet.RadioEngine.Audio.WavAudio.Read(TheOwnersRecordingReadsTests.Wav("cw-2026-10-03-143951"));
        var readers = new[] { audio.SampleRate, audio.Samples.Length }.AsParallel().AsOrdered().Select(block =>
        {
            var one = new CwBackedReader(audio.SampleRate);

            foreach (var some in audio.Samples.Chunk(block))
            {
                one.Push(some);
            }

            one.Finish();

            return one;
        }).ToList();
        var reader = readers[0];

        Assert.NotEmpty(reader.Missed);
        Assert.Equal(reader.Missed.Select(m => m.Seconds).Distinct().Order(), reader.Missed.Select(m => m.Seconds));
        Assert.Equal(readers[1].Missed.Select(m => m.Seconds), reader.Missed.Select(m => m.Seconds));
        Assert.Equal(readers[1].Decided.Select(d => (d.Letter.Text, d.Letter.Seconds, d.Backed)), reader.Decided.Select(d => (d.Letter.Text, d.Letter.Seconds, d.Backed)));

        var doubts = reader.Decided.Where(l => !l.Letter.IsSpace && !l.Backed).ToList();

        Assert.NotEmpty(doubts);
        Assert.All(doubts, d => Assert.Contains(d.Said!, s => s.Votes && s.Text != d.Letter.Text));
        Assert.All(reader.Decided.Where(l => l.Letter.IsSpace || l.Backed), l => Assert.Null(l.Said));
        Assert.All(reader.Missed, m => Assert.DoesNotContain(reader.Decided, l => !l.Letter.IsSpace && Math.Abs(l.Letter.Seconds - m.Seconds) <= CwCheckReadings.NearSeconds));
        Assert.All(reader.Missed, m => Assert.All(m.Said, s => Assert.False(string.IsNullOrEmpty(s.Text))));
    }
}
