# Outside tools: unit-606

Written by `tools/standard/code-check.py` (STD-DEC-035). Not edited by hand.

CHECKED: 4c1834ca8193466fd4b83197fd28eed94741d25c
BASE: a03dcb56cb5055917a03253c9e9d04389ca1325c
WHEN: 2026-12-23 22:27 -0500 on LabMachine, 28 min
FILTER: only the tests matching (FullyQualifiedName~TheCheckReadingsTests|FullyQualifiedName~TheDeepRulesTests|FullyQualifiedName~TheRecordNamesTheReaderTests|FullyQualifiedName~CallsignPrivacyTests|FullyQualifiedName~TheOperatorsFolderIsNotOursTests|FullyQualifiedName~DecisionLogOrderTests)&FullyQualifiedName!~TheReferenceIsMatched&FullyQualifiedName!~ReadingsThatFellBehindStartAgain&FullyQualifiedName!~OnlyTheDimmingChanges&FullyQualifiedName!~TheCountsAreWhatPrinted&FullyQualifiedName!~InTheBackgroundTheyAnswerTheSame&FullyQualifiedName!~ReadingsThatFallBehindHoldNothingUp
FILE: src/Hamlet.App/Telemetry/AppEvents.cs
FILE: src/Hamlet.App/ViewModels/CwChecksWatch.cs
FILE: src/Hamlet.App/ViewModels/MainWindowViewModel.AutoCapture.cs
FILE: src/Hamlet.App/ViewModels/MainWindowViewModel.cs
FILE: src/Hamlet.RadioEngine/Cw/CwCheckReadings.cs
FILE: src/Hamlet.RadioEngine/Cw/CwDeepPrinter.cs
FILE: src/Hamlet.RadioEngine/Cw/CwDeepReader.cs
FILE: src/Hamlet.RadioEngine/Cw/CwDimming.cs
FILE: src/Hamlet.RadioEngine/Cw/CwEnvelopeDetector.cs
FILE: tests/Hamlet.App.Tests/Cw/TheRecordNamesTheReaderTests.cs
FILE: tests/Hamlet.App.Tests/DecisionLogOrderTests.cs
FILE: tests/Hamlet.App.Tests/Telemetry/CallsignPrivacyTests.cs
FILE: tests/Hamlet.RadioEngine.Tests/Cw/TheCheckReadingsTests.cs
FILE: tests/Hamlet.RadioEngine.Tests/Cw/TheDeepReaderTests.cs
FILE: tests/Hamlet.RadioEngine.Tests/Cw/TheRecordingsScoreboardTests.cs
FILE: tests/Hamlet.RadioEngine.Tests/Cw/TheReferencesAgainstTheSoundTraces.cs
FILE: tools/arbiter/layer-check.bat
FILE: tools/arbiter/reload.bat
FILE: tools/arbiter/rules-at.bat
NOT READ BY ANY OF THE FIVE: .bat

| Tool | State | Result |
|---|---|---|
| Lizard | ran | 108 functions touched; 2 already over 15, not made worse |
| Roslynator | ran | 16 files in 4 projects |
| AltCover | ran | 84 of 86 changed lines run by tests |
| Stryker.NET | ran | 102 of 106 mutants on the changed lines caught |
| Cppcheck | n/a | no C or C++ changed |

| Finding | Tool | Where | What | Answer |
|---|---|---|---|---|
| F1 | AltCover | src/Hamlet.App/ViewModels/MainWindowViewModel.AutoCapture.cs:172 | no test runs this line |  |
| F2 | AltCover | src/Hamlet.App/ViewModels/MainWindowViewModel.AutoCapture.cs:174 | no test runs this line |  |
| F3 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.AutoCapture.cs:174 | Statement mutation: no test reaches it as `;` |  |
| F4 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwCheckReadings.cs:130 | Equality mutation: no test notices it as `letter.Seconds > _answersFrom` |  |
| F5 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwCheckReadings.cs:138 | Block removal mutation: no test notices it as `{}` |  |
| F6 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwDeepPrinter.cs:108 | Equality mutation: no test notices it as `_heard - since <= CwCheckReadings.LongestWaitSeconds * sampleRate` |  |
