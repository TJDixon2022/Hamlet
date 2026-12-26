# Outside tools: unit-609

Written by `tools/standard/code-check.py` (STD-DEC-035). Not edited by hand.

CHECKED: 6d986d7eeee648889402a3d1b880162a83f3719f
BASE: 544fc7a7db82db69b3f113134f98c79e83522158
WHEN: 2026-12-25 22:17 -0500 on LabMachine, 20 min
FILTER: only the tests matching (FullyQualifiedName~Capture.TheSortersRulesTests|FullyQualifiedName~Capture.OnePressOnAndOnePressOffTests|FullyQualifiedName~TheNightReachesTheLibraryTests.ItGoesWhileItRecords|FullyQualifiedName~TheNightReachesTheLibraryTests.AStretchToThePiecesEnd|FullyQualifiedName~TheNightReachesTheLibraryTests.TheHourIsFrom|FullyQualifiedName~TheNightReachesTheLibraryTests.ASessionGoesOnce|FullyQualifiedName~TheNightReachesTheLibraryTests.WhatHeIsTold|FullyQualifiedName~HowStrongItWasTests.NearTheFiltersEdge|FullyQualifiedName~Cw.TheSoundIsMovedTests|FullyQualifiedName~TheDeepReaderTests.UnderItsBand|FullyQualifiedName~TheRecordNamesTheReaderTests)&FullyQualifiedName!~ACallAnywhereInTheFilter&FullyQualifiedName!~TurningThePitchLosesNothing&FullyQualifiedName!~TheSortersReaderIsMovedToo&FullyQualifiedName!~ThePcIsHeldWhileItIsOn&FullyQualifiedName!~OneHamletAtATime&FullyQualifiedName!~SortingAPieceAgain&FullyQualifiedName!~TheSpeedIsNear&FullyQualifiedName!~AtALimitItStopsAndSaysSo&FullyQualifiedName!~ASoundCardThatWentAway&FullyQualifiedName!~ASpunDialIsNot&FullyQualifiedName!~ADiaryThatCannot&FullyQualifiedName!~TheTrainingRadioIsNotRecorded&FullyQualifiedName!~APieceWaitsForTheLiveReading&FullyQualifiedName!~OneQuietStretchAnHour
FILE: src/Hamlet.App/Telemetry/AppEvents.cs
FILE: src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs
FILE: src/Hamlet.App/ViewModels/MainWindowViewModel.cs
FILE: src/Hamlet.RadioEngine/Capture/ParkCatches.cs
FILE: src/Hamlet.RadioEngine/Capture/ParkFiles.cs
FILE: src/Hamlet.RadioEngine/Capture/ParkLibrary.cs
FILE: src/Hamlet.RadioEngine/Capture/ParkRecorder.cs
FILE: src/Hamlet.RadioEngine/Capture/ParkSorter.cs
FILE: src/Hamlet.RadioEngine/Capture/ParkStrength.cs
FILE: src/Hamlet.RadioEngine/Cw/CwBackedReader.cs
FILE: src/Hamlet.RadioEngine/Cw/CwDeepPrinter.cs
FILE: src/Hamlet.RadioEngine/Cw/CwEnvelopeDetector.cs
FILE: src/Hamlet.RadioEngine/Cw/CwPitchMove.cs
FILE: src/Hamlet.RadioEngine/Cw/CwReaderInForce.cs
FILE: src/Hamlet.RadioEngine/Cw/CwRules.cs
FILE: tests/Hamlet.App.Tests/Cw/TheRecordNamesTheReaderTests.cs
FILE: tests/Hamlet.RadioEngine.Tests/Capture/HowStrongItWasTests.cs
FILE: tests/Hamlet.RadioEngine.Tests/Capture/OnePressOnAndOnePressOffTests.cs
FILE: tests/Hamlet.RadioEngine.Tests/Capture/TheNightReachesTheLibraryTests.cs
FILE: tests/Hamlet.RadioEngine.Tests/Capture/TheSortersRulesTests.cs
FILE: tests/Hamlet.RadioEngine.Tests/Cw/TheCheckReadingsTests.cs
FILE: tests/Hamlet.RadioEngine.Tests/Cw/TheDeepReaderTests.cs
FILE: tests/Hamlet.RadioEngine.Tests/Cw/TheSoundIsMovedTests.cs
FILE: tests/Hamlet.RadioEngine.Tests/Cw/TheSoundIsMovedTraces.cs
FILE: tests/Hamlet.RadioEngine.Tests/Cw/TheW1awTableTests.cs

