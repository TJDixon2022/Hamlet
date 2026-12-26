using System.Globalization;
using Hamlet.RadioEngine.Audio;
using Hamlet.RadioEngine.Capture;
using Hamlet.RadioEngine.Civ;
using Hamlet.RadioEngine.Contacts;
using Hamlet.RadioEngine.Cw;
using Hamlet.RadioEngine.Rig;
using Hamlet.RadioEngine.Telemetry;

namespace Hamlet.App.Telemetry;

/// <summary>
/// Every telemetry event the shell can emit, and the only place their data
/// bags are built.
/// </summary>
/// <remarks>
/// <para>HM-DEC-018 forbids callsigns, machine identifiers and message
/// content in telemetry. HM-DEC-019 puts the operator's callsign into the
/// same settings file as the telemetry switches, which makes that rule easy
/// to break by accident at a call site.</para>
/// <para>So there are no call sites: ViewModels call these methods, the
/// payloads are constructed here, and one test walks every method on this
/// class with a profile loaded and asserts the callsign never reaches a
/// written line. A rule with one place to hold is a rule that can be
/// proved.</para>
/// </remarks>
public static class AppEvents
{
    /// <summary>The app started.</summary>
    /// <param name="telemetry">Sink, or null when telemetry is unavailable.</param>
    public static void AppStart(ITelemetry? telemetry)
        => telemetry?.Write(TelemetryCategory.Diagnostics, "app_start");

    /// <summary>The app is shutting down.</summary>
    /// <param name="telemetry">Sink, or null.</param>
    public static void AppStop(ITelemetry? telemetry)
        => telemetry?.Write(TelemetryCategory.Diagnostics, "app_stop");

    /// <summary>A clock query is about to be made.</summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="server">Which server is about to be asked.</param>
    /// <remarks>
    /// <para>**THE ATTEMPT IS RECORDED BEFORE THE RESULT, AND THAT IS THE WHOLE
    /// POINT** (work instruction 303 task 1). With only an outcome event, a query
    /// that was never made and one that died on the way out look identical - and
    /// **that is exactly the pair that cost twenty minutes on the wrong machine.**
    /// With this line, *no record at all* means *nothing was tried*, which is a
    /// fact somebody can act on.</para>
    /// <para>**A HOSTNAME IS NOT PERSONAL** (§2.1). Nothing about the operator is
    /// written here: `pool.ntp.org` is a public address and an offset is a property
    /// of this machine's clock.</para>
    /// </remarks>
    public static void ClockQueryStarted(ITelemetry? telemetry, string server)
        => telemetry?.Write(
            TelemetryCategory.Diagnostics,
            "clock_query_started",
            new Dictionary<string, object?> { ["server"] = server });

    /// <summary>A clock query finished, however it finished.</summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="answer">What the query did.</param>
    /// <remarks>
    /// <para>**ONE EVENT, THREE SHAPES, AND THE OUTCOME IS ALWAYS NAMED** (§8.1). A
    /// measurement carries the offset and the round trip; a failure carries the
    /// stable token that says which failure it was. **Six ways to fail used to
    /// return one value and leave no trace.**</para>
    /// <para>**A FAILURE IS A WARNING AND NOT INFORMATION.** Slot timing depends on
    /// this, so a query nobody could complete is something a person would want to
    /// find by scanning the file.</para>
    /// </remarks>
    public static void ClockQueryFinished(ITelemetry? telemetry, ClockAnswer answer)
    {
        ArgumentNullException.ThrowIfNull(answer);

        var data = new Dictionary<string, object?>
        {
            ["server"] = answer.Server,
            ["outcome"] = answer.DidMeasure ? "measured" : "failed",
            ["reason"] = answer.Reason,
            ["detail"] = answer.Detail,
        };

        if (answer.DidMeasure)
        {
            data["offsetSeconds"] = Math.Round(answer.Offset.OffsetSeconds ?? 0, 3);
        }

        if (answer.RoundTrip is { } trip)
        {
            data["roundTripMs"] = Math.Round(trip.TotalMilliseconds, 1);
        }

        telemetry?.Write(
            TelemetryCategory.Diagnostics,
            "clock_query_finished",
            data,
            answer.DidMeasure ? TelemetryLevel.Info : TelemetryLevel.Warn);
    }

    /// <summary>Something consequential changed, and the record says what.</summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="what">What changed, as a stable token.</param>
    /// <param name="from">What it was, or `unknown`.</param>
    /// <param name="to">What it is now.</param>
    /// <param name="why">What caused it, in a few words.</param>
    /// <param name="level">How loud it is; a loss is a warning.</param>
    /// <param name="mode">Which mode the application was on, or null.</param>
    /// <remarks>
    /// <para>**A SNAPSHOT IS A PICTURE OF STARTUP AND TODAY'S FAULTS HAPPENED LATER**
    /// (work instruction 304 task 3). The transmit device did not go missing while
    /// Hamlet was starting; it went missing across a reboot, and the file has to be
    /// able to say when a fact stopped being what the snapshot said.</para>
    /// <para>**ONE STABLE NAME, AND `from` AND `to` RATHER THAN JUST THE NEW VALUE.**
    /// A reader diffing a day's file wants the transition, because the transition is
    /// what a person can act on.</para>
    /// <para>**NOTHING PERSONAL** (§2.1). A device name, a port and a version are
    /// not personal; a callsign, a name, a grid and a location are, and nothing here
    /// takes one.</para>
    /// </remarks>
    public static void StateChanged(
        ITelemetry? telemetry,
        string what,
        string? from,
        string to,
        string why,
        TelemetryLevel level = TelemetryLevel.Info,
        string? mode = null)
        => telemetry?.Write(
            TelemetryCategory.Diagnostics,
            "state_changed",
            new Dictionary<string, object?>
            {
                ["what"] = what,
                ["from"] = string.IsNullOrWhiteSpace(from)
                    ? StartupSnapshot.Unknown
                    : from,
                ["to"] = to,
                ["why"] = why,

                // **WHICH MODE THE APPLICATION WAS ON WHEN IT CHANGED** (work
                // instruction 305 task 4). A state change reads differently on CW
                // and on FT8, and until this field the record could not say which
                // one the operator was looking at.
                ["mode"] = string.IsNullOrWhiteSpace(mode)
                    ? StartupSnapshot.Unknown
                    : mode,
            },
            level);

    /// <summary>The About window was opened.</summary>
    /// <param name="telemetry">Sink, or null.</param>
    public static void AboutOpened(ITelemetry? telemetry)
        => telemetry?.Write(TelemetryCategory.Diagnostics, "about_opened");

    /// <summary>Diagnostics were copied to the clipboard for a bug report.</summary>
    /// <param name="telemetry">Sink, or null.</param>
    public static void DiagnosticsCopied(ITelemetry? telemetry)
        => telemetry?.Write(TelemetryCategory.Diagnostics, "diagnostics_copied");

    /// <summary>The settings dialog was opened.</summary>
    /// <param name="telemetry">Sink, or null.</param>
    public static void SettingsOpened(ITelemetry? telemetry)
        => telemetry?.Write(TelemetryCategory.Diagnostics, "settings_opened");

    /// <summary>
    /// An operator-profile field was edited. Records WHICH field changed and
    /// never the value — the value is the identifying part (HM-DEC-019).
    /// </summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="field">Field name, e.g. "callsign".</param>
    public static void ProfileEdited(ITelemetry? telemetry, string field)
        => telemetry?.Write(TelemetryCategory.Diagnostics, "profile_edited",
            new Dictionary<string, object?> { ["field"] = field });

    /// <summary>A rig connection succeeded.</summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="port">Port name or the simulated-rig entry.</param>
    /// <param name="rigType">"simulated" or "IC-7300".</param>
    public static void ConnectOk(ITelemetry? telemetry, string port, string rigType)
        => telemetry?.Write(TelemetryCategory.Rig, "connect_ok",
            new Dictionary<string, object?> { ["port"] = port, ["rigType"] = rigType });

    /// <summary>A rig connection failed.</summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="port">Port name or the simulated-rig entry.</param>
    /// <param name="rigType">"simulated" or "IC-7300".</param>
    /// <param name="reason">Short machine-readable reason, e.g. "no_response".</param>
    public static void ConnectFailed(
        ITelemetry? telemetry, string port, string rigType, string reason)
        => telemetry?.Write(TelemetryCategory.Rig, "connect_failed",
            new Dictionary<string, object?>
            {
                ["port"] = port,
                ["rigType"] = rigType,
                ["reason"] = reason,
            },
            TelemetryLevel.Warn);

    /// <summary>The selected band changed.</summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="bandName">Band name, e.g. "40 m".</param>
    public static void BandChanged(ITelemetry? telemetry, string bandName)
        => telemetry?.Write(TelemetryCategory.Tuning, "band_changed",
            new Dictionary<string, object?> { ["band"] = bandName });

    /// <summary>Hamlet set the radio's mode to match the map.</summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="mode">The mode asked for, e.g. "Usb".</param>
    /// <param name="dataMode">Whether the data variant was asked for.</param>
    /// <param name="outcome">What the radio said: confirmed, refused, no answer.</param>
    /// <remarks>
    /// THE FIRST WRITE THIS APP MAKES, so its record carries what was asked and
    /// what came back rather than only that something happened (§0.0.1,
    /// HM-DEC-056). Nothing identifying: a mode name and an outcome (HM-DEC-018).
    /// </remarks>
    public static void ModeFollowed(
        ITelemetry? telemetry, string mode, bool dataMode, string outcome)
        => telemetry?.Write(TelemetryCategory.Rig, "mode_followed",
            new Dictionary<string, object?>
            {
                ["mode"] = mode,
                ["dataMode"] = dataMode,
                ["outcome"] = outcome,
            });

    /// <summary>The operator switched the happening-now list's lens.</summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="lens">"BestChance" or "WhatsNew".</param>
    /// <remarks>
    /// Which question somebody asks and how often is the thing worth knowing
    /// about this control, and it is two words with nothing identifying in
    /// either (HM-DEC-018, HM-DEC-057).
    /// </remarks>
    public static void SpotLensChosen(ITelemetry? telemetry, string lens)
        => telemetry?.Write(TelemetryCategory.Explore, "spot_lens_chosen",
            new Dictionary<string, object?> { ["lens"] = lens });

    /// <summary>A mode family was switched on or off in the spot list.</summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="family">"Cw", "Digital" or "Phone".</param>
    /// <param name="isOn">Whether it is now shown.</param>
    public static void SpotFamilyToggled(ITelemetry? telemetry, string family, bool isOn)
        => telemetry?.Write(TelemetryCategory.Explore, "spot_family_toggled",
            new Dictionary<string, object?> { ["family"] = family, ["on"] = isOn });

    /// <summary>A frequency was saved as a favorite (HM-DEC-060).</summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="bandName">Which band it is on.</param>
    /// <remarks>
    /// The band and nothing else. A frequency somebody saved is closer to a
    /// habit than a setting, and the band answers "which bands does this person
    /// use" without recording where they sit (HM-DEC-018).
    /// </remarks>
    public static void FavoriteSaved(ITelemetry? telemetry, string bandName)
        => telemetry?.Write(TelemetryCategory.Tuning, "favorite_saved",
            new Dictionary<string, object?> { ["band"] = bandName });

    /// <summary>The calling cycle was armed (HM-DEC-098, §0.0.1).</summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="rounds">How many rounds it was armed for.</param>
    /// <param name="intervalSeconds">How long each round is.</param>
    /// <param name="messageLength">
    /// How many characters the message is. **The length and never the text**: the
    /// message carries the operator's callsign and HM-DEC-018 keeps that out of
    /// the record without exception.
    /// </param>
    public static void AutoCallArmed(
        ITelemetry? telemetry, int rounds, double intervalSeconds, int messageLength)
        => telemetry?.Write(TelemetryCategory.Rig, "auto_call_armed",
            new Dictionary<string, object?>
            {
                ["rounds"] = rounds,
                ["intervalSeconds"] = intervalSeconds,
                ["messageLength"] = messageLength,
            });

    /// <summary>The calling cycle started transmitting.</summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="rounds">How many rounds it will run at most.</param>
    public static void AutoCallStarted(ITelemetry? telemetry, int rounds)
        => telemetry?.Write(TelemetryCategory.Rig, "auto_call_started",
            new Dictionary<string, object?> { ["rounds"] = rounds });

    /// <summary>One round of the cycle went out.</summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="round">Which round, counting from one.</param>
    /// <param name="hz">Where the radio was.</param>
    /// <remarks>
    /// **THIS IS WHAT TELLS A CYCLE ROUND FROM THREE MANUAL PRESSES.** Before it
    /// existed the record carried the same three send events either way, so
    /// nobody could say from a log whether the cycle had run at all (§0.0.1).
    /// </remarks>
    public static void AutoCallRound(ITelemetry? telemetry, int round, long hz)
        => telemetry?.Write(TelemetryCategory.Rig, "auto_call_round",
            new Dictionary<string, object?> { ["round"] = round, ["hz"] = hz });

    /// <summary>The cycle stopped, and why.</summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="cause">The stop, as a stable token.</param>
    /// <param name="rounds">How many rounds went out before it stopped.</param>
    /// <param name="answered">
    /// True only where what was heard was shaped like somebody answering.
    /// </param>
    /// <remarks>
    /// **THE REASON IS THE POINT OF THE EVENT** (HM-DEC-077). Every interlock in
    /// `BENCH_CARD.md` has a sentence it is supposed to give, and this carries the
    /// same one as a stable token, so an evening at the dummy load produces
    /// evidence rather than a notebook. A cause is never a display string.
    /// </remarks>
    public static void AutoCallStopped(
        ITelemetry? telemetry, string cause, int rounds, bool answered)
        => telemetry?.Write(TelemetryCategory.Rig, "auto_call_stopped",
            new Dictionary<string, object?>
            {
                ["cause"] = cause,
                ["rounds"] = rounds,
                ["answered"] = answered,
            });

