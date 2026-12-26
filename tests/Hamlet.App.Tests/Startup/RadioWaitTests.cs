using Hamlet.App.Startup;
using Xunit;

namespace Hamlet.App.Tests.Startup;

/// <summary>When the radio is looked for, where, and when it counts as having been off (work instruction 610, HM-DEC-316).</summary>
public sealed class RadioWaitTests
{
    private static readonly DateTime Opened = new(2026, 12, 26, 1, 0, 0, DateTimeKind.Utc);

    private static DateTime At(double seconds) => Opened.AddSeconds(seconds);

    // What is asked in so many seconds, a look a second.
    private static List<(int Second, string Port)> Asked(RadioWait wait, int from, int to, string remembered, params string[] ports)
        => Enumerable.Range(from, to - from).Select(s => (Second: s, Port: wait.Next(At(s), remembered, ports, []))).Where(a => a.Port is not null).Select(a => (a.Second, a.Port!)).ToList();

    /// <summary>The radio's own port is asked every ten seconds for as long as it takes, and another only once five minutes have gone by, and then once in five.</summary>
    [Fact]
    public void ItsOwnPortOftenAndAnotherRarely()
    {
        var asked = Asked(new RadioWait(Opened, false), 0, 1000, "COM3", "COM3", "COM7");

        Assert.Equal([0, 10, 20, 30], asked.Where(a => a.Port == "COM3").Take(4).Select(a => a.Second));
        Assert.InRange(asked.Count(a => a.Port == "COM3"), 95, 100);
        Assert.Equal(3, asked.Count(a => a.Port == "COM7"));
        Assert.True(asked.First(a => a.Port == "COM7").Second is >= 300 and <= 302);
    }

    /// <summary>With its own port gone, each other is asked at once and then left for five minutes; one that appears is asked as it appears.</summary>
    [Fact]
    public void WithItsOwnGoneAnotherIsAskedAsItAppears()
    {
        var wait = new RadioWait(Opened, false);

        Assert.Equal([(0, "COM5"), (1, "COM7")], Asked(wait, 0, 200, "COM3", "COM5", "COM7"));
        Assert.Equal([(200, "COM9")], Asked(wait, 200, 290, "COM3", "COM5", "COM7", "COM9"));

        // Taken out and put back in, it is new.
        Assert.Empty(Asked(wait, 290, 291, "COM3", "COM5", "COM7"));
        Assert.Equal([(291, "COM9")], Asked(wait, 291, 295, "COM3", "COM5", "COM7", "COM9"));
        Assert.Equal([(295, "COM3")], Asked(wait, 295, 300, "COM3", "COM3", "COM5", "COM7", "COM9"));
    }

    /// <summary>Never chosen, any port may be its own; none is none; one that has not come back is left alone.</summary>
    [Fact]
    public void WithNoneRememberedEachIsAskedAndAHungOneIsNot()
    {
        Assert.Equal([(0, "COM5"), (1, "COM7")], Asked(new RadioWait(Opened, false), 0, 100, "", "COM5", "COM7"));
        Assert.Empty(Asked(new RadioWait(Opened, false), 0, 100, "COM3"));
        Assert.Null(new RadioWait(Opened, false).Next(Opened, "COM3", ["COM3"], ["com3"]));
    }

    /// <summary>Another port's five minutes are up on the second, not after it, and of two that are due the one left longest goes first.</summary>
    [Fact]
    public void FiveMinutesAreFiveMinutes()
    {
        var wait = new RadioWait(Opened, false);

        Assert.Null(wait.Next(At(299), "COM3", ["COM3", "COM7"], ["COM3"]));
        Assert.Equal("COM7", wait.Next(At(300), "COM3", ["COM3", "COM7"], ["COM3"]));
        Assert.Equal("COM5", wait.Next(At(301), "COM3", ["COM3", "COM5", "COM7"], ["COM3"]));
        Assert.Null(wait.Next(At(599), "COM3", ["COM3", "COM5", "COM7"], ["COM3"]));
        Assert.Equal("COM7", wait.Next(At(600), "COM3", ["COM3", "COM5", "COM7"], ["COM3"]));
        Assert.Equal("COM5", wait.Next(At(601), "COM3", ["COM3", "COM5", "COM7"], ["COM3"]));
        Assert.Equal("COM7", wait.Next(At(950), "COM3", ["COM3", "COM5", "COM7"], ["COM3"]));
    }