| Tool | State | Result |
|---|---|---|
| Lizard | ran | 187 functions touched |
| Roslynator | ran | 25 files in 4 projects |
| AltCover | ran | 137 of 166 changed lines run by tests |
| Stryker.NET | ran | 129 of 196 mutants on the changed lines caught |
| Cppcheck | n/a | no C or C++ changed |

| Finding | Tool | Where | What | Answer |
|---|---|---|---|---|
| F1 | Lizard | src/Hamlet.App/ViewModels/MainWindowViewModel.cs:0 | complexity 37, over 15, was 36: *global* |  |
| F2 | Lizard | src/Hamlet.App/ViewModels/MainWindowViewModel.cs:0 | complexity 37, over 15, was 36: *global* |  |
| F3 | Lizard | src/Hamlet.App/ViewModels/MainWindowViewModel.cs:0 | complexity 37, over 15, was 36: *global* |  |
| F4 | Lizard | src/Hamlet.App/ViewModels/MainWindowViewModel.cs:0 | complexity 37, over 15, was 36: *global* |  |
| F5 | Lizard | src/Hamlet.App/ViewModels/MainWindowViewModel.cs:0 | complexity 37, over 15, was 36: *global* |  |
| F6 | Lizard | src/Hamlet.App/ViewModels/MainWindowViewModel.cs:0 | complexity 37, over 15, was 36: *global* |  |
| F7 | Lizard | src/Hamlet.App/ViewModels/MainWindowViewModel.cs:0 | complexity 37, over 15, was 36: *global* |  |
| F8 | Lizard | src/Hamlet.App/ViewModels/MainWindowViewModel.cs:0 | complexity 37, over 15, was 36: *global* |  |
| F9 | Lizard | src/Hamlet.App/ViewModels/MainWindowViewModel.cs:0 | complexity 37, over 15, was 36: *global* |  |
| F10 | Lizard | src/Hamlet.App/ViewModels/MainWindowViewModel.cs:0 | complexity 37, over 15, was 36: *global* |  |
| F11 | Lizard | src/Hamlet.App/ViewModels/MainWindowViewModel.cs:0 | complexity 37, over 15, was 36: *global* |  |
| F12 | Lizard | src/Hamlet.App/ViewModels/MainWindowViewModel.cs:0 | complexity 37, over 15, was 36: *global* |  |
| F13 | Lizard | src/Hamlet.App/ViewModels/MainWindowViewModel.cs:0 | complexity 37, over 15, was 36: *global* |  |
| F14 | Lizard | src/Hamlet.App/ViewModels/MainWindowViewModel.cs:0 | complexity 37, over 15, was 36: *global* |  |
| F15 | Lizard | src/Hamlet.App/ViewModels/MainWindowViewModel.cs:0 | complexity 37, over 15, was 36: *global* |  |
| F16 | Lizard | src/Hamlet.App/ViewModels/MainWindowViewModel.cs:0 | complexity 37, over 15, was 36: *global* |  |
| F17 | Lizard | src/Hamlet.App/ViewModels/MainWindowViewModel.cs:0 | complexity 37, over 15, was 36: *global* |  |
| F18 | Lizard | src/Hamlet.App/ViewModels/MainWindowViewModel.cs:0 | complexity 37, over 15, was 36: *global* |  |
| F19 | Lizard | src/Hamlet.App/ViewModels/MainWindowViewModel.cs:0 | complexity 37, over 15, was 36: *global* |  |
| F20 | Lizard | src/Hamlet.App/ViewModels/MainWindowViewModel.cs:0 | complexity 37, over 15, was 36: *global* |  |
| F21 | Lizard | src/Hamlet.App/ViewModels/MainWindowViewModel.cs:0 | complexity 37, over 15, was 36: *global* |  |
| F22 | Lizard | src/Hamlet.App/ViewModels/MainWindowViewModel.cs:0 | complexity 37, over 15, was 36: *global* |  |
| F23 | Lizard | src/Hamlet.App/ViewModels/MainWindowViewModel.cs:0 | complexity 37, over 15, was 36: *global* |  |
| F24 | Lizard | src/Hamlet.App/ViewModels/MainWindowViewModel.cs:0 | complexity 37, over 15, was 36: *global* |  |
| F25 | Lizard | src/Hamlet.App/ViewModels/MainWindowViewModel.cs:0 | complexity 37, over 15, was 36: *global* |  |
| F26 | Lizard | src/Hamlet.App/ViewModels/MainWindowViewModel.cs:0 | complexity 37, over 15, was 36: *global* |  |
| F27 | Lizard | src/Hamlet.App/ViewModels/MainWindowViewModel.cs:0 | complexity 37, over 15, was 36: *global* |  |
| F28 | Lizard | src/Hamlet.RadioEngine/Cw/CwDeepPrinter.cs:82 | complexity 17, over 15: CwDeepPrinter::Take( CwLearnedReader learned , double learnedOriginSeconds , bool final) |  |
| F29 | Lizard | src/Hamlet.RadioEngine/Cw/CwEnvelopeDetector.cs:1738 | complexity 35, over 15, was 31: CwEnvelopeDetector::SetPassband( double ? pitchHz , double ? widthHz) |  |
| F30 | Roslynator | tests/Hamlet.App.Tests/Cw/TheRecordNamesTheReaderTests.cs:33 | RCS1139 Add summary element to documentation comment |  |
| F31 | Roslynator | tests/Hamlet.RadioEngine.Tests/Capture/HowStrongItWasTests.cs:117 | RCS1077 Optimize LINQ method call |  |
| F32 | Roslynator | tests/Hamlet.RadioEngine.Tests/Cw/TheCheckReadingsTests.cs:533 | RCS1139 Add summary element to documentation comment |  |
| F33 | Roslynator | tests/Hamlet.RadioEngine.Tests/Cw/TheDeepReaderTests.cs:182 | RCS1139 Add summary element to documentation comment |  |
| F34 | Roslynator | tests/Hamlet.RadioEngine.Tests/Cw/TheSoundIsMovedTraces.cs:47 | RCS1268 Simplify numeric comparison |  |
| F35 | Roslynator | tests/Hamlet.RadioEngine.Tests/Cw/TheSoundIsMovedTraces.cs:70 | RCS1139 Add summary element to documentation comment |  |
| F36 | Roslynator | tests/Hamlet.RadioEngine.Tests/Cw/TheSoundIsMovedTraces.cs:83 | CA1861 Avoid constant arrays as arguments |  |
| F37 | Roslynator | tests/Hamlet.RadioEngine.Tests/Cw/TheSoundIsMovedTraces.cs:99 | CA1861 Avoid constant arrays as arguments |  |
| F38 | Roslynator | tests/Hamlet.RadioEngine.Tests/Cw/TheSoundIsMovedTraces.cs:103 | RCS1139 Add summary element to documentation comment |  |
| F39 | Roslynator | tests/Hamlet.RadioEngine.Tests/Cw/TheSoundIsMovedTraces.cs:141 | RCS1139 Add summary element to documentation comment |  |
| F40 | Roslynator | tests/Hamlet.RadioEngine.Tests/Cw/TheSoundIsMovedTraces.cs:163 | RCS1139 Add summary element to documentation comment |  |
| F41 | Roslynator | tests/Hamlet.RadioEngine.Tests/Cw/TheSoundIsMovedTraces.cs:181 | RCS1139 Add summary element to documentation comment |  |
| F42 | Roslynator | tests/Hamlet.RadioEngine.Tests/Cw/TheSoundIsMovedTraces.cs:199 | RCS1139 Add summary element to documentation comment |  |
| F43 | Roslynator | tests/Hamlet.RadioEngine.Tests/Cw/TheSoundIsMovedTraces.cs:221 | RCS1139 Add summary element to documentation comment |  |
| F44 | Roslynator | tests/Hamlet.RadioEngine.Tests/Cw/TheSoundIsMovedTraces.cs:257 | RCS1139 Add summary element to documentation comment |  |
| F45 | AltCover | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:325 | no test runs lines 325 to 328 |  |
| F46 | AltCover | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:80 | no test runs lines 80 to 81 |  |
| F47 | AltCover | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:88 | no test runs lines 88 to 94 |  |
| F48 | AltCover | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:99 | no test runs lines 99 to 100 |  |
| F49 | AltCover | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:125 | no test runs this line |  |
| F50 | AltCover | src/Hamlet.RadioEngine/Cw/CwDeepPrinter.cs:49 | no test runs lines 49 to 50 |  |
| F51 | AltCover | src/Hamlet.RadioEngine/Cw/CwDeepPrinter.cs:55 | no test runs lines 55 to 61 |  |
| F52 | AltCover | src/Hamlet.RadioEngine/Cw/CwDeepPrinter.cs:94 | no test runs lines 94 to 95 |  |
| F53 | AltCover | src/Hamlet.RadioEngine/Cw/CwDeepPrinter.cs:129 | no test runs this line |  |
| F54 | AltCover | src/Hamlet.RadioEngine/Cw/CwDeepPrinter.cs:137 | no test runs this line |  |
| F55 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:27 | Linq method mutation (Order() to OrderDescending()): no test notices it as `Parts.Select(p => p.StrengthDb ?? ParkStrength.Of(Path.Combine(Folder, p.Name + ` |  |
| F56 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:27 | Null coalescing mutation (left to right): no test notices it as `ParkStrength.Of(Path.Combine(Folder, p.Name + ".wav"), p.Letters, p.FilterHz, p.` |  |
| F57 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:27 | Null coalescing mutation (remove left): no test notices it as `ParkStrength.Of(Path.Combine(Folder, p.Name + ".wav"), p.Letters, p.FilterHz, p.` |  |
| F58 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:27 | Null coalescing mutation (remove right): no test notices it as `p.StrengthDb` |  |
| F59 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:27 | String mutation: no test notices it as `""` |  |
| F60 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:410 | Statement mutation: no test notices it as `;` |  |
| F61 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:416 | String mutation: no test notices it as `""` |  |
| F62 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:445 | Equality mutation: no test notices it as `whole.Parts[^1].StartUtc.AddSeconds(whole.Parts[^1].Seconds + SameEndSeconds) <=` |  |
| F63 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:237 | Null coalescing mutation (left to right): no test notices it as `before.Radio.FilterHz?? now.Radio.FilterHz` |  |
| F64 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:267 | Conditional (false) mutation: no test notices it as `(false?"the dial moved" :"the radio's mode, filter or CW pitch changed")` |  |
| F65 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:267 | String mutation: no test notices it as `""` |  |
| F66 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:482 | String mutation: no test notices it as `""` |  |
| F67 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:482 | String mutation: no test notices it as `""` |  |
| F68 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:467 | String mutation: no test notices it as `""` |  |
| F69 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:39 | Linq method mutation (Order() to OrderDescending()): no test notices it as `agreed.Select(l => l.Hz!.Value).OrderDescending` |  |
| F70 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:49 | Linq method mutation (Min() to Max()): no test notices it as `places.Max` |  |
| F71 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:64 | Arithmetic mutation: no test notices it as `toneHz + BesideHz` |  |
| F72 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:64 | Arithmetic mutation: no test notices it as `toneHz - BesideHz` |  |
| F73 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:67 | Arithmetic mutation: no test notices it as `0.4 / width` |  |
| F74 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:68 | Arithmetic mutation: no test notices it as `(width / 2) + Math.Clamp((width / 2) - NearestHz, 0, InsideHz)` |  |
| F75 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:68 | Arithmetic mutation: no test notices it as `(width / 2) + NearestHz` |  |
| F76 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:68 | Arithmetic mutation: no test notices it as `width * 2` |  |
| F77 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:72 | Equality mutation: no test notices it as `Math.Abs(hz - toneHz) > NearestHz` |  |
| F78 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:72 | Arithmetic mutation: no test notices it as `hz + toneHz` |  |
| F79 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:80 | Statement mutation: no test reaches it as `;` |  |
| F80 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:81 | Statement mutation: no test reaches it as `;` |  |
| F81 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:89 | Negate expression: no test reaches it as `!(_move.TryTake(out var moved))` |  |
| F82 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:91 | Statement mutation: no test reaches it as `;` |  |
| F83 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:92 | Statement mutation: no test reaches it as `;` |  |
| F84 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:99 | Statement mutation: no test reaches it as `;` |  |
| F85 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:100 | Statement mutation: no test reaches it as `;` |  |
| F86 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:125 | Statement mutation: no test reaches it as `;` |  |
| F87 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:125 | Conditional (true) mutation: no test reaches it as `(true?null :Said(next))` |  |
| F88 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:125 | Conditional (false) mutation: no test reaches it as `(false?null :Said(next))` |  |
| F89 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:125 | Logical mutation: no test reaches it as `next.IsSpace && backed.Value` |  |
| F90 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwDeepPrinter.cs:49 | Statement mutation: no test reaches it as `;` |  |
| F91 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwDeepPrinter.cs:50 | Statement mutation: no test reaches it as `;` |  |
| F92 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwDeepPrinter.cs:56 | Negate expression: no test reaches it as `!(_move.TryTake(out var moved))` |  |
| F93 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwDeepPrinter.cs:58 | Statement mutation: no test reaches it as `;` |  |
| F94 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwDeepPrinter.cs:59 | Statement mutation: no test reaches it as `;` |  |
| F95 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwDeepPrinter.cs:94 | Statement mutation: no test reaches it as `;` |  |
| F96 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwDeepPrinter.cs:95 | Statement mutation: no test reaches it as `;` |  |
| F97 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwDeepPrinter.cs:129 | Statement mutation: no test reaches it as `;` |  |
| F98 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwDeepPrinter.cs:137 | Logical mutation: no test reaches it as `!letter.IsSpace && _checks?.WillAnswer(letter) == true \|\| _heard - since < CwChe` |  |
| F99 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwDeepPrinter.cs:137 | Logical mutation: no test reaches it as `!letter.IsSpace \|\| _checks?.WillAnswer(letter) == true` |  |
| F100 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwDeepPrinter.cs:137 | LogicalNotExpression to un-LogicalNotExpression mutation: no test reaches it as `letter.IsSpace` |  |
| F101 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwDeepPrinter.cs:137 | Equality mutation: no test reaches it as `_checks?.WillAnswer(letter) != true` |  |
| F102 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwDeepPrinter.cs:137 | Boolean mutation: no test reaches it as `false` |  |
| F103 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwDeepPrinter.cs:137 | Equality mutation: no test reaches it as `_heard - since > CwCheckReadings.LongestWaitSeconds * _sampleRate` |  |
| F104 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwDeepPrinter.cs:137 | Equality mutation: no test reaches it as `_heard - since <= CwCheckReadings.LongestWaitSeconds * _sampleRate` |  |
| F105 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwDeepPrinter.cs:137 | Arithmetic mutation: no test reaches it as `_heard + since` |  |
| F106 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwDeepPrinter.cs:137 | Arithmetic mutation: no test reaches it as `CwCheckReadings.LongestWaitSeconds / _sampleRate` |  |
| F107 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwEnvelopeDetector.cs:1759 | Conditional (true) mutation: no test notices it as `(true?pitchHz :null)` |  |
| F108 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwEnvelopeDetector.cs:1759 | Conditional (false) mutation: no test notices it as `(false?pitchHz :null)` |  |
| F109 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwEnvelopeDetector.cs:1761 | Logical mutation: no test notices it as `low == _lowHz && high == _highHz && fromRig == _fromRig \|\| middle == _middleHz` |  |
| F110 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwEnvelopeDetector.cs:1761 | Logical mutation: no test notices it as `low == _lowHz && high == _highHz \|\| fromRig == _fromRig` |  |
| F111 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwEnvelopeDetector.cs:1761 | Logical mutation: no test notices it as `low == _lowHz \|\| high == _highHz` |  |
| F112 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwEnvelopeDetector.cs:1761 | Equality mutation: no test notices it as `low != _lowHz` |  |
| F113 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwEnvelopeDetector.cs:1761 | Equality mutation: no test notices it as `high != _highHz` |  |
| F114 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwEnvelopeDetector.cs:1761 | Equality mutation: no test notices it as `fromRig != _fromRig` |  |
| F115 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwEnvelopeDetector.cs:1761 | Equality mutation: no test notices it as `middle != _middleHz` |  |
| F116 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwEnvelopeDetector.cs:1820 | Null coalescing mutation (remove left): no test notices it as `new CwDeepPrinter(SampleRate, _samplesSeen / (double)SampleRate, pitchHz!.Value)` |  |
| F117 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwEnvelopeDetector.cs:1820 | Arithmetic mutation: no test notices it as `_samplesSeen * (double)SampleRate` |  |
| F118 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwEnvelopeDetector.cs:1822 | Statement mutation: no test notices it as `;` |  |
| F119 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwPitchMove.cs:75 | Statement mutation: no test notices it as `;` |  |
| F120 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwPitchMove.cs:82 | Equality mutation: no test notices it as `_turns[1].FromSeconds <= now - KeptSeconds` |  |
| F121 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwPitchMove.cs:135 | Statement mutation: no test notices it as `;` |  |
