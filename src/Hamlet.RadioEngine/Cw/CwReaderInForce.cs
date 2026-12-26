namespace Hamlet.RadioEngine.Cw;

/// <summary>
/// **WHICH READER'S LETTERS PRINT, AND WHY** (work instruction 604, HM-DEC-308).
/// </summary>
/// <param name="Token">The reader, a stable token for the record.</param>
/// <param name="Reason">Why it is the one, a stable token for the record.</param>
/// <param name="Sheet">Both in words, for the capture sheet.</param>
public sealed record CwReaderInForce(string Token, string Reason, string Sheet)
{
    /// <summary>The parts of the radio's filter the reader cannot hear, in words, or null where it hears all of it (work instruction 609).</summary>
    public string? NotRead { get; init; }

    /// <summary>DeepCW prints.</summary>
    public static readonly CwReaderInForce DeepCw = new("deepcw", "deepcw_on", "DeepCW  (the learned reader names the prosigns and gives the pitch, the speed and the light)");

    /// <summary>The learned reader prints because DeepCW's switch is off.</summary>
    public static readonly CwReaderInForce Learned = new("learned", "deepcw_off", "the learned reader  (DeepCW is switched off)");

    /// <summary>The learned reader prints because the radio's CW pitch is under what DeepCW hears and the sound is not moved (<see cref="CwRules.PitchMove"/>).</summary>
    public static readonly CwReaderInForce LearnedPitchTooLow = new("learned", "pitch_under_450_hz", "the learned reader  (the radio's CW pitch is under 450 Hz, where DeepCW does not hear)");

    /// <summary>The sequence reader prints because the learned reader's switch is off.</summary>
    public static readonly CwReaderInForce Sequence = new("sequence", "learned_reader_off", "the sequence reader  (the learned reader is switched off)");

    /// <summary>The sender gate prints because no passband has come from the radio.</summary>
    public static readonly CwReaderInForce Grid = new("grid", "no_passband_from_radio", "the sender gate  (the radio has not said its CW pitch and filter width)");
}
