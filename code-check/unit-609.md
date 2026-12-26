# Outside tools: unit-609

Written by `tools/standard/code-check.py` (STD-DEC-035). Not edited by hand.

CHECKED: 517ae6de84aafae8c009acd846d5a30c090e345a
BASE: 544fc7a7db82db69b3f113134f98c79e83522158
WHEN: 2026-12-25 21:31 -0500 on LabMachine, 40 min
FILTER: only the tests matching (FullyQualifiedName~Capture.TheSortersRulesTests|FullyQualifiedName~Capture.OnePressOnAndOnePressOffTests|FullyQualifiedName~TheNightReachesTheLibraryTests.ItGoesWhileItRecords|FullyQualifiedName~TheNightReachesTheLibraryTests.AStretchToThePiecesEnd|FullyQualifiedName~TheNightReachesTheLibraryTests.ASessionGoesOnce|FullyQualifiedName~TheNightReachesTheLibraryTests.WhatHeIsTold|FullyQualifiedName~HowStrongItWasTests.NearTheFiltersEdge|FullyQualifiedName~Cw.TheSoundIsMovedTests|FullyQualifiedName~TheDeepReaderTests.UnderItsBand|FullyQualifiedName~TheRecordNamesTheReaderTests)&FullyQualifiedName!~ACallAnywhereInTheFilter&FullyQualifiedName!~TurningThePitchLosesNothing&FullyQualifiedName!~TheSortersReaderIsMovedToo&FullyQualifiedName!~ThePcIsHeldWhileItIsOn&FullyQualifiedName!~OneHamletAtATime&FullyQualifiedName!~SortingAPieceAgain&FullyQualifiedName!~TheSpeedIsNear&FullyQualifiedName!~AtALimitItStopsAndSaysSo&FullyQualifiedName!~ASoundCardThatWentAway&FullyQualifiedName!~ASpunDialIsNot&FullyQualifiedName!~ADiaryThatCannot&FullyQualifiedName!~TheTrainingRadioIsNotRecorded&FullyQualifiedName!~APieceWaitsForTheLiveReading&FullyQualifiedName!~OneQuietStretchAnHour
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
FILE: tests/Hamlet.RadioEngine.Tests/Capture/TheNightReachesTheLibraryTests.cs
FILE: tests/Hamlet.RadioEngine.Tests/Capture/TheSortersRulesTests.cs
FILE: tests/Hamlet.RadioEngine.Tests/Cw/TheCheckReadingsTests.cs
FILE: tests/Hamlet.RadioEngine.Tests/Cw/TheDeepReaderTests.cs
FILE: tests/Hamlet.RadioEngine.Tests/Cw/TheSoundIsMovedTests.cs
FILE: tests/Hamlet.RadioEngine.Tests/Cw/TheSoundIsMovedTraces.cs
FILE: tests/Hamlet.RadioEngine.Tests/Cw/TheW1awTableTests.cs
PAID: Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs | 562bae0bdb9a652226931c93e1670d094508d886 | d41b8f169f7a23d6336c22e9a515da9e7eeb3347
PAID: Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkFiles.cs | 562bae0bdb9a652226931c93e1670d094508d886 | d41b8f169f7a23d6336c22e9a515da9e7eeb3347
PAID: Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs | 562bae0bdb9a652226931c93e1670d094508d886 | d41b8f169f7a23d6336c22e9a515da9e7eeb3347
PAID: Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs | 562bae0bdb9a652226931c93e1670d094508d886 | d41b8f169f7a23d6336c22e9a515da9e7eeb3347
PAID: Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs | 562bae0bdb9a652226931c93e1670d094508d886 | d41b8f169f7a23d6336c22e9a515da9e7eeb3347