    /// <summary>A place was written into the recent list (HM-OPEN-039).</summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="hz">Where it was.</param>
    /// <param name="named">
    /// Whether a station was identified there. **Whether and never who**
    /// (HM-DEC-073, HM-DEC-018).
    /// </param>
    public static void RecentRemembered(ITelemetry? telemetry, long hz, bool named)
        => telemetry?.Write(TelemetryCategory.Tuning, "recent_remembered",
            new Dictionary<string, object?> { ["hz"] = hz, ["named"] = named });

    /// <summary>A return folded into an entry already in the list.</summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="hz">Where the operator arrived.</param>
    /// <param name="existingHz">The entry it folded into.</param>
    /// <param name="gapHz">How far apart they were.</param>
    /// <param name="visits">How many visits that entry now carries.</param>
    /// <remarks>
    /// **THE ONE THAT PROVES THE TOLERANCE.** HM-DEC-072 rules two hundred hertz
    /// is one place and HM-DEC-134 rests on it, and neither could be checked
    /// against a live session while the fold left no trace: a list with no
    /// duplicates and a list that never folded anything look identical.
    /// </remarks>
    public static void RecentFolded(
        ITelemetry? telemetry, long hz, long existingHz, long gapHz, int visits)
        => telemetry?.Write(TelemetryCategory.Tuning, "recent_folded",
            new Dictionary<string, object?>
            {
                ["hz"] = hz,
                ["existingHz"] = existingHz,
                ["gapHz"] = gapHz,
                ["visits"] = visits,
            });

    /// <summary>The dial moved on before the dwell was met.</summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="hz">Where it was.</param>
    /// <param name="shortBySeconds">How far short of the dwell it fell.</param>
    /// <remarks>
    /// **A LIST THAT STAYS EMPTY WHILE SOMEBODY SITS STILL LOOKS IDENTICAL TO A
    /// BROKEN ONE**, which is why the near miss is recorded and not only the hit.
    /// </remarks>
    public static void RecentDwellShort(
        ITelemetry? telemetry, long hz, double shortBySeconds)
        => telemetry?.Write(TelemetryCategory.Tuning, "recent_dwell_short",
            new Dictionary<string, object?>
            {
                ["hz"] = hz,
                ["shortBySeconds"] = shortBySeconds,
            });

    /// <summary>An entry fell off the end of the list.</summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="hz">Where it was.</param>
    public static void RecentDropped(ITelemetry? telemetry, long hz)
        => telemetry?.Write(TelemetryCategory.Tuning, "recent_dropped",
            new Dictionary<string, object?> { ["hz"] = hz });

    /// <summary>The operator removed a recent entry, or all of them (HM-DEC-134).</summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="all">True for a clear, false for one entry.</param>
    /// <param name="removed">How many went.</param>
    public static void RecentRemoved(ITelemetry? telemetry, bool all, int removed)
        => telemetry?.Write(TelemetryCategory.Tuning, "recent_removed",
            new Dictionary<string, object?> { ["all"] = all, ["removed"] = removed });

    /// <summary>The frequency write itself, which had no event at all.</summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="hz">Where the radio was told to go.</param>
    /// <param name="outcome">`proceeded` or `failed`.</param>
    /// <param name="seconds">How long the command took, or null.</param>
    /// <remarks>
    /// **`tune_requested` SAID SOMEBODY ASKED AND NOTHING SAID WHAT HAPPENED.**
    /// The one command in the middle of every tune left no trace, so a display
    /// disagreeing with the radio could not be placed on either side of it: it
    /// was impossible to tell a write that never went from one that went and was
    /// then undone by a stale reading (§0.0.1).
    /// </remarks>
    public static void TuneWritten(
        ITelemetry? telemetry, long hz, string outcome, double? seconds)
        => telemetry?.Write(
            TelemetryCategory.Tuning,
            "tune_written",
            new Dictionary<string, object?>
            {
                ["outcome"] = outcome,
                ["reason"] = outcome == "proceeded" ? "radio_took_it" : "write_failed",
                ["hz"] = hz,
                ["seconds"] = seconds is { } t ? Math.Round(t, 3) : null,
            },
            outcome == "proceeded" ? TelemetryLevel.Info : TelemetryLevel.Warn);

    /// <summary>The displayed frequency went back to where it had been.</summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="hz">The value it went back to.</param>
    /// <param name="askedFor">Where the operator had just tuned.</param>
    /// <param name="source">What produced the reading that did it.</param>
    /// <param name="sinceTuneSeconds">How long after the tune, or null.</param>
    /// <remarks>
    /// **THIS IS THE SIGNATURE OF THE WHOLE DEFECT AND IT IS ONE LINE.** A
    /// frequency returning to a value it held moments ago, right after a write,
    /// is not an ordinary observation: the radio does not tune itself backwards.
    /// The operator watched it happen on every tune from the app for two builds
    /// and nothing in the record could have been searched for it, because nothing
    /// emitted it.
    /// </remarks>
    public static void FrequencyWentBackwards(
        ITelemetry? telemetry, long hz, long askedFor, string source,
        double? sinceTuneSeconds)
        => telemetry?.Write(
            TelemetryCategory.Tuning,
            "frequency_went_backwards",
            new Dictionary<string, object?>
            {
                ["outcome"] = "degraded",
                ["reason"] = "reading_older_than_the_tune",
                ["hz"] = hz,
                ["askedFor"] = askedFor,
                ["determinedBy"] = source,
                ["secondsSinceTune"] = sinceTuneSeconds is { } t
                    ? Math.Round(t, 3)
                    : null,
            },
            TelemetryLevel.Warn);

    /// <summary>A favorite was removed.</summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="bandName">Which band it was on.</param>
    public static void FavoriteRemoved(ITelemetry? telemetry, string bandName)
        => telemetry?.Write(TelemetryCategory.Tuning, "favorite_removed",
            new Dictionary<string, object?> { ["band"] = bandName });

    /// <summary>A favorite was tuned to.</summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="bandName">Which band it is on.</param>
    public static void FavoriteTuned(ITelemetry? telemetry, string bandName)
        => telemetry?.Write(TelemetryCategory.Tuning, "favorite_tuned",
            new Dictionary<string, object?> { ["band"] = bandName });

    /// <summary>A tune was requested from a story card or a spot.</summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="hz">Target frequency.</param>
    /// <param name="source">Where the click came from, e.g. "story_or_spot".</param>
    public static void TuneRequested(ITelemetry? telemetry, long hz, string source)
        => telemetry?.Write(TelemetryCategory.Tuning, "tune_requested",
            new Dictionary<string, object?> { ["hz"] = hz, ["source"] = source });

    /// <summary>A neighborhood on the map was opened.</summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="name">Neighborhood name.</param>
    public static void NeighborhoodClicked(ITelemetry? telemetry, string name)
        => telemetry?.Write(TelemetryCategory.Explore, "neighborhood_clicked",
            new Dictionary<string, object?> { ["name"] = name });

    /// <summary>A field-guide card was opened.</summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="mode">Mode name, e.g. "FT8".</param>
    public static void ModeCardOpened(ITelemetry? telemetry, string mode)
        => telemetry?.Write(TelemetryCategory.Explore, "mode_card_opened",
            new Dictionary<string, object?> { ["mode"] = mode });

    /// <summary>
    /// The happening-now feed reloaded. Counts and the trigger, never the
    /// content of a spot — a spot names a station (HM-DEC-018).
    /// </summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="trigger">"manual", "timer" or "resume".</param>
    /// <param name="spotCount">Spots in the new set.</param>
    /// <param name="newCount">How many of them were not in the previous set.</param>
    public static void SpotsRefreshed(
        ITelemetry? telemetry, string trigger, int spotCount, int newCount)
        => telemetry?.Write(TelemetryCategory.Explore, "spots_refreshed",
            new Dictionary<string, object?>
            {
                ["trigger"] = trigger,
                ["spotCount"] = spotCount,
                ["newCount"] = newCount,
            });

    /// <summary>
    /// Old spots were dropped from history, so the store stays bounded
    /// (HM-DEC-045). Counts only; a spot names a station.
    /// </summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="removed">How many rows went.</param>
    /// <param name="remaining">How many are left.</param>
    public static void SpotHistoryPruned(ITelemetry? telemetry, int removed, int remaining)
        => telemetry?.Write(TelemetryCategory.Explore, "spot_history_pruned",
            new Dictionary<string, object?>
            {
                ["removed"] = removed,
                ["remaining"] = remaining,
            });

    /// <summary>
    /// The history database could not be opened, so this session remembers
    /// spots in memory only (HM-DEC-045).
    /// </summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <remarks>
    /// Worth recording rather than swallowing: it is the difference between
    /// "the app forgot" and "the disk would not take it", and only the log can
    /// tell them apart afterwards (§0.0.1).
    /// </remarks>
    public static void SpotHistoryUnavailable(ITelemetry? telemetry)
        => telemetry?.Write(TelemetryCategory.Diagnostics, "spot_history_unavailable",
            new Dictionary<string, object?>(),
            TelemetryLevel.Warn);

    /// <summary>Auto-refresh paused or resumed with window visibility.</summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="running">True when the timer is running.</param>
    /// <param name="intervalMinutes">Configured interval; 0 is off.</param>
    public static void SpotTimerChanged(
        ITelemetry? telemetry, bool running, int intervalMinutes)
        => telemetry?.Write(TelemetryCategory.Explore, "spot_timer_changed",
            new Dictionary<string, object?>
            {
                ["running"] = running,
                ["intervalMinutes"] = intervalMinutes,
            });

    /// <summary>An activity source was switched on or off (HM-DEC-022).</summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="sourceName">Source name, e.g. "POTA".</param>
    /// <param name="enabled">True when the source is now on.</param>
    public static void SourceToggled(
        ITelemetry? telemetry, string sourceName, bool enabled)
        => telemetry?.Write(TelemetryCategory.Explore, "source_toggled",
            new Dictionary<string, object?>
            {
                ["source"] = sourceName,
                ["enabled"] = enabled,
            });

    /// <summary>
    /// A source failed a refresh. Records which network and how it failed,
    /// never the request — a spot query carries the operator's callsign in
    /// its User-Agent, and that stays out of the log (HM-DEC-024).
    /// </summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="sourceName">Source name, e.g. "POTA".</param>
    /// <param name="state">The state it landed in, e.g. "Degraded".</param>
    public static void SourceUnhealthy(
        ITelemetry? telemetry, string sourceName, string state)
        => telemetry?.Write(TelemetryCategory.Explore, "source_unhealthy",
            new Dictionary<string, object?>
            {
                ["source"] = sourceName,
                ["state"] = state,
            },
            TelemetryLevel.Warn);

    /// <summary>
    /// The lead card was rebuilt. Records whether there was anything to
    /// suggest and the winning score, never the station it named.
    /// </summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="hasSuggestion">True when a spot cleared the bar.</param>
    /// <param name="score">The chosen spot's score, or 0.</param>
    public static void LeadCardBuilt(
        ITelemetry? telemetry, bool hasSuggestion, int score)
        => telemetry?.Write(TelemetryCategory.Explore, "lead_card_built",
            new Dictionary<string, object?>
            {
                ["hasSuggestion"] = hasSuggestion,
                ["score"] = score,
            });

    /// <summary>A dot on the neighborhood map was clicked to tune.</summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="hz">Target frequency.</param>
    public static void MapDotTuned(ITelemetry? telemetry, long hz)
        => telemetry?.Write(TelemetryCategory.Tuning, "map_dot_tuned",
            new Dictionary<string, object?> { ["hz"] = hz });

    /// <summary>
    /// A spot marker on the dial tape was clicked to tune.
    /// </summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="hz">Target frequency.</param>
    /// <remarks>
    /// Kept apart from the map's event rather than folded into it. The two
    /// surfaces show the same spots at two zoom levels, and which one people
    /// reach for is the question that says whether the tape is earning its
    /// space.
    /// </remarks>
    public static void TapeMarkerTuned(ITelemetry? telemetry, long hz)
        => telemetry?.Write(TelemetryCategory.Tuning, "tape_marker_tuned",
            new Dictionary<string, object?> { ["hz"] = hz });

    /// <summary>
    /// The operator chose a capture device to decode from.
    /// </summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="looksLikeRadio">
    /// Whether the chosen device's name matches the radio's USB codec.
    /// </param>
    /// <remarks>
    /// The device NAME is deliberately not recorded. It can carry a computer's
    /// name, a person's name, or the model of somebody's headset, and none of
    /// that belongs in a file the operator might paste into a public issue
    /// (HM-DEC-018). Whether Hamlet's guess was the one they kept is the part
    /// that would actually help.
    /// </remarks>
    public static void AudioDeviceChosen(ITelemetry? telemetry, bool looksLikeRadio)
        => telemetry?.Write(TelemetryCategory.Decode, "audio_device_chosen",
            new Dictionary<string, object?> { ["looksLikeRadio"] = looksLikeRadio });

    /// <summary>
    /// The diagnostics screen was opened (HM-DEC-050).
    /// </summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="knownCount">How many values had actually been read.</param>
    /// <remarks>
    /// The count and nothing else. What the radio is tuned to and how its
    /// filters are set are the operator's business, and none of it belongs in a
    /// file they might paste into a public issue (HM-DEC-018). That somebody
    /// needed this screen, and how much Hamlet knew when they did, is the part
    /// worth recording.
    /// </remarks>
    public static void RigDiagnosticsOpened(ITelemetry? telemetry, int knownCount)
        => telemetry?.Write(TelemetryCategory.Rig, "rig_diagnostics_opened",
            new Dictionary<string, object?> { ["knownValues"] = knownCount });

