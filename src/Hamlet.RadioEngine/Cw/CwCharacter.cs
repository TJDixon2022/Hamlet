namespace Hamlet.RadioEngine.Cw;

/// <summary>How much the decoder is willing to stand behind a character.</summary>
/// <remarks>
/// THREE STATES, AND THE THIRD ONE IS THE POINT (§0.0). A decoder with two
/// states has to pick a letter for everything it hears, and the letters it
/// picks under pressure are indistinguishable from the ones it is sure of.
/// </remarks>
public enum CwConfidence
{
    /// <summary>
    /// The timings clustered cleanly and the tone stood well above the noise.
    /// Shown normally, because it can be read as what was sent.
    /// </summary>
    High,

    /// <summary>
    /// The timings were ambiguous, the signal was marginal, or both. Shown
    /// dimmed, because the reader has to be able to see Hamlet struggling.
    /// </summary>
    Low,

    /// <summary>
    /// Something was clearly heard and could not be resolved into anything.
    /// Shown as a placeholder and never as a letter.
    /// </summary>
    Unreadable,
}

/// <summary>
/// Which of Hamlet's two passes produced a character (HM-DEC-096, phase 1).
/// </summary>
/// <remarks>
/// <para>**HAMLET READS THE SAME AUDIO TWICE AND THE READER HAS TO BE ABLE TO
/// TELL WHICH ONE IS SPEAKING.** The streaming pass answers at the leading edge,
/// while somebody is still sending, and it decides where the threshold is before
/// it has heard the stretch that threshold describes. The settled pass runs a few
/// seconds behind with the whole stretch in hand.</para>
/// <para>A provisional reading shown as though it were final is §0.0 broken by
/// omission: it is a guess presented as a decode, however good a guess it usually
/// is.</para>
/// </remarks>
public enum CwReadingStage
{
    /// <summary>
    /// The leading edge, read as the elements completed. Correct far more often
    /// than not and never final.
    /// </summary>
    Provisional,

    /// <summary>
    /// The leading edge while the settled pass has refused or is re-acquiring, so
    /// nothing is coming along behind to confirm it. Shown marked (phase 4).
    /// </summary>
    Unstable,

    /// <summary>
    /// Read a second time from a threshold fitted to the stretch it sits in. This
    /// is what the transcript keeps.
    /// </summary>
    Settled,
}

