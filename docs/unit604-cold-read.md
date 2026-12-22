# Unit 604: the cold read of the work instruction against the tree

Read 2026-12-22 on LABMACHINE, at `53706c0b`. Nothing here is evidence about the radio.

## The reader today

| Place | What it reads of the learned reader |
|---|---|
| `CwRules.LearnedReader` | on by default; one switch, per thread, read when the passband is set |
| `CwEnvelopeDetector.SetPassband` | builds it, only once the radio has given a CW pitch and filter width; the sequence reader is built only where it is not |
| `CwEnvelopeDetector.Process` | hands it every sample; the grid's marks feed nothing while it reads |
| `CwEnvelopeDetector.SequenceSymbols` | its committed letters, as dots, dashes and letter ends |
| `CwDecoder.PullRuns`, `Flush` | print those through `CwRunReader`'s table; drop them while the radio sends or a digital mode is up |
| `CwDecoder.PanelPitchHz`, `WordsPerMinute`, `SpeedProof` | its letters' median pitch and letter rate, marked not proved |
| the hold-still light | its newest uncommitted second |
| `CwChain.Wire` | the one wiring, used by the app, the scan's ear (`CwCatchEar`) and the tests |
| the capture sheet, `cw_listen` | **neither names it**: the sheet's `senders` and `weak` lines say "the sequence reader" while the learned reader reads |

DeepCW fits at the same seam: a second reader in the detector, its letters out through `SequenceSymbols`. Nothing after that changes.

## Tests that assert its letters or figures

`TheLearnedReaderTests` (its vector, panel and switch), `TheScoreboardGuardsCwTests` (the last rows of `docs\cw-scoreboard.md`),
`TheRecordingsScoreboardTests` (the first recording, silences allowed), `TheStraightKeyReadsTests`, `TheWeakEndTests`,
`TheSequenceReaderShipsTests`, `TheRequirementsAreMeasuredTests`, and in the app `TheLearnedReaderOnThePanelProbe`.
`TheSequenceReaderTests`, `TheGapLearningTests` and `TheWildBankTests` turn it off themselves.

## The figures before, measured once

| Figure | Before | The record says |
|---|---|---|
| twelve-plus-three | 286: 302 of 353 right, 13 wrong, 3 invented | 286 |
| its spaces | 70 right, 4 added | the same |
| W1AW | 2128: 2132 of 2151, 4 wrong, 0 invented | 2128 |
| letters in silences | 11 | 11 |
| the first recording | `FER CHAT<BT> BEST 7V 73 <SK> KC4ZP DE WA` | the same |

They agree with the record. They came from the two board guards, 77 s. A first try with unit 597's `TheQuickMeasure` met its 7 minute
limit without a figure, because it also makes and reads the 48-hand wild bank; it was not run again.

## The audio's rate

The radio's codec and every October recording are 48,000 samples a second; the learned reader's vector and the made fixtures are 8,000;
DeepCW's vector is 3,200. 8,000 is no whole multiple of 3,200, so the learned reader's way with such rates, a straight line between two
samples, would fold sound into DeepCW's band. The port resamples exactly at each output sample's own place instead.

## What the instruction does not say, and what I will do

1. **The operator's own sending would leak (HM-DEC-147).** A letter is dropped by the state of the transmitter when it is *printed*. DeepCW
   prints two seconds or more after a letter is sent, the quiet rule up to two more, and decoding resumes half a second after the
   transmitter drops: Hamlet would print the end of its operator's own message as received. So a DeepCW letter is dropped by *when it was
   sent*. The learned reader has the same fault for its last second and a half today; its print must not change with DeepCW off, so that
   goes on the open list and is not repaired here.
2. **The two readers need one clock** for the prosign join: each is stamped from the moment it was built, which is when the radio's
   passband arrived, not when listening began.
3. **A second is read only when the sample after it arrives**, as the reference does, so a recording that ends on a whole second reads the same.
4. **DeepCW needs the learned reader on.** With the learned reader's switch off the sequence reader reads as before, whatever DeepCW's says.
5. The light, the pitch and the speed on the panel stay the learned reader's. Nothing is added to the screen.
