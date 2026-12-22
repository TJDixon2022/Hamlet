using Hamlet.RadioEngine.Rig;

namespace Hamlet.RadioEngine.Scan;

/// <summary>
/// Asks the radio whether it is transmitting, right before a scan writes the dial (T-25, CLAUDE.md 0.2.1).
/// </summary>
internal static class TransmitCheck
{
    /// <summary>Whether the radio is transmitting, read now rather than taken from the last poll.</summary>
    /// <param name="monitor">What Hamlet knows about the radio.</param>
    /// <param name="cancellationToken">Cancellation.</param>
    /// <returns>What the radio answered; where it did not answer, what was last known.</returns>
    /// <remarks>
    /// The poll is a quarter of a second or more behind and stops while the window is hidden. **A gap remains**: the
    /// time from the radio's answer to the tuning command reaching it, which is normally one short exchange and is up
    /// to the link's 750 ms timeout for each command already waiting its turn.
    /// </remarks>
    public static async Task<bool> IsTransmittingNowAsync(this RigStateMonitor monitor, CancellationToken cancellationToken)
    {
        var known = monitor.State.IsTransmitting;

        await monitor.RefreshAsync(RigField.TransmitStatus, cancellationToken).ConfigureAwait(false);

        var state = monitor.State;

        return state[RigField.TransmitStatus].IsKnown ? state.IsTransmitting : known;
    }
}
