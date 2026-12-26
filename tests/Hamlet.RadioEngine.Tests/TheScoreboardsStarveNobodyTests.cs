using System.Collections.Concurrent;
using Xunit;

namespace Hamlet.RadioEngine.Tests;

/// <summary>**THE SCOREBOARDS STARVE NOBODY** (work instruction 610, HM-OPEN-099): their long reads take no thread of the pool the other tests wait on.</summary>
public sealed class TheScoreboardsStarveNobodyTests
{
    [Fact]
    public void EverythingIsDoneOnceOnThreadsOfItsOwn()
    {
        var done = new ConcurrentBag<int>();

        OwnThreads.ForEach(Enumerable.Range(0, 100), i =>
        {
            Assert.False(Thread.CurrentThread.IsThreadPoolThread);
            done.Add(i);
        });
        OwnThreads.ForEach(Array.Empty<int>(), done.Add);

        Assert.Equal(Enumerable.Range(0, 100), done.Order());
        Assert.False(OwnThreads.Run(() => Thread.CurrentThread.IsThreadPoolThread).Value);
    }

    [Fact]
    public void AFailureIsNotLost()
    {
        var e = Assert.Throws<AggregateException>(() => OwnThreads.ForEach([1, 2, 3], i => throw new FormatException($"{i}"), workers: 1));

        Assert.Equal("1", Assert.Single(e.InnerExceptions).Message);
        Assert.IsType<FormatException>(Assert.Throws<AggregateException>(() => OwnThreads.Run<int>(() => throw new FormatException()).Value).InnerException);
    }

    /// <summary>What stands on the engine line and reads sound for minutes; a new one that goes back to the pool is found here and not on a busy PC.</summary>
    [Theory]
    [InlineData("TheRecordingsScoreboardTests")]
    [InlineData("TheW1awTableTests")]
    [InlineData("TheKeyingMapTests")]
    [InlineData("TheFistBankGuardsTests")]
    [InlineData("TheStraightKeyReadsTests")]
    [InlineData("TheCheckReadingsTests")]
    [InlineData("Measure/CwMeasure")]
    public void ALongReadTakesNoneOfThePool(string file)
    {
        var text = File.ReadAllText(Path.Combine(Cw.CwFixtures.Folder, "..", "..", "Hamlet.RadioEngine.Tests", "Cw", file + ".cs"));

        Assert.DoesNotContain("Parallel.For", text, StringComparison.Ordinal);
        Assert.DoesNotContain("Task.Run", text, StringComparison.Ordinal);
        Assert.Contains("OwnThreads.", text, StringComparison.Ordinal);
    }
}
