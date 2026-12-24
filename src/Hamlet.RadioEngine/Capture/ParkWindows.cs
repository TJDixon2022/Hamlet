namespace Hamlet.RadioEngine.Capture;

/// <summary>
/// **WHAT IS MORSE AND IS KEPT** (work instruction 607, HM-DEC-313): thirty seconds in which at least five letters are backed (HM-DEC-309), with
/// thirty more either side, joined where they touch.
/// </summary>
/// <remarks>
/// The planner measured the five in Python: noise, static and a carrier gave none in 38 windows, the recorded hands 18 to 45 in each, a made call
/// at -7 dB six. The thirty seconds may begin at any letter, not only on a grid, so a short call across a grid's line is not lost by it.
/// </remarks>
public static class ParkWindows
{
    /// <summary>The backed letters a window needs.</summary>
    public const int Letters = 5;

    /// <summary>A window's length, in seconds.</summary>
    public const double Seconds = 30;

    /// <summary>What is kept either side of one, in seconds.</summary>
    public const double Margin = 30;

    /// <summary>The stretches to keep.</summary>
    /// <param name="backed">When each backed letter starts, in seconds, in order.</param>
    /// <returns>Where each stretch begins and ends, in order, none touching another; one may begin before nought.</returns>
    public static IReadOnlyList<(double From, double To)> Keep(IReadOnlyList<double> backed)
    {
        ArgumentNullException.ThrowIfNull(backed);

        var keep = new List<(double From, double To)>();

        for (var i = 0; i + Letters <= backed.Count; i++)
        {
            if (backed[i + Letters - 1] - backed[i] >= Seconds)
            {
                continue;
            }

            var (from, to) = (backed[i] - Margin, backed[i] + Seconds + Margin);

            if (keep.Count > 0 && from <= keep[^1].To)
            {
                keep[^1] = (keep[^1].From, to);
            }
            else
            {
                keep.Add((from, to));
            }
        }

        return keep;
    }
}