| Tool | State | Result |
|---|---|---|
| Lizard | ran | 185 functions touched |
| Roslynator | ran | 24 files in 4 projects |
| AltCover | ran | 137 of 166 changed lines run by tests |
| Stryker.NET | ran | 419 of 700 mutants on the changed lines caught |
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
| F31 | Roslynator | tests/Hamlet.RadioEngine.Tests/Capture/HowStrongItWasTests.cs:114 | RCS1077 Optimize LINQ method call |  |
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
| F55 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:15 | Linq method mutation (Sum() to Max()): no test notices it as `Parts.Max` |  |
| F56 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:21 | Linq method mutation (Sum() to Max()): no test notices it as `Parts.Max` |  |
| F57 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:27 | Linq method mutation (Order() to OrderDescending()): no test notices it as `Parts.Select(p => p.StrengthDb ?? ParkStrength.Of(Path.Combine(Folder, p.Name + ` |  |
| F58 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:27 | Null coalescing mutation (left to right): no test notices it as `ParkStrength.Of(Path.Combine(Folder, p.Name + ".wav"), p.Letters, p.FilterHz, p.` |  |
| F59 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:27 | Null coalescing mutation (remove left): no test notices it as `ParkStrength.Of(Path.Combine(Folder, p.Name + ".wav"), p.Letters, p.FilterHz, p.` |  |
| F60 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:27 | Null coalescing mutation (remove right): no test notices it as `p.StrengthDb` |  |
| F61 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:27 | String mutation: no test notices it as `""` |  |
| F62 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:35 | Conditional (true) mutation: no test notices it as `(true?CwConfidence.High :CwConfidence.Low)` |  |
| F63 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:35 | Conditional (false) mutation: no test notices it as `(false?CwConfidence.High :CwConfidence.Low)` |  |
| F64 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:35 | Logical mutation: no test notices it as `l.Backed && l.T == " "` |  |
| F65 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:35 | Equality mutation: no test notices it as `l.T != " "` |  |
| F66 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:35 | String mutation: no test notices it as `""` |  |
| F67 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:35 | String mutation: no test notices it as `"Stryker was here!"` |  |
| F68 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:46 | Linq method mutation (Order() to OrderDescending()): no test notices it as `Parts.SelectMany(p => p.Letters.Zip(p.Letters.Skip(1))) .Where(p => p.First.Back` |  |
| F69 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:46 | Linq method mutation (Skip() to Take()): no test notices it as `p.Letters.Take` |  |
| F70 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:47 | Logical mutation: no test notices it as `p.First.Backed && p.Second.Backed && Length(p.First.T) > 0 \|\| Length(p.Second.T)` |  |
| F71 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:47 | Logical mutation: no test notices it as `p.First.Backed && p.Second.Backed \|\| Length(p.First.T) > 0` |  |
| F72 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:47 | Logical mutation: no test notices it as `p.First.Backed \|\| p.Second.Backed` |  |
| F73 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:47 | Equality mutation: no test notices it as `Length(p.First.T) < 0` |  |
| F74 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:47 | Equality mutation: no test notices it as `Length(p.First.T) >= 0` |  |
| F75 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:47 | Equality mutation: no test notices it as `Length(p.Second.T) < 0` |  |
| F76 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:47 | Equality mutation: no test notices it as `Length(p.Second.T) >= 0` |  |
| F77 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:48 | Arithmetic mutation: no test notices it as `(p.Second.At - p.First.At) * (Length(p.First.T) + 3)` |  |
| F78 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:48 | Arithmetic mutation: no test notices it as `p.Second.At + p.First.At` |  |
| F79 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:48 | Arithmetic mutation: no test notices it as `Length(p.First.T) - 3` |  |
| F80 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:49 | Equality mutation: no test notices it as `d < 0` |  |
| F81 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:49 | Equality mutation: no test notices it as `d >= 0` |  |
| F82 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:53 | Conditional (true) mutation: no test notices it as `(true?null :(int)Math.Round(1.2 / dits[dits.Count / 2]))` |  |
| F83 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:53 | Conditional (false) mutation: no test notices it as `(false?null :(int)Math.Round(1.2 / dits[dits.Count / 2]))` |  |
| F84 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:53 | Equality mutation: no test notices it as `dits.Count > 4` |  |
| F85 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:53 | Equality mutation: no test notices it as `dits.Count <= 4` |  |
| F86 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:53 | Arithmetic mutation: no test notices it as `1.2 * dits[dits.Count / 2]` |  |
| F87 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:59 | Linq method mutation (FirstOrDefault() to First()): no test notices it as `MorseAlphabet.All.First` |  |
| F88 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:59 | Equality mutation: no test notices it as `p.Value != text` |  |
| F89 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:59 | Arithmetic mutation: no test notices it as `pattern.Sum(e => e == '-' ? 4 : 2) + 1` |  |
| F90 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:59 | Linq method mutation (Sum() to Max()): no test notices it as `pattern.Max` |  |
| F91 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:59 | Conditional (true) mutation: no test notices it as `(true?4 :2)` |  |
| F92 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:59 | Conditional (false) mutation: no test notices it as `(false?4 :2)` |  |
| F93 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:59 | Equality mutation: no test notices it as `e != '-'` |  |
| F94 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:77 | Equality mutation: no test reaches it as `s.Session.Pieces.Count < 0` |  |
| F95 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:77 | Equality mutation: no test reaches it as `s.Session.Pieces.Count >= 0` |  |
| F96 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:78 | Logical mutation: no test reaches it as `seenUtc is null && s.Session.Pieces.Max(p => p.StartUtc.AddSeconds(p.HeardSecond` |  |
| F97 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:78 | Equality mutation: no test reaches it as `seenUtc is not null` |  |
| F98 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:78 | Equality mutation: no test reaches it as `s.Session.Pieces.Max(p => p.StartUtc.AddSeconds(p.HeardSeconds)) < seenUtc` |  |
| F99 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:78 | Equality mutation: no test reaches it as `s.Session.Pieces.Max(p => p.StartUtc.AddSeconds(p.HeardSeconds)) >= seenUtc` |  |
| F100 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:78 | Linq method mutation (Max() to Min()): no test reaches it as `s.Session.Pieces.Min` |  |
| F101 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:80 | Equality mutation: no test reaches it as `night.Count != 0` |  |
| F102 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:82 | Linq method mutation (TakeLast() to SkipLast()): no test reaches it as `sessions.SkipLast` |  |
| F103 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:100 | String mutation: no test reaches it as `""` |  |
| F104 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:101 | Logical mutation: no test reaches it as `seenUtc is null && File.GetLastWriteTimeUtc(f) > seenUtc` |  |
| F105 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:101 | Equality mutation: no test reaches it as `seenUtc is not null` |  |
| F106 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:101 | Equality mutation: no test reaches it as `File.GetLastWriteTimeUtc(f) < seenUtc` |  |
| F107 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:101 | Equality mutation: no test reaches it as `File.GetLastWriteTimeUtc(f) >= seenUtc` |  |
| F108 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:102 | Equality mutation: no test reaches it as `ParkFiles.Load<ParkKept>(f) is not { FollowsOn: null }` |  |
| F109 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:110 | Statement mutation: no test notices it as `;` |  |
| F110 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:114 | Logical mutation: no test notices it as `!string.Equals(Path.GetDirectoryName(folder), Path.TrimEndingDirectorySeparator(` |  |
| F111 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:115 | Linq method mutation (All() to Any()): no test notices it as `caught.Parts.Any` |  |
| F112 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:117 | Boolean mutation: no test reaches it as `true` |  |
| F113 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:132 | Equality mutation: no test reaches it as `error is not IOException or UnauthorizedAccessException` |  |
| F114 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:135 | Boolean mutation: no test reaches it as `true` |  |
| F115 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:141 | Conditional (true) mutation: no test notices it as `(true?Directory.GetDirectories(parkedFolder).Order(StringComparer.Ordinal) :[])` |  |
| F116 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:141 | Linq method mutation (Order() to OrderDescending()): no test notices it as `Directory.GetDirectories(parkedFolder).OrderDescending` |  |
| F117 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:146 | Linq method mutation (OrderBy() to OrderByDescending()): no test notices it as `Directory.GetFiles(folder, "kept-*.json").Select(f => ParkFiles.Load<ParkKept>(f` |  |
| F118 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:148 | Linq method mutation (First() to FirstOrDefault()): no test notices it as `g.FirstOrDefault` |  |
| F119 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:151 | Logical mutation: no test notices it as `k.FollowsOn is null && !names.Contains(k.FollowsOn)` |  |
| F120 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:151 | Equality mutation: no test notices it as `k.FollowsOn is not null` |  |
| F121 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:151 | LogicalNotExpression to un-LogicalNotExpression mutation: no test notices it as `names.Contains(k.FollowsOn)` |  |
| F122 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:155 | Equality mutation: no test notices it as `parts.Count <= kept.Count` |  |
| F123 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkFiles.cs:16 | String mutation: no test notices it as `"Stryker was here!"` |  |
| F124 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkFiles.cs:29 | String mutation: no test notices it as `"Stryker was here!"` |  |
| F125 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkFiles.cs:108 | Linq method mutation (Sum() to Max()): no test notices it as `Pieces.Max` |  |
| F126 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkFiles.cs:111 | Linq method mutation (Sum() to Max()): no test notices it as `Pieces.Max` |  |
| F127 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkFiles.cs:114 | Linq method mutation (Sum() to Max()): no test notices it as `Pieces.Max` |  |
| F128 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkFiles.cs:117 | Linq method mutation (Sum() to Max()): no test notices it as `Pieces.Max` |  |
| F129 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkFiles.cs:120 | Equality mutation: no test notices it as `p.KeptWhole is null` |  |
| F130 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkFiles.cs:131 | Boolean mutation: no test notices it as `false` |  |
| F131 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkFiles.cs:141 | String mutation: no test notices it as `""` |  |
| F132 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkFiles.cs:156 | Conditional (true) mutation: no test notices it as `(true?JsonSerializer.Deserialize<T>(File.ReadAllText(path), Json) :null)` |  |
| F133 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkFiles.cs:159 | Block removal mutation: no test reaches it as `{}` |  |
| F134 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkFiles.cs:191 | Statement mutation: no test notices it as `;` |  |
| F135 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkFiles.cs:258 | Statement mutation: no test notices it as `;` |  |
| F136 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:410 | Statement mutation: no test notices it as `;` |  |
| F137 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:416 | Logical mutation: no test notices it as `s.To == mark \|\| s.Name.StartsWith(session + "/", StringComparison.OrdinalIgnoreC` |  |
| F138 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:416 | String mutation: no test notices it as `""` |  |
| F139 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:437 | Linq method mutation (Max() to Min()): no test notices it as `sent.Select(s => s.AtUtc).DefaultIfEmpty(record.Pieces.Select(p => p.StartUtc).D` |  |
| F140 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:437 | Linq method mutation (Min() to Max()): no test notices it as `record.Pieces.Select(p => p.StartUtc).DefaultIfEmpty(nowUtc).Max` |  |
| F141 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:445 | Equality mutation: no test notices it as `whole.Parts[^1].StartUtc.AddSeconds(whole.Parts[^1].Seconds + SameEndSeconds) <=` |  |
| F142 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:237 | Null coalescing mutation (left to right): no test notices it as `before.Radio.FilterHz?? now.Radio.FilterHz` |  |
| F143 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:237 | Null coalescing mutation (remove left): no test notices it as `before.Radio.FilterHz` |  |
| F144 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:237 | Null coalescing mutation (remove right): no test notices it as `now.Radio.FilterHz` |  |
| F145 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:238 | Null coalescing mutation (left to right): no test notices it as `before.Radio.PitchHz ?? now.PitchSettingHz?? now.Radio.PitchHz` |  |
| F146 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:238 | Null coalescing mutation (remove left): no test notices it as `before.Radio.PitchHz ?? now.PitchSettingHz` |  |
| F147 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:238 | Null coalescing mutation (remove right): no test notices it as `now.Radio.PitchHz` |  |
| F148 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:238 | Null coalescing mutation (left to right): no test notices it as `now.PitchSettingHz?? before.Radio.PitchHz` |  |
| F149 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:238 | Null coalescing mutation (remove left): no test notices it as `now.PitchSettingHz` |  |
| F150 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:238 | Null coalescing mutation (remove right): no test notices it as `before.Radio.PitchHz` |  |
| F151 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:267 | Statement mutation: no test notices it as `;` |  |
| F152 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:267 | Conditional (true) mutation: no test notices it as `(true?"the dial moved" :"the radio's mode, filter or CW pitch changed")` |  |
| F153 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:267 | Conditional (false) mutation: no test notices it as `(false?"the dial moved" :"the radio's mode, filter or CW pitch changed")` |  |
| F154 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:267 | Equality mutation: no test notices it as `_now.Radio.FrequencyHz == _pieceRadio.FrequencyHz` |  |
| F155 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:267 | String mutation: no test notices it as `""` |  |
| F156 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:267 | String mutation: no test notices it as `""` |  |
| F157 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:482 | String mutation: no test notices it as `$""` |  |
| F158 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:482 | String mutation: no test reaches it as `""` |  |
| F159 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:482 | String mutation: no test reaches it as `""` |  |
| F160 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:482 | String mutation: no test notices it as `""` |  |
| F161 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:89 | Statement mutation: no test notices it as `;` |  |
| F162 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:105 | Linq method mutation (Order() to OrderDescending()): no test notices it as `Directory.GetDirectories(_root).OrderDescending` |  |
| F163 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:108 | Linq method mutation (Order() to OrderDescending()): no test notices it as `Directory.GetFiles(folder, "piece-*.wav") .Select(f => PieceName().Match(Path.Ge` |  |
| F164 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:108 | String mutation: no test notices it as `""` |  |
| F165 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:131 | Equality mutation: no test notices it as `left.Count >= 0` |  |
| F166 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:149 | Statement mutation: no test notices it as `;` |  |
| F167 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:152 | Object initializer mutation: no test notices it as `new Thread(() => Work(untilEmpty: false)) {}` |  |
| F168 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:152 | Boolean mutation: no test notices it as `false` |  |
| F169 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:152 | String mutation: no test notices it as `""` |  |
| F170 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:162 | Statement mutation: no test notices it as `;` |  |
| F171 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:166 | Statement mutation: no test notices it as `;` |  |
| F172 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:169 | Statement mutation: no test notices it as `;` |  |
| F173 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:193 | Statement mutation: no test notices it as `;` |  |
| F174 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:212 | Statement mutation: no test notices it as `;` |  |
| F175 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:217 | Conditional (false) mutation: no test notices it as `(false?0 :1)` |  |
| F176 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:234 | Statement mutation: no test notices it as `;` |  |
| F177 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:261 | Statement mutation: no test notices it as `;` |  |
| F178 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:287 | Statement mutation: no test notices it as `;` |  |
| F179 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:288 | Statement mutation: no test notices it as `;` |  |
| F180 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:291 | Statement mutation: no test notices it as `;` |  |
| F181 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:320 | Logical mutation: no test notices it as `last.Folder == next.Folder \|\| last.EndSample > 0` |  |
| F182 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:320 | Equality mutation: no test notices it as `last.EndSample >= 0` |  |
| F183 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:351 | Statement mutation: no test notices it as `;` |  |
| F184 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:359 | Equality mutation: no test notices it as `_pending.Count >= 0` |  |
| F185 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:365 | Statement mutation: no test notices it as `;` |  |
| F186 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:365 | Equality mutation: no test notices it as `l.Letter.Seconds <= heard.To - AfterSeconds` |  |
| F187 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:386 | Equality mutation: no test notices it as `k.To >= k.From` |  |
| F188 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:402 | Conditional (true) mutation: no test notices it as `(true?_goesOnFrom :null)` |  |
| F189 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:426 | Linq method mutation (Max() to Min()): no test notices it as `SessionOf(piece.Folder).Pieces.Where(p => p.QuietSeconds > 0).Min` |  |
| F190 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:426 | Equality mutation: no test notices it as `p.QuietSeconds >= 0` |  |
| F191 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:428 | Equality mutation: no test notices it as `(piece.StartUtc - before).TotalSeconds <= QuietEverySeconds` |  |
| F192 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:434 | Arithmetic mutation: no test notices it as `e.To + e.From` |  |
| F193 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:436 | Equality mutation: no test notices it as `longest.To - longest.From <= ParkWindows.Seconds` |  |
| F194 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:445 | Statement mutation: no test notices it as `;` |  |
| F195 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:446 | Arithmetic mutation: no test notices it as `from + heard.From` |  |
| F196 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:455 | Equality mutation: no test notices it as `l.Letter.Seconds > from` |  |
| F197 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:455 | Equality mutation: no test notices it as `l.Letter.Seconds <= to` |  |
| F198 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:467 | String mutation: no test notices it as `""` |  |
| F199 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:489 | String mutation: no test notices it as `""` |  |
| F200 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:490 | String mutation: no test notices it as `$""` |  |
| F201 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:496 | String mutation: no test notices it as `"Stryker was here!"` |  |
| F202 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:500 | Conditional (true) mutation: no test notices it as `(true?File.ReadAllText(sheet) :"no sheet: Hamlet closed while the piece was bein` |  |
| F203 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:500 | String mutation: no test reaches it as `""` |  |
| F204 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:526 | Statement mutation: no test notices it as `;` |  |
| F205 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:531 | Block removal mutation: no test notices it as `{}` |  |
| F206 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:542 | Linq method mutation (Append() to Prepend()): no test notices it as `before.Prepend` |  |
| F207 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:544 | Equality mutation: no test reaches it as `sorted.KeptWhole is null` |  |
| F208 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:576 | String mutation: no test notices it as `$""` |  |
| F209 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:578 | String mutation: no test notices it as `""` |  |
| F210 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:39 | Linq method mutation (Order() to OrderDescending()): no test notices it as `agreed.Select(l => l.Hz!.Value).OrderDescending` |  |
| F211 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:40 | Null coalescing mutation (remove left): no test notices it as `CwPitchMove.UnknownPitchHz` |  |
| F212 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:49 | Linq method mutation (Min() to Max()): no test notices it as `places.Max` |  |
| F213 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:64 | Arithmetic mutation: no test notices it as `toneHz + BesideHz` |  |
| F214 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:64 | Arithmetic mutation: no test notices it as `toneHz - BesideHz` |  |
| F215 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:67 | Arithmetic mutation: no test notices it as `0.4 / width` |  |
| F216 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:68 | Arithmetic mutation: no test notices it as `(width / 2) + Math.Clamp((width / 2) - NearestHz, 0, InsideHz)` |  |
| F217 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:68 | Arithmetic mutation: no test notices it as `(width / 2) + NearestHz` |  |
| F218 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:68 | Arithmetic mutation: no test notices it as `width * 2` |  |
| F219 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:72 | Equality mutation: no test notices it as `Math.Abs(hz - toneHz) > NearestHz` |  |
| F220 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:72 | Arithmetic mutation: no test notices it as `hz + toneHz` |  |
| F221 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:80 | Statement mutation: no test reaches it as `;` |  |
| F222 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:81 | Statement mutation: no test reaches it as `;` |  |
| F223 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:84 | Statement mutation: no test reaches it as `;` |  |
| F224 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:89 | Negate expression: no test reaches it as `!(_move.TryTake(out var moved))` |  |
| F225 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:91 | Statement mutation: no test reaches it as `;` |  |
| F226 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:92 | Statement mutation: no test reaches it as `;` |  |
| F227 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:99 | Statement mutation: no test reaches it as `;` |  |
| F228 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:100 | Statement mutation: no test reaches it as `;` |  |
| F229 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:101 | Statement mutation: no test reaches it as `;` |  |
| F230 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:102 | Statement mutation: no test reaches it as `;` |  |
| F231 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:103 | Statement mutation: no test reaches it as `;` |  |
| F232 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:110 | Statement mutation: no test reaches it as `;` |  |
| F233 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:112 | Statement mutation: no test reaches it as `;` |  |
| F234 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:115 | Negate expression: no test reaches it as `!(_waiting.TryPeek(out var next))` |  |
| F235 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:117 | Conditional (true) mutation: no test reaches it as `(true?false :_checks.Backed(next))` |  |
| F236 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:117 | Conditional (false) mutation: no test reaches it as `(false?false :_checks.Backed(next))` |  |
| F237 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:117 | Boolean mutation: no test reaches it as `true` |  |
| F238 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:119 | Equality mutation: no test reaches it as `backed is not null` |  |
| F239 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:121 | Statement mutation: no test reaches it as `;` |  |
| F240 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:125 | Statement mutation: no test reaches it as `;` |  |
| F241 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:125 | Conditional (true) mutation: no test reaches it as `(true?null :Said(next))` |  |
| F242 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:125 | Conditional (false) mutation: no test reaches it as `(false?null :Said(next))` |  |
| F243 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:125 | Logical mutation: no test reaches it as `next.IsSpace && backed.Value` |  |
| F244 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwDeepPrinter.cs:49 | Statement mutation: no test reaches it as `;` |  |
| F245 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwDeepPrinter.cs:50 | Statement mutation: no test reaches it as `;` |  |
| F246 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwDeepPrinter.cs:56 | Negate expression: no test reaches it as `!(_move.TryTake(out var moved))` |  |
| F247 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwDeepPrinter.cs:58 | Statement mutation: no test reaches it as `;` |  |
| F248 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwDeepPrinter.cs:59 | Statement mutation: no test reaches it as `;` |  |
| F249 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwDeepPrinter.cs:94 | Statement mutation: no test reaches it as `;` |  |
| F250 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwDeepPrinter.cs:95 | Statement mutation: no test reaches it as `;` |  |
| F251 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwDeepPrinter.cs:129 | Statement mutation: no test reaches it as `;` |  |
| F252 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwDeepPrinter.cs:137 | Logical mutation: no test reaches it as `!letter.IsSpace && _checks?.WillAnswer(letter) == true \|\| _heard - since < CwChe` |  |
| F253 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwDeepPrinter.cs:137 | Logical mutation: no test reaches it as `!letter.IsSpace \|\| _checks?.WillAnswer(letter) == true` |  |
| F254 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwDeepPrinter.cs:137 | LogicalNotExpression to un-LogicalNotExpression mutation: no test reaches it as `letter.IsSpace` |  |
| F255 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwDeepPrinter.cs:137 | Equality mutation: no test reaches it as `_checks?.WillAnswer(letter) != true` |  |
| F256 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwDeepPrinter.cs:137 | Boolean mutation: no test reaches it as `false` |  |
| F257 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwDeepPrinter.cs:137 | Equality mutation: no test reaches it as `_heard - since > CwCheckReadings.LongestWaitSeconds * _sampleRate` |  |
| F258 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwDeepPrinter.cs:137 | Equality mutation: no test reaches it as `_heard - since <= CwCheckReadings.LongestWaitSeconds * _sampleRate` |  |
| F259 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwDeepPrinter.cs:137 | Arithmetic mutation: no test reaches it as `_heard + since` |  |
| F260 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwDeepPrinter.cs:137 | Arithmetic mutation: no test reaches it as `CwCheckReadings.LongestWaitSeconds / _sampleRate` |  |
| F261 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwEnvelopeDetector.cs:1759 | Conditional (true) mutation: no test notices it as `(true?pitchHz :null)` |  |
| F262 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwEnvelopeDetector.cs:1759 | Conditional (false) mutation: no test notices it as `(false?pitchHz :null)` |  |
| F263 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwEnvelopeDetector.cs:1761 | Logical mutation: no test notices it as `low == _lowHz && high == _highHz && fromRig == _fromRig \|\| middle == _middleHz` |  |
| F264 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwEnvelopeDetector.cs:1761 | Logical mutation: no test notices it as `low == _lowHz && high == _highHz \|\| fromRig == _fromRig` |  |
| F265 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwEnvelopeDetector.cs:1761 | Logical mutation: no test notices it as `low == _lowHz \|\| high == _highHz` |  |
| F266 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwEnvelopeDetector.cs:1761 | Equality mutation: no test notices it as `low != _lowHz` |  |
| F267 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwEnvelopeDetector.cs:1761 | Equality mutation: no test notices it as `high != _highHz` |  |
| F268 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwEnvelopeDetector.cs:1761 | Equality mutation: no test notices it as `fromRig != _fromRig` |  |
| F269 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwEnvelopeDetector.cs:1761 | Equality mutation: no test notices it as `middle != _middleHz` |  |
| F270 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwEnvelopeDetector.cs:1820 | Null coalescing mutation (remove left): no test notices it as `new CwDeepPrinter(SampleRate, _samplesSeen / (double)SampleRate, pitchHz!.Value)` |  |
| F271 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwEnvelopeDetector.cs:1820 | Arithmetic mutation: no test notices it as `_samplesSeen * (double)SampleRate` |  |
| F272 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwEnvelopeDetector.cs:1822 | Statement mutation: no test notices it as `;` |  |
| F273 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwPitchMove.cs:75 | Statement mutation: no test notices it as `;` |  |
| F274 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwPitchMove.cs:82 | Equality mutation: no test notices it as `_turns[1].FromSeconds <= now - KeptSeconds` |  |
| F275 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwPitchMove.cs:135 | Statement mutation: no test notices it as `;` |  |
| F276 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:61 | Null coalescing mutation (remove left): no test notices it as `new KeepAwake()` |  |
| F277 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:64 | Null coalescing mutation (remove left): no test notices it as `new ParkDisk(parkedFolder)` |  |
| F278 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:93 | String mutation: no test reaches it as `""` |  |
| F279 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:110 | Conditional (true) mutation: no test notices it as `(true?sorting :$"recording stopped · {_stopped}" + (sorting.Length > 0 ? " · " +` |  |
| F280 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:110 | String mutation: no test reaches it as `$""` |  |
| F281 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:110 | Conditional (true) mutation: no test reaches it as `(true?" · " + sorting :string.Empty)` |  |
| F282 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:110 | Conditional (false) mutation: no test reaches it as `(false?" · " + sorting :string.Empty)` |  |
| F283 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:110 | Equality mutation: no test reaches it as `sorting.Length < 0` |  |
| F284 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:110 | Equality mutation: no test reaches it as `sorting.Length >= 0` |  |
| F285 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:110 | String mutation: no test reaches it as `""` |  |
| F286 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:110 | String mutation: no test reaches it as `"Stryker was here!"` |  |
| F287 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:113 | Conditional (true) mutation: no test notices it as `(true?string.Empty :" · this PC may still go to sleep")` |  |
| F288 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:113 | String mutation: no test reaches it as `""` |  |
| F289 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:114 | String mutation: no test reaches it as `""` |  |
| F290 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:120 | Conditional (false) mutation: no test notices it as `(false?TrainingWords :Silent ? ParkRecorder.NoSoundWords + ", trying again every` |  |
| F291 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:121 | Conditional (false) mutation: no test notices it as `(false?ParkRecorder.NoSoundWords + ", trying again every minute" :_recorder.Wait` |  |
| F292 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:121 | String mutation: no test reaches it as `""` |  |
| F293 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:124 | Equality mutation: no test notices it as `_clock().Ticks - Interlocked.Read(ref _heardAt) >= SilentAfter.Ticks` |  |
| F294 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:168 | Block removal mutation: no test reaches it as `{}` |  |
| F295 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:172 | Conditional (true) mutation: no test notices it as `(true?_recorder.Start() :TakenWords)` |  |
| F296 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:175 | Block removal mutation: no test reaches it as `{}` |  |
| F297 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:194 | Statement mutation: no test notices it as `;` |  |
| F298 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:195 | Statement mutation: no test notices it as `;` |  |
| F299 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:205 | SubtractAssignmentExpression to AddAssignmentExpression mutation: no test notices it as `_source.SamplesReady += OnSamples` |  |
| F300 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:209 | Conditional (false) mutation: no test notices it as `(false?null :source)` |  |
| F301 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:223 | Statement mutation: no test notices it as `;` |  |
| F302 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:227 | Boolean mutation: no test reaches it as `true` |  |
| F303 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:230 | Null coalescing mutation (left to right): no test notices it as `_hz?? now.Radio.FrequencyHz` |  |
| F304 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:230 | Null coalescing mutation (remove right): no test notices it as `now.Radio.FrequencyHz` |  |
| F305 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:236 | Boolean mutation: no test reaches it as `true` |  |
| F306 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:237 | Null coalescing mutation (remove left): no test reaches it as `ParkDisk.UnreadWords` |  |
| F307 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:238 | Statement mutation: no test reaches it as `;` |  |
| F308 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:239 | Statement mutation: no test reaches it as `;` |  |
| F309 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:239 | String mutation: no test reaches it as `$""` |  |
| F310 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:240 | Boolean mutation: no test reaches it as `true` |  |
| F311 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:243 | String mutation: no test reaches it as `""` |  |
| F312 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:245 | Logical mutation: no test notices it as `_training \|\| !Silent && _clock() - _tried < TryEvery` |  |
| F313 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:245 | Logical mutation: no test notices it as `_training && !Silent` |  |
| F314 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:245 | LogicalNotExpression to un-LogicalNotExpression mutation: no test notices it as `Silent` |  |
| F315 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:245 | Equality mutation: no test reaches it as `_clock() - _tried > TryEvery` |  |
| F316 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:245 | Equality mutation: no test reaches it as `_clock() - _tried <= TryEvery` |  |
| F317 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:247 | Boolean mutation: no test notices it as `true` |  |
| F318 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:251 | Statement mutation: no test reaches it as `;` |  |
| F319 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:251 | String mutation: no test reaches it as `""` |  |
| F320 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:253 | Boolean mutation: no test reaches it as `false` |  |
| F321 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:259 | Statement mutation: no test notices it as `;` |  |
| F322 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:261 | Negate expression: no test notices it as `!(_wanted)` |  |
| F323 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:263 | Statement mutation: no test notices it as `;` |  |
| F324 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:263 | String mutation: no test notices it as `""` |  |
| F325 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:266 | Statement mutation: no test notices it as `;` |  |
| F326 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:288 | String mutation: no test reaches it as `""` |  |
| F327 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:289 | String mutation: no test reaches it as `""` |  |
| F328 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:290 | String mutation: no test reaches it as `""` |  |
| F329 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:291 | String mutation: no test reaches it as `""` |  |
| F330 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:292 | String mutation: no test reaches it as `""` |  |
| F331 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:293 | String mutation: no test reaches it as `""` |  |
| F332 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:294 | String mutation: no test reaches it as `""` |  |
| F333 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:305 | Boolean mutation: no test reaches it as `false` |  |
| F334 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:315 | Boolean mutation: no test reaches it as `true` |  |
| F335 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:319 | Statement mutation: no test notices it as `;` |  |
