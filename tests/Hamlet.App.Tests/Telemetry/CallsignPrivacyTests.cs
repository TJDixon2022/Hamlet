using System.Reflection;
using Hamlet.App.Settings;
using Hamlet.App.Telemetry;
using Hamlet.App.ViewModels;
using Hamlet.RadioEngine.Civ;
using Hamlet.RadioEngine.Telemetry;
using Xunit;

namespace Hamlet.App.Tests.Telemetry;

/// <summary>
/// The privacy guarantee of HM-DEC-018, re-proved now that HM-DEC-019 puts
/// the callsign in the same file as the telemetry switches.
/// </summary>
public sealed class CallsignPrivacyTests : IDisposable
{
    /// <summary>Every public event-writing method on <see cref="AppEvents"/>.
    /// If this number moves, a new event was added and the walk below has to
    /// grow with it — that is the point.</summary>
    private const int ExpectedEventMethodCount = 88;

    private const string Callsign = "KC3QIS";
    // "Timothy", not "Tim": a three-letter needle matches "timer", which is a
    // legitimate trigger value, and the test would fail on its own search
    // string rather than on a leak.
    private const string OperatorName = "Timothy";
    private const string Location = "Pittsburgh, PA";
    private const string Grid = "EN90";

    private readonly string _folder = Path.Combine(
        Path.GetTempPath(), "hamlet-tests", Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        try
        {
            if (Directory.Exists(_folder))
            {
                Directory.Delete(_folder, recursive: true);
            }
        }
        catch (IOException)
        {
            // A leftover temp folder is not a test failure.
        }
    }