    /// <summary>
    /// **The digital decoder says it exists**, as the CW decoder already does.
    /// </summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="mode">FT8 or FT4.</param>
    /// <param name="slotSeconds">How long one slot runs on that grid.</param>
    /// <param name="sampleRate">What the audio path declared.</param>
    /// <param name="device">The capture device, by name, or null.</param>
    /// <remarks>
    /// <para>**THE FT8 DECODER NEVER SAID IT EXISTED, SO ITS SILENCE WAS
    /// UNREADABLE** (work instruction 305 task 4). The file from 2026-09-10 carried
    /// `decoder_started` with `pitchHz 600` and two `decode_quality` events counting
    /// elements and characters - **all three of those are the CW decoder.** Nothing
    /// anywhere said a digital decoder had started, so a Digital tab that decoded
    /// nothing and a Digital tab that was never listening were the same file.</para>
    /// <para>**A DEVICE NAME IS NOT PERSONAL** (§2.1, and Tim of 2026-09-10 in those
    /// words). No callsign, no name, no grid and no location goes in one.</para>
    /// </remarks>
    public static void DigitalDecoderStarted(
        ITelemetry? telemetry,
        string mode,
        double slotSeconds,
        int sampleRate,
        string? device)
        => telemetry?.Write(TelemetryCategory.Decode, "digital_decoder_started",
            new Dictionary<string, object?>
            {
                ["mode"] = mode,
                ["slotSeconds"] = slotSeconds,
                ["sampleRate"] = sampleRate,
                ["device"] = string.IsNullOrWhiteSpace(device)
                    ? StartupSnapshot.Unknown
                    : device,
            });

    /// <summary>
    /// The CW decoder started listening (HM-DEC-048).
    /// </summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="simulated">Whether the audio is synthesized.</param>
    /// <param name="sampleRate">Samples per second.</param>
    /// <param name="pitchHz">The pitch it was told to start looking at.</param>
    /// <param name="deviceChoice">
    /// Which of the five rules picked the capture device, or null where no device
    /// was chosen at all — the training radio, which opens none (unit 236).
    /// </param>
    /// <param name="looksLikeRadio">
    /// Whether the chosen device's name matches the radio's USB codec, or null
    /// where nothing was chosen.
    /// </param>
    /// <param name="captureDevicesOffered">
    /// How many capture devices the machine offered, or null where the list was
    /// never asked for.
    /// </param>
    /// <remarks>
    /// <para>The parameters a decode ran with, which §0.0.1 asks for by name. What
    /// is NOT here, and never will be, is anything that was decoded: the category's
    /// own description says decoder runs and confidence statistics, never
    /// message content, and a transcript names two stations who did not agree to
    /// be in this file (HM-DEC-018).</para>
    /// <para>**AND SINCE UNIT 236 IT SAYS WHY THIS DEVICE** — never which one.
    /// Hamlet chooses the capture device for the operator on every launch, from a
    /// remembered id unit 235 measured to be absent from his settings, and until
    /// now no file anywhere said which of the five rules had run. A machine with no
    /// USB codec in the list and nothing remembered falls through to the system
    /// default, which is Hamlet listening to a laptop microphone all morning while
    /// every layer below it works perfectly.</para>
    /// <para>**THE BRANCH IS RECORDED AND THE DEVICE IS NOT** (HM-DEC-018), which
    /// is the shape <c>AudioDeviceChosen</c> above already has and for the same
    /// reason: a device name can carry a computer's name, a person's name or the
    /// model of somebody's headset.</para>
    /// <para>**THE THREE NEW PARAMETERS ARE OPTIONAL SO EVERY EXISTING CALLER
    /// KEEPS COMPILING AND KEEPS ITS MEANING**, which is unit 233's precedent for
    /// adding beside rather than substituting. This was extended rather than given
    /// an event of its own because it is one fact about one moment: a separate line
    /// could be present when this one is missing, and a reader joining two lines by
    /// timestamp is exactly the ambiguity §0.0.1 exists to prevent.</para>
    /// </remarks>
    public static void DecoderStarted(
        ITelemetry? telemetry,
        bool simulated,
        int sampleRate,
        int pitchHz,
        AudioDeviceChoiceReason? deviceChoice = null,
        bool? looksLikeRadio = null,
        int? captureDevicesOffered = null)
        => telemetry?.Write(TelemetryCategory.Decode, "decoder_started",
            new Dictionary<string, object?>
            {
                ["simulated"] = simulated,
                ["sampleRate"] = sampleRate,
                ["pitchHz"] = pitchHz,
                ["deviceChoice"] = deviceChoice?.ToString(),
                ["looksLikeRadio"] = looksLikeRadio,
                ["captureDevicesOffered"] = captureDevicesOffered,
            });

    /// <summary>
    /// The waterfall's spectrum source changed (HM-DEC-026). Records whether
    /// the signals are simulated, because "the waterfall was showing
    /// synthetic signals" is the first thing worth knowing when someone
    /// reports that a decode looked wrong.
    /// </summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="sourceKind">"training", or the radio's scope.</param>
    /// <param name="bandName">Band being swept, e.g. "40 m".</param>
    /// <param name="simulated">True when the frames are synthesised.</param>
    public static void SpectrumSourceChanged(
        ITelemetry? telemetry, string sourceKind, string bandName, bool simulated)
        => telemetry?.Write(TelemetryCategory.Explore, "spectrum_source_changed",
            new Dictionary<string, object?>
            {
                ["source"] = sourceKind,
                ["band"] = bandName,
                ["simulated"] = simulated,
            });

    /// <summary>
    /// A field-guide audio sample was played (HM-DEC-027). The mode and the
    /// speed, which is the part that says whether the copy-speed ladder is
    /// being used at all.
    /// </summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="mode">Mode demonstrated, e.g. "Cw".</param>
    /// <param name="wordsPerMinute">CW speed; meaningless for other modes.</param>
    public static void ModeSamplePlayed(
        ITelemetry? telemetry, string mode, int wordsPerMinute)
        => telemetry?.Write(TelemetryCategory.Explore, "mode_sample_played",
            new Dictionary<string, object?>
            {
                ["mode"] = mode,
                ["wpm"] = wordsPerMinute,
            });

    /// <summary>
    /// A license class was resolved from a lookup (HM-DEC-028). The class and
    /// which service answered — never the callsign, which is what was sent to
    /// get this answer and still never enters telemetry (HM-DEC-019).
    /// </summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="licenseClass">Class name, e.g. "General".</param>
    /// <param name="sourceName">Service that answered.</param>
    public static void LicenseClassResolved(
        ITelemetry? telemetry, string licenseClass, string sourceName)
        => telemetry?.Write(TelemetryCategory.Diagnostics, "license_class_resolved",
            new Dictionary<string, object?>
            {
                ["class"] = licenseClass,
                ["source"] = sourceName,
            });

    /// <summary>
    /// A lookup disagreed with a hand-set class, so the operator was asked.
    /// </summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="found">What the lookup said.</param>
    /// <param name="existing">What the operator had set.</param>
    public static void LicenseClassMismatch(
        ITelemetry? telemetry, string found, string existing)
        => telemetry?.Write(TelemetryCategory.Diagnostics, "license_class_mismatch",
            new Dictionary<string, object?>
            {
                ["found"] = found,
                ["existing"] = existing,
            },
            TelemetryLevel.Warn);

    /// <summary>A license lookup did not produce a class.</summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="outcome">"NotFound" or "Unavailable".</param>
    public static void LicenseClassLookupFailed(ITelemetry? telemetry, string outcome)
        => telemetry?.Write(TelemetryCategory.Diagnostics, "license_lookup_failed",
            new Dictionary<string, object?> { ["outcome"] = outcome },
            TelemetryLevel.Warn);

    /// <summary>
    /// The transmit guard rail was switched on or off (HM-DEC-029).
    /// </summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="enabled">True when Hamlet will hold transmissions back.</param>
    public static void TransmitGuardToggled(ITelemetry? telemetry, bool enabled)
        => telemetry?.Write(TelemetryCategory.Diagnostics, "transmit_guard_toggled",
            new Dictionary<string, object?> { ["enabled"] = enabled });

    /// <summary>The upgrade ladder was opened from the band-map status line.</summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="fromClass">The class the operator holds now.</param>
    public static void UpgradeLadderOpened(ITelemetry? telemetry, string fromClass)
        => telemetry?.Write(TelemetryCategory.Explore, "upgrade_ladder_opened",
            new Dictionary<string, object?> { ["fromClass"] = fromClass });

    /// <summary>A panel was expanded or collapsed (HM-DEC-021).</summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="panelKey">Stable panel id, e.g. "spots".</param>
    /// <param name="expanded">True when the panel is now open.</param>
    public static void PanelToggled(ITelemetry? telemetry, string panelKey, bool expanded)
        => telemetry?.Write(TelemetryCategory.Diagnostics, "panel_toggled",
            new Dictionary<string, object?>
            {
                ["panel"] = panelKey,
                ["expanded"] = expanded,
            });

    // ---- Decisions, not only completions (HM-DEC-077) --------------------

    /// <summary>
    /// Hamlet evaluated whether a send could reach the air.
    /// </summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="readiness">The verdict, carrying what decided it.</param>
    /// <param name="state">Rig state as Hamlet believed it.</param>
    /// <param name="trigger">What caused the evaluation, as a stable token.</param>
    /// <remarks>
    /// <para>THE EVENT THE EVENING THIS WAS WRITTEN NEEDED AND DID NOT HAVE. A
    /// disabled button fires no handler, so nothing was written, so the record
    /// could not tell "Hamlet refused" from "Hamlet is broken" from "nobody
    /// pressed it". This fires when readiness recomputes rather than when
    /// something is pressed, which is what makes the absence of a press
    /// visible.</para>
    /// <para>NO MESSAGE TEXT, EVER (HM-DEC-018). It names preconditions and
    /// carries numbers. There is no parameter here that could hold what was
    /// being sent.</para>
    /// </remarks>
    public static void TransmitReadinessEvaluated(
        ITelemetry? telemetry, CwReadiness readiness, RigState state, string trigger)
    {
        if (telemetry is null || readiness is null || state is null)
        {
            return;
        }

        var body = readiness.AsEvent();

        telemetry.Write(
            TelemetryCategory.Rig, "transmit_readiness",
            body.ToBag(Merge(
                new Dictionary<string, object?>
                {
                    ["trigger"] = trigger,
                    ["state"] = readiness.State.ToString(),
                },
                RigSnapshot.Full(state, DateTime.UtcNow))),
            body.Level);
    }

    /// <summary>
    /// The rig state as Hamlet holds it, on a slow heartbeat.
    /// </summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="previous">What was reported last time, or null.</param>
    /// <param name="state">What Hamlet knows now.</param>
    /// <remarks>
    /// A DELTA, SO A QUIET SESSION STILL HAS A SPINE. The long session that
    /// prompted this ran nearly two hours with its last human action in the
    /// first five minutes, and nothing in between said what the radio was doing.
    /// </remarks>
    public static void RigHeartbeat(
        ITelemetry? telemetry, RigState? previous, RigState state)
    {
        if (telemetry is null || state is null)
        {
            return;
        }

        telemetry.Write(
            TelemetryCategory.Rig, "rig_heartbeat",
            RigSnapshot.Delta(previous, state, DateTime.UtcNow));
    }

    /// <summary>
    /// A connection outcome, with the state it produced.
    /// </summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="outcome">What happened.</param>
    /// <param name="reason">A stable token for why.</param>
    /// <param name="port">Port name or the simulated-rig entry.</param>
    /// <param name="rigType">"simulated" or the model.</param>
    /// <param name="state">Rig state after it, or null.</param>
    /// <param name="unrequested">
    /// True when nobody asked for this, which makes it a warning however well
    /// it went (HM-DEC-077).
    /// </param>
    /// <remarks>
    /// A RECONNECT NOBODY ASKED FOR IS A WARNING. The evening this was written,
    /// a second connect fired thirteen seconds after the first with the decoder
    /// restarting alongside it, and it was logged identically to a healthy one.
    /// </remarks>
    public static void ConnectOutcome(
        ITelemetry? telemetry, Outcome outcome, string reason,
        string port, string rigType, RigState? state, bool unrequested = false)
    {
        if (telemetry is null)
        {
            return;
        }

        var body = new OutcomeEvent(outcome, reason, Array.Empty<DeterminedBy>());

        var extra = new Dictionary<string, object?>
        {
            ["port"] = port,
            ["rigType"] = rigType,
            ["unrequested"] = unrequested,
        };

        if (state is not null)
        {
            foreach (var pair in RigSnapshot.Full(state, DateTime.UtcNow))
            {
                extra[pair.Key] = pair.Value;
            }
        }

        var level = unrequested && body.Level == TelemetryLevel.Info
            ? TelemetryLevel.Warn
            : body.Level;

        telemetry.Write(
            TelemetryCategory.Rig, "connect_outcome", body.ToBag(extra), level);
    }

    /// <summary>
    /// A rig read did not come back.
    /// </summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="field">Which field, as its name.</param>
    /// <param name="command">The CI-V command, e.g. "16 47".</param>
    public static void RigReadTimedOut(
        ITelemetry? telemetry, string field, string command)
        => telemetry?.Write(
            TelemetryCategory.Rig, "rig_read_timeout",
            new Dictionary<string, object?>
            {
                ["outcome"] = "failed",
                ["reason"] = "timeout",
                ["field"] = field,
                ["command"] = command,
            },
            TelemetryLevel.Warn);

