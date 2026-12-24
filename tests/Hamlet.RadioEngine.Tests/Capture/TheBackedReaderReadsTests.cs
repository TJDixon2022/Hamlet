using Hamlet.RadioEngine.Cw;
using Hamlet.RadioEngine.Tests.Cw;
using Xunit;

namespace Hamlet.RadioEngine.Tests.Capture;

/// <summary>The reader the sorter uses, on one short made call (work instruction 607): the letters in order, each backed, and nothing left undecided.</summary>
public sealed class TheBackedReaderReadsTests
{
    [Fact]
    public void AShortCallIsReadAndBacked()
    {
        var call = TheDeepReaderTests.Call(8000, "DE W1AW", 600, 0.01);
        var reader = new CwBackedReader(8000);

        reader.Push(call.AsSpan(0, call.Length / 2));

        var half = reader.DecidedToSeconds;

        Assert.InRange(half, 0, call.Length / 16000.0);
        reader.Push(call.AsSpan(call.Length / 2));
        reader.Finish();

        Assert.Equal("DEW1AW", string.Concat(reader.Decided.Where(l => l.Backed).Select(l => l.Letter.Text)));
        Assert.All(reader.Decided.Where(l => l.Letter.IsSpace), l => Assert.False(l.Backed));
        Assert.True(reader.DecidedToSeconds > half);
    }
}
