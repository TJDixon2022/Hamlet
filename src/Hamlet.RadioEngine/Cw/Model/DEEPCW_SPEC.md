# DEEPCW - the CW reader: what the engine must compute

`deepcw.onnx` is DeepCW's `model.onnx`, unchanged, from github.com/e04/deepcw-engine at `a0ec852`, SHA-256
`cd5ee38106348ad86a8f2d40ef1ce7dccea0d7f7fbfd0f2dee0fd1a8a28773ae`. MIT, `DEEPCW_LICENSE.txt` (AGPL until the author changed
it on 2026-10-27; the file Hamlet carries comes from after that). The license text ships beside the model.

**The reference is code, not this page:** `tools/prototype/deepcw-reader/`. `decode_morse.py` is the author's example,
unchanged; `reference.py` adds Hamlet's two rules and writes the vectors in `tests/fixtures/deepcw/`. Where this page and the
code differ, the code is right.

## 1. Audio and features
- Mono, **3,200 samples a second**, after an anti-alias low-pass that passes 1,200 Hz and stops 1,600 Hz. Level does not matter.
- Short-time transform: 256 samples, periodic Hann, hop 48 (15 ms), the window's audio reflect-padded by 128 at each end.
  Magnitude, not power. Bins 32 to 96, **400 to 1,200 Hz, 65 bins**. It hears nothing outside them.
- Over the whole window: noise = the value at index floor(0.9 (n - 1)) of all magnitudes sorted, over sqrt(-2 ln 0.1), and
  at least 1e-3 of the largest and 1e-5. Feature = ln(1 + magnitude / noise).
- Input `spectrogram` `[1, 1, T, 65]`. Output `log_probs` `[1, T2, 42]`, one frame per 30 ms; characters as in
  `deepcw.onnx.json`, index 40 the space, 41 the blank. **It has no prosigns.**

## 2. Streaming
A run every second once two seconds are in, over at most 12 s. Overlapping runs are averaged frame by frame with ramped
weights, and a frame is final 2 s behind the newest audio. All of it is `PosteriorStitcher` and `decode_ctc_greedy`: port
them as they are, the word space from a long blank run included. A letter's probability is the largest its character
reaches, in the averaged scores, over the letter's frames.

## 3. Hamlet's two rules
**The quiet rule.** Letters whose starts are 2.0 s apart or less form a group; spaces do not count. A group of three or more
prints. A smaller one prints only where the mean of its probabilities is at least 0.97. Live, a letter waits until its group
has three, or until 2.0 s of final audio after it hold no other.

**The prosign join.** The learned reader (`CWNET_SPEC.md`) hears the same audio and prints nothing itself. Where it names
`<BT>`, `<SK>`, `<AR>`, `<AS>` or `<KN>` at time t, and two neighbouring letters with no space between spell it, the second
starting within 0.5 s of t, they are printed as that prosign. Live, a pair that could be one waits until the learned reader
is final to 0.5 s past the second letter. The words "BT" or "AS" on their own are left alone.

## 4. What was measured, 2026-12-22, in Python, scored the same way for both
| Set | Letters | Learned reader: errors | DeepCW with the rules: errors |
|---|---|---|---|
| 13 hand-sent stretches | 304 | 46 | 18 |
| Bryan, draft truth | 143 | 18 | 15 |
| Ken, draft truth | 75 | 23 | 25 |
| W1AW | 2,182 | 16 | 8 |
| Synthetic CQ, 0 dB in 500 Hz | 84 | 36 | 0 |
| Synthetic CQ, -3 dB | 84 | 81 | 2 |

Noise with nobody sending, 48 min of made noise: 33 false letters without the quiet rule, 0 with it. 15 min of fresh noise,
with the line at 0.9 where it is now 0.97: 14 and 1. The two rules cost no letter on any set above.

Known: `<AR>` sent fast can come out as other letters (`3RW3`), which the join cannot mend.

## 5. The check readings: which letters to doubt (work instruction 605)
DeepCW gives nearly every letter a probability of 1, right or wrong, so its probability cannot say which to doubt. Reading
the same sound at another speed can. When a letter is right, the network reads it at every speed; when it is wrong, the
readings often part.

