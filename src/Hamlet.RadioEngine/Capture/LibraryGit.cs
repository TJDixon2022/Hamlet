using System.ComponentModel;
using System.Diagnostics;
using System.Text;

namespace Hamlet.RadioEngine.Capture;

/// <summary>Why a call to git did not do what was asked (work instruction 608).</summary>
internal enum LibraryFault
{
    /// <summary>It did.</summary>
    None,

    /// <summary>There is no git on this PC.</summary>
    NoGit,

    /// <summary>The library wants a login this PC does not have.</summary>
    NotLetIn,

    /// <summary>The library was not reached, or not in time.</summary>
    NoAnswer,
}

/// <summary>What a call to git gave.</summary>
/// <param name="Fault">Why it failed, or none.</param>
/// <param name="Out">What it printed.</param>
internal readonly record struct LibrarySaid(LibraryFault Fault, string Out);

/// <summary>
/// The PC's own git and its own login (work instruction 608, HM-DEC-314). **IT CAN ASK NOBODY ANYTHING**: every way git has of asking for a name or a key is
/// shut, a window included, and every call has a limit after which it and all it started are stopped.
/// </summary>
/// <param name="program">Git.</param>
/// <param name="folder">Where it works.</param>
/// <param name="closing">Hamlet is closing.</param>
internal sealed class LibraryGit(string program, string folder, CancellationToken closing)
{
    // What git, Windows' credential manager and the servers say where a login is missing or wrong, in English: LC_ALL sees to that.
    private static readonly string[] NotLetInWords =
        ["authentication failed", "could not read username", "could not read password", "terminal prompts disabled", "unable to get password",
        "interactivity has been disabled", "repository not found", "error: 403", "permission to", "access denied"];

    /// <summary>Run git once.</summary>
    /// <param name="limit">The longest it may take.</param>
    /// <param name="input">What it reads, or null.</param>
    /// <param name="args">What to do.</param>
    /// <returns>What it gave.</returns>
    /// <exception cref="OperationCanceledException">Hamlet is closing.</exception>
    public LibrarySaid Run(TimeSpan limit, string? input, params string[] args)
    {
        closing.ThrowIfCancellationRequested();

        using var git = new Process { StartInfo = StartOf(args) };

        try
        {
            git.Start();
        }
        catch (Win32Exception)
        {
            return new LibrarySaid(LibraryFault.NoGit, string.Empty);
        }

        using var late = CancellationTokenSource.CreateLinkedTokenSource(closing);

        late.CancelAfter(limit);

        try
        {
            var printed = git.StandardOutput.ReadToEndAsync(late.Token);
            var complained = git.StandardError.ReadToEndAsync(late.Token);

            git.StandardInput.Write(input ?? string.Empty);
            git.StandardInput.Close();
            git.WaitForExitAsync(late.Token).GetAwaiter().GetResult();

            var said = printed.GetAwaiter().GetResult();
            var error = complained.GetAwaiter().GetResult();

            return git.ExitCode == 0 ? new LibrarySaid(LibraryFault.None, said)
                : new LibrarySaid(NotLetInWords.Any(w => error.Contains(w, StringComparison.OrdinalIgnoreCase)) ? LibraryFault.NotLetIn : LibraryFault.NoAnswer, said);
        }
        catch (Exception error) when (error is OperationCanceledException or IOException)
        {
            Stop(git);
            closing.ThrowIfCancellationRequested();

            return new LibrarySaid(LibraryFault.NoAnswer, string.Empty);
        }
    }

    /// <summary>How git is started.</summary>
    /// <param name="args">What to do.</param>
    /// <returns>The start.</returns>
    internal ProcessStartInfo StartOf(string[] args)
    {
        var start = new ProcessStartInfo(program)
        {
            WorkingDirectory = folder,
            CreateNoWindow = true,
            UseShellExecute = false,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardInputEncoding = new UTF8Encoding(false),
            StandardOutputEncoding = Encoding.UTF8,
        };

        foreach (var (name, value) in new[]
        {
            ("GIT_TERMINAL_PROMPT", "0"), ("GCM_INTERACTIVE", "never"), ("GIT_ASKPASS", string.Empty), ("GIT_SSH_COMMAND", "ssh -oBatchMode=yes"), ("LC_ALL", "C"),
            ("GIT_AUTHOR_NAME", "Hamlet"), ("GIT_AUTHOR_EMAIL", "hamlet@localhost"), ("GIT_COMMITTER_NAME", "Hamlet"), ("GIT_COMMITTER_EMAIL", "hamlet@localhost"),
        })
        {
            start.Environment[name] = value;
        }

        // Another program's idea of where the repository is, or of a window to ask in, is not taken over.
        foreach (var name in new[] { "SSH_ASKPASS", "GIT_DIR", "GIT_WORK_TREE", "GIT_INDEX_FILE" })
        {
            start.Environment.Remove(name);
        }

        // No window to ask in, no hook of the PC's, nothing left running behind it, and a line gone dead for a minute is given up.
        foreach (var setting in new[]
        {
            "core.askPass=", "credential.interactive=false", "core.hooksPath=" + Path.Combine(folder, "no-hooks"), "gc.auto=0", "maintenance.auto=false",
            "http.lowSpeedLimit=1000", "http.lowSpeedTime=60",
        })
        {
            start.ArgumentList.Add("-c");
            start.ArgumentList.Add(setting);
        }

        Array.ForEach(args, start.ArgumentList.Add);

        return start;
    }

    private static void Stop(Process git)
    {
        try
        {
            git.Kill(entireProcessTree: true);
            git.WaitForExit(TimeSpan.FromSeconds(5));
        }
        catch (Exception error) when (error is InvalidOperationException or Win32Exception or AggregateException)
        {
            // It ended by itself in between.
        }
    }
}
