namespace Hamlet.RadioEngine.Cw;

/// <summary>
/// **WHAT DIMS A LETTER NOW, AND WHY THAT RULE** (work instruction 605, HM-DEC-309, §8.1).
/// </summary>
/// <param name="Token">The rule, a stable token for the record.</param>
/// <param name="Reason">Why it is the one, a stable token for the record.</param>
/// <param name="Sheet">Both in words, for the capture sheet.</param>
public sealed record CwDimming(string Token, string Reason, string Sheet)
{
    /// <summary>The token of the check readings' rule.</summary>
    public const string Unbacked = "check_readings";

    /// <summary>The token of the net's own probability, under one half (HM-DEC-305).</summary>
    public const string UnderHalf = "probability_under_half";

    /// <summary>The reason where the check readings did not keep up.</summary>
    public const string Behind = "check_readings_behind";

    /// <summary>The reason where check readings that fell behind have caught up and started again (work instruction 606).</summary>
    public const string CaughtUp = "check_readings_caught_up";

    /// <summary>The reason where the check readings failed.</summary>
    public const string Failed = "check_readings_failed";

    /// <summary>A letter dims where the check readings that can hear its pitch do not have it too.</summary>
    public static readonly CwDimming Checks = new(Unbacked, "check_readings_on", "where the same sound read at 0.90 and 1.25 times the speed does not give the same letter");

    /// <summary>A letter dims under one half because the check readings are switched off.</summary>
    public static readonly CwDimming ChecksOff = new(UnderHalf, "check_readings_off", "where the network's probability is under one half  (the check readings are switched off)");

    /// <summary>A letter dims under one half because DeepCW is not the reader.</summary>
    public static readonly CwDimming NotDeepCw = new(UnderHalf, "deepcw_not_reading", "where the reader's probability is under one half  (the check readings are DeepCW's, and it is not reading)");

    /// <summary>A letter dims under one half because the check readings did not keep up.</summary>
    public static readonly CwDimming ChecksBehind = new(UnderHalf, Behind, "where the network's probability is under one half  (the check readings did not keep up on this computer)");

    /// <summary>A letter dims under one half because the check readings failed.</summary>
    public static readonly CwDimming ChecksFailed = new(UnderHalf, Failed, "where the network's probability is under one half  (the check readings failed)");
}
