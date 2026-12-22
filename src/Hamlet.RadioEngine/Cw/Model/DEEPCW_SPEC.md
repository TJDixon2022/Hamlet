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
