using Hamlet.RadioEngine.Audio;
using Xunit;

namespace Hamlet.RadioEngine.Tests.Cw.Measure;

/// <summary>
/// **THE EXAM STAYS SHUT** (work instruction 610, task 4): the ordinary command refuses it, opening it is written in the tree, a changed key shows, and nothing
/// of PRACTICE or from a reader of Hamlet's gets in. The sound and callsigns here are made up, in a folder of the test's own.
/// </summary>
public sealed class TheExamIsShutTests : IDisposable
{
    private static readonly (IReadOnlySet<string>, IReadOnlyList<string>) NoPractice = (new HashSet<string>(), []);
    private static readonly CwSetting Shipped = new(CwPrinting.DeepCw, false);
    private readonly string _root = Directory.CreateTempSubdirectory("hamlet-exam-").FullName;
    private readonly string _folder;
    private readonly string _list;
    private readonly CwExam _exam;

    public TheExamIsShutTests()
    {
        _folder = Directory.CreateDirectory(Path.Combine(_root, "exam")).FullName;
        _list = Path.Combine(_root, "EXAM.md");
        _exam = new CwExam(_list);
    }

    public void Dispose() => Directory.Delete(_root, recursive: true);

    private void Put(string name, string text, string sender = "QQ1AAA", string kind = "hand", string from = "by ear", int length = 800)
    {
        WavAudio.Write(Path.Combine(_folder, name + ".wav"), new MonoAudio(8000, new float[length]));
        File.WriteAllText(Path.Combine(_folder, name + ".key.txt"), $"sender {sender}\nkind {kind}\nkey {from}\ntext {text}\n");
    }

    // A reading that got every letter right, and says it was asked.
    private static Func<IReadOnlyList<CwKeyedSound>, IReadOnlyDictionary<CwSetting, IReadOnlyList<CwSoundCount>>> Perfect(Action? asked = null) => sounds =>
    {
        asked?.Invoke();

        return new Dictionary<CwSetting, IReadOnlyList<CwSoundCount>>
        {
            [Shipped] = sounds.Select(s => new CwSoundCount(
                CwMeasure.BySender(s.Keys.Select(k => new CwSenderCount(k.Sender, k.Kind, k.Group, k.KeyFrom, k.Text.Letters.Length, k.Text.Letters.Length, 0, 0, 0, 0, 0, 0, 0, 0, 0))), 0, 0, 0)).ToList(),
        };
    };

    [Fact]
    public void WhatIsSealedIsFingerprintsAndNothingElse()
    {
        Put("one", "CQ DE QQ1AAA");
        Put("two", "TEST DE QQ2BBB", "QQ2BBB", length: 900);

        Assert.Equal(2, _exam.Seal(_folder, NoPractice));
        Assert.Equal(0, _exam.Seal(_folder, NoPractice));

        var tree = File.ReadAllText(_list);

        Assert.Equal(2, _exam.Sealed().Count);
        Assert.Equal(CwExam.Fingerprint(Path.Combine(_folder, "one.key.txt")), _exam.Sealed()[CwExam.Fingerprint(Path.Combine(_folder, "one.wav"))]);
        Assert.DoesNotContain("QQ1AAA", tree, StringComparison.Ordinal);
        Assert.DoesNotContain("one", tree.Split('\n').Where(l => l.StartsWith("| ", StringComparison.Ordinal)).Skip(1).Take(3).Aggregate(string.Concat), StringComparison.Ordinal);
        Assert.DoesNotContain(_folder, tree, StringComparison.Ordinal);
    }

    [Fact]
    public void TheOrdinaryCommandRefusesIt()
    {
        Put("one", "CQ DE QQ1AAA");
        _exam.Refuse(_folder);
        _exam.Seal(_folder, NoPractice);

        Assert.Throws<ArgumentException>(() => _exam.Refuse(_folder));

        // By its marker, from a folder within it, and by its fingerprint where the marker is gone and the file has another name.
        Assert.Throws<ArgumentException>(() => _exam.Refuse(Directory.CreateDirectory(Path.Combine(_folder, "a part")).FullName));

        var copy = Directory.CreateDirectory(Path.Combine(_root, "copy")).FullName;

        File.Copy(Path.Combine(_folder, "one.wav"), Path.Combine(copy, "practice.wav"));
        Assert.Throws<ArgumentException>(() => _exam.Refuse(copy));

        // And the command itself, which leaves nothing behind but the refusal.
        using var output = new StringWriter();
        using var log = new StringWriter();

        Assert.Equal(1, CwMeasureCommand.Run(["score", _folder], output, log));
        Assert.Contains("that folder is EXAM", log.ToString(), StringComparison.Ordinal);
        Assert.Empty(output.ToString());
        Assert.Equal(1, CwMeasureCommand.Run(["exam", "open", _folder], output, log));
        Assert.Contains(CwExam.Opens, log.ToString(), StringComparison.Ordinal);
    }