    /// <summary>
    /// What the decoder has been hearing, aggregated over an interval.
    /// </summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="window">The counts and measurements.</param>
    /// <remarks>
    /// COUNTS AND MEASUREMENTS, NEVER TEXT (HM-DEC-018). The window carries how
    /// many characters were emitted at each confidence and why things were
    /// rejected. It has no member that can hold a decoded character, which is
    /// deliberate: the shape refuses rather than the call site remembering.
    /// </remarks>
    public static void DecodeWindow(ITelemetry? telemetry, DecodeWindow? window)
    {
        if (telemetry is null || window is null || window.IsEmpty)
        {
            return;
        }

        telemetry.Write(
            TelemetryCategory.Decode, "decode_window", window.ToBag(),
            window.Level);
    }
    /// <summary>A ratio rounded for the record, or null where none was taken.</summary>
    /// <remarks>
    /// **NULL AND NOT NaN, AND NOT ZERO.** A JSON NaN is not valid JSON in most
    /// readers, and a zero would read as a sound card that delivered nothing
    /// (HM-DEC-009). Absent is the honest entry for a measurement nobody took.
    /// </remarks>
    private static object? Ratio(double value)
        => double.IsNaN(value) ? null : Math.Round(value, 4);



    /// <summary>
    /// **What the screen actually drew when a slot decoded** (work instruction 305
    /// task 5).
    /// </summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="decodes">How many messages came out of the slot.</param>
    /// <param name="rowsAdded">How many of them became rows on the whole table.</param>
    /// <param name="rowsShown">How many rows the filters left on the visible one.</param>
    /// <param name="mine">How many rows are addressed to the operator.</param>
    /// <param name="cards">How many contact cards stand after it.</param>
    /// <remarks>
    /// <para>**A SLOT THAT DECODES AND SHOWS NO ROW IS INVISIBLE.** The record could
    /// say a slot was cut and what came out of the decoder, and stopped there - so a
    /// message that decoded and was filtered out, a message that decoded and was
    /// swallowed as a duplicate, and a message that reached the screen all left the
    /// same line. **This closes the last gap between *it decoded* and *he saw
    /// it*.**</para>
    /// <para>**COUNTS AND NEVER CONTENT** (§2.1, HM-DEC-018). How many rows landed
    /// on which list makes the screen readable; what any of them said does not, and
    /// this payload has nowhere to put it.</para>
    /// <para>**ONE EVENT PER SLOT**, which the instruction says is enough. A line
    /// per row would be four a second on a busy band and would drown the file it is
    /// meant to make readable.</para>
    /// </remarks>
    public static void DecodesReachedTheScreen(
        ITelemetry? telemetry,
        int decodes,
        int rowsAdded,
        int rowsShown,
        int mine,
        int cards)
        => telemetry?.Write(TelemetryCategory.Decode, "decodes_drawn",
            new Dictionary<string, object?>
            {
                ["outcome"] = rowsAdded > 0 ? "proceeded" : "degraded",
                ["reason"] = decodes == 0
                    ? "nothing_decoded"
                    : rowsAdded == 0
                        ? "decoded_but_no_row_added"
                        : "drawn",
                ["decodes"] = decodes,
                ["rowsAdded"] = rowsAdded,
                ["rowsOnTheTable"] = rowsShown,
                ["rowsAddressedToTheOperator"] = mine,
                ["cards"] = cards,
            },
            decodes > 0 && rowsAdded == 0 ? TelemetryLevel.Warn : TelemetryLevel.Info);

    /// <summary>
    /// **What became of a decoded row, or a card, on the screen** (R36, work instruction 380
    /// section 6 ruling 1, criterion 3.1 and 3.2).
    /// </summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="kind">A row or a card.</param>
    /// <param name="state">Which of the five things became of it.</param>
    /// <param name="by">
    /// The gate or the panel that did it - <see cref="OnScreenBy"/>, a <c>PanelKeys</c> value,
    /// or empty where nothing did.
    /// </param>
    /// <param name="isTextOnly">
    /// True for a PSK31 or Olivia item, false for a slotted one. **It chooses the category and
    /// it is a fact about the item**, handed in by the call site rather than decided there.
    /// </param>
    /// <param name="offsetHz">Where a text row sits, or where the station a card stands for
    /// sits, or null.</param>
    /// <param name="slot">A slotted row's slot as <c>HHmmss</c>, or "".</param>
    /// <param name="dialHz">The dial it was heard on, or 0.</param>
    /// <param name="count">1 for an item event, and <c>n</c> where one line stands for
    /// <c>n</c> items inside a sampling window.</param>
    /// <param name="subMode">The strip label the operator chose, or "" for unknown.</param>
    /// <param name="places">
    /// **Where every one of the <paramref name="count"/> items actually was** - unit 381's whole
    /// subject - or null where the call site has no list to give.
    /// </param>
    /// <param name="viewport">The scroller's numbers, on a <c>scrolled_out</c> line only.</param>
    /// <remarks>
    /// <para>**WHAT A PLACE IS, AND WHAT IT IS NOT** (work instruction 381 section 6 ruling 1).
    /// A place is **an audio offset in whole Hz, written as a number** - the figure Tim reads off
    /// his own waterfall - and it is **never an identity**. The three maps behind this line are
    /// keyed by a row object, by a channel and **by a callsign**; not one of those keys reaches
    /// the file, and an item Hamlet has no offset for is **counted and not named** (HM-DEC-018
    /// §2.1). The tenth of a hertz is deliberately dropped: unit 381 task 1 weighed it on the
    /// file at **5.07 bytes a place in whole Hz against 6.93 at one decimal**, and a row is
    /// identified by which carrier it is rather than by a tenth of a hertz nobody tunes to.</para>
    /// <para>**AND `count` DOES NOT CHANGE MEANING BECAUSE A LIST ARRIVED.** It is still the
    /// number of ITEMS, never the number of changes: a live PSK31 row is rebuilt four times a
    /// second, and unit 380 measured 521 state changes across four carriers in 38 seconds. A
    /// place list is not a licence to count changes again.</para>
    /// <para>**ONE WRITER, ONE EVENT NAME, AND R13 CUTS BOTH WAYS.** The rule is *no new event
    /// type where an existing writer will carry it*: none of the eleven existing writers carries
    /// what became of a row, and five new ones where one will do is the same fault from the other
    /// side. <see cref="DecodesReachedTheScreen"/> is the nearest thing in the tree and it is a
    /// per-slot COUNT - it can say four rows were drawn and three were not, and it cannot say
    /// WHICH, or WHERE, or BY WHAT, which is the whole of R36's complaint.</para>
    /// <para>**THE CATEGORY IS CHOSEN HERE AND NEVER AT A CALL SITE.** A text row is the
    /// operator's PSK31 story and goes in <see cref="TelemetryCategory.Psk31"/>; a slotted row is
    /// FT8's and goes in <see cref="TelemetryCategory.Decode"/>. That is the switch he already
    /// uses for each mode, and the <c>Psk31</c> member's own remarks say why the two are not one:
    /// a switch somebody turns off to quieten FT8 would take the PSK31 answers with it. **No new
    /// category** - the enum's comment makes adding one a deliberate act, it would need a
    /// Settings switch, and nothing in this step licenses it.</para>
    /// <para>**AN OFFSET, A SLOT, A KIND, A COUNT, A REASON** (HM-DEC-018 §2.1, and the
    /// <c>Psk31</c> category's own narrower line). There is no parameter here that could hold a
    /// callsign, a grid, an operator's name or a word of decoded text, and the privacy walk in
    /// <c>CallsignPrivacyTests</c> scans the serialised JSON rather than trusting this
    /// sentence.</para>
    /// <para>**IT IS A READING AND NOTHING ACTS ON IT** (CLAUDE.md §0.2). Nothing on the screen
    /// changes because a line was written, and nothing the screen does depends on one having
    /// been.</para>
    /// </remarks>
    public static void OnScreen(
        ITelemetry? telemetry,
        OnScreenKind kind,
        OnScreenState state,
        string by,
        bool isTextOnly,
        double? offsetHz,
        string slot,
        long dialHz,
        int count,
        string? subMode,
        OnScreenPlaces? places = null,
        OnScreenViewport? viewport = null)
    {
        if (telemetry is null)
        {
            return;
        }

        var data = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["kind"] = kind == OnScreenKind.Card ? "card" : "row",
            ["state"] = Word(state),
            ["by"] = by ?? "",
            ["count"] = count,
            ["subMode"] = string.IsNullOrWhiteSpace(subMode)
                ? StartupSnapshot.Unknown
                : subMode,
        };

        // **WHERE IT WAS, IN WHICHEVER TERMS THE ITEM HAS.** A text row has an audio offset
        // and no slot; a slotted row has both a slot and a dial. **A fact Hamlet does not have
        // is absent rather than zero** (§0.0): a `slot` of "" and a `dialHz` of 0 would read as
        // a row heard at the bottom of the band in the first second of the day.
        if (offsetHz is { } hz)
        {
            data["offsetHz"] = Math.Round(hz, 1);
        }

        if (!string.IsNullOrEmpty(slot))
        {
            data["slot"] = slot;
        }

        if (dialHz > 0)
        {
            data["dialHz"] = dialHz;
        }

        // **WHERE EVERY ITEM THIS LINE COUNTS ACTUALLY WAS**, and not the head's place alone
        // (work instruction 381 section 6 ruling 1). `offsetHz` above is unchanged and is still
        // the head, so every reader and every guard written against unit 380's file goes on
        // working - **the head is simply the first element of `at`**, in whole Hz.
        //
        // **A PLACE IS A NUMBER AND NEVER AN IDENTITY** (HM-DEC-018 §2.1). The three maps behind
        // this line are keyed by a row object, by a channel and BY A CALLSIGN, and not one of
        // those keys reaches this dictionary: an item Hamlet has no offset for is counted in
        // `atDropped` rather than named by its key.
        //
        // **AN ABSENT FACT IS ABSENT AND NEVER ZERO** (§0.0). An empty list writes no `at`, no
        // truncation writes no `atDropped`, and a group inside one slot writes no `slotLast`.
        if (places is { } where)
        {
            if (where.At.Count > 0)
            {
                data["at"] = where.At;
            }

            // **TRUNCATION IS NEVER SILENT** (ruling 1 item 4). `count` still counts them all,
            // so `count == at.length + atDropped` and a reader can check the file against
            // itself.
            if (where.Dropped > 0)
            {
                data["atDropped"] = where.Dropped;
            }

            // The span the places sit inside, where the group reached past its head's slot.
            if (!string.IsNullOrEmpty(where.SlotLast)
                && !string.Equals(where.SlotLast, slot, StringComparison.Ordinal))
            {
                data["slotLast"] = where.SlotLast;
            }
        }

        if (viewport is { } seen)
        {
            data["firstIndex"] = seen.First;
            data["lastIndex"] = seen.Last;
            data["extent"] = Math.Round(seen.Extent, 1);
            data["viewport"] = Math.Round(seen.Viewport, 1);
            data["offset"] = Math.Round(seen.Offset, 1);
        }

