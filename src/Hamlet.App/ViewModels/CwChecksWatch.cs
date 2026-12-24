using Hamlet.RadioEngine.Cw;

namespace Hamlet.App.ViewModels;

/// <summary>
/// **WHEN THE CHECK READINGS STOP AND WHEN THEY COME BACK** (work instruction 606, HM-DEC-310, §8.1): looked at once a second, it says what has
/// just changed, for the record, and whether the operator has still to be told.
/// </summary>
internal sealed class CwChecksWatch
{
    /// <summary>What the operator reads, once a listening session, in the line that tells the CW story.</summary>
    public const string FellBehindWords = "This computer is busy just now, so Hamlet has stopped double-checking the Morse it prints. "
        + "The letters keep coming, only a doubtful one may look surer than it is, and the checking starts again once things quiet down.";

    private object? _session;
    private bool _stopped;
    private bool _missed;
    private bool _told;

    /// <summary>One change worth recording.</summary>
    /// <param name="Reason">Why, a stable token of <see cref="CwDimming"/>.</param>
    /// <param name="TellTheOperator">Whether it is the first time this session they fell behind.</param>
    internal sealed record Change(string Reason, bool TellTheOperator);

    /// <summary>Look at the check readings now.</summary>
    /// <param name="session">The detector listening: another one is another session.</param>
    /// <param name="dimming">What dims a letter now.</param>
    /// <param name="lettersUnchecked">Letters printed without an answer so far.</param>
    /// <returns>What has changed since the last look, or null.</returns>
    public Change? Look(object session, CwDimming dimming, long lettersUnchecked)
    {
        if (!ReferenceEquals(session, _session))
        {
            (_session, _stopped, _missed, _told) = (session, false, false, false);
        }

        if (dimming.Reason is CwDimming.Behind or CwDimming.Failed)
        {
            if (_stopped)
            {
                return null;
            }

            var tell = dimming.Reason == CwDimming.Behind && !_told;

            (_stopped, _missed, _told) = (true, true, _told || tell);
            return new Change(dimming.Reason, tell);
        }

        if (dimming != CwDimming.Checks)
        {
            return null;
        }

        if (_stopped)
        {
            _stopped = false;
            return new Change(CwDimming.CaughtUp, false);
        }

        // A letter or two went without an answer though the readings never stopped: recorded once, and nothing to tell him.
        if (lettersUnchecked > 0 && !_missed)
        {
            _missed = true;
            return new Change(CwDimming.Behind, false);
        }

        return null;
    }
}
