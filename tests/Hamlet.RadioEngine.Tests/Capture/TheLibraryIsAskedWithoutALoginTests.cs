using System.Diagnostics;
using System.Net;
using Hamlet.RadioEngine.Capture;
using Xunit;

namespace Hamlet.RadioEngine.Tests.Capture;

/// <summary>
/// **ASKED WITHOUT A LOGIN, THE LIBRARY MUST NOT ANSWER, AND GIT NEVER ASKS FOR ONE** (work instruction 608, task 1, HM-DEC-314), against a server on this PC.
/// </summary>
public sealed class TheLibraryIsAskedWithoutALoginTests : IDisposable
{
    private readonly HttpListener _server = new();
    private readonly string _address;
    private readonly List<string?> _logins = [];
    private int _status = 200;
    private string _type = "application/x-git-upload-pack-advertisement";
    private bool _silent;

    public TheLibraryIsAskedWithoutALoginTests()
    {
        // A port nobody has: Windows names one, and it is let go again for the server to take.
        var probe = new System.Net.Sockets.TcpListener(IPAddress.Loopback, 0);

        probe.Start();
        _address = $"http://localhost:{((IPEndPoint)probe.LocalEndpoint).Port}/a/library";
        probe.Stop();
        _server.Prefixes.Add(_address[..^"a/library".Length]);
        _server.Start();
        _ = Task.Run(AnswerAsync);
    }

    public void Dispose() => _server.Close();

    private async Task AnswerAsync()
    {
        while (_server.IsListening)
        {
            var context = await _server.GetContextAsync();

            lock (_logins)
            {
                _logins.Add(context.Request.Headers["Authorization"]);
            }

            if (_silent)
            {
                continue;
            }

            context.Response.StatusCode = _status;
            context.Response.ContentType = _type;

            if (_status == 401)
            {
                context.Response.Headers["WWW-Authenticate"] = "Basic realm=\"library\"";
            }

            context.Response.Close();
        }
    }

    /// <summary>
    /// Only a plain "sign in first" is private. A git answer is public, and anything else, a hotel's sign-in page or a server that is refusing everybody just now,
    /// says nothing about who can read it, so nothing is sent.
    /// </summary>
    [Theory]
    [InlineData(200, "application/x-git-upload-pack-advertisement", LibraryAnswer.Public)]
    [InlineData(200, "text/html", LibraryAnswer.NoAnswer)]
    [InlineData(401, "text/plain", LibraryAnswer.Private)]
    [InlineData(403, "text/plain", LibraryAnswer.NoAnswer)]
    [InlineData(404, "text/plain", LibraryAnswer.NoAnswer)]
    [InlineData(500, "text/plain", LibraryAnswer.NoAnswer)]
    public void WhatEachAnswerMeans(int status, string type, LibraryAnswer means)
    {
        (_status, _type) = (status, type);

        Assert.Equal(means, LibraryGate.Ask(_address, CancellationToken.None));
        Assert.Equal([null], _logins);
    }

    [Fact]
    public void AServerThatIsNotThereIsNoAnswer()
    {
        _server.Close();
        Assert.Equal(LibraryAnswer.NoAnswer, LibraryGate.Ask(_address, CancellationToken.None));
    }

    /// <summary>A server that wants a login gets none and no window opens: git comes back at once, saying it was not let in.</summary>
    [Fact]
    public void GitIsNotLetInAndAsksNobody()
    {
        _status = 401;

        var git = new LibraryGit("git", Path.GetTempPath(), CancellationToken.None);
        var clock = Stopwatch.StartNew();
        var said = git.Run(TimeSpan.FromSeconds(60), null, "ls-remote", _address);

        Assert.Equal(LibraryFault.NotLetIn, said.Fault);
        Assert.InRange(clock.Elapsed.TotalSeconds, 0, 50);
    }

    /// <summary>A server that never answers is given up at the limit, and git with it; so is one under way when Hamlet closes.</summary>
    [Fact]
    public void EveryCallHasALimit()
    {
        _silent = true;

        var clock = Stopwatch.StartNew();

        Assert.Equal(LibraryFault.NoAnswer, new LibraryGit("git", Path.GetTempPath(), CancellationToken.None).Run(TimeSpan.FromSeconds(1), null, "ls-remote", _address).Fault);

        using var closing = new CancellationTokenSource(TimeSpan.FromSeconds(1));

        Assert.Throws<OperationCanceledException>(() => new LibraryGit("git", Path.GetTempPath(), closing.Token).Run(TimeSpan.FromMinutes(5), null, "ls-remote", _address));
        Assert.InRange(clock.Elapsed.TotalSeconds, 1, 40);
    }

    /// <summary>Every way git has of asking a person is shut, for every call.</summary>
    [Fact]
    public void EveryWayOfAskingIsShut()
    {
        var start = new LibraryGit("git", Path.GetTempPath(), CancellationToken.None).StartOf(["fetch"]);

        Assert.Equal(("0", "never", string.Empty), (start.Environment["GIT_TERMINAL_PROMPT"], start.Environment["GCM_INTERACTIVE"], start.Environment["GIT_ASKPASS"]));
        Assert.False(start.Environment.ContainsKey("SSH_ASKPASS"));
        Assert.True(start is { CreateNoWindow: true, UseShellExecute: false });
        Assert.Contains("core.askPass=", start.ArgumentList);
        Assert.Contains(start.ArgumentList, a => a.StartsWith("core.hooksPath=", StringComparison.Ordinal));
        Assert.Equal("fetch", start.ArgumentList[^1]);

        // Its words are told apart in English, a commit names nobody, and nothing goes on behind it.
        Assert.Equal(("C", "ssh -oBatchMode=yes"), (start.Environment["LC_ALL"], start.Environment["GIT_SSH_COMMAND"]));
        Assert.All(["GIT_AUTHOR_NAME", "GIT_COMMITTER_NAME"], n => Assert.Equal("Hamlet", start.Environment[n]));
        Assert.All(["GIT_AUTHOR_EMAIL", "GIT_COMMITTER_EMAIL"], n => Assert.Equal("hamlet@localhost", start.Environment[n]));
        Assert.All(["credential.interactive=false", "gc.auto=0", "maintenance.auto=false", "http.lowSpeedLimit=1000", "http.lowSpeedTime=60"], s => Assert.Contains(s, start.ArgumentList));
        Assert.All(["GIT_DIR", "GIT_WORK_TREE", "GIT_INDEX_FILE"], n => Assert.False(start.Environment.ContainsKey(n)));
    }
}
