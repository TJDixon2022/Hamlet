using System.Diagnostics;
using Hamlet.RadioEngine.Audio;
using Hamlet.RadioEngine.Capture;

namespace Hamlet.RadioEngine.Tests.Capture;

/// <summary>
/// A library on this PC's own disk and made nights to send to it (work instruction 608, HM-DEC-314). **Never a real one**: every address here is a folder
/// of the test's own, and what the address answers without a login is said by the test.
/// </summary>
public abstract class LibraryFolder : ParkFolder
{
    private protected const int Rate = ParkRecorder.Rate;

    /// <summary>The library: a bare repository, as a server keeps one.</summary>
    protected string Remote => Path.Combine(Captures, "remote.git");

    /// <summary>What the address answers without a login.</summary>
    private protected LibraryAnswer Answers { get; set; } = LibraryAnswer.Private;

    /// <summary>How many times it was asked without one.</summary>
    protected int Asked { get; private set; }

    /// <summary>Make the library, empty.</summary>
    protected void MakeRemote()
    {
        Directory.CreateDirectory(Remote);
        Git("init", "-q", "--bare", "-b", "main");
        Git("config", "uploadpack.allowFilter", "true");
    }

    private protected ParkLibrary Library()
    {
        var library = new ParkLibrary(Parked, () => Now)
        {
            Ask = (_, _) =>
            {
                Asked++;
                return Answers;
            },
            AnyAddress = true,
        };

        library.Use(Remote);

        return library;
    }

    /// <summary>One stretch of a night: made sound, its sheet and its letters, one in lower case doubted.</summary>
    /// <param name="session">The session.</param>
    /// <param name="name">The recording.</param>
    /// <param name="text">Its text.</param>
    /// <param name="seconds">How long.</param>
    /// <param name="followsOn">What it goes on from.</param>
    /// <returns>Its path without an extension.</returns>
    protected string Keep(string session, string name, string text, int seconds = 2, string? followsOn = null)
    {
        var folder = Path.Combine(Parked, session);
        var random = new Random(name.GetHashCode(StringComparison.Ordinal));
        var letters = text.Select((c, n) => new ParkLetter(char.ToUpperInvariant(c).ToString(), n * 0.1, char.IsUpper(c) || char.IsDigit(c), c == ' ' ? null : 600)).ToList();
        var path = Path.Combine(folder, name);

        Directory.CreateDirectory(folder);
        WavAudio.Write(path + ".wav", new MonoAudio(Rate, Enumerable.Range(0, seconds * Rate).Select(_ => (float)(random.NextDouble() - 0.5)).ToArray()));
        File.WriteAllText(path + ".txt", "the sheet of " + name);
        ParkFiles.Save(path + ".json", new ParkKept(name, Now, seconds, 7_055_000, "CW", 500, followsOn, letters.Count(l => l.Backed), letters));

        return path;
    }

    /// <summary>What the library holds, in order.</summary>
    /// <returns>The paths.</returns>
    protected string[] Held() => Git("ls-tree", "-r", "--name-only", "main").Split('\n', StringSplitOptions.RemoveEmptyEntries);

    /// <summary>How many times something was added to it.</summary>
    /// <returns>How many.</returns>
    protected int Commits() => int.Parse(Git("rev-list", "--count", "--all").Trim(), System.Globalization.CultureInfo.InvariantCulture);

    /// <summary>A text file in the library.</summary>
    /// <param name="path">Its path there.</param>
    /// <returns>What it says.</returns>
    protected string Text(string path) => Git("show", "main:" + path);

    /// <summary>Run git on the library, as somebody looking at it would.</summary>
    /// <param name="args">What to do.</param>
    /// <returns>What it said.</returns>
    protected string Git(params string[] args)
    {
        var start = new ProcessStartInfo("git") { WorkingDirectory = Remote, RedirectStandardOutput = true, RedirectStandardError = true, CreateNoWindow = true };

        Array.ForEach(args, start.ArgumentList.Add);

        using var git = Process.Start(start)!;
        var said = git.StandardOutput.ReadToEnd();

        git.WaitForExit();

        return said;
    }

    /// <inheritdoc/>
    protected override void Dispose(bool disposing)
    {
        // Git marks what it stores read-only, and Windows will not delete that.
        if (Directory.Exists(Captures))
        {
            foreach (var file in Directory.GetFiles(Captures, "*", SearchOption.AllDirectories))
            {
                File.SetAttributes(file, FileAttributes.Normal);
            }
        }

        base.Dispose(disposing);
    }
}