**The rule.** The sound is read twice more by the same network, played 0.90 and 1.25 times as fast (resampled, so the pitch
moves with it), each reading streamed as in section 2 and its times put back on the sound's own clock. A letter is *backed*
where both readings have the same letter within 0.2 s of it, start to start. A letter that is not backed is shown dimmed. It
is never dropped or changed. A joined prosign is backed where both its letters are.

The check readings print nothing. `reference.py checks` is the reference; `tests/fixtures/deepcw/deepcw-checks.csv` holds
every letter of the October recordings and W1AW piece 2, before the rules of section 3, and whether it is backed.

**Measured, 2026-12-22, in Python.** *Wrong* is by the board's references, some of which are themselves wrong.
| Sound | Right letters dimmed | Wrong letters dimmed |
|---|---|---|
| The set the speeds were chosen on: 13 hand-sent stretches, Ken, Bryan, W1AW pieces 2 and `212015` | 3 of 901 | 15 of 58 |
| W1AW pieces 1 and 4, not used in choosing | 0 of 939 | 1 of 3 |
| Made calls, 0 dB in 500 Hz | 0 of 141 | none wrong |
| Made calls, -5 dB | 16 of 99 | 6 of 11 |
| Made calls, -7 dB | 21 of 34 | 15 of 19 |

Dimming by the probability catches almost none (HM-DEC-308). Dimming where the learned reader disagrees would dim 52 of 290
right letters on the hands for 10 of 19 wrong. Any figure from 0.1 to 0.5 s for *near* gives the same result within one
letter each way. A third and fourth speed, 0.80 and 1.12, catch 5 more wrong letters and dim 12 more right ones.

**Which readings vote (work instruction 606).** A check reading moves the pitch with the speed, and DeepCW hears nothing
outside its own 400 to 1200 Hz. A reading votes on a letter only where the letter's pitch times the reading's speed lies from
400 to 1200 Hz: the 0.90 reading from 444 Hz up, the 1.25 reading up to 960 Hz. One of them can always vote. A letter is
backed where every reading that votes has it.

*Measured, 2026-12-23, in Python:* one 21-letter call at 6 dB in 250 Hz, at 19 pitches. The 0.90 reading had all 21 from
430 Hz up and at most 1 at 420 Hz and under; the 1.25 reading had all 21 up to 970 Hz and at most 1 from 980 Hz.

## The pitch move (work instruction 609): behind a switch, off

`CwPitchMove`, switch `CwRules.PitchMove`. The sound is mixed so that the radio's CW pitch, the middle of its filter, lands at 700 Hz before DeepCW and both check readings hear it: complex mix down, a low-pass on both halves (pass 535 Hz, stop 1000 Hz) while resampling to 6400 Hz, mix up, twice the real part. No time moves. Each letter's pitch is given as it was on the air, by the move in force when it was sent. An unknown pitch is taken as 600 Hz.

**The gate, 2026-12-25.** CW pitch 600.

| Measure | As it is | Moved |
|---|---|---|
| Made keying, 40 letters, 350 Hz: clean, 6 dB, 6 dB | 5, 0, 0 | 40, 40, 40 |
| The same at 375 Hz | 5, 2, 0 | 40, 40, 40 |
| The same at 18 pitches from 400 to 1000 Hz | 40 each | 40 each |
| October, hand sent: right, wrong, invented, of 363 | 343, 10, 13 | 343, 10, **17** |
| Letters in October's silences | 11 | **15** |
| Bryan, right of 144 | 127 | 128 |
| Ken, right of 76 | 50 | 52 |
| W1AW, right and wrong, of 2151 | 2142, 7 (the board, unit 605) | 2142, 7 |
| 24 minutes of made noise, letters | 0 | 0 |
| 48 times 10 s of noise before a call: letters, tries | 9 in 7 | 12 in 10 |

It failed on one condition of three: noise as silent as before. The four more letters are `E`, `G`, `V` (dimmed) and `E` (not dimmed), each just before a station starts, where the quiet rule takes a stray letter for the call's own; the sound holds no keying at any of them. The scoreboard guard would refuse them.
