# <Request or Notice> <FROM>-<nnn>: <one-line title>

```
FROM:     <requesting project, its PROJECT line>
TO:       <receiving project, its PROJECT line>
NUMBER:   <FROM>-<nnn>
KIND:     <request: work is asked for | notice: something the receiver must know>
OPENED:   <date and time, from the clock>
BRANCH:   request/<FROM>-<nnn>, in the receiving repository
STATUS:   OPEN
ANSWERED: -
```

Written by the requesting project's session from `tools\templates\request.template.md` (CLAUDE_CODE.md §0,
messages between projects). This is a message, not an instruction. The receiving project plans it under its
own gate, its own CLAUDE.md and Tim's rulings, and may decline it, change it or ask a question here.

## What is needed, or what you need to know

<A notice: what is decided or changed, from when, what it means for the receiver, and Tim's words with their
date where he ruled it. The whole of it: never a pointer to something only the sender can read.
A request: what the requesting project needs from the receiving one, and why. Name the behaviour, the interface or the
file, and what "done" looks like from the requester's side.>

## What the requester relies on

<What the requesting project will build on the answer, and by when, if there is a when.>

## Response

<Written by the receiving project. Set STATUS to DONE, NOTED (a notice, read and taken in), DECLINED or QUESTION, fill ANSWERED with the date,
and say what was done, where (branch and commit), and anything the requester must change.>