/// <summary>
/// One decoded character, with the evidence behind it.
/// </summary>
/// <param name="Text">
/// What was heard: a letter, a digit, a prosign such as <c>&lt;AR&gt;</c>, a
/// space, or the unreadable placeholder.
/// </param>
/// <param name="Confidence">How much the decoder stands behind it.</param>
/// <param name="Score">The confidence as a number from 0 to 1.</param>
/// <param name="Pattern">The dots and dashes as actually measured.</param>
/// <param name="SignalToNoiseDb">
/// How far the weakest element of this character stood above the noise.
/// </param>
/// <param name="WordsPerMinute">The sending speed as estimated at this moment.</param>
/// <param name="At">When it arrived, measured from the start of the audio.</param>
/// <remarks>
/// <para>THE EVIDENCE TRAVELS WITH THE CHARACTER (§0.0.1). A wrong decode that
/// arrives with the pattern that produced it, the signal margin at the time and
/// the speed the decoder believed it was running at is something somebody can
/// fix. A wrong letter on its own is an argument.</para>
/// <para><see cref="At"/> comes from counting samples and never from a clock,
/// which is what lets a fixture decode identically on any machine at any speed
/// (§5).</para>
/// </remarks>
public sealed record CwCharacter(
    string Text,
    CwConfidence Confidence,
    double Score,
    string Pattern,
    double SignalToNoiseDb,
    int WordsPerMinute,
    TimeSpan At)
{
    /// <summary>Which pass read it (HM-DEC-096, phase 1).</summary>
    public CwReadingStage Stage { get; init; } = CwReadingStage.Provisional;

    /// <summary>
    /// The learned reader's probability for this letter, or null where no net read it (work instruction 600, HM-DEC-305).
    /// </summary>
    /// <remarks>
    /// <para>The softmax of the net's scores at the first output frame of the run that took this letter: the frame the greedy
    /// collapse emitted it on. It is the same figure the learned reader writes to <see cref="Score"/> and dims under one half,
    /// carried apart so that a reader of the letter can tell the net's probability from the sequence reader's own score, which
    /// shares the field and means something else. The sequence reader never sets it.</para>
    /// <para>Nothing reads it to decide what prints or how it is shown; it travels with the letter so the scoreboard can set it
    /// beside the board's right or wrong (§0.0.1).</para>
    /// </remarks>
    public double? NetProbability { get; init; }

    /// <summary>The rule that dimmed this letter, a stable token of <see cref="CwDimming"/>; null where a net did not dim it (work instruction 605).</summary>
    public string? DimmedBy { get; init; }

    /// <summary>True when this is the gap between two words rather than a character.</summary>
    public bool IsWordGap => Text == MorseAlphabet.WordGap;

    /// <summary>True when something was heard and could not be resolved.</summary>
    public bool IsUnreadable => Confidence == CwConfidence.Unreadable;

    /// <summary>True when nothing is coming along behind to confirm this.</summary>
    public bool IsUnstable => Stage == CwReadingStage.Unstable;

    /// <summary>
    /// How much better this character's own span is explained by keying than by
    /// the key having been up throughout it.
    /// </summary>
    /// <remarks>
    /// <para>**THE EVIDENCE FOR THIS CHARACTER, RATHER THAN FOR THE WINDOW IT
    /// SAT IN** (§0.0.1, HM-DEC-007). <see cref="Score"/> is the whole window's
    /// likelihood ratio, so every character read out of one window carries the
    /// same number and nothing beside a wrong letter said whether that letter
    /// had a signal behind it. This one is measured over the character's own
    /// marks and nothing else.</para>
    /// <para>It is written to the capture sidecar and to nothing else. What the
    /// screen asserts does not change on the strength of a field added to make
    /// later work measurable (§0.0), and a number a reader cannot calibrate is
    /// worse on a display than absent.</para>
    /// <para><see cref="double.NaN"/> where the pass that produced this
    /// character does not measure it, which is not the same as zero: zero is a
    /// character all-key-up explains exactly as well.</para>
    /// </remarks>
    public double SpanLogLikelihoodRatio { get; init; } = double.NaN;

    /// <summary>How long one hop of <see cref="SpanHops"/> is, in milliseconds.</summary>
    /// <remarks>Moved here from the probabilistic decoder when it came out (work instruction 545); the sender gate counts
    /// a printed letter's span in it and the scope places the letter by it.</remarks>
    public const double HopMilliseconds = 5.0;

    /// <summary>How many hops this character spans, or nought where unmeasured.</summary>
    public int SpanHops { get; init; }

    /// <summary>
    /// The character's own evidence per hop, in the units the window ratio uses.
    /// </summary>
    /// <remarks>
    /// **THE ONLY FORM OF THIS QUANTITY THAT MEANS THE SAME THING ON TWO
    /// RECORDINGS.** The raw sum scales with the recording's own noise estimate,
    /// so a correct character on one capture scores three thousand and one on
    /// another scores eleven billion. Divided by its own span it is the same
    /// arithmetic the window ratio is, over one character instead of a window.
    /// </remarks>
    public double SpanMarginForRecord
        => SpanHops <= 0 ? 0 : SpanLogLikelihoodRatio / SpanHops;

    /// <summary>
    /// The widest likelihood figure the capture sheet prints before it says it
    /// clamped.
    /// </summary>
    /// <remarks>
    /// **A BOUND ON WHAT THE RECORD CARRIES, NOT A MEASUREMENT** (work instruction
    /// 392, a seam for today's application). HEAD's value, so the sheet's clamp
    /// reads the same whichever decoder is in the build.
    /// </remarks>
    public const double WidestRecordedLlr = 1_000_000;

    /// <summary>
    /// The margin between the reading emitted and its best rival over this
    /// character's own span.
    /// </summary>
    /// <remarks>
    /// <para>**SET BY THE STREAM FROM THE PATH'S OWN LATTICE** (work instruction
    /// 442, task 2; the probabilistic decoder's rival margin, retired by work instruction 545): the path's
    /// score for the reading emitted less its score for the best different
    /// reading of the same span, another letter or the same elements split, in
    /// natural log. Negative where a rival scores better.</para>
    /// <para>It was a seam for the sheet until then (work instruction 392), and
    /// the sheet prints NaN as "unmeasured", which a pass that does not measure
    /// it still returns.</para>
    /// </remarks>
    public double MarginLlr { get; init; } = double.NaN;

    /// <summary>
    /// The probability that this character is right, from 0 to 1 (HM-REQ-124).
    /// </summary>
    /// <remarks>
    /// <para>**A NUMBER BESIDE THE CHARACTER, NEVER A CLASS** (work instruction
    /// 464, task 2). Set by the stream where <see cref="MarginLlr"/> is set, by
    /// the character probability's logistic (retired by work instruction 545): a logistic in the rival margin,
    /// fitted once over the keyed corpus and measured held-out by recording in
    /// `docs/phase-requirements/calibration.md`. <see cref="Confidence"/>, the
    /// lattice, the class rule and every threshold are untouched by it, and
    /// nothing the operator sees reads it (HM-REQ-121, criterion 9.6).</para>
    /// <para><see cref="double.NaN"/> where the pass that produced this
    /// character does not set it.</para>
    /// </remarks>
    public double Probability { get; init; } = double.NaN;

    /// <summary>
    /// The rival reading <see cref="MarginLlr"/> was taken against, dits and dahs
    /// with a space where it splits the letter; null where there is none.
    /// </summary>
    /// <remarks>
    /// For the record only (work instruction 449, task 1). Nothing decides on it.
    /// </remarks>
    public string? RivalReading { get; init; }

    /// <summary>The margin's share of the span, for the record.</summary>
    /// <remarks>
    /// HEAD's arithmetic (work instruction 392). NaN wherever
    /// <see cref="MarginLlr"/> is.
    /// </remarks>
    public double MarginShareForRecord
        => double.IsNaN(SpanLogLikelihoodRatio)
            || double.IsNaN(MarginLlr)
            || Math.Abs(SpanLogLikelihoodRatio) < 1e-6
            ? double.NaN
            : MarginLlr / SpanLogLikelihoodRatio;
}
