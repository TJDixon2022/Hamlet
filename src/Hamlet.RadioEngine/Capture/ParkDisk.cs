namespace Hamlet.RadioEngine.Capture;

/// <summary>
/// **THE PARKED FOLDER HAS A LIMIT AND NOTHING MAKES ROOM IN IT** (work instruction 607, HM-DEC-313): twenty gigabytes at most, nothing written
/// under twenty gigabytes free, and at either the recording stops. Kept Morse is never deleted to make room for more.
/// </summary>
/// <remarks>W1AW's and the trouble captures have a folder and a limit of their own (<see cref="AutoCaptureDisk"/>); neither counts toward the other.</remarks>
/// <param name="parkedFolder">The parked folder: <c>captures\parked</c>.</param>
/// <param name="freeBytes">How many bytes the disk has free; the drive's own unless a test gives one.</param>
/// <param name="cap">The most the folder may hold.</param>
/// <param name="floor">The least the disk may have free.</param>
public sealed class ParkDisk(string parkedFolder, Func<long>? freeBytes = null, long cap = ParkDisk.CapBytes, long floor = ParkDisk.FloorBytes)
{
    /// <summary>The most parked recordings may hold: twenty gigabytes.</summary>
    public const long CapBytes = 20L << 30;

    /// <summary>The least the disk may have free: twenty gigabytes, as for the automatic captures.</summary>
    public const long FloorBytes = 20L << 30;

    /// <summary>What it says at its own limit.</summary>
    public const string FullWords = "the 20 GB for parked recordings is full";

    /// <summary>What it says at the disk's.</summary>
    public const string LowWords = "the disk has under 20 GB free";

    /// <summary>What it says where the disk will not answer.</summary>
    public const string UnreadWords = "the disk could not be measured";

    /// <summary>Why <paramref name="bytes"/> more may not be written, or null where they may.</summary>
    /// <param name="bytes">What is about to be written.</param>
    /// <returns>The reason, or null.</returns>
    public string? Refuses(long bytes)
    {
        try
        {
            if ((freeBytes?.Invoke() ?? AutoCaptureDisk.FreeBytesOf(parkedFolder)) < floor)
            {
                return LowWords;
            }

            var used = Directory.Exists(parkedFolder)
                ? new DirectoryInfo(parkedFolder).EnumerateFiles("*", SearchOption.AllDirectories).Sum(f => f.Length)
                : 0;

            return used + bytes > cap ? FullWords : null;
        }
        catch (Exception)
        {
            // Never-throw (§8): a disk that cannot be measured is not known to have room.
            return UnreadWords;
        }
    }
}
