# Tell me: nightshift suggests tonight's night

The developer asked nightshift where it would go tonight. Give three suggestions, the best first, each one a target and a night type that can run as it stands. Then ask which, one question.

If they named a night type (`tellme complexity`, "something different, like complexity"), all three suggestions are of that type, on three different targets. Otherwise the three suggestions are of three different night types.

## What to read

- The Atlas (`atlas.json`): per file, complexity, static findings, tests reaching it, lines; per subsystem, what relies on it (`links`).
- The tally: what each night worked on, when, what it found, and how long each night type really takes here.
- Earlier reports (`NightShift\reports\`): the "Left for later" sections, the potential bugs, and proven defects that were not fixed.
- Nights waiting for review. If there are any, say so first, in one line: reviewing them is often the best use of the next few minutes.

## Start from the Atlas

The Atlas on screen already marks its own top three with numbered circles, 1, 2 and 3: the riskiest code that no night has reached, or not for over 30 days. The developer sees those circles, so your suggestions and the circles have to tell one story.

- Take the three circled subsystems as your starting targets, in that order. They are the three highest by the same ranking described below; `open_atlas.py` drew them from the same records you are reading.
- Say the circle's number with each suggestion: "Circle 1 on the Atlas".
- Depart from a circle only for a reason the Atlas cannot see: unfinished business an earlier night left, a night type the developer asked for that does not suit that code, or a target too large for the night. Say the reason in one line, so nobody wonders why your list and the map differ.

## Choosing the target

Rank by what a latent bug there would cost, and by how little attention the code has had:

- risk in the code: complex, many static findings, few or no tests
- reach: other subsystems rely on it, so a bug there travels
- attention: no night yet ranks above a night long ago, which ranks above a night in the last 30 days
- unfinished business: something an earlier night found and left

Leave out retired and not-built code. Size the target to the default night length, using the tally's record for that night type: a subsystem if it fits, otherwise its riskiest files.

## Choosing the night type

Pick the type that this code needs next, in this order of need:

| The code's state | Suggest |
|---|---|
| An earlier night left proven or strongly suspected defects there | Bug fixing |
| Little or nothing tests it | Test sufficiency |
| Tests reach it, and no mutation testing night has been there | Mutation testing |
| Complex, and never read by a complexity night | Complexity |
| Many static findings nobody has sorted | Static analysis |
| A complexity night recommended refactoring, and the tests now guard it | Refactoring |

Do not suggest mutation testing for code that can only be driven by hand through the UI, or refactoring where the safety net is thin. Suggest only night types that `NightShift\precheck.json` lists as ready on this machine.

Variety is part of the value. Different night types find different things, and a product that has only ever had one type of night has only been looked at one way. So, when the developer did not name a type:

- the three suggestions are three different night types
- a type this repository has never run ranks above one it has run, where the code gives it something to do
- do not lead with the type of the last night unless the numbers clearly call for it

The report-only types, complexity and static analysis, can run on any code, including code that is hard to test, such as a large UI class. They are often the right first look at the riskiest part of a product.

## How to say it

For each suggestion, three lines at most:

1. the target and the night type, in the words the developer can give back to nightshift, and its circle number on the Atlas
2. why, with the numbers that decided it
3. what the night would probably produce, how it would be reviewed, and the estimate

After the three suggestions, point the developer at the Atlas for the detail, in one or two lines: it is open in the browser; the circles numbered 1, 2 and 3 are these suggestions; hovering a circle shows why it ranks there, and clicking it shows the subsystem's files, the risk of each, the nights it has had and the tasks left on it. Do not repeat that detail in the terminal.

Then ask which one tonight should be, and say they can name something else. Their answer is the answer to the target question: carry on with step 7 of the skill. Change nothing before that.
