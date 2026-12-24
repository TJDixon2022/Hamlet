namespace Hamlet.RadioEngine.Tests.Capture;

/// <summary>A parked folder of a test's own, gone when the test ends (work instruction 607).</summary>
public abstract class ParkFolder : IDisposable
{
    /// <summary>A stand-in for Hamlet's captures folder.</summary>
    protected string Captures { get; } = Path.Combine(Path.GetTempPath(), "hamlet-607-" + Guid.NewGuid().ToString("N"));

    /// <summary>The parked folder.</summary>
    protected string Parked => Path.Combine(Captures, "parked");

    /// <summary>The test's clock.</summary>
    protected DateTime Now { get; set; } = new(2026, 12, 24, 2, 0, 0, DateTimeKind.Utc);

    /// <inheritdoc/>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Deletes the folder.</summary>
    /// <param name="disposing">Always true.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (Directory.Exists(Captures))
        {
            Directory.Delete(Captures, recursive: true);
        }
    }

    /// <summary>The names of the files under the parked folder, in order.</summary>
    /// <param name="pattern">Which.</param>
    /// <returns>The names.</returns>
    protected string[] Files(string pattern)
        => Directory.Exists(Parked) ? Directory.GetFiles(Parked, pattern, SearchOption.AllDirectories).Select(f => Path.GetFileName(f)).Order(StringComparer.Ordinal).ToArray() : [];
}
