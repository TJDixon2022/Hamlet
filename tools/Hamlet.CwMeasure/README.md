# How well Hamlet reads Morse

Work instruction 610. The counting is in `tests/Hamlet.RadioEngine.Tests/Cw/Measure`, beside the boards whose references and scorer it uses. This is its command.

    dotnet run -c Release --project tools/Hamlet.CwMeasure -- practice --move both

| Asked | Does |
|---|---|
| `practice` | scores everything Hamlet's reading has been worked on with, a line a sender. All of it, `--move both --workers 12`, took 16 minutes on LABMACHINE; `--part air`, `made` or `banks` does a third |
| `practice --list` | writes `tests/fixtures/cw/PRACTICE.md` |
| `score <folder>` | scores any folder of recordings with keys |
| `exam holds`, `seal`, `open <folder>` | the exam: what it holds, taking new recordings in, and opening it, which is written in `tests/fixtures/cw/EXAM.md` first |

`--reader deepcw|learned|sequence`, `--move off|on|both`, `--workers 8`.

## What a line says

**Percentage = (right − invented) ÷ letters sent.** Sent = right + wrong + missed + doubtful. A dimmed letter counts as printed. Spaces are beside it, not in it. No figure
joins two of `computer`, `hand`, `made hand` and `unknown`.

A letter nobody is sure was sent stays in the count, and the line gives a range: every doubtful letter wrong, then every one right.

## A key

Beside `x.wav`, `x.key.txt`. A sender to a block, a blank line between blocks:

    sender   K1ABC
    kind     hand
    key      by ear
    cwpitch  600
    filter   500
    pitch    612
    from     3
    to       41
    text     CQ CQ DE K1{A}BC ? 5NN {?} TU

`{A}` was read but nobody is sure of it, `{?}` was sent and nobody can name it, and a `?` alone is a stretch nobody has read, which counts nothing. `pitch`, `from` and
`to` are only needed where somebody else sends too. `whole yes` says the key holds everything he sent.

## Hearing a doubtful letter

Anybody may, and nothing waits for it. In `x.heard.txt` write a line for each: its number, counted from 1 over the file's `{ }`, and the letter, or `-` where nothing was
sent. `x.doubtful.txt`, where the second method made the key, says at what second each one is. **Do it without seeing what Hamlet read.** The range narrows; the key, and its
fingerprint, stay as they were. Where two people disagree the letter stays doubtful.

## The exam

Recordings no unit has scored or tuned on, from operators not in PRACTICE, in a folder outside every repository. `seal` refuses an operator or a text of PRACTICE, and a key
that does not say it is `published text`, `the second method` or `by ear`. W1AW may be in it as `computer`, on text not in PRACTICE.

`second_method.py key <minute.wav>` makes a key without any reader of Hamlet's, from `tools/reference-decoder`. Measured on 2026-12-26 it was right 63 times in 100 on the
made hands and 97 on W1AW, where 98 was asked, so **it settles nothing**: every letter it writes is doubtful, and every sender unknown.
