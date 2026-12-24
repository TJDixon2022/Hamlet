# Outside tools: unit-606

Written by `tools/standard/code-check.py` (STD-DEC-035). Not edited by hand.

CHECKED: b5989be2f4c19ad9948473aa6fe39a5511c3990e
BASE: a03dcb56cb5055917a03253c9e9d04389ca1325c
WHEN: 2026-12-23 21:57 -0500 on LabMachine, 31 min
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
| Lizard | ran | 102 functions touched; 1 already over 15, not made worse |
| Roslynator | ran | 16 files in 4 projects |
| AltCover | ran | 70 of 80 changed lines run by tests |
| Stryker.NET | ran | 94 of 104 mutants on the changed lines caught |
| Cppcheck | n/a | no C or C++ changed |

| Finding | Tool | Where | What | Answer |
|---|---|---|---|---|
| F1 | Lizard | src/Hamlet.RadioEngine/Cw/CwDeepPrinter.cs:55 | complexity 20, over 15, was 19: Take( CwLearnedReader learned , double learnedOriginSeconds , bool final) |  |
| F2 | Roslynator | tests/Hamlet.App.Tests/Cw/TheRecordNamesTheReaderTests.cs:113 | RCS1139 Add summary element to documentation comment |  |
| F3 | Roslynator | tests/Hamlet.App.Tests/Cw/TheRecordNamesTheReaderTests.cs:125 | RCS1139 Add summary element to documentation comment |  |
| F4 | Roslynator | tests/Hamlet.App.Tests/Cw/TheRecordNamesTheReaderTests.cs:146 | RCS1139 Add summary element to documentation comment |  |
| F5 | Roslynator | tests/Hamlet.App.Tests/DecisionLogOrderTests.cs:133 | RCS1139 Add summary element to documentation comment |  |
| F6 | Roslynator | tests/Hamlet.RadioEngine.Tests/Cw/TheCheckReadingsTests.cs:113 | RCS1139 Add summary element to documentation comment |  |
| F7 | Roslynator | tests/Hamlet.RadioEngine.Tests/Cw/TheCheckReadingsTests.cs:130 | RCS1139 Add summary element to documentation comment |  |
| F8 | Roslynator | tests/Hamlet.RadioEngine.Tests/Cw/TheCheckReadingsTests.cs:145 | RCS1139 Add summary element to documentation comment |  |
| F9 | Roslynator | tests/Hamlet.RadioEngine.Tests/Cw/TheCheckReadingsTests.cs:186 | RCS1139 Add summary element to documentation comment |  |
| F10 | Roslynator | tests/Hamlet.RadioEngine.Tests/Cw/TheCheckReadingsTests.cs:248 | RCS1139 Add summary element to documentation comment |  |
| F11 | Roslynator | tests/Hamlet.RadioEngine.Tests/Cw/TheCheckReadingsTests.cs:283 | RCS1139 Add summary element to documentation comment |  |
| F12 | Roslynator | tests/Hamlet.RadioEngine.Tests/Cw/TheReferencesAgainstTheSoundTraces.cs:67 | RCS1139 Add summary element to documentation comment |  |
| F13 | AltCover | src/Hamlet.App/ViewModels/MainWindowViewModel.AutoCapture.cs:154 | no test runs this line |  |
| F14 | AltCover | src/Hamlet.App/ViewModels/MainWindowViewModel.AutoCapture.cs:156 | no test runs this line |  |
| F15 | AltCover | src/Hamlet.App/ViewModels/MainWindowViewModel.AutoCapture.cs:158 | no test runs lines 158 to 161 |  |
| F16 | AltCover | src/Hamlet.RadioEngine/Cw/CwCheckReadings.cs:138 | no test runs lines 138 to 139 |  |
| F17 | AltCover | src/Hamlet.RadioEngine/Cw/CwEnvelopeDetector.cs:352 | no test runs this line |  |
| F18 | AltCover | src/Hamlet.RadioEngine/Cw/CwEnvelopeDetector.cs:355 | no test runs this line |  |
| F19 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.AutoCapture.cs:158 | Negate expression: no test reaches it as `!(change.TellTheOperator)` |  |
| F20 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.AutoCapture.cs:160 | Statement mutation: no test reaches it as `;` |  |
| F21 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwCheckReadings.cs:138 | Block removal mutation: no test reaches it as `{}` |  |
| F22 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwCheckReadings.cs:205 | Arithmetic mutation: no test notices it as `_originSeconds - (_heard / (double)_sampleRate)` |  |
| F23 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwCheckReadings.cs:205 | Arithmetic mutation: no test notices it as `_heard * (double)_sampleRate` |  |
| F24 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwCheckReadings.cs:210 | Arithmetic mutation: no test notices it as `now - SettleSeconds` |  |
| F25 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwCheckReadings.cs:214 | Boolean mutation: no test notices it as `false` |  |
| F26 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwEnvelopeDetector.cs:352 | Null coalescing mutation (remove left): no test reaches it as `0` |  |
| F27 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwEnvelopeDetector.cs:355 | Null coalescing mutation (remove left): no test reaches it as `false` |  |
| F28 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwEnvelopeDetector.cs:355 | Boolean mutation: no test reaches it as `true` |  |