    [Fact]
    public void AnOpeningIsWrittenBeforeItIsRead()
    {
        Put("one", "CQ DE QQ1AAA");
        _exam.Seal(_folder, NoPractice);

        var during = string.Empty;
        var table = _exam.Open(_folder, [Shipped], new DateTime(2027, 1, 2, 3, 4, 0, DateTimeKind.Utc), "abcdef12", Perfect(() => during = File.ReadAllText(_list)));

        Assert.EndsWith("| 2027-01-02 03:04 | abcdef12 | DeepCW, the move off | opened, no score |\n", during, StringComparison.Ordinal);
        Assert.EndsWith("| 2027-01-02 03:04 | abcdef12 | DeepCW, the move off | DeepCW, the move off: hand 100% of 10 |\n", File.ReadAllText(_list), StringComparison.Ordinal);
        Assert.DoesNotContain("QQ1AAA", table, StringComparison.Ordinal);
        Assert.Single(_exam.Sealed());

        // One that fails is an opening still, and what was sealed stays.
        Assert.Throws<IOException>(() => _exam.Open(_folder, [Shipped], new DateTime(2027, 1, 3, 0, 0, 0, DateTimeKind.Utc), "abcdef12", _ => throw new IOException()));
        Assert.EndsWith("opened, no score |\n", File.ReadAllText(_list), StringComparison.Ordinal);
        Assert.Contains("hand 100% of 10", File.ReadAllText(_list), StringComparison.Ordinal);
    }

    [Fact]
    public void AChangedKeyShows()
    {
        Put("one", "CQ DE QQ1AAA");
        _exam.Seal(_folder, NoPractice);
        Put("one", "CQ DE QQ1AAB");

        Assert.Throws<ArgumentException>(() => _exam.Open(_folder, [Shipped], DateTime.UnixEpoch, "x", Perfect()));
        Assert.Throws<ArgumentException>(() => _exam.Seal(_folder, NoPractice));
        Assert.DoesNotContain("1970", File.ReadAllText(_list), StringComparison.Ordinal);
    }

    /// <summary>Somebody who hears a doubtful letter writes beside the key, not in it: the key is the one sealed, and the range narrows.</summary>
    [Fact]
    public void WhatIsHeardChangesNoKey()
    {
        Put("one", "CQ DE QQ1A{?}A");
        _exam.Seal(_folder, NoPractice);
        File.WriteAllText(Path.Combine(_folder, "one.heard.txt"), "1 A\n");
        _exam.Open(_folder, [Shipped], DateTime.UnixEpoch, "x", sounds =>
        {
            Assert.DoesNotContain(true, sounds.Single().Keys.Single().Text.Doubtful);

            return Perfect()(sounds);
        });
    }

    [Theory]
    [InlineData("CQ DE QQ1AAA", "QQ1AAA", "hand", "DeepCW")]
    [InlineData("CQ DE QQ1AAA", "QQ1AAA", "hand", "")]
    [InlineData("CQ DE QQ1AAA", "QQ1AAA", "made hand", "by ear")]
    [InlineData("CQ DE QQ9ZZZ", "QQ9ZZZ", "hand", "by ear")]
    [InlineData("UR 599 QQ9ZZZ", "somebody", "unknown", "the second method")]
    [InlineData("AND W1AW", "W1AW", "hand", "by ear")]
    [InlineData("NOW PREDICTED SUNSPOT NUMBERS FOR THE WEEK ARE", "W1AW", "computer", "published text")]
    public void WhatIsInPracticeOrFromHamletDoesNotGetIn(string text, string sender, string kind, string from)
    {
        Put("one", text, sender, kind, from);

        Assert.Throws<ArgumentException>(() => _exam.Seal(_folder, (new HashSet<string>(), ["QQ9ZZZ CQ CQ DE QQ9ZZZ", "W1AW PREDICTED SUNSPOT NUMBERS FOR THE"])));
        Assert.Empty(_exam.Sealed());
    }

    [Fact]
    public void W1awMayBeInItOnTextThatIsNotInPractice()
    {
        Put("one", "QST DE W1AW THE KEPLERIAN BULLETIN", "W1AW", "computer", "published text");

        Assert.Equal(1, _exam.Seal(_folder, (new HashSet<string>(), ["W1AW PREDICTED SUNSPOT NUMBERS FOR THE"])));
        Assert.Throws<ArgumentException>(() => new CwExam(Path.Combine(_root, "other.md")).Seal(_folder, (new HashSet<string> { CwExam.Fingerprint(Path.Combine(_folder, "one.wav")) }, [])));
    }

    [Fact]
    public void AnExamInARepositoryIsRefused()
    {
        Put("one", "CQ DE QQ1AAA");
        Directory.CreateDirectory(Path.Combine(_root, ".git"));

        Assert.Throws<ArgumentException>(() => _exam.Seal(_folder, NoPractice));
        Assert.Throws<ArgumentException>(() => _exam.Open(_folder, [Shipped], DateTime.UnixEpoch, "x", Perfect()));
    }

    [Fact]
    public void WhatItHoldsIsCounted()
    {
        Put("one", "CQ DE QQ1AAA");
        Put("two", "R{?} QQ1AAA");
        Put("three", "QST DE W1AW", "W1AW", "computer", "published text");
        WavAudio.Write(Path.Combine(_folder, "four.wav"), new MonoAudio(8000, new float[80]));

        Assert.Equal(
            "computer: 1 senders, 9 letters, 0 of them doubtful\nhand: 1 senders, 18 letters, 1 of them doubtful\nunknown: 0 senders, 0 letters, 0 of them doubtful\nrecordings with no key: 1",
            CwExam.Holding(_folder));
        Assert.Contains("hand: 0 senders", CwExam.Holding(Path.Combine(_root, "none")), StringComparison.Ordinal);
    }

    [Fact]
    public void TheTreesListIsAsTheCommandWritesIt()
        => Assert.StartsWith(CwExam.Empty[..CwExam.Empty.IndexOf("|---|---|", StringComparison.Ordinal)], File.ReadAllText(Path.Combine(CwFixtures.Folder, "EXAM.md")).ReplaceLineEndings("\n"), StringComparison.Ordinal);
}
