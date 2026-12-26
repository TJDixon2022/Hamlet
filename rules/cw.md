# cw.md - Reading Morse

Read before touching the CW receive path, the terminal, the captures or the scan.

Each rule carries its ruling. The ruling whole, with its reasons and what was rejected, is in `DECISIONS.md`: search it by id.

## Who reads and who prints

- DeepCW reads every letter the terminal prints. The learned reader hears the same audio, names the prosigns, and prints instead under a CW pitch of 450 Hz. The quiet rule and the prosign join are in `DEEPCW_SPEC.md`. (HM-DEC-308)
- A letter DeepCW prints is dimmed where its check readings do not have it. The reading changes no letter, drops none and moves none. (HM-DEC-309)
- Only a check reading that can hear a letter's pitch votes on it. Readings that fell behind start again, three times at most, and the operator is told once. (HM-DEC-310)
- Where the check readings do not apply, a letter is dimmed under a probability of one half. (HM-DEC-305)
- The learned reader ships on. The sequence reader stays behind the switch, off, and its tests turn it on with `CwRules.Off`. (HM-DEC-304)
- The panel shows the net's own pitch and light, and its letter rate is marked not proved. The learned net has heard no recording: it is trained on made keying only. (HM-DEC-303)
- Hamlet may know words. The wild bank is the yardstick, reported and not guarded. No further units on marks, lanes, seams, the handover or the opening as a mark problem. (HM-DEC-296)
- The reader at the end of the shape side is a lookup table: no threshold and no figure goes back into it. (HM-DEC-236)
- The light claims no more than the printer does. A steady or random carrier is not a sender. (HM-DEC-239)
- Every character carries a confidence, and nothing raises one. Audio comes through `IAudioSource`. (HM-DEC-048)
- A callsign is claimed only in its place in a contact and only where every character is solid. Where it came from stays with it. (HM-DEC-073)
- Decoding stops while the radio transmits, by the radio's own state (`1C 00`), and starts half a second after. Not knowing is not transmitting. Sent text never enters the received stream. (HM-DEC-147)

## How well it reads

- The measure is `dotnet run -c Release --project tools/Hamlet.CwMeasure -- practice`. A sender's percentage is right less invented, out of the letters sent; dimmed letters count as printed. A doubtful letter in a key stays in the count and gives a range. No figure joins two kinds of sender. (work instruction 610)
- The boards' "right" has already lost a letter for each one invented, so it is the measure's right less its invented. Their score takes the wrong and the invented off a second time. (work instruction 610)
- PRACTICE is everything worked with so far, `tests\fixtures\cw\PRACTICE.md`. EXAM is in a folder outside every repository; the tree holds its fingerprints and its openings, `tests\fixtures\cw\EXAM.md`. Never tune on EXAM, and never make its key with a reader Hamlet has. (work instruction 610)

## The chain and the screen

- `CwChain` is the one wiring for the app, the scan's ear, the scoreboard and the bench. (HM-DEC-246)
- The audio callback only queues. The chain drains the queue on its own thread, and audio lost is said on the sheet, the verdict row and the story line. (HM-DEC-252)
- The passband last read is held until a new reading replaces it. The sheet carries the version and the passband's rebuilds. (HM-DEC-259)
- A letter on the scroll stays until it slides off; Clear clears it with the terminal. (HM-DEC-213)
- The scroll's blocks are kept once and leave only with time. (HM-DEC-215)
- A station within 75 Hz of the filter's edge is said to be there, and nothing is written to the radio. (HM-DEC-218)
- The light beside the scope says its state in words as well as in color. (HM-DEC-225)
- `Weak stations` is a setting in the scan's popover, kept across restarts, on by default. (HM-DEC-276)
- Hamlet scores the terminal against W1AW's own text with `CwScorer`. (HM-DEC-214)

## Captures and the scan

- Thirty seconds of exactly what the decoder heard can be saved, with the radio's state beside it. (HM-DEC-088)
- A capture that cannot prove it is fresh is not written. (HM-DEC-090)
- Hamlet captures by itself on W1AW's frequencies and on its own triggers: at most 10 GB, oldest out first, nothing under 20 GB free, and it deletes nothing outside `captures\auto`. (HM-DEC-253)
- `Park & record` records everything heard in CW into `captures\parked`: at most 20 GB of its own, nothing under 20 GB free, and at a limit it stops and never deletes kept Morse. It keeps 30 seconds with at least five backed letters and 30 either side, and deletes a piece only once that is written and read back. It only listens, and the scan and it never run together. (HM-DEC-313)
- Recordings made by `Park & record` may be used for training. The owner's existing recordings stay the test and are never trained on. No recording made by it is committed: this repository is public. (HM-DEC-313)
- The kept Morse of `Park & record`, and nothing else, goes to a private repository of the operator's own once he has pasted its address in `Caught`. Hamlet asks the address without a login before every sending and refuses one anybody can open. It stores no token, and changes or deletes nothing already there. (HM-DEC-314)
- What goes with a recording is a draft, and says so. Agreement between the readings is never called accuracy: they are one network, and can be wrong together. (HM-DEC-314)
- In the library's `index.csv` one operator is never in both `train` and `test`. A stretch with no callsign is `unknown` and used for neither. What a person writes there stays. (HM-DEC-314)
- While `Park & record` records, the minute from each :00 and :30 UTC is kept as it was heard and sent to the library, chosen by the clock alone. Nothing Hamlet read goes with it, it is never counted as caught Morse, and the program never deletes one. (HM-DEC-315)
- `Park & record` needs no press: Hamlet opens at sign-in, waits for the radio, and records when it answers. Stop holds until the radio is next turned on. Waiting writes nothing to the radio. Everywhere else Hamlet still tries a port once. (HM-DEC-316)
- A splinter, a sender held under a shape of 0.1, does not count toward the four senders that start a capture. (HM-DEC-278)
- The scan watches a span, lists what stands, visits each by ear in frequency order, then moves on. (HM-DEC-247)
- The scan measures again after each move until the tone sits at the pitch, and a tone that hardly ever keys up is a carrier, left and remembered. (HM-DEC-248)