    /// <remarks>
    /// Proves HM-DEC-018 and HM-DEC-019: with a full operator profile loaded,
    /// every telemetry event the shell can emit is written, and not one line
    /// contains the callsign, the operator's name, their location or their
    /// grid square. This is the rule that a profile sharing settings.json with
    /// the telemetry switches makes easy to break by accident.
    /// </remarks>
    [Fact]
    public void NoTelemetryLine_ContainsAnyProfileValue()
    {
        var settings = new AppSettings();
        settings.Operator.Callsign = Callsign;
        settings.Operator.OperatorName = OperatorName;
        settings.Operator.Location = Location;
        settings.Operator.GridSquare = Grid;

        var telemetry = new JsonlTelemetry(
            _folder, "test", settings.IsTelemetryEnabled, 50L * 1024 * 1024);
        WriteEveryEvent(telemetry);
        telemetry.Dispose();

        var lines = ReadAllLines();

        Assert.NotEmpty(lines);
        Assert.All(lines, line =>
        {
            Assert.DoesNotContain(Callsign, line, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain(OperatorName, line, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain(Location, line, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain(Grid, line, StringComparison.OrdinalIgnoreCase);
        });
    }

    /// <remarks>
    /// Proves the walk above is complete: every public method on AppEvents is
    /// exercised. A new event added without a line here fails this test rather
    /// than quietly escaping the privacy check.
    /// </remarks>
    [Fact]
    public void EveryAppEvent_IsCoveredByThePrivacyWalk()
    {
        var methods = typeof(AppEvents).GetMethods(
            BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly);

        Assert.Equal(ExpectedEventMethodCount, methods.Length);
    }

    /// <remarks>
    /// Proves the guarantee structurally as well as behaviorally: the
    /// telemetry payload builders cannot read the profile, because they are
    /// never handed one. No AppEvents method takes an AppSettings or an
    /// OperatorProfile, and the class holds no state to reach it through.
    /// </remarks>
    [Fact]
    public void AppEvents_CannotSeeTheProfile()
    {
        var methods = typeof(AppEvents).GetMethods(
            BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly);

        Assert.All(methods, m => Assert.All(m.GetParameters(), p =>
        {
            Assert.NotEqual(typeof(AppSettings), p.ParameterType);
            Assert.NotEqual(typeof(OperatorProfile), p.ParameterType);
        }));

        Assert.Empty(typeof(AppEvents).GetFields(
            BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static));
    }

    /// <remarks>
    /// Proves HM-DEC-019: the About box's copyable diagnostics block — which
    /// is written to end up in a public issue tracker — carries the build,
    /// the runtime and the session id, and none of the operator's identity.
    /// </remarks>
    [Fact]
    public void CopiedDiagnostics_CarryNoProfileValues()
    {
        var settings = new AppSettings();
        settings.Operator.Callsign = Callsign;
        settings.Operator.OperatorName = OperatorName;
        settings.Operator.Location = Location;
        settings.Operator.GridSquare = Grid;

        using var telemetry = new JsonlTelemetry(_folder, "test", _ => true);
        var about = new AboutViewModel(settings, telemetry);

        Assert.Contains(telemetry.SessionId, about.DiagnosticsText, StringComparison.Ordinal);
        Assert.DoesNotContain(Callsign, about.DiagnosticsText, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(OperatorName, about.DiagnosticsText, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(Location, about.DiagnosticsText, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(Grid, about.DiagnosticsText, StringComparison.OrdinalIgnoreCase);

        // The byline is displayed in the window and must NOT be in the paste.
        Assert.Equal("by Timothy, KC3QIS", about.Byline);
    }

    /// <summary>Every event the shell can emit, once each.</summary>
    private static void WriteEveryEvent(ITelemetry telemetry)
    {
        // The decision events (HM-DEC-077). This work expanded what is logged
        // more than anything before it, so the walk grows with it rather than
        // the new events quietly escaping the privacy check.
        var now = new DateTime(2026, 8, 15, 21, 0, 0, DateTimeKind.Utc);

        var radio = new Hamlet.RadioEngine.Rig.RigCapabilities(
            "IC-7300", HasSpectrumScope: true, HasBuiltInCwKeyer: true,
            HasUsbAudio: true, CanTransmit: true, new[] { "40 m" });

        var state = Hamlet.RadioEngine.Rig.RigState.Empty.With(new[]
        {
            Hamlet.RadioEngine.Rig.RigValue.Known(
                Hamlet.RadioEngine.Rig.RigField.Mode,
                (int)Hamlet.RadioEngine.Civ.CivMode.Cw, "CW", now, "CI-V 04"),
            Hamlet.RadioEngine.Rig.RigValue.Known(
                Hamlet.RadioEngine.Rig.RigField.BreakIn, 0, "off", now, "CI-V 16 47"),
        });

        AppEvents.TransmitReadinessEvaluated(
            telemetry,
            Hamlet.RadioEngine.Cw.TransmitReadiness.Check(true, radio, state, now),
            state,
            "recomputed");

        // The button's own state (HM-DEC-078), which is what the record could
        // not see while the engine said Ready and the screen said no.
        AppEvents.SendButtonsEnabledChanged(
            telemetry, false,
            Hamlet.RadioEngine.Cw.TransmitReadiness.Check(true, radio, state, now));
        AppEvents.SendButtonsEnabledChanged(telemetry, true, null);

        // The send lifecycle (HM-DEC-079). These are the events that make a
        // transmission visible, and they are also the ones most tempted to
        // carry the text. A CQ is the operator's callsign twice over, so the
        // length goes in the record and the words never do.
        AppEvents.SendStarted(telemetry, 27, 1, 7_030_000, "CW");
        AppEvents.SendFinished(telemetry, 27, "Sent", 1, 1, 18.6, 7_030_000);

        // The CW Stop (T-20): which of its two frames got out, never what was being sent.
        var frame = new CivFrame(0x94, 0xE0, 0x17, new byte[] { 0xFF });
        AppEvents.CwStopFired(telemetry, new AbortRecord(
            new AbortAttempt(frame, false, "the port is closed"), new AbortAttempt(frame, true, null)));

        // The whole chain of a transmission (HM-DEC-082): every link, and not
        // one of them a callsign or a word of the message.
        AppEvents.TransmitChain(telemetry, "none", 18.6, 143, 48, 41, 0);
        AppEvents.TransmitChain(telemetry, "PowerMade", 18.6, 0, null, null, 0);

        // Hamlet changing somebody's radio (HM-DEC-084): the field, the
        // command and the numbers, and nothing that could identify anybody.
        AppEvents.SettingChanged(
            telemetry, "AutoNotch", "CI-V 16 41", 1, 0, "Confirmed");
        AppEvents.SettingChanged(
            telemetry, "RfGain", "CI-V 14 02", null, 255, "NoAnswer");

        AppEvents.RigHeartbeat(telemetry, null, state);
        AppEvents.RigHeartbeat(telemetry, state, state);

        AppEvents.ConnectOutcome(
            telemetry, Hamlet.RadioEngine.Telemetry.Outcome.Proceeded, "ok",
            "COM3", "IC-7300", state);

        AppEvents.RigReadTimedOut(telemetry, "BreakIn", "16 47");

        var window = new Hamlet.RadioEngine.Telemetry.DecodeWindow();
        window.Emitted(Hamlet.RadioEngine.Cw.CwConfidence.High);
        window.Rejected(Hamlet.RadioEngine.Telemetry.DecodeRejection.Contested);
        window.Observed(-98.5, 604, 15);
        AppEvents.DecodeWindow(telemetry, window);

        // The decode-quality figures and a capture, both of which describe audio
        // and could describe a station if anybody let them (HM-DEC-088).
        AppEvents.DecodeQuality(
            telemetry,
            new Hamlet.RadioEngine.Cw.CwDecodeReport(
                new Hamlet.RadioEngine.Audio.AudioLevel(-12, -20, -46, false, 30),
                620, 2, 40, 11, 2, Printing: true),
            Hamlet.RadioEngine.Cw.CwShapeSideReading.Nothing,
            "sampled");

        // The ten-second listening row (work instruction 549): senders, the light and a capture's folder name alone.
        AppEvents.CwListen(
            telemetry,
            new Hamlet.RadioEngine.Cw.CwListenSample(
                12, 0, 4, 3,
                [new Hamlet.RadioEngine.Cw.CwSenderStanding(600, 0.41, 120, true) { Qualified = true }],
                9, "reading", "w1aw-2026-10-07-205900"));

        // The check readings falling behind (work instruction 605): a reason and a count.
        AppEvents.CwCheckReadings(telemetry, Hamlet.RadioEngine.Cw.CwDimming.Behind, 3, Hamlet.RadioEngine.Cw.CwDimming.ChecksBehind, 1, true);

        // Park and record (work instruction 607): what it is doing and why, and counts. It runs all night, so nothing of where or what may be in it.
        AppEvents.CwPark(telemetry, new Hamlet.RadioEngine.Capture.ParkState("recording", "asked"), 192.4, 14, 2, true);
        AppEvents.CwPark(telemetry, new Hamlet.RadioEngine.Capture.ParkState("stopped", "disk_low"), 192.4, 14, 0, false);

        // Waiting for the radio (work instruction 610): tokens, and not even which port.
        AppEvents.RadioWaited(telemetry, "waiting", "no_answer");

        // The sending to his own library (work instruction 608): the address names him, so the state has nowhere to put one.
        AppEvents.CwLibrary(telemetry, new Hamlet.RadioEngine.Capture.LibraryState("sent", "day_full", 3, 1));
        AppEvents.CwLibrary(telemetry, new Hamlet.RadioEngine.Capture.LibraryState("refused", "public", 14));

        AppEvents.AudioCaptured(telemetry, 30, 7_030_000, worked: true);
        AppEvents.AudioCaptured(telemetry, 0, 7_030_000, worked: false);

        // The FT8 slot census (unit 233). This is the newest ground the rule has
        // to cover and the most tempting: an FT8 message is very often a pair of
        // callsigns, and the tab decodes four slots a minute unattended. The
        // method cannot be handed one - it takes Ft8SlotCensus, which has no
        // member that can hold a character - and this walk is what keeps that
        // provable rather than asserted.
        AppEvents.Ft8SlotsRead(
            telemetry,
            new[]
            {
                // Measured, so the level fields unit 236 added are walked in their
                // written form rather than as nulls.
                new Hamlet.RadioEngine.Audio.Ft8SlotCensus(
                    now, 12, 3, 2, 2, 1, new[] { 33, 27, 21 }, 48_000)
                {
                    Level = new Hamlet.RadioEngine.Audio.Ft8SlotLevel(
                        -2.05, -14.17, 720_000, 13),
                },

                // And refused, which is the other branch of the same fields.
                new Hamlet.RadioEngine.Audio.Ft8SlotCensus(
                    now, 0, 0, 0, 0, 0, Array.Empty<int>(), 48_000)
                {
                    Level = new Hamlet.RadioEngine.Audio.Ft8SlotLevel(
                        null, null, 720_000, 720_000),
                },
            },
            string.Empty,
            new Hamlet.RadioEngine.Audio.ClockOffset(0.25, now.AddMinutes(-2)),
            now);

        AppEvents.Ft8SlotsRead(
            telemetry,
            Array.Empty<Hamlet.RadioEngine.Audio.Ft8SlotCensus>(),
            Hamlet.RadioEngine.Audio.Ft8SlotCutter.NoOffset,
            Hamlet.RadioEngine.Audio.ClockOffset.Unknown,
            now);

        // A capture press that produced nothing, all four ways (unit 234). The
        // two exception members are the ones that matter here: the paths they
        // stand for catch exceptions whose messages carry a file path, and a
        // Windows file path carries the operator's own account name.
        foreach (var reason in Enum.GetValues<DigitalCaptureRefusal>())
        {
            AppEvents.DigitalCaptureRefused(telemetry, reason);
        }

        // A press on a row's achievement mark, both kinds (unit 327 task 3). The
        // station behind that press is always a callsign, an entity and a continent,
        // and none of the three is a parameter of this method.
        foreach (var kind in Enum.GetValues<Hamlet.RadioEngine.Contacts.NudgeKind>())
        {
            AppEvents.NudgeOpened(telemetry, kind);
        }

        // **THE ACHIEVEMENT SCORES** (work instruction 331 task 6, §R13). The points file
        // is the operator's own private judgement of his own station, so the load event
        // carries a count of kinds and a hash of the bytes and no value out of it; the
        // score event carries the kind, the delta and the total after, and **never the
        // entity, the band or the callsign that earned it**. Neither method has a
        // parameter one could be put in.
        AppEvents.AchievementPointsLoaded(telemetry, kinds: 8, hash: "1a2b3c4d", rankNames: 8);
        AppEvents.AchievementPointsLoaded(telemetry, kinds: 0, hash: "", rankNames: 0);
        AppEvents.AchievementScoreChanged(telemetry, "countries", 5, 470);
        AppEvents.AchievementScoreChanged(telemetry, "total_miles", 5, 475);

        // **THE ACHIEVEMENTS NAVIGATION** (work instruction 332 task 1): the page opening,
        // and a category opening and closing by its kind only. A continent's kind is its
        // code, which names a continent and not anybody on it. **Since work instruction 335
        // the opening also carries how many cards it drew** - a count, never a card.
        AppEvents.AchievementsOpened(telemetry, 8, 2);
        AppEvents.AchievementCategoryOpened(telemetry, "countries", 9);
        AppEvents.AchievementCategoryOpened(telemetry, "continent-EU", 4);
        AppEvents.AchievementCategoryClosed(telemetry, "continent-EU");

        // **THE GREEN ZONE** (work instruction 332 task 2): the panel's size and regions,
        // and the sun. **The operator's grid is not a parameter of either**, though the map
        // draws a marker at it.
        AppEvents.GreenZoneRendered(telemetry, 778, 193, "left,map,right");
        AppEvents.TerminatorComputed(telemetry, -90.9, 4.39);

        // The scope path and the link carrying it (HM-DEC-092).
        AppEvents.ScopeOutputRequested(telemetry, "Confirmed", 115_200, 0);
        AppEvents.ScopeOutputRequested(telemetry, "NoAnswer", 9_600, 3);
        AppEvents.CivLink(
            telemetry,
            new Hamlet.RadioEngine.Rig.CivLinkHealth(
                "COM3", 115_200, 120, 118, 2, 0x27, DateTime.UtcNow),
            sweeps: 44, dropped: 1);

        AppEvents.AppStart(telemetry);
        AppEvents.AppStop(telemetry);
        AppEvents.AboutOpened(telemetry);
        AppEvents.DiagnosticsCopied(telemetry);
        AppEvents.SettingsOpened(telemetry);
        AppEvents.ProfileEdited(telemetry, "callsign");
        AppEvents.ConnectOk(telemetry, "COM3", "IC-7300");
        AppEvents.ConnectFailed(telemetry, "COM3", "IC-7300", "no_response");
        AppEvents.BandChanged(telemetry, "40 m");
        AppEvents.TuneRequested(telemetry, 7_030_000, "story_or_spot");
        AppEvents.NeighborhoodClicked(telemetry, "The QRP corner");
        AppEvents.ModeCardOpened(telemetry, "FT8");
        AppEvents.SpotsRefreshed(telemetry, "timer", 7, 1);
        AppEvents.SpotTimerChanged(telemetry, running: true, intervalMinutes: 5);
        AppEvents.PanelToggled(telemetry, PanelKeys.Spots, expanded: false);

        // HM-DEC-024 sends the callsign to POTA, SOTA and RBN over the wire.
        // These four events exist because of that work, and they are walked
        // here for exactly that reason: the rule did not change, so the proof
        // has to grow to cover the new ground.
        AppEvents.SourceToggled(telemetry, "POTA", enabled: true);
        AppEvents.SourceUnhealthy(telemetry, "RBN", "Degraded");
        AppEvents.LeadCardBuilt(telemetry, hasSuggestion: true, score: 88);
        AppEvents.MapDotTuned(telemetry, 7_032_000);

        // HM-DEC-047 puts the same spots on the dial tape, and clicking one is
        // its own gesture with its own event. A spot names a station, so a new
        // way of clicking a spot is new ground this walk has to cover.
        AppEvents.TapeMarkerTuned(telemetry, 7_032_000);

        // HM-DEC-048 adds audio input, and a capture device's NAME routinely
        // carries a computer's name or a person's. The event records only
        // whether Hamlet's guess was kept, and this walk is what keeps that
        // provable rather than asserted.
        AppEvents.AudioDeviceChosen(telemetry, looksLikeRadio: true);

        // The decoder's own run parameters, which §0.0.1 asks for by name. The
        // walk covering it is what keeps "never message content" provable: a
        // transcript names two stations who did not agree to be in this file.
        AppEvents.DecoderStarted(
            telemetry, simulated: true, sampleRate: 8_000, pitchHz: 600);

        // And with the device branch unit 236 added, in every one of its five
        // states. What is written is the BRANCH, never the device: a name can
        // carry a computer's name, a person's name or a headset model, and this
        // walk is what keeps that provable rather than asserted.
        foreach (var reason in
            Enum.GetValues<Hamlet.RadioEngine.Audio.AudioDeviceChoiceReason>())
        {
            AppEvents.DecoderStarted(
                telemetry,
                simulated: false,
                sampleRate: 48_000,
                pitchHz: 600,
                reason,
                looksLikeRadio: true,
                captureDevicesOffered: 4);
        }

        // HM-DEC-050 puts the radio's whole state on a screen. What it is tuned
        // to and how its filters are set are the operator's business, so the
        // event carries a count and nothing else, and this walk is what keeps
        // that provable.
        AppEvents.RigDiagnosticsOpened(telemetry, knownCount: 18);

        // HM-DEC-026 and HM-DEC-027 added the training radio and the field
        // guide's audio. Neither touches the profile, and both join the walk
        // so that stays provable rather than assumed.
        AppEvents.SpectrumSourceChanged(telemetry, "training", "40 m", simulated: true);
        AppEvents.ModeSamplePlayed(telemetry, "Cw", 18);

        // HM-DEC-028 sends the callsign to a lookup service to learn the
        // license class. That is the same bargain as HM-DEC-024's spot feeds:
        // the callsign goes over the wire and still never into this file, so
        // these five events join the walk that proves it.
        AppEvents.LicenseClassResolved(telemetry, "General", "callook.info");
        AppEvents.LicenseClassMismatch(telemetry, "Extra", "General");
        AppEvents.LicenseClassLookupFailed(telemetry, "Unavailable");
        AppEvents.UpgradeLadderOpened(telemetry, "Technician");
        AppEvents.TransmitGuardToggled(telemetry, enabled: true);

        // HM-DEC-045 keeps a local history of every spot Hamlet sees, which is
        // the first time the app has written spot data to disk at all. Both
        // events carry counts only. A spot names a station, and the store is
        // one folder away from this file, so this walk covering them is the
        // thing that keeps the two apart provable rather than assumed.
        AppEvents.SpotHistoryPruned(telemetry, 120, 400);
        AppEvents.SpotHistoryUnavailable(telemetry);
        AppEvents.ModeFollowed(telemetry, "Usb", dataMode: true, "Confirmed");
        AppEvents.SpotLensChosen(telemetry, "WhatsNew");
        AppEvents.SpotFamilyToggled(telemetry, "Cw", isOn: true);
        AppEvents.FavoriteSaved(telemetry, "40 m");
        AppEvents.FavoriteRemoved(telemetry, "40 m");
        AppEvents.FavoriteTuned(telemetry, "40 m");

        // The calling cycle (HM-DEC-098) and the recent list (HM-OPEN-039,
        // HM-DEC-134). The message goes in by its length and never its text,
        // because it carries the operator's own callsign every time.
        AppEvents.AutoCallArmed(telemetry, 10, 30.0, messageLength: 24);
        AppEvents.AutoCallStarted(telemetry, 10);
        AppEvents.AutoCallRound(telemetry, 1, 7_030_000);
        AppEvents.AutoCallStopped(telemetry, "operator_stopped", 3, answered: false);
        AppEvents.RecentRemembered(telemetry, 7_030_000, named: true);
        AppEvents.RecentFolded(telemetry, 7_059_600, 7_059_500, 100, 2);
        AppEvents.RecentDwellShort(telemetry, 7_047_000, 14.5);
        AppEvents.RecentDropped(telemetry, 7_047_000);
        AppEvents.RecentRemoved(telemetry, all: false, removed: 1);

        // The tune write and the signature of the snap-back it used to cause.
        // A frequency is a place and not a person, so both carry theirs.
        AppEvents.TuneWritten(telemetry, 7_030_000, "proceeded", 0.031);
        AppEvents.FrequencyWentBackwards(
            telemetry, 7_030_000, 7_061_000, "CI-V 03", 0.4);

        // **SIX THAT HAD ESCAPED THE WALK, AND THE COUNT ABOVE IS WHY THAT MATTERED**
        // (work instruction 322 task 2, found while adding a seventh category). This
        // test was failing at 71 methods against a pin of 65 **before this unit changed
        // anything**: six events were added by units 315 to 320 without a line here, so
        // for six events the privacy scan was not running at all. **None of them carries
        // anything personal** - a server, a device, a mode, some counts and two stable
        // tokens - which is what a hand reading of each payload found, and what the
        // restored walk now proves on every run rather than on somebody remembering.
        AppEvents.ClockQueryStarted(telemetry, "pool.ntp.org");

        AppEvents.ClockQueryFinished(
            telemetry,
            new Hamlet.RadioEngine.Audio.ClockAnswer(
                "pool.ntp.org",
                new Hamlet.RadioEngine.Audio.ClockOffset(0.033, now),
                "measured",
                "",
                TimeSpan.FromMilliseconds(42)));

        AppEvents.DecodesReachedTheScreen(telemetry, 4, 4, 12, 1, 2);

        // **WHAT BECAME OF A ROW AND OF A CARD ON THE SCREEN** (R36, work instruction 380 task
        // 2, criterion 3.5). **This is the newest ground the rule has to cover and one of the
        // most tempting**: the thing a reader most wants to know about a hidden row is WHICH
        // row, and the obvious way to say which is the station's callsign. It is not a
        // parameter of this method, and neither is a grid nor a word of the text - an offset, a
        // slot, a dial, a kind, a count and a reason are, and this walk is what keeps that
        // provable rather than asserted. **Every one of the five states, both kinds, both
        // categories and the scrolled-out line's viewport numbers are walked**, so no branch of
        // the one writer escapes the scan.
        // **AND THE PLACE LIST IS WALKED WITH THE PROFILE LOADED** (work instruction 381 section
        // 6 ruling 1 item 6, criterion 3.5 re-earned rather than assumed). `at` is the newest
        // ground and the most tempting of all: the thing a reader most wants to know about a
        // hidden row is WHICH row, and the shortest way to say which is the callsign - which is
        // exactly what the card map is keyed by. **A populated list goes through every branch**,
        // so the scan reads real elements rather than an absent key, and the truncated shape and
        // the spanned-slot shape are walked beside it.
        var places = new OnScreenPlaces(new long[] { 617, 884, 1084, 1410, 1802, 2205 }, 0, "");
        var truncated = new OnScreenPlaces(new long[] { 700, 1100, 1600 }, 9, "214150");
        var placeless = new OnScreenPlaces(Array.Empty<long>(), 4, "");

        foreach (var became in Enum.GetValues<OnScreenState>())
        {
            // A slotted row, which goes in the Decode category.
            AppEvents.OnScreen(
                telemetry, OnScreenKind.Row, became, OnScreenBy.CqFilter,
                isTextOnly: false, offsetHz: 1240, slot: "214135", dialHz: 14_074_000,
                count: 6, subMode: "FT8", places: places);

            // A text row, which goes in the Psk31 category and has no slot and no dial.
            AppEvents.OnScreen(
                telemetry, OnScreenKind.Row, became, OnScreenBy.Nothing,
                isTextOnly: true, offsetHz: 1100.5, slot: "", dialHz: 0,
                count: 12, subMode: "Olivia", places: truncated);

            // A card, on both sides of the same choice - one placed, one Hamlet has no
            // measurement for, which is the shape that is counted and never named.
            AppEvents.OnScreen(
                telemetry, OnScreenKind.Card, became, OnScreenBy.Dismissed,
                isTextOnly: true, offsetHz: 700, slot: "", dialHz: 0,
                count: 1, subMode: "PSK31",
                places: new OnScreenPlaces(new long[] { 700 }, 0, ""));

            AppEvents.OnScreen(
                telemetry, OnScreenKind.Card, became, OnScreenBy.AddressedToOperator,
                isTextOnly: false, offsetHz: null, slot: "214150", dialHz: 14_074_000,
                count: 4, subMode: "", places: placeless);
        }

        // The scroll-settle shape, where the payload is widest, and it carries no place list.
        AppEvents.OnScreen(
            telemetry, OnScreenKind.Row, OnScreenState.ScrolledOut,
            PanelKeys.DigitalDecoded, isTextOnly: false, offsetHz: null, slot: "",
            dialHz: 0, count: 26, subMode: "FT8",
            places: null,
            viewport: new OnScreenViewport(11, 18, 720.4, 141.2, 200));

        AppEvents.OnScreen(
            telemetry, OnScreenKind.Card, OnScreenState.Folded,
            PanelKeys.DigitalMine, isTextOnly: true, offsetHz: null, slot: "",
            dialHz: 0, count: 3, subMode: "Olivia",
            places: new OnScreenPlaces(new long[] { 1240, 1500, 1760 }, 0, "214205"));

        AppEvents.DigitalDecoderStarted(telemetry, "Ft8", 15.0, 48_000, "USB Audio CODEC");

        AppEvents.OperatorAction(telemetry, "cq_pressed", "Digital", "14 characters");

        // The card's X, in 9.1's token (work instruction 389): the press and which of the two it
        // was, and never whose card.
        AppEvents.OperatorAction(telemetry, "card_dismissed", "Digital", "asked");

        AppEvents.SendRefusedAfterReadBack(telemetry, "Ft8", "arm", "no_transmit_device");

        AppEvents.TransmitPath(telemetry, "no_transmit_device", 0);

        AppEvents.StateChanged(
            telemetry, "digital_sub_mode", "FT8", "PSK31",
            "the operator pressed the mode chip", mode: "PSK31");
    }

    private string[] ReadAllLines()
        => Directory.Exists(_folder)
            ? Directory.GetFiles(_folder, "*.jsonl").SelectMany(File.ReadAllLines).ToArray()
            : Array.Empty<string>();
}