    /// <summary>A lost link is looked for afresh, its own port at once.</summary>
    [Fact]
    public void ALostLinkIsLookedForAtOnce()
    {
        var wait = new RadioWait(Opened, false);

        Assert.Equal("COM3", wait.Next(At(0), "COM3", ["COM3"], []));
        Assert.Null(wait.Next(At(1), "COM3", ["COM3"], []));
        wait.LookAgain(At(2));
        Assert.Equal("COM3", wait.Next(At(2), "COM3", ["COM3"], []));
    }

    /// <summary>
    /// **WHAT STOP HOLDS AGAINST**: half a minute without an answer is off. Opened by hand, the radio may have been on all along; opened by signing in, it is taken to
    /// have been off. A port held by another program says nothing of the radio, and another device's says nothing at all.
    /// </summary>
    [Fact]
    public void WhenItCountsAsOff()
    {
        var wait = new RadioWait(Opened, false);

        Assert.False(wait.IsOff(At(29)));
        Assert.True(wait.IsOff(At(30)));
        wait.Tried("COM3", "COM3", RadioTry.Refused, At(20));
        Assert.False(wait.IsOff(At(49)));
        wait.Tried("COM3", "COM3", RadioTry.Silent, At(40));
        wait.Tried("COM5", "COM3", RadioTry.Refused, At(40));
        wait.Tried("COM3", "COM3", RadioTry.Hung, At(40));
        Assert.True(wait.IsOff(At(50)));
        wait.Tried("COM5", "COM3", RadioTry.Answered, At(60));
        Assert.False(wait.IsOff(At(89)));

        var signedIn = new RadioWait(Opened, true);

        Assert.True(signedIn.IsOff(Opened));
        signedIn.Tried("COM3", "COM3", RadioTry.Refused, At(1));
        Assert.True(signedIn.IsOff(At(1)));
        signedIn.Answered(At(2));
        Assert.False(signedIn.IsOff(At(3)));
    }
}

/// <summary>What Hamlet adds at sign-in and takes away again (work instruction 610): on a list made here, never this PC's.</summary>
public sealed class SignInEntryTests
{
    private const string Program = @"C:\Program Files\Hamlet\Hamlet.App.exe";

    /// <summary>On adds one line, off takes that one away and no other, and a Hamlet that moved corrects its own.</summary>
    [Fact]
    public void OnAddsItAndOffTakesItAway()
    {
        var list = new MadeList();

        list.Lines["Another"] = "another.exe";
        Assert.True(new SignInEntry(list, @"D:\old\Hamlet.exe").Set(true));
        Assert.True(new SignInEntry(list, Program).Set(true));
        Assert.Equal($"\"{Program}\" --at-sign-in", list.Lines["Hamlet"]);

        var writes = list.Writes;

        Assert.True(new SignInEntry(list, Program).Set(true));
        Assert.Equal(writes, list.Writes);
        Assert.True(new SignInEntry(list, Program).Set(false));
        Assert.True(new SignInEntry(list, Program).Set(false));
        Assert.Equal(["Another"], list.Lines.Keys);
    }

    /// <summary>Run by a tool it adds nothing, and a list that will not be changed is said and not thrown.</summary>
    [Fact]
    public void WhatCannotBeAddedIsSaid()
    {
        var list = new MadeList();

        Assert.False(new SignInEntry(list, @"C:\Program Files\dotnet\dotnet.exe").Set(true));
        Assert.False(new SignInEntry(list, null).Set(true));
        Assert.Empty(list.Lines);
        list.Refuses = true;
        Assert.False(new SignInEntry(list, Program).Set(true));
    }

    /// <summary>A list of a test's own.</summary>
    internal sealed class MadeList : ISignInList
    {
        public Dictionary<string, string> Lines { get; } = [];

        public int Writes { get; private set; }

        public bool Refuses { get; set; }

        public string? Read(string name) => Refuses ? throw new UnauthorizedAccessException() : Lines.GetValueOrDefault(name);

        public void Write(string name, string command)
        {
            Writes++;
            Lines[name] = command;
        }

        public void Remove(string name) => Lines.Remove(name);
    }
}
