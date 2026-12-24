using Hamlet.RadioEngine.Audio;
using Hamlet.RadioEngine.Capture;
using Hamlet.RadioEngine.Tests.Cw;
using Xunit;
using Xunit.Abstractions;

namespace Hamlet.RadioEngine.Tests.Capture;

/// <summary>
/// **ONE NIGHT, FROM THE SORTER TO THE LIBRARY** (work instruction 608, task 5, HM-DEC-314): made calls, strong, weak and fast, over made hiss, sorted by the real
/// reader and sent by the real git to a repository on this PC's disk. With the network gone, to a public address, and twice. Its record is the report's picture of
/// what a night looks like. On neither standing line: it is the unit's proof, and the rules are held by the tests beside it.
/// </summary>
public sealed class OneNightInTheLibraryTrace(ITestOutputHelper output) : LibraryFolder
{
    [Fact]
    public void ANightGoesToTheLibrary()
    {
        var folder = Path.Combine(Parked, "2026-12-24-020000");
        var random = new Random(608);
        var sound = Enumerable.Range(0, 300 * Rate).Select(_ => (float)(0.1 * (random.NextDouble() - 0.5))).ToArray();

        foreach (var (at, text, loud) in new[] { (40, "CQ CQ DE W1AW W1AW K", 1.0), (215, "CQ TEST DE K1ABC K1ABC K 73 GL OM TU", 0.05) })
        {
            var call = TheDeepReaderTests.Call(Rate, text, noise: 0);

            for (var i = 0; i < call.Length; i++)
            {
                sound[(at * Rate) + i] += (float)(loud * call[i]);
            }
        }

        using (var sorter = new ParkSorter(Parked))
        {
            for (var n = 0; n < 2; n++)
            {
                var piece = new ParkPiece(n + 1, n * 150L * Rate, (n + 1) * 150L * Rate, Now.AddSeconds(n * 150), new ParkRadio(7_055_000, "CW", 500)) { Folder = folder };

                Directory.CreateDirectory(folder);
                WavAudio.Write(piece.WavPath, new MonoAudio(Rate, sound.AsSpan(n * 150 * Rate, 150 * Rate).ToArray()));
                File.WriteAllText(piece.PathOf(".txt"), "a made sheet");
                sorter.Add(piece);
            }

            sorter.End(folder);
            sorter.SortAll();
        }

        using var library = Library();

        void Send(string how)
        {
            library.SendNow();
            output.WriteLine($"{how}: {library.State.Doing}, {library.State.Reason}. {library.Line}");
        }

        Send("the network gone");
        Assert.Equal(("waiting", "no_answer"), (library.State.Doing, library.State.Reason));

        MakeRemote();
        Answers = LibraryAnswer.Public;
        Send("a public address");
        Assert.Equal(("refused", 0), (library.State.Doing, Commits()));

        Answers = LibraryAnswer.Private;
        Send("a private one");
        Assert.Equal(("sent", 1), (library.State.Doing, Commits()));

        var held = Git("ls-tree", "-r", "-l", "main");

        library.Wake();
        Send("again");
        File.Delete(Path.Combine(Parked, ParkLibrary.LedgerName));

        using (var forgetful = Library())
        {
            forgetful.SendNow();
        }

        Assert.Equal((1, held), (Commits(), Git("ls-tree", "-r", "-l", "main")));
        Assert.DoesNotContain("quiet", held, StringComparison.Ordinal);
        Assert.NotEmpty(Files("quiet-*"));

        foreach (var line in held.Split('\n', StringSplitOptions.RemoveEmptyEntries))
        {
            output.WriteLine(string.Join("  ", line.Split((char[])[' ', '\t'], StringSplitOptions.RemoveEmptyEntries).Skip(3)));
        }

        output.WriteLine(Text("index.csv"));
        output.WriteLine(Text("nights.txt"));

        foreach (var draft in Held().Where(h => h.EndsWith(ParkDraft.Extension, StringComparison.Ordinal)))
        {
            output.WriteLine(Text(draft));
        }
    }
}
