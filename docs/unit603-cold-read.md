# Unit 603 - cold read and trace

Read 2026-12-21 22:58 -0500 on LABMACHINE at `9d60fb1d`, before any code. Gate: all four checks hold. Read from code;
nothing here has been run yet, and nothing is evidence about a radio.

## The CW Stop (T-20)

| Caller | When | What an added PTT off does |
|---|---|---|
| `CwTransmitter.Abort`, from `CwTransmitViewModel.Abort` | The operator presses Stop | Unkeys the radio if the stop code did not |
| `AutoCaller.Stop` | Stop, or a hand on the dial, during a calling cycle | The same |
| `AutoCaller.Leave` | Every end of a cycle, ordinary ones too | One more frame per cycle. After `Stop` both pairs go out, so a stopped cycle sends four frames |

- `Ic7300Rig.AbortCw` raises `FrameTrace` before the write, inside one `try`: a throwing handler loses the stop. True.
- PTT off is `1C 00 00`: at a cycle's end it would also end a transmission the operator is making over CI-V control at
  that moment. The cycle has already stopped for that reason, and unkeying is the side 0.2 puts first.
- **Not in the instruction: nothing in `src` subscribes to `FrameTrace`.** "Both frames reach `FrameTrace`" is therefore
  not a record. The app's record needs its own route, so the rig announces what became of both frames and the app
  writes it.
- "No wait" holds in Hamlet's code. The port's own write timeout is 2 s, so a wedged driver can hold the calling thread
  up to 2 s a frame, 4 s now for two. The FT8 Stop has that already.
- The FT8 `TransmitAbort` remarks say nothing calls it and describe the old `AbortCw`. Both go stale here.

## The dial (T-25): every frequency write in both scanners

| Write | Checked before it today | Can go out while transmitting |
|---|---|---|
| `CwCatchScan` advance to a span | The last poll, just before | Only inside the poll's gap |
| `CwCatchScan` landing on a peak | The last poll, just before | Only inside the poll's gap |
| `CwCatchScan` half a filter either side, the longer listen, and up to three centring moves | **Nothing, for 2.5 s or more a move** | **Yes, even when the poll already says transmitting** |
| `CwCatchScan` going home | Nothing; skipped only for a lost link or a changed band | **Yes** |
| `BandScanner` each candidate | The last poll, just before | Only inside the poll's gap |
| `BandScanner.GoHome` | Nothing | **Yes**, reached with `Transmitting` from `Blocked()` |
| `BandScanner.RestoreHomeAsync`, on connect | Nothing | **Yes** |

- The planner is right that `BandScanner` does not do what the ruling says it does.
- The poll is every 250 ms plus the time its reads take, and it **stops altogether while the window is hidden**. So the
  check reads the transmit state from the radio just before the write, rather than trusting the last poll.
- The restore on connect is not in the instruction's list. It is the same absolute rule, and a kept note makes it run
  more often, so it is guarded too: it writes nothing and keeps the note.
- `BandScanner` sentences for a finished or stopped scan say "the dial is back where you left it" whatever happened.
  That would be untrue more often after this unit, so the claim is made only when it is so.

## Tests that assert the behavior being changed

- `CwTransmitTests.TheStopFrameIsCommand17CarryingFf`: exactly one frame. It changes to both, in order.
- None asserts a homeward write during a transmission. `AScanRefusesToStartWhileTheRadioIsTransmitting` covers only the
  start, where nothing moves.

## Section 8's three questions

All three are so in the tree: `CwTransmitViewModel.Abort` says "Stopped." whatever happened, `Remember` overwrites, and
the reconnect line always blames the last close. Both scanners share one note file, so either can overwrite the other's.