        telemetry.Write(
            isTextOnly ? TelemetryCategory.Psk31 : TelemetryCategory.Decode,
            "on_screen",
            data);
    }

    /// <summary>The five states as the file spells them.</summary>
    private static string Word(OnScreenState state)
        => state switch
        {
            OnScreenState.Drawn => "drawn",
            OnScreenState.Filtered => "filtered",
            OnScreenState.ScrolledOut => "scrolled_out",
            OnScreenState.Folded => "folded",
            _ => "removed",
        };

    /// <summary>
    /// **The owner's points file was read, or was not** (work instruction 331 task 6, §R13).
    /// </summary>
    /// <param name="telemetry">The sink, or null.</param>
    /// <param name="kinds">How many of the eight kinds the file named.</param>
    /// <param name="hash">Eight hex characters of SHA-256 over the bytes read, or "".</param>
    /// <param name="rankNames">How many ranks the file names (work instruction 336 task 2).</param>
    /// <remarks>
    /// **THE HASH AND THE COUNTS, AND NOTHING ELSE** (§R13, and the instruction's own list).
    /// No callsign, no entity name, **no point value and no rank name**: the numbers and the
    /// names are the owner's private judgement of his own station and a record of them is a
    /// record of something he did not ask anybody to keep. The hash is enough to tell two runs
    /// of one file from a run of two files, and the count of rank names says whether his names
    /// were read without saying what they are.
    /// </remarks>
    public static void AchievementPointsLoaded(
        ITelemetry? telemetry, int kinds, string hash, int rankNames)
        => telemetry?.Write(TelemetryCategory.Explore, "achievement_points_loaded",
            new Dictionary<string, object?>
            {
                ["outcome"] = kinds > 0 ? "proceeded" : "degraded",
                ["reason"] = kinds > 0 ? "read" : "unreadable",
                ["kinds"] = kinds,
                ["fileHash"] = hash,
                ["rankNames"] = rankNames,
            },
            kinds > 0 ? TelemetryLevel.Info : TelemetryLevel.Warn);

    /// <summary>**The achievements window opened** (work instruction 332 task 1, §R13).</summary>
    /// <param name="telemetry">The sink, or null.</param>
    /// <param name="kinds">How many badges the page drew.</param>
    /// <param name="states">How many states the log scored (work instruction 336 task 1).</param>
    /// <remarks>
    /// **THIS IS THE RECORD THAT THE LOG WAS READ AND SCORED**, so the count of states scored is
    /// here (R13): a count and never a code, because which states he has worked is a record of
    /// where he was heard (HM-DEC-018).
    /// </remarks>
    public static void AchievementsOpened(ITelemetry? telemetry, int kinds, long states)
        => telemetry?.Write(TelemetryCategory.Explore, "achievements_opened",
            new Dictionary<string, object?>
            {
                ["kinds"] = kinds,
                ["states"] = states,
            });

    /// <summary>
    /// **A badge was pressed and its category replaced the page** (work instruction 332 task
    /// 1, §R13).
    /// </summary>
    /// <param name="telemetry">The sink, or null.</param>
    /// <param name="kind">The kind, by its points-file key or `continent-XX`.</param>
    /// <param name="cards">How many cards and badges the category drew.</param>
    /// <remarks>
    /// **THE KIND AND A COUNT, AND NOTHING ABOUT WHAT IS INSIDE IT** (work instruction 335
    /// task 1, R13). The count says how full the page was, so a page that drew nothing can be
    /// told from one that drew forty; the cards themselves are never written, because the
    /// countries he has worked are a record of where he was heard.
    /// </remarks>
    public static void AchievementCategoryOpened(ITelemetry? telemetry, string kind, int cards)
        => telemetry?.Write(TelemetryCategory.Explore, "achievement_category_opened",
            new Dictionary<string, object?>
            {
                ["kind"] = kind,
                ["cards"] = cards,
            });

    /// <summary>**The back control left a category** (work instruction 332 task 1, §R13).</summary>
    /// <param name="telemetry">The sink, or null.</param>
    /// <param name="kind">The kind that closed.</param>
    public static void AchievementCategoryClosed(ITelemetry? telemetry, string kind)
        => telemetry?.Write(TelemetryCategory.Explore, "achievement_category_closed",
            new Dictionary<string, object?>
            {
                ["kind"] = kind,
            });

    /// <summary>
    /// **The green zone drew, once a session** (work instruction 332 task 2, §R13).
    /// </summary>
    /// <param name="telemetry">The sink, or null.</param>
    /// <param name="width">The panel's width.</param>
    /// <param name="height">The panel's height.</param>
    /// <param name="regions">Which regions drew: `left,map,right`.</param>
    public static void GreenZoneRendered(
        ITelemetry? telemetry, double width, double height, string regions)
        => telemetry?.Write(TelemetryCategory.Explore, "green_zone_rendered",
            new Dictionary<string, object?>
            {
                ["width"] = Math.Round(width, 1),
                ["height"] = Math.Round(height, 1),
                ["regions"] = regions,
            });

    /// <summary>
    /// **The night side was worked out from the clock** (work instruction 332 task 2, §R13).
    /// </summary>
    /// <param name="telemetry">The sink, or null.</param>
    /// <param name="subsolarLongitude">Where the sun is overhead, degrees east.</param>
    /// <param name="declination">The sun's declination, degrees north.</param>
    /// <remarks>
    /// **THE SUN AND NOTHING ELSE** (the instruction's own words). Not the operator's grid:
    /// where he lives is not something this record needs to say the sun was computed.
    /// </remarks>
    public static void TerminatorComputed(
        ITelemetry? telemetry, double subsolarLongitude, double declination)
        => telemetry?.Write(TelemetryCategory.Explore, "terminator_computed",
            new Dictionary<string, object?>
            {
                ["subsolarLongitude"] = Math.Round(subsolarLongitude, 2),
                ["declination"] = Math.Round(declination, 2),
            });

    /// <summary>
    /// **One kind's score moved** (work instruction 331 task 6, §R13).
    /// </summary>
    /// <param name="telemetry">The sink, or null.</param>
    /// <param name="kind">Which kind, by its points-file key.</param>
    /// <param name="delta">How much it moved by.</param>
    /// <param name="totalAfter">The running total after the move.</param>
    /// <remarks>
    /// **THE KIND AND THE ARITHMETIC, AND NEVER WHAT EARNED IT** (§R13). *Countries went
    /// up by 5* is a fact about a score; *Norway* is a fact about where he was heard, and
    /// this record does not carry one.
    /// </remarks>
    public static void AchievementScoreChanged(
        ITelemetry? telemetry, string kind, int delta, int totalAfter)
        => telemetry?.Write(TelemetryCategory.Explore, "achievement_score_changed",
            new Dictionary<string, object?>
            {
                ["outcome"] = "proceeded",
                ["reason"] = "scored",
                ["kind"] = kind,
                ["delta"] = delta,
                ["totalAfter"] = totalAfter,
            });

    /// <summary>
    /// What every FT8 slot the tab decoded gave up, one line each (unit 233).
    /// </summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="slots">The census, one entry per slot that was cut and run.</param>
    /// <param name="refusal">
    /// Why nothing could be run, in the reader's own words, or "" where it ran.
    /// </param>
    /// <param name="offset">The clock offset the reading was cut against.</param>
    /// <param name="nowUtc">
    /// <param name="arrival">What the audio path delivered, as counts.</param>
    /// <param name="level">How loud the audio is, or null where nothing measured it.</param>
    /// The moment the line is written, by the PC clock, used only to age the clock
    /// measurement. Passed rather than read, so the payload is a function of its
    /// arguments.
    /// </param>
    /// <remarks>
    /// <para>**THIS IS THE ARTEFACT THAT SURVIVES AN UNATTENDED SESSION**, and it
    /// is the whole reason unit 233 exists. On 2026-09-03 the owner sat at 14.074,
    /// got an empty table, and the machine kept no record of it at all: the capture
    /// folder was never created, and the only thing telemetry had ever said about a
    /// decode was a CW confidence count. Since unit 225 the tab decodes every slot
    /// with no press, so a morning at the radio can produce 240 of these an hour or
    /// none — and *none* is itself readable.</para>
    /// <para>**A SLOT THAT REFUSED IS AN EVENT, NOT A SILENCE.** Where the reader
    /// could not cut anything, its sentence is written verbatim and no slot lines
    /// are. Where it cut slots, there is one line per slot whether or not the slot
    /// produced text.</para>
    /// <para>**COUNTS AND MEASUREMENTS, NEVER TEXT** (HM-DEC-018), and the signature
    /// is what enforces it. <see cref="Ft8Reception"/> is deliberately *not* the
    /// parameter here even though the call site holds one: it carries
    /// <see cref="Ft8Decode"/> rows, and an FT8 message is very often a pair of
    /// callsigns. <see cref="Ft8SlotCensus"/> has no member that can hold a
    /// character, so the shape refuses rather than this method remembering — the
    /// same reasoning that keeps <see cref="DecodeWindow"/> unable to hold a decoded
    /// letter. The refusal sentence is Hamlet's own words about its own state and is
    /// not anything that was on the air.</para>
    /// <para>**A COSTAS MATCH COUNT IS NOT A SIGNAL-TO-NOISE RATIO** (`CLAUDE.md`
    /// §0.0), and the key says so. There is no `snr` in this payload and none is
    /// invented: a plausible number under that heading would be read as a
    /// measurement by everyone downstream.</para>
    /// <para>**AND SINCE UNIT 236 IT SAYS WHETHER THERE WAS ANY AUDIO AT ALL.**
    /// Every field above describes the decode, so a muted sound card, a radio with
    /// its USB cable out, a laptop microphone in a quiet room and a band with no
    /// decodable FT8 in it produced byte-identical lines — which is the fork the
    /// bench check of 2026-09-03 died on. The level fields are a measurement of the
    /// audio the slot was cut from, taken at the rate it arrived, and the count of
    /// samples that were exactly zero is what separates a dead input from a quiet
    /// one. **A level is not a signal-to-noise ratio** (`CLAUDE.md` §0.0) and an
    /// all-zero slot writes null rather than a floor (HM-DEC-009).</para>
    /// <para>**IT COUNTS AND IT DOES NOT INTERPRET** (`CLAUDE.md` §12.1). Nothing
    /// here concludes that the band was quiet or that a station was weak.</para>
    /// </remarks>
    public static void Ft8SlotsRead(
        ITelemetry? telemetry,
        IReadOnlyList<Ft8SlotCensus>? slots,
        string refusal,
        ClockOffset offset,
        DateTime nowUtc,
        AudioArrival arrival = default,
        AudioLevel? level = null)
    {
        if (telemetry is null)
        {
            return;
        }

        var age = offset.Age(nowUtc);

        if (!string.IsNullOrEmpty(refusal))
        {
            telemetry.Write(
                TelemetryCategory.Decode,
                "ft8_slot",
                new Dictionary<string, object?>(StringComparer.Ordinal)
                {
                    ["outcome"] = "refused",

                    // Verbatim, because a paraphrase of a refusal is a different
                    // refusal and the operator is reading the same sentence.
                    ["refusal"] = refusal,
                    ["clockOffsetSeconds"] = offset.OffsetSeconds is { } known
                        ? Math.Round(known, 3)
                        : null,
                    ["clockOffsetAgeSeconds"] = age is { } old
                        ? Math.Round(old.TotalSeconds, 1)
                        : null,

                    // **THE AUDIO PATH'S OWN NUMBERS, ON THE REFUSAL TOO.** A
                    // refusal that cannot say whether the audio arrived is the
                    // line that read `nothing decoded yet` for an evening while
                    // the tap was filling at 13% of real time.
                    ["arrivalRatio"] = Ratio(arrival.RecentRatio),
                    ["slotArrivalRatio"] = Ratio(arrival.SlotRatio),
                    ["queueDroppedChunks"] = arrival.QueueDroppedChunks,
                    ["queueDroppedSamples"] = arrival.QueueDroppedSamples,
                    ["callbackFailures"] = arrival.CallbackFailures,
                    ["emptyBuffers"] = arrival.EmptyBuffers,
                    ["longestCallbackMicroseconds"] =
                        Math.Round(arrival.LongestCallbackMicroseconds, 0),

                    // **THE BUDGET THAT FIGURE IS MEASURED AGAINST, AND HOW OFTEN
                    // IT WAS MISSED.** Unit 238 recorded the longest callback and
                    // nothing to compare it to, so 91,372 us read as a
                    // catastrophe against a budget the device never had. The
                    // count of overruns is the number that means something on its
                    // own; the count over half the period is the one that moves
                    // first, while the machine is close and still working.
                    ["bufferPeriodMicroseconds"] =
                        Math.Round(arrival.BufferPeriodMicroseconds, 0),
                    ["callbacksOverPeriod"] = arrival.CallbacksOverPeriod,
                    ["callbacksOverHalfPeriod"] = arrival.CallbacksOverHalfPeriod,
                    ["callbacksTimed"] = arrival.CallbacksTimed,

                    // Unit 240: the waterfall's transform moved off the device
                    // callback, so a slow frame costs a row rather than audio.
                    // Both numbers travel together, because a drop count with no
                    // frame duration cannot say whether the machine is coping.
                    ["droppedFrames"] = arrival.DroppedFrames,
                    ["longestFrameMicroseconds"] =
                        Math.Round(arrival.LongestFrameMicroseconds, 0),

                    // **AUDIO HEALTH ON THE DIGITAL SIDE, AS THE CW DECODER HAS
                    // ALWAYS HAD IT** (work instruction 305 task 4). The collapse
                    // from -12.9 dB to -67.9 dB on 2026-09-10 was caught only
                    // because the CW decoder happened to be sampling; on FT8 there
                    // was nothing at all. **Null where nothing supplied it**, which
                    // is a different fact from a measured silence (§0.0).
                    ["audioPeakDb"] = level is { } peak
                        ? Math.Round(peak.PeakDb, 1)
                        : null,
                    ["audioFloorDb"] = level is { } floor
                        ? Math.Round(floor.FloorDb, 1)
                        : null,
                    ["nearlySilent"] = level?.NearlySilent,
                },
                TelemetryLevel.Warn);

            return;
        }

        if (slots is null)
        {
            return;
        }

        foreach (var slot in slots)
        {
            // **THE ONE CASE WORTH FINDING BY SCANNING**: the search found places
            // and not one of them became words. A slot with nothing in it is the
            // ordinary state of a receiver and is written at info, in the manner
            // DecodeWindow already levels a quiet band.
            var foundAndNotRead =
                slot.CandidateCount > 0 && slot.BecameTextCount == 0;

            telemetry.Write(
                TelemetryCategory.Decode,
                "ft8_slot",
                new Dictionary<string, object?>(StringComparer.Ordinal)
                {
                    ["outcome"] = "decoded",
                    ["slotStartUtc"] = slot.SlotStartUtc.ToString(
                        "yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture),
                    ["candidates"] = slot.CandidateCount,
                    ["paritySatisfied"] = slot.ParitySatisfiedCount,
                    ["checksumPassed"] = slot.ChecksumPassedCount,
                    ["becameText"] = slot.BecameTextCount,
                    ["duplicates"] = slot.DuplicateCount,
                    ["topCostasMatchCounts"] = slot.TopSyncScores,

                    // The same counters on a slot that decoded, because a slot
                    // that produced candidates and no text is exactly the case
                    // where the question is whether it was ever whole audio.
                    ["arrivalRatio"] = Ratio(arrival.RecentRatio),
                    ["slotArrivalRatio"] = Ratio(arrival.SlotRatio),
                    ["queueDroppedChunks"] = arrival.QueueDroppedChunks,
                    ["queueDroppedSamples"] = arrival.QueueDroppedSamples,
                    ["callbackFailures"] = arrival.CallbackFailures,
                    ["emptyBuffers"] = arrival.EmptyBuffers,
                    ["longestCallbackMicroseconds"] =
                        Math.Round(arrival.LongestCallbackMicroseconds, 0),

                    // **THE BUDGET THAT FIGURE IS MEASURED AGAINST, AND HOW OFTEN
                    // IT WAS MISSED.** Unit 238 recorded the longest callback and
                    // nothing to compare it to, so 91,372 us read as a
                    // catastrophe against a budget the device never had. The
                    // count of overruns is the number that means something on its
                    // own; the count over half the period is the one that moves
                    // first, while the machine is close and still working.
                    ["bufferPeriodMicroseconds"] =
                        Math.Round(arrival.BufferPeriodMicroseconds, 0),
                    ["callbacksOverPeriod"] = arrival.CallbacksOverPeriod,
                    ["callbacksOverHalfPeriod"] = arrival.CallbacksOverHalfPeriod,
                    ["callbacksTimed"] = arrival.CallbacksTimed,

                    // Unit 240: the waterfall's transform moved off the device
                    // callback, so a slow frame costs a row rather than audio.
                    // Both numbers travel together, because a drop count with no
                    // frame duration cannot say whether the machine is coping.
                    ["droppedFrames"] = arrival.DroppedFrames,
                    ["longestFrameMicroseconds"] =
                        Math.Round(arrival.LongestFrameMicroseconds, 0),
                    ["sampleRate"] = slot.SampleRate,

                    // Unit 249: which decoder read this slot and which stages
                    // were on. An unrecorded one writes null rather than naming
                    // the port, because naming a decoder nobody recorded would
                    // put a false attribution in the record that exists to
                    // settle attribution.
                    ["decoder"] = slot.Decoder.IsRecorded
                        ? slot.Decoder.Name
                        : null,
                    ["decoderFineSync"] = slot.Decoder.FineSync,
                    ["decoderOrderedStatistics"] = slot.Decoder.OrderedStatistics,

                    // The port's own counts beside them, where the comparison
                    // was asked for. Null is "nobody asked" and never a zero,
                    // which would read as "the port found nothing".
                    ["portMessages"] = slot.PortComparison?.Messages,
                    ["portCandidates"] = slot.PortComparison?.CandidateCount,
                    ["portParitySatisfied"] = slot.PortComparison?.ParitySatisfiedCount,
                    ["portChecksumPassed"] = slot.PortComparison?.ChecksumPassedCount,
                    ["portBecameText"] = slot.PortComparison?.BecameTextCount,
                    ["portMilliseconds"] = slot.PortComparison is null
                        ? null
                        : Math.Round(slot.PortComparison.Value.Milliseconds, 0),

                    // **HOW LOUD THE AUDIO WAS, WHICH NONE OF THE ABOVE COULD
                    // SAY** (unit 236). Everything before this line describes the
                    // decode. On 2026-09-03 the phase's closing line was performed
                    // at the radio and produced nothing, and four units could not
                    // establish whether any audio had reached the decoder at all,
                    // because a muted sound card and a quiet band write the same
                    // line here.
                    //
                    // **A LEVEL IS NOT A SIGNAL-TO-NOISE RATIO** (`CLAUDE.md`
                    // §0.0) and the keys say what they are: decibels relative to
                    // full scale. **These keys are not the `snr*` keys below and
                    // never were**: `audioRmsDbFullScale` is how loud the sound
                    // card was, in decibels relative to full scale, and it is not
                    // comparable with this mode's published sensitivity figure or
                    // with anything in another slot recorded at another gain.
                    // Until unit 251 this payload had no signal-to-noise ratio in
                    // it at all and this comment said so; it now has four fields
                    // that are one, named `snr`, and the two families are kept
                    // apart by their names rather than by a reader's care.
                    //
                    // **NULL WHERE THE SLOT WAS ALL ZEROS** (HM-DEC-009). The
                    // logarithm of nought is not a number, and a floor written in
                    // its place is a measurement somebody will average.
                    // `audioZeroSamples` standing at `audioSamples` is what says
                    // why, and it is the one field that separates a dead input
                    // from a quiet one.
                    ["audioPeakDbFullScale"] = slot.Level.PeakDbFullScale is { } peak
                        ? Math.Round(peak, 2)
                        : null,
                    ["audioRmsDbFullScale"] = slot.Level.RmsDbFullScale is { } rms
                        ? Math.Round(rms, 2)
                        : null,
                    ["audioSamples"] = slot.Level.SampleCount,
                    ["audioZeroSamples"] = slot.Level.ZeroSampleCount,
                    ["audioZeroSampleFraction"] =
                        slot.Level.ZeroSampleFraction is { } zeros
                            ? Math.Round(zeros, 6)
                            : null,

                    // **HOW STRONG THE STATIONS IN THIS SLOT WERE** (unit 251),
                    // in decibels in the 2500 Hz reference bandwidth this mode is
                    // quoted in. **This one really is a signal-to-noise ratio**,
                    // measured per message from the power in the tone that was
                    // transmitted against the seven that were not, and agreeing
                    // with a commanded ratio to 0.26 dB on average and 0.62 dB at
                    // the 95th percentile over 510 synthesized messages.
                    //
                    // **A SPREAD AND NEVER A MEAN.** A slot holds several
                    // stations at once and one averaged number would describe none
                    // of them; the weakest and the strongest say what the receiver
                    // was being asked to do.
                    //
                    // **AND STILL NOT ONE WORD OF WHAT WAS SAID** (HM-DEC-018).
                    // This method is handed the census and never the reception,
                    // and the census cannot hold a message. That is why these are
                    // four numbers on the slot line rather than a per-message
                    // event: a per-message line would have carried callsigns into
                    // the one file that ruling keeps them out of.
                    //
                    // **NULL IS "NOTHING WAS MEASURED" AND NEVER A ZERO**, which
                    // would read as a station at exactly 0 dB. `snrMeasured` and
                    // `snrNotMeasured` are carried separately for the same reason
                    // `audioZeroSamples` is: a slot where nothing could be
                    // measured and a slot with nothing in it are opposite facts.
                    ["snrMeasured"] = slot.SignalToNoise.Measured,
                    ["snrNotMeasured"] = slot.SignalToNoise.NotMeasured,
                    ["snrWeakestDb"] = slot.SignalToNoise.WeakestDb is { } weakest
                        ? Math.Round(weakest, 1)
                        : null,
                    ["snrStrongestDb"] = slot.SignalToNoise.StrongestDb is { } strongest
                        ? Math.Round(strongest, 1)
                        : null,

                    ["clockOffsetSeconds"] = offset.OffsetSeconds is { } known
                        ? Math.Round(known, 3)
                        : null,
                    ["clockOffsetAgeSeconds"] = age is { } old
                        ? Math.Round(old.TotalSeconds, 1)
                        : null,
                },
                foundAndNotRead ? TelemetryLevel.Warn : TelemetryLevel.Info);
        }
    }

    /// <summary>
    /// Hamlet asked the radio to send its spectrum (HM-DEC-092).
    /// </summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="outcome">What the radio answered.</param>
    /// <param name="baudRate">The rate the link is running at.</param>
    /// <param name="unanswered">Commands the link has not answered.</param>
    /// <remarks>
    /// **THERE WAS NO ATTEMPT ANYWHERE IN THE LOG.** The panel read the setting,
    /// found it off, printed advice and stopped, and nothing recorded that it had
    /// declined to act. A refusal is an outcome and is as loggable as a success
    /// (§8.1).
    /// </remarks>
    public static void ScopeOutputRequested(
        ITelemetry? telemetry, string outcome, int baudRate, long unanswered)
        => telemetry?.Write(
            TelemetryCategory.Rig,
            "scope_output_requested",
            new Dictionary<string, object?>
            {
                // **THE TWO FIELDS SAID OPPOSITE THINGS IN THE SAME EVENT.**
                // It logged `outcome: failed` with `reason: confirmed` and no
                // unanswered commands, while 2,748 scope frames were arriving:
                // the write plainly worked and the record called it a failure.
                // The caller was changed to pass the stable token and this line
                // was still comparing against the enum's name, which is exactly
                // what a stable token is for and exactly how it gets missed.
                ["outcome"] = string.Equals(outcome, "confirmed", StringComparison.Ordinal)
                    ? "proceeded"
                    : "failed",

                // **THE REASON IS THE RUNG OF THE LADDER** (FACT-003). Silence
                // and a readback that disagreed are different faults in
                // different places, and they arrived under one word for six
                // connects.
                ["reason"] = outcome,
                ["command"] = "27 11",
                ["baudRate"] = baudRate,
                ["unansweredCommands"] = unanswered,
            },
            string.Equals(outcome, "Confirmed", StringComparison.Ordinal)
                ? TelemetryLevel.Info
                : TelemetryLevel.Warn);

    /// <summary>
    /// How the CI-V conversation is going (HM-DEC-092).
    /// </summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="link">What the link reports about itself.</param>
    /// <param name="sweeps">Spectrum sweeps that have arrived.</param>
    /// <param name="dropped">Sweeps that arrived incomplete and were dropped.</param>
    /// <remarks>
    /// A panel that has data and a panel that has never had data are different
    /// states, and so are a link answering everything and one dropping commands.
    /// On this station radio frequency energy knocks USB devices off the bus, so
    /// a link that stops answering mid-send is expected rather than mysterious.
    /// </remarks>
    public static void CivLink(
        ITelemetry? telemetry, CivLinkHealth link, long sweeps, long dropped)
        => telemetry?.Write(
            TelemetryCategory.Rig,
            "civ_link",
            new Dictionary<string, object?>
            {
                ["outcome"] = link.IsHealthy ? "proceeded" : "degraded",
                ["reason"] = link.IsHealthy ? "answering" : "commands_unanswered",
                ["port"] = link.PortName,
                ["baudRate"] = link.BaudRate,
                ["sent"] = link.Sent,
                ["answered"] = link.Answered,
                ["unanswered"] = link.Unanswered,
                ["lastUnansweredCommand"] = link.LastUnansweredCommand is { } c
                    ? $"{c:X2}"
                    : null,
                ["sweeps"] = sweeps,
                ["sweepsDropped"] = dropped,

                // **WHAT ARRIVED, BEFORE ANYTHING FILTERED IT.** Everything above
                // is about commands Hamlet sent. Nothing was about what the radio
                // says on its own, which is what decides whether the frequency on
                // screen follows the dial in a tenth of a second or in thirty.
                ["inbound"] = link.Inbound,
                ["inboundFromRadio"] = link.InboundFromRadio,
                ["inboundBroadcast"] = link.InboundBroadcast,
                ["inboundTransceive"] = link.InboundTransceive,
                ["inboundScope"] = link.InboundScope,
                ["inboundBytes"] = link.InboundBytes,
                ["scopeShare"] = link.ScopeShare is { } share
                    ? Math.Round(share, 3)
                    : null,

                // Null before anything has arrived at all, because a quiet link
                // and a radio that is not broadcasting are different facts.
                ["radioIsBroadcasting"] = link.IsRadioBroadcasting,
                ["secondsSinceBroadcast"] = link.LastBroadcastUtc is { } b
                    ? Math.Round((DateTime.UtcNow - b).TotalSeconds, 1)
                    : null,
            },
            link.IsHealthy ? TelemetryLevel.Info : TelemetryLevel.Warn);

    /// <summary>
    /// How well the decoder is doing, and on what (HM-DEC-088).
    /// </summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="report">What the decoder measured.</param>
    /// <param name="reason">Why this was written, as a stable token.</param>
    /// <remarks>
    /// <para>**THE OPERATOR ASKED FOR THIS EXPLICITLY: the decoder work is
    /// experimental and has to be measurable, or nobody can tell whether it
    /// helped.** So every figure a change could move is here, and every one of
    /// them is a measurement of the audio rather than a claim about a station
    /// (§0.0). No speed, no callsign, no text.</para>
    /// <para>**RATE-LIMITED BY THE CALLER, NOT HERE**, and the reason is a real
    /// fault: the file that prompted HM-DEC-077 wrote the same unchanged state
    /// twice per Morse element and buried everything that mattered. What decides
    /// when this is worth writing is which of these numbers moved, and only the
    /// caller knows that.</para>
    /// <para>**THE COUNTS ARE THE SHAPE SIDE'S** (work instruction 549, task 3): the owner's telemetry of 2026-10-07 showed
    /// `charactersEmitted` 576 and `elementsResolved` 1402 all day, the decoder's own counters; why they stood still was not
    /// found on this computer, so the row reads the counts the capture sheet and the roster already read. Characters and
    /// unsure are re-sourced from the shape side's letters printed and printed as the placeholder, the tone already was, and
    /// `elementsResolved` is dropped for `marksStood`, the marks that stood and reached the gate, which is a different count
    /// and so has a different name. `countsFrom` says so in the row.</para>
    /// </remarks>
    /// <param name="shape">What the shape side holds: the source of the counts.</param>
    public static void DecodeQuality(
        ITelemetry? telemetry, CwDecodeReport report, CwShapeSideReading shape, string reason)
        => telemetry?.Write(
            TelemetryCategory.Decode,
            "decode_quality",
            new Dictionary<string, object?>
            {
                ["reason"] = reason,
                ["inputPeakDb"] = Math.Round(report.Level.PeakDb, 1),
                ["inputRmsDb"] = Math.Round(report.Level.RmsDb, 1),
                ["inputFloorDb"] = Math.Round(report.Level.FloorDb, 1),
                ["clipping"] = report.Clipping,
                ["nearlySilent"] = report.NearlySilent,

                // **FROM THE SHAPE SIDE** (work instruction 545): the printed sender's pitch, null where nobody is printed
                // rather than a zero that reads like a measurement (HM-DEC-050), and the senders the gate holds. The old
                // decoder's signal over noise and its unmeasured word spacing came out with it.
                ["toneHz"] = report.Printing ? Math.Round(report.ToneHz) : null,
                ["sendersHeld"] = report.SendersHeld,

                ["countsFrom"] = "shape side",
                ["marksStood"] = shape.MarksStood,
                ["charactersEmitted"] = shape.LettersPrinted,
                ["charactersUnsure"] = shape.LettersUnreadable,
            });

    /// <summary>
    /// What the CW listening did over ten seconds, written every ten seconds while listening (work instruction 549, task 3).
    /// </summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="sample">The sample.</param>
    /// <param name="appVersion">The app's version, so a row says which build heard it (work instruction 555).</param>
    /// <param name="passbandRebuilds">How many times the detector rebuilt its passband since listening started (work instruction 555).</param>
    /// <param name="agc">The AGC in the radio's words, or null where unread (work instruction 564).</param>
    /// <param name="agcSetBy">Whose the AGC is, in words (work instruction 564).</param>
    /// <param name="bank">The lane bank in one line, or null where nothing is listening (work instruction 569).</param>
    /// <param name="weakStations">Whether the lane bank hands a weak station to the printer, the operator's setting (work instruction 571).</param>
    /// <param name="shadows">The shadows held in the last minute, each pitch, its share and the station it shadows, or null where nothing is listening (work instruction 573).</param>
    /// <param name="reader">Which reader's letters print and why, or null where nothing is listening (work instruction 604).</param>
    /// <param name="dimming">What dims a letter now and why that rule, or null where nothing is listening (work instruction 605).</param>
    /// <remarks>
    /// The audio, every sender held with its pitch, shape, marks, whether it has qualified and which is printed, the letters
    /// printed, the light, and an automatic capture under way by its folder's name alone: no path, no text, no callsign
    /// (HM-DEC-018).
    /// </remarks>
    public static void CwListen(ITelemetry? telemetry, CwListenSample sample, string? appVersion = null, int? passbandRebuilds = null, string? agc = null, string? agcSetBy = null, string? bank = null, bool? weakStations = null, string? shadows = null, CwReaderInForce? reader = null, CwDimming? dimming = null)
        => telemetry?.Write(
            TelemetryCategory.Cw,
            "cw_listen",
            new Dictionary<string, object?>
            {
                ["audioLostMs"] = Math.Round(sample.AudioLostMs),
                ["audioLostLast10sMs"] = Math.Round(sample.AudioLostLast10sMs),
                ["audioLongestStallMs"] = Math.Round(sample.LongestStallMs),
                ["audioQueuePeak"] = sample.QueuePeak,
                ["sendersHeld"] = sample.Senders.Count,
                ["senders"] = sample.Senders
                    .Select(s => new Dictionary<string, object?>
                    {
                        ["pitchHz"] = Math.Round(s.PitchHz),
                        ["shape"] = Math.Round(s.ShapeScore, 3),
                        ["marks"] = s.Marks,
                        ["qualified"] = s.Qualified,
                        ["printed"] = s.Printed,
                    })
                    .ToList(),
                ["printedPitchHz"] = sample.Senders.FirstOrDefault(s => s.Printed) is { } printed ? Math.Round(printed.PitchHz) : null,
                ["lettersPrinted10s"] = sample.LettersPrinted,
                ["light"] = sample.Light,
                ["capture"] = sample.CaptureUnderWay,
                ["appVersion"] = appVersion,
                ["passbandRebuilds"] = passbandRebuilds,

                // The AGC as the radio reports it and whose it is: set by Hamlet for CW, by hand, or the radio's own (work
                // instruction 564, HM-DEC-268).
                ["agc"] = agc,
                ["agcSetBy"] = agcSetBy,

                // Whether the lane bank hands a weak station to the printer, beside the AGC (work instruction 571, HM-DEC-275).
                ["weakStations"] = weakStations,

                // The lane bank in one line: lanes, how many stand, the best standing lane (work instruction 569).
                ["bank"] = bank,

                // The shadows held in the last minute, lanes and grid alike, by pitch and share alone (work instruction 573).
                ["shadows"] = shadows,

                // Whose letters print and the stable reason it is that reader (work instruction 604, HM-DEC-308).
                ["reader"] = reader?.Token,
                ["readerReason"] = reader?.Reason,

                // The parts of the radio's filter it cannot hear, or null where it hears all of it (work instruction 609).
                ["filterNotRead"] = reader?.NotRead,

                // How many of those letters were dimmed, by which rule, and which rule is in force now (work instruction 605, HM-DEC-309).
                ["lettersDimmed10s"] = sample.LettersUnbacked + sample.LettersUnderHalf,
                ["dimmedByCheckReadings10s"] = sample.LettersUnbacked,
                ["dimmedByProbability10s"] = sample.LettersUnderHalf,
                ["dimming"] = dimming?.Token,
                ["dimmingReason"] = dimming?.Reason,
            });

    /// <summary>
    /// The check readings had no answer in time for a letter or stopped, so letters dim by the old line, or they have caught up and started
    /// again (work instructions 605 and 606, §8.1).
    /// </summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="reason">Why, a stable token.</param>
    /// <param name="lettersUnchecked">Letters printed without an answer so far.</param>
    /// <param name="dimming">What dims a letter now.</param>
    /// <param name="restarts">How many times they have started again.</param>
    /// <param name="willStartAgain">Whether they are stopped and will start again once caught up.</param>
    public static void CwCheckReadings(ITelemetry? telemetry, string reason, long lettersUnchecked, CwDimming dimming, int restarts, bool willStartAgain)
        => telemetry?.Write(
            TelemetryCategory.Cw,
            "cw_check_readings",
            new Dictionary<string, object?>
            {
                ["outcome"] = reason == CwDimming.CaughtUp ? "proceeded" : "degraded",
                ["reason"] = reason,
                ["determinedBy"] = new Dictionary<string, object?>
                {
                    ["lettersUnchecked"] = lettersUnchecked,
                    ["stillReading"] = dimming == CwDimming.Checks,
                    ["restarts"] = restarts,
                    ["willStartAgain"] = willStartAgain,
                },
                ["dimming"] = dimming.Token,
            },
            reason == CwDimming.CaughtUp ? TelemetryLevel.Info : TelemetryLevel.Warn);

    /// <summary>
    /// Park and record changed what it is doing (work instruction 607, HM-DEC-313, HM-DEC-077): no frequency, no callsign, no text (HM-DEC-018).
    /// </summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="state">What it is doing and why.</param>
    /// <param name="recordedMinutes">How much the session has recorded.</param>
    /// <param name="kept">How many recordings the session has kept.</param>
    /// <param name="left">How many pieces are still to be sorted.</param>
    /// <param name="holdsAwake">Whether Windows is holding the PC awake for it.</param>
    /// <param name="untouchedMinutes">How many of the clock's untouched minutes have been kept since Hamlet opened (work instruction 610).</param>
    public static void CwPark(ITelemetry? telemetry, ParkState state, double recordedMinutes, int kept, int left, bool holdsAwake, int untouchedMinutes = 0)
        => telemetry?.Write(
            TelemetryCategory.Cw,
            "cw_park",
            new Dictionary<string, object?>
            {
                ["outcome"] = state.Doing,
                ["reason"] = state.Reason,
                ["determinedBy"] = new Dictionary<string, object?>
                {
                    ["recordedMinutes"] = Math.Round(recordedMinutes, 1),
                    ["kept"] = kept,
                    ["left"] = left,
                    ["holdsAwake"] = holdsAwake,
                    ["untouchedMinutes"] = untouchedMinutes,
                },
            },
            state.Doing == "stopped" ? TelemetryLevel.Warn : TelemetryLevel.Info);

    /// <summary>
    /// Waiting for the radio changed what it is doing (work instruction 610, HM-DEC-316, HM-DEC-077): stable tokens, and no frequency, callsign or text.
    /// </summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="doing"><c>waiting</c>, <c>connected</c>, <c>held</c>, <c>paused</c> or <c>off</c>.</param>
    /// <param name="reason">Why, a stable token.</param>
    public static void RadioWaited(ITelemetry? telemetry, string doing, string reason)
        => telemetry?.Write(
            TelemetryCategory.Rig,
            "radio_wait",
            new Dictionary<string, object?> { ["outcome"] = doing, ["reason"] = reason });

    /// <summary>
    /// The sending of kept Morse to his own library changed what it is doing (work instruction 608, HM-DEC-314, HM-DEC-077): counts and a reason, and never
    /// the address, a callsign, a text or a file's name (HM-DEC-018).
    /// </summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="state">What it is doing and why.</param>
    public static void CwLibrary(ITelemetry? telemetry, LibraryState state)
        => telemetry?.Write(
            TelemetryCategory.Cw,
            "cw_library",
            new Dictionary<string, object?>
            {
                ["outcome"] = state.Doing,
                ["reason"] = state.Reason,
                ["determinedBy"] = new Dictionary<string, object?>
                {
                    ["waiting"] = state.Waiting,
                    ["staying"] = state.Staying,
                },
            },
            state.Doing is "refused" or "waiting" ? TelemetryLevel.Warn : TelemetryLevel.Info);

    /// <summary>
    /// The operator kept a recording of what the decoder was hearing
    /// (HM-DEC-088).
    /// </summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="seconds">How much audio was written.</param>
    /// <param name="frequencyHz">Where the radio was.</param>
    /// <param name="worked">Whether the file was actually written.</param>
    /// <remarks>
    /// The file name is not here and neither is anything on the recording. A
    /// capture may contain somebody's callsign being sent, which §2.1 makes
    /// Tim's to review before it goes anywhere, and HM-DEC-018 keeps it out of
    /// the record regardless.
    /// </remarks>
    public static void AudioCaptured(
        ITelemetry? telemetry, double seconds, long frequencyHz, bool worked)
        => telemetry?.Write(
            TelemetryCategory.Decode,
            "audio_captured",
            new Dictionary<string, object?>
            {
                ["outcome"] = worked ? "proceeded" : "failed",
                ["reason"] = worked ? "written" : "could_not_write",
                ["seconds"] = Math.Round(seconds, 1),
                ["frequencyHz"] = frequencyHz,
            },
            worked ? TelemetryLevel.Info : TelemetryLevel.Warn);

    /// <summary>
    /// The send buttons became usable, or stopped being (HM-DEC-078).
    /// </summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="enabled">Whether the operator can press them now.</param>
    /// <param name="readiness">The verdict behind it, or null.</param>
    /// <remarks>
    /// <para>WHAT THE OPERATOR SAW, BESIDE WHAT THE ENGINE DECIDED. The record
    /// said the engine reached Ready while the screen showed dead buttons, and
    /// nothing anywhere could show that disagreement. An event describing the
    /// engine is not a record of the application (§0.0.1); it is a record of
    /// half of it, and it was the half that was working.</para>
    /// <para>A button that is off while readiness says Ready is a warning,
    /// because that combination is the failure itself and somebody should be
    /// able to find it by scanning (HM-DEC-077).</para>
    /// </remarks>
    public static void SendButtonsEnabledChanged(
        ITelemetry? telemetry, bool enabled, CwReadiness? readiness)
    {
        if (telemetry is null)
        {
            return;
        }

        var verdict = readiness?.State.ToString() ?? "unknown";
        var disagrees = !enabled && readiness is { MaySend: true };

        telemetry.Write(
            TelemetryCategory.Rig, "send_buttons_enabled",
            new Dictionary<string, object?>
            {
                ["outcome"] = enabled ? "proceeded" : "refused",
                ["reason"] = readiness?.Reason ?? "no_verdict",
                ["enabled"] = enabled,
                ["readinessState"] = verdict,
                ["readinessMaySend"] = readiness?.MaySend,
                ["disagreesWithEngine"] = disagrees,
            },
            disagrees ? TelemetryLevel.Error : TelemetryLevel.Info);
    }

    /// <summary>
    /// **A send stopped between read-back and arming, and this says where and why** (work
    /// instruction 362 task 1).
    /// </summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="mode">The digital mode the send was composed in.</param>
    /// <param name="stage">The stage it stopped at: `read_back` or `arm`.</param>
    /// <param name="reason">A stable token for why.</param>
    /// <remarks>
    /// **TWO FT8 SENDS ON 2026-09-19 STOPPED AFTER `read_back` AND THE FILE SAID NOTHING.** Both
    /// returns there wrote a sentence to the screen and nothing to the record, so a send that
    /// could not go and a send that vanished read the same. A refusal is a warning (§8.1); no
    /// text and no callsign go in it (§2.1).
    /// </remarks>
    /// <param name="device">The endpoint the refusal was about, or "".</param>
    /// <param name="rateAsked">The rate asked of it, or 0.</param>
    /// <param name="osError">What the operating system said, or "".</param>
    public static void SendRefusedAfterReadBack(
        ITelemetry? telemetry, string mode, string stage, string reason,
        string device = "", int rateAsked = 0, string osError = "")
    {
        if (telemetry is null)
        {
            return;
        }

        var payload = new Dictionary<string, object?>
        {
            ["mode"] = mode,
            ["stage"] = stage,
            ["reason"] = reason,
        };

        // **AND THE PRESS CARRIES THEM TOO, NOT ONLY THE CONNECT** (work instruction
        // 369 task 2, criterion 0.4). The refusal is decided at connect and written
        // to `transmit_path`; this is where the operator's own press lands, and a
        // reader following one press should not have to find an earlier event to
        // learn which device it was about.
        if (device.Length > 0)
        {
            payload["device"] = device;
            payload["rateAsked"] = rateAsked;
            payload["osError"] = osError;
        }

        telemetry.Write(
            TelemetryCategory.Transmit, "send_refused", payload, TelemetryLevel.Warn);
    }

    /// <summary>
    /// **Whether a transmit path was built when the radio connected, and if not, why** (work
    /// instruction 362 task 1).
    /// </summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="reason">`built`, or the stable token naming what was missing.</param>
    /// <param name="sampleRate">The endpoint's rate where one was opened, or 0.</param>
    /// <remarks>
    /// **THE ONE FACT THE RECORD NEVER HELD.** An FT8 press with nothing armed stopped after
    /// read-back with nothing after it, and the reason nothing was armed was decided here, at
    /// connect, and written only to the screen. A refusal is a warning (§8.1).
    /// </remarks>
    /// <param name="device">The endpoint asked for, or "" where none was.</param>
    /// <param name="rateAsked">The rate asked of it, or 0.</param>
    /// <param name="osError">What the operating system said, or "".</param>
    public static void TransmitPath(
        ITelemetry? telemetry, string reason, int sampleRate,
        string device = "", int rateAsked = 0, string osError = "")
    {
        if (telemetry is null)
        {
            return;
        }

        var payload = new Dictionary<string, object?>
        {
            ["outcome"] = reason == "built" ? "proceeded" : "refused",
            ["reason"] = reason,
            ["sampleRate"] = sampleRate,
        };

        // **THE THREE FACTS A DEVICE REFUSAL HAS TO CARRY** (work instruction 369
        // task 2, criterion 0.4, §0.0.1). `transmit_device_would_not_open` said only
        // that it would not open, so the file could not tell a device that had been
        // unplugged from one whose format Hamlet cannot write, and neither could the
        // operator. **They are written only where there is one**: an absent key and
        // an empty one are different pictures, and every other refusal genuinely has
        // no device to name.
        if (device.Length > 0)
        {
            payload["device"] = device;
            payload["rateAsked"] = rateAsked;
            payload["osError"] = osError;
        }

        telemetry.Write(
            TelemetryCategory.Transmit, "transmit_path", payload,
            reason == "built" ? TelemetryLevel.Info : TelemetryLevel.Warn);
    }

    /// <summary>
    /// **The operator did something.** Written the moment the action is taken and
    /// before anything it triggers (work instruction 305 task 2).
    /// </summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="action">A stable token for what was done.</param>
    /// <param name="mode">Which tab or mode it was done on.</param>
    /// <param name="detail">A stable token for the variant, or null.</param>
    /// <remarks>
    /// <para>**HE PRESSED CQ AND NOTHING RECORDED THE PRESS.** One telemetry file
    /// from 2026-09-10 holds seventeen events and not one of them is an operator
    /// doing anything, so **he did not press** and **he pressed and nothing
    /// happened** are the same file. This is the event that separates them, and it
    /// is written first so an action with no outcome after it reads as an action
    /// that went nowhere.</para>
    /// <para>**IT CARRIES WHAT WAS DONE AND NEVER TO WHOM** (§2.1). That a reply was
    /// chosen is the fact; which station it was addressed to and what it said are
    /// not, and this payload has nowhere to put them.</para>
    /// <para>**INFO RATHER THAN WARNING**, because an operator acting is the normal
    /// case. What makes it findable is that it is there at all.</para>
    /// </remarks>
    public static void OperatorAction(
        ITelemetry? telemetry, string action, string mode, string? detail = null)
        => telemetry?.Write(
            TelemetryCategory.Transmit, "operator_action",
            new Dictionary<string, object?>
            {
                ["action"] = action,
                ["mode"] = mode,
                ["detail"] = string.IsNullOrWhiteSpace(detail)
                    ? StartupSnapshot.Unknown
                    : detail,
            });

    /// <summary>The CW Stop's two frames, and which of them got out (T-20, CLAUDE.md 0.2 and 8.1).</summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="abort">What became of the stop code and of PTT off.</param>
    /// <remarks>
    /// An error where neither got out, a warning where one did not. **No message text and no callsign**: it says which
    /// frames were taken, never what was being sent.
    /// </remarks>
    public static void CwStopFired(ITelemetry? telemetry, AbortRecord abort)
    {
        var (outcome, reason) = (abort.CwStop.Written, abort.PttOff.Written) switch
        {
            (true, true) => (Outcome.Proceeded, "stop_and_ptt_off_sent"),
            (false, true) => (Outcome.Degraded, "cw_stop_not_sent"),
            (true, false) => (Outcome.Degraded, "ptt_off_not_sent"),
            _ => (Outcome.Failed, "nothing_reached_the_radio"),
        };

        var decided = new OutcomeEvent(outcome, reason,
        [
            DeterminedBy.Fact("CwStopFrame", abort.CwStop.Written ? 1 : 0),
            DeterminedBy.Fact("PttOffFrame", abort.PttOff.Written ? 1 : 0),
        ]);

        telemetry?.Write(
            TelemetryCategory.Transmit, "cw_stop",
            decided.ToBag(new Dictionary<string, object?>
            {
                ["cwStopSent"] = abort.CwStop.Written,
                ["pttOffSent"] = abort.PttOff.Written,
                ["cwStopFailure"] = abort.CwStop.Failure,
                ["pttOffFailure"] = abort.PttOff.Failure,
            }),
            decided.Level);
    }

    /// <summary>
    /// A message went to the radio (HM-DEC-079).
    /// </summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="characters">How long the message was.</param>
    /// <param name="pieces">How many keyer messages it takes.</param>
    /// <param name="frequencyHz">Where.</param>
    /// <param name="mode">The mode, or "".</param>
    /// <remarks>
    /// <para>THE RECORD HAD EVERY DECISION THE GATE MADE AND NOTHING ABOUT WHAT
    /// THE RADIO DID. Two successful transmissions became invisible, and had to
    /// be reconstructed afterward from the shape of a status line flapping
    /// (§0.0.1).</para>
    /// <para>**THE TEXT ITSELF IS NOT WRITTEN, AND THAT IS NOT AN OVERSIGHT.**
    /// A CQ is the operator's own callsign twice over, and HM-DEC-018 forbids a
    /// callsign in telemetry without exception. The length, the piece count, the
    /// frequency, the mode and the duration make a transmission fully visible
    /// and identify nobody, which is everything the diagnosis needed and
    /// nothing it did not.</para>
    /// </remarks>
    public static void SendStarted(
        ITelemetry? telemetry, int characters, int pieces, long frequencyHz, string mode)
        => telemetry?.Write(
            TelemetryCategory.Rig, "cw_send_started",
            new Dictionary<string, object?>
            {
                ["outcome"] = "proceeded",
                ["reason"] = "ok",
                ["characters"] = characters,
                ["pieces"] = pieces,
                ["frequencyHz"] = frequencyHz,
                ["mode"] = mode,
            });

    /// <summary>
    /// A message finished, one way or another (HM-DEC-079).
    /// </summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="characters">How long the message was.</param>
    /// <param name="outcome">What became of it.</param>
    /// <param name="piecesSent">How many pieces actually went.</param>
    /// <param name="piecesTotal">How many it needed.</param>
    /// <param name="seconds">How long the radio really keyed.</param>
    /// <param name="frequencyHz">Where.</param>
    /// <param name="establishedBy">How the end of it was established.</param>
    /// <remarks>
    /// <para>The duration is the number that proves it: eighteen seconds is a
    /// full CQ at twenty words a minute, and a send that returned in a tenth of a
    /// second never keyed anything. No text here either, for the same reason.
    /// </para>
    /// <para>**AND FOR A WHILE THIS FILE SAID EXACTLY THAT AND RECORDED A
    /// HUNDREDTH OF A SECOND ANYWAY** (HM-DEC-085), because it was measured
    /// across the send call, and command `17` hands the message to the radio's
    /// keyer and returns. So the record proved the opposite of the truth on every
    /// row. How the end was established goes in beside it, because a duration
    /// watched and a duration calculated are different kinds of fact and a file
    /// that cannot tell them apart cannot settle an argument (§0.0.1).</para>
    /// </remarks>
    public static void SendFinished(
        ITelemetry? telemetry, int characters, string outcome,
        int piecesSent, int piecesTotal, double seconds, long frequencyHz,
        string establishedBy = "")
    {
        var worked = string.Equals(outcome, "Sent", StringComparison.Ordinal);

        telemetry?.Write(
            TelemetryCategory.Rig,
            worked ? "cw_send_completed" : "cw_send_ended",
            new Dictionary<string, object?>
            {
                ["outcome"] = worked ? "proceeded" : "failed",
                ["reason"] = outcome.ToLowerInvariant(),
                ["characters"] = characters,
                ["piecesSent"] = piecesSent,
                ["piecesTotal"] = piecesTotal,
                ["seconds"] = Math.Round(seconds, 2),
                ["establishedBy"] = establishedBy,
                ["frequencyHz"] = frequencyHz,
            },
            worked ? TelemetryLevel.Info : TelemetryLevel.Warn);
    }

    /// <summary>
    /// The whole chain of one transmission, kept (HM-DEC-082).
    /// </summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="brokeAt">Which link failed, or "none".</param>
    /// <param name="keyedSeconds">How long it keyed, or null.</param>
    /// <param name="powerReading">The Po meter's peak, or null.</param>
    /// <param name="swrReading">The SWR meter's worst, or null.</param>
    /// <param name="skimmers">How many were reporting, or null.</param>
    /// <param name="reports">How many reported this operator.</param>
    /// <remarks>
    /// EVERY LINK, NOT JUST THE OUTCOME, so a later history of "times you were
    /// heard" can be built from what is already on disk. A null stays null: a
    /// meter that was not read and a meter that read zero are different facts and
    /// the file has to keep them apart (§0.0). No text, as ever (HM-DEC-018).
    /// </remarks>
    public static void TransmitChain(
        ITelemetry? telemetry, string brokeAt, double? keyedSeconds,
        int? powerReading, int? swrReading, int? skimmers, int reports)
        => telemetry?.Write(
            TelemetryCategory.Rig, "transmit_chain",
            new Dictionary<string, object?>
            {
                ["outcome"] = brokeAt == "none" ? "proceeded" : "degraded",
                ["reason"] = brokeAt,
                ["keyedSeconds"] = keyedSeconds is { } s ? Math.Round(s, 2) : null,
                ["powerReading"] = powerReading,
                ["swrReading"] = swrReading,
                ["skimmersReporting"] = skimmers,
                ["reports"] = reports,
            },
            brokeAt == "none" ? TelemetryLevel.Info : TelemetryLevel.Warn);

    /// <summary>
    /// Hamlet changed a setting on the radio (HM-DEC-084).
    /// </summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="field">Which setting.</param>
    /// <param name="command">The CI-V command, for the citation.</param>
    /// <param name="was">What it was, or null when it was never read.</param>
    /// <param name="now">What it is.</param>
    /// <param name="outcome">Whether the read-back confirmed it.</param>
    /// <remarks>
    /// EVERY WRITE IS IN THE RECORD. Hamlet changing somebody's radio without
    /// the file saying so would be the one thing worse than not changing it, and
    /// the before value is what makes the record an undo rather than a note.
    /// Null stays null: never read and read as zero are different facts (§0.0).
    /// </remarks>
    public static void SettingChanged(
        ITelemetry? telemetry, string field, string command,
        int? was, int now, string outcome)
        => telemetry?.Write(
            TelemetryCategory.Rig, "setting_changed",
            new Dictionary<string, object?>
            {
                ["outcome"] = outcome == "Confirmed" ? "proceeded" : "failed",
                ["reason"] = outcome.ToLowerInvariant(),
                ["field"] = field,
                ["command"] = command,
                ["was"] = was,
                ["now"] = now,
            },
            outcome == "Confirmed" ? TelemetryLevel.Info : TelemetryLevel.Warn);

    /// <summary>
    /// A digital capture press produced no files, and why.
    /// </summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="reason">Which of the four ways it produced nothing.</param>
    /// <remarks>
    /// <para>**A PRESS THAT PRODUCED NOTHING IS ALWAYS WORTH FINDING**, so it is
    /// <see cref="TelemetryLevel.Warn"/>. Scanning a morning's file for warnings
    /// is how the owner finds out what happened at the radio, and a refused
    /// capture at info level is a line nobody reads.</para>
    /// <para>**THE PAYLOAD IS A REASON CODE AND NOTHING ELSE** (HM-DEC-018). No
    /// message text, no path, no callsign, no free text of any kind — see
    /// <see cref="DigitalCaptureRefusal"/> for why the parameter is an enum.</para>
    /// <para>**IT IS NOT A SCREEN CLAIM** (`CLAUDE.md` §12.1). The status bar
    /// keeps the sentence it always had, unchanged and in Tim's words; this adds
    /// a line to a log file and nothing to any tab.</para>
    /// </remarks>
    public static void DigitalCaptureRefused(
        ITelemetry? telemetry, DigitalCaptureRefusal reason)
        => telemetry?.Write(
            TelemetryCategory.Decode,
            "digital_capture_refused",
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["reason"] = reason.ToString(),
            },
            TelemetryLevel.Warn);

    /// <summary>The operator pressed a row's achievement mark and read the reason.</summary>
    /// <param name="telemetry">Sink, or null.</param>
    /// <param name="kind">Which of the two marks it was.</param>
    /// <remarks>
    /// <para>**THE KIND AND NOTHING ELSE** (work instruction 327 task 3, HM-DEC-018, §2.1).
    /// Not the callsign, not the entity, not the continent, not the frequency. *He pressed a
    /// door* and *he pressed a counter* are the two facts, and the second one is the whole
    /// question the philosophy asks about this feature: **is the teaching being read**
    /// (§3.5).</para>
    /// <para>**`Explore` IS THE CATEGORY IT BELONGS TO** - neighborhood clicks, field-guide
    /// opens, spot tunes - and a press on a mark to find out why a station is interesting is
    /// the same kind of act. No category is added for it; this enum's own comment asks that
    /// one be added deliberately or not at all.</para>
    /// <para>**IT IS A LOG LINE AND NOT A SCREEN CLAIM** (`CLAUDE.md` §12.1). Nothing in the
    /// application reads this back, counts it, or shows him a number about his own
    /// curiosity.</para>
    /// </remarks>
    public static void NudgeOpened(ITelemetry? telemetry, NudgeKind kind)
        => telemetry?.Write(
            TelemetryCategory.Explore,
            "nudge_opened",
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["kind"] = kind == NudgeKind.Door ? "door" : "counter",
            });

    private static IReadOnlyDictionary<string, object?> Merge(
        IReadOnlyDictionary<string, object?> a, IReadOnlyDictionary<string, object?> b)
    {
        var merged = new Dictionary<string, object?>(StringComparer.Ordinal);

        foreach (var pair in a)
        {
            merged[pair.Key] = pair.Value;
        }

        foreach (var pair in b)
        {
            merged[pair.Key] = pair.Value;
        }

        return merged;
    }
}
