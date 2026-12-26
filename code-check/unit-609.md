# Outside tools: unit-609

Written by `tools/standard/code-check.py` (STD-DEC-035). Not edited by hand.

CHECKED: bfd22fe5e72e4d3f91dd112c0fee44cbfed10b78
BASE: 544fc7a7db82db69b3f113134f98c79e83522158
WHEN: 2026-12-25 23:22 -0500 on LabMachine, 18 min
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
OWED: Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs | 544fc7a7db82db69b3f113134f98c79e83522158 | bfd22fe5e72e4d3f91dd112c0fee44cbfed10b78
OWED: Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkFiles.cs | 544fc7a7db82db69b3f113134f98c79e83522158 | bfd22fe5e72e4d3f91dd112c0fee44cbfed10b78
OWED: Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs | 544fc7a7db82db69b3f113134f98c79e83522158 | bfd22fe5e72e4d3f91dd112c0fee44cbfed10b78
OWED: Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs | 544fc7a7db82db69b3f113134f98c79e83522158 | bfd22fe5e72e4d3f91dd112c0fee44cbfed10b78
OWED: Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs | 544fc7a7db82db69b3f113134f98c79e83522158 | bfd22fe5e72e4d3f91dd112c0fee44cbfed10b78
OWED: Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs | 544fc7a7db82db69b3f113134f98c79e83522158 | bfd22fe5e72e4d3f91dd112c0fee44cbfed10b78
OWED: Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs | 544fc7a7db82db69b3f113134f98c79e83522158 | bfd22fe5e72e4d3f91dd112c0fee44cbfed10b78
OWED: Stryker.NET | src/Hamlet.RadioEngine/Cw/CwDeepPrinter.cs | 544fc7a7db82db69b3f113134f98c79e83522158 | bfd22fe5e72e4d3f91dd112c0fee44cbfed10b78
OWED: Stryker.NET | src/Hamlet.RadioEngine/Cw/CwEnvelopeDetector.cs | 544fc7a7db82db69b3f113134f98c79e83522158 | bfd22fe5e72e4d3f91dd112c0fee44cbfed10b78
OWED: Stryker.NET | src/Hamlet.RadioEngine/Cw/CwPitchMove.cs | 544fc7a7db82db69b3f113134f98c79e83522158 | bfd22fe5e72e4d3f91dd112c0fee44cbfed10b78
OWED: Stryker.NET | src/Hamlet.RadioEngine/Cw/CwReaderInForce.cs | 544fc7a7db82db69b3f113134f98c79e83522158 | bfd22fe5e72e4d3f91dd112c0fee44cbfed10b78
OWED: Stryker.NET | src/Hamlet.RadioEngine/Cw/CwRules.cs | 544fc7a7db82db69b3f113134f98c79e83522158 | bfd22fe5e72e4d3f91dd112c0fee44cbfed10b78

| Tool | State | Result |
|---|---|---|
| Lizard | ran | 187 functions touched |
| Roslynator | ran | 25 files in 4 projects |
| AltCover | ran | 137 of 166 changed lines run by tests |
| Stryker.NET | owed | src/Hamlet.RadioEngine/Hamlet.RadioEngine.csproj: stopped: under 400 MB of memory left; 1 of 1 mutants on the changed lines caught in the rest |
| Cppcheck | n/a | no C or C++ changed |

| Finding | Tool | Where | What | Answer |
|---|---|---|---|---|
| F1 | Lizard | src/Hamlet.App/ViewModels/MainWindowViewModel.cs:0 | complexity 37, over 15, was 36: *global* | Kept: One optional phrase in the line that names the reader. Lizard cannot part this file's members and gives the whole file's count 27 times. Splitting the file is not this unit's. |
| F2 | Lizard | src/Hamlet.App/ViewModels/MainWindowViewModel.cs:0 | complexity 37, over 15, was 36: *global* | Kept: One optional phrase in the line that names the reader. Lizard cannot part this file's members and gives the whole file's count 27 times. Splitting the file is not this unit's. |
| F3 | Lizard | src/Hamlet.App/ViewModels/MainWindowViewModel.cs:0 | complexity 37, over 15, was 36: *global* | Kept: One optional phrase in the line that names the reader. Lizard cannot part this file's members and gives the whole file's count 27 times. Splitting the file is not this unit's. |
| F4 | Lizard | src/Hamlet.App/ViewModels/MainWindowViewModel.cs:0 | complexity 37, over 15, was 36: *global* | Kept: One optional phrase in the line that names the reader. Lizard cannot part this file's members and gives the whole file's count 27 times. Splitting the file is not this unit's. |
| F5 | Lizard | src/Hamlet.App/ViewModels/MainWindowViewModel.cs:0 | complexity 37, over 15, was 36: *global* | Kept: One optional phrase in the line that names the reader. Lizard cannot part this file's members and gives the whole file's count 27 times. Splitting the file is not this unit's. |
| F6 | Lizard | src/Hamlet.App/ViewModels/MainWindowViewModel.cs:0 | complexity 37, over 15, was 36: *global* | Kept: One optional phrase in the line that names the reader. Lizard cannot part this file's members and gives the whole file's count 27 times. Splitting the file is not this unit's. |
| F7 | Lizard | src/Hamlet.App/ViewModels/MainWindowViewModel.cs:0 | complexity 37, over 15, was 36: *global* | Kept: One optional phrase in the line that names the reader. Lizard cannot part this file's members and gives the whole file's count 27 times. Splitting the file is not this unit's. |
| F8 | Lizard | src/Hamlet.App/ViewModels/MainWindowViewModel.cs:0 | complexity 37, over 15, was 36: *global* | Kept: One optional phrase in the line that names the reader. Lizard cannot part this file's members and gives the whole file's count 27 times. Splitting the file is not this unit's. |
| F9 | Lizard | src/Hamlet.App/ViewModels/MainWindowViewModel.cs:0 | complexity 37, over 15, was 36: *global* | Kept: One optional phrase in the line that names the reader. Lizard cannot part this file's members and gives the whole file's count 27 times. Splitting the file is not this unit's. |
| F10 | Lizard | src/Hamlet.App/ViewModels/MainWindowViewModel.cs:0 | complexity 37, over 15, was 36: *global* | Kept: One optional phrase in the line that names the reader. Lizard cannot part this file's members and gives the whole file's count 27 times. Splitting the file is not this unit's. |
| F11 | Lizard | src/Hamlet.App/ViewModels/MainWindowViewModel.cs:0 | complexity 37, over 15, was 36: *global* | Kept: One optional phrase in the line that names the reader. Lizard cannot part this file's members and gives the whole file's count 27 times. Splitting the file is not this unit's. |
| F12 | Lizard | src/Hamlet.App/ViewModels/MainWindowViewModel.cs:0 | complexity 37, over 15, was 36: *global* | Kept: One optional phrase in the line that names the reader. Lizard cannot part this file's members and gives the whole file's count 27 times. Splitting the file is not this unit's. |
| F13 | Lizard | src/Hamlet.App/ViewModels/MainWindowViewModel.cs:0 | complexity 37, over 15, was 36: *global* | Kept: One optional phrase in the line that names the reader. Lizard cannot part this file's members and gives the whole file's count 27 times. Splitting the file is not this unit's. |
| F14 | Lizard | src/Hamlet.App/ViewModels/MainWindowViewModel.cs:0 | complexity 37, over 15, was 36: *global* | Kept: One optional phrase in the line that names the reader. Lizard cannot part this file's members and gives the whole file's count 27 times. Splitting the file is not this unit's. |
| F15 | Lizard | src/Hamlet.App/ViewModels/MainWindowViewModel.cs:0 | complexity 37, over 15, was 36: *global* | Kept: One optional phrase in the line that names the reader. Lizard cannot part this file's members and gives the whole file's count 27 times. Splitting the file is not this unit's. |
| F16 | Lizard | src/Hamlet.App/ViewModels/MainWindowViewModel.cs:0 | complexity 37, over 15, was 36: *global* | Kept: One optional phrase in the line that names the reader. Lizard cannot part this file's members and gives the whole file's count 27 times. Splitting the file is not this unit's. |
| F17 | Lizard | src/Hamlet.App/ViewModels/MainWindowViewModel.cs:0 | complexity 37, over 15, was 36: *global* | Kept: One optional phrase in the line that names the reader. Lizard cannot part this file's members and gives the whole file's count 27 times. Splitting the file is not this unit's. |
| F18 | Lizard | src/Hamlet.App/ViewModels/MainWindowViewModel.cs:0 | complexity 37, over 15, was 36: *global* | Kept: One optional phrase in the line that names the reader. Lizard cannot part this file's members and gives the whole file's count 27 times. Splitting the file is not this unit's. |
| F19 | Lizard | src/Hamlet.App/ViewModels/MainWindowViewModel.cs:0 | complexity 37, over 15, was 36: *global* | Kept: One optional phrase in the line that names the reader. Lizard cannot part this file's members and gives the whole file's count 27 times. Splitting the file is not this unit's. |
| F20 | Lizard | src/Hamlet.App/ViewModels/MainWindowViewModel.cs:0 | complexity 37, over 15, was 36: *global* | Kept: One optional phrase in the line that names the reader. Lizard cannot part this file's members and gives the whole file's count 27 times. Splitting the file is not this unit's. |
| F21 | Lizard | src/Hamlet.App/ViewModels/MainWindowViewModel.cs:0 | complexity 37, over 15, was 36: *global* | Kept: One optional phrase in the line that names the reader. Lizard cannot part this file's members and gives the whole file's count 27 times. Splitting the file is not this unit's. |
| F22 | Lizard | src/Hamlet.App/ViewModels/MainWindowViewModel.cs:0 | complexity 37, over 15, was 36: *global* | Kept: One optional phrase in the line that names the reader. Lizard cannot part this file's members and gives the whole file's count 27 times. Splitting the file is not this unit's. |
| F23 | Lizard | src/Hamlet.App/ViewModels/MainWindowViewModel.cs:0 | complexity 37, over 15, was 36: *global* | Kept: One optional phrase in the line that names the reader. Lizard cannot part this file's members and gives the whole file's count 27 times. Splitting the file is not this unit's. |
| F24 | Lizard | src/Hamlet.App/ViewModels/MainWindowViewModel.cs:0 | complexity 37, over 15, was 36: *global* | Kept: One optional phrase in the line that names the reader. Lizard cannot part this file's members and gives the whole file's count 27 times. Splitting the file is not this unit's. |
| F25 | Lizard | src/Hamlet.App/ViewModels/MainWindowViewModel.cs:0 | complexity 37, over 15, was 36: *global* | Kept: One optional phrase in the line that names the reader. Lizard cannot part this file's members and gives the whole file's count 27 times. Splitting the file is not this unit's. |
| F26 | Lizard | src/Hamlet.App/ViewModels/MainWindowViewModel.cs:0 | complexity 37, over 15, was 36: *global* | Kept: One optional phrase in the line that names the reader. Lizard cannot part this file's members and gives the whole file's count 27 times. Splitting the file is not this unit's. |
| F27 | Lizard | src/Hamlet.App/ViewModels/MainWindowViewModel.cs:0 | complexity 37, over 15, was 36: *global* | Kept: One optional phrase in the line that names the reader. Lizard cannot part this file's members and gives the whole file's count 27 times. Splitting the file is not this unit's. |
| F28 | Lizard | src/Hamlet.RadioEngine/Cw/CwDeepPrinter.cs:82 | complexity 17, over 15: CwDeepPrinter::Take( CwLearnedReader learned , double learnedOriginSeconds , bool final) | Kept: Run by TurningThePitchLosesNothing and TheDeepReaderTests, which read real sound and were left out of this run; they pass. Not telling it of a turned pitch, put in by hand in its caller, was caught. Take's branches are the order letters wait in. |
| F29 | Lizard | src/Hamlet.RadioEngine/Cw/CwEnvelopeDetector.cs:1738 | complexity 35, over 15, was 31: CwEnvelopeDetector::SetPassband( double ? pitchHz , double ? widthHz) | Kept: SetPassband chooses the reader and gained the move's switch and the turn: four branches on one decision, under one lock. Splitting it would hand half-changed state between methods. |
| F30 | Roslynator | tests/Hamlet.App.Tests/Cw/TheRecordNamesTheReaderTests.cs:33 | RCS1139 Add summary element to documentation comment | Kept: Style in tests: a remark where it asks for a summary, as this project's traces are written, and small arrays in traces that run once by hand. |
| F31 | Roslynator | tests/Hamlet.RadioEngine.Tests/Capture/HowStrongItWasTests.cs:118 | RCS1077 Optimize LINQ method call | Kept: Style in tests: a remark where it asks for a summary, as this project's traces are written, and small arrays in traces that run once by hand. |
| F32 | Roslynator | tests/Hamlet.RadioEngine.Tests/Cw/TheCheckReadingsTests.cs:533 | RCS1139 Add summary element to documentation comment | Kept: Style in tests: a remark where it asks for a summary, as this project's traces are written, and small arrays in traces that run once by hand. |
| F33 | Roslynator | tests/Hamlet.RadioEngine.Tests/Cw/TheDeepReaderTests.cs:182 | RCS1139 Add summary element to documentation comment | Kept: Style in tests: a remark where it asks for a summary, as this project's traces are written, and small arrays in traces that run once by hand. |
| F34 | Roslynator | tests/Hamlet.RadioEngine.Tests/Cw/TheSoundIsMovedTraces.cs:47 | RCS1268 Simplify numeric comparison | Kept: Style in tests: a remark where it asks for a summary, as this project's traces are written, and small arrays in traces that run once by hand. |
| F35 | Roslynator | tests/Hamlet.RadioEngine.Tests/Cw/TheSoundIsMovedTraces.cs:70 | RCS1139 Add summary element to documentation comment | Kept: Style in tests: a remark where it asks for a summary, as this project's traces are written, and small arrays in traces that run once by hand. |
| F36 | Roslynator | tests/Hamlet.RadioEngine.Tests/Cw/TheSoundIsMovedTraces.cs:83 | CA1861 Avoid constant arrays as arguments | Kept: Style in tests: a remark where it asks for a summary, as this project's traces are written, and small arrays in traces that run once by hand. |
| F37 | Roslynator | tests/Hamlet.RadioEngine.Tests/Cw/TheSoundIsMovedTraces.cs:99 | CA1861 Avoid constant arrays as arguments | Kept: Style in tests: a remark where it asks for a summary, as this project's traces are written, and small arrays in traces that run once by hand. |
| F38 | Roslynator | tests/Hamlet.RadioEngine.Tests/Cw/TheSoundIsMovedTraces.cs:103 | RCS1139 Add summary element to documentation comment | Kept: Style in tests: a remark where it asks for a summary, as this project's traces are written, and small arrays in traces that run once by hand. |
| F39 | Roslynator | tests/Hamlet.RadioEngine.Tests/Cw/TheSoundIsMovedTraces.cs:141 | RCS1139 Add summary element to documentation comment | Kept: Style in tests: a remark where it asks for a summary, as this project's traces are written, and small arrays in traces that run once by hand. |
| F40 | Roslynator | tests/Hamlet.RadioEngine.Tests/Cw/TheSoundIsMovedTraces.cs:163 | RCS1139 Add summary element to documentation comment | Kept: Style in tests: a remark where it asks for a summary, as this project's traces are written, and small arrays in traces that run once by hand. |
| F41 | Roslynator | tests/Hamlet.RadioEngine.Tests/Cw/TheSoundIsMovedTraces.cs:181 | RCS1139 Add summary element to documentation comment | Kept: Style in tests: a remark where it asks for a summary, as this project's traces are written, and small arrays in traces that run once by hand. |
| F42 | Roslynator | tests/Hamlet.RadioEngine.Tests/Cw/TheSoundIsMovedTraces.cs:199 | RCS1139 Add summary element to documentation comment | Kept: Style in tests: a remark where it asks for a summary, as this project's traces are written, and small arrays in traces that run once by hand. |
| F43 | Roslynator | tests/Hamlet.RadioEngine.Tests/Cw/TheSoundIsMovedTraces.cs:221 | RCS1139 Add summary element to documentation comment | Kept: Style in tests: a remark where it asks for a summary, as this project's traces are written, and small arrays in traces that run once by hand. |
| F44 | Roslynator | tests/Hamlet.RadioEngine.Tests/Cw/TheSoundIsMovedTraces.cs:257 | RCS1139 Add summary element to documentation comment | Kept: Style in tests: a remark where it asks for a summary, as this project's traces are written, and small arrays in traces that run once by hand. |
| F45 | AltCover | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:325 | no test runs lines 325 to 328 | Kept: Run by ParkAndRecordIsOnePressTests, left out of this run because its windows are slow; it passed in the app line. |
| F46 | AltCover | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:80 | no test runs lines 80 to 81 | Kept: Run by TheSortersReaderIsMovedToo and TheBackedReaderReadsTests, which read real sound and were left out of this run. They pass, and a fault put in Turn by hand was caught. |
| F47 | AltCover | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:88 | no test runs lines 88 to 94 | Kept: Run by TheSortersReaderIsMovedToo and TheBackedReaderReadsTests, which read real sound and were left out of this run. They pass, and a fault put in Turn by hand was caught. |
| F48 | AltCover | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:99 | no test runs lines 99 to 100 | Kept: Run by TheSortersReaderIsMovedToo and TheBackedReaderReadsTests, which read real sound and were left out of this run. They pass, and a fault put in Turn by hand was caught. |
| F49 | AltCover | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:125 | no test runs this line | Kept: Run by TheSortersReaderIsMovedToo and TheBackedReaderReadsTests, which read real sound and were left out of this run. They pass, and a fault put in Turn by hand was caught. |
| F50 | AltCover | src/Hamlet.RadioEngine/Cw/CwDeepPrinter.cs:49 | no test runs lines 49 to 50 | Kept: Run by TurningThePitchLosesNothing and TheDeepReaderTests, which read real sound and were left out of this run; they pass. Not telling it of a turned pitch, put in by hand in its caller, was caught. Take's branches are the order letters wait in. |
| F51 | AltCover | src/Hamlet.RadioEngine/Cw/CwDeepPrinter.cs:55 | no test runs lines 55 to 61 | Kept: Run by TurningThePitchLosesNothing and TheDeepReaderTests, which read real sound and were left out of this run; they pass. Not telling it of a turned pitch, put in by hand in its caller, was caught. Take's branches are the order letters wait in. |
| F52 | AltCover | src/Hamlet.RadioEngine/Cw/CwDeepPrinter.cs:94 | no test runs lines 94 to 95 | Kept: Run by TurningThePitchLosesNothing and TheDeepReaderTests, which read real sound and were left out of this run; they pass. Not telling it of a turned pitch, put in by hand in its caller, was caught. Take's branches are the order letters wait in. |
| F53 | AltCover | src/Hamlet.RadioEngine/Cw/CwDeepPrinter.cs:129 | no test runs this line | Kept: Run by TurningThePitchLosesNothing and TheDeepReaderTests, which read real sound and were left out of this run; they pass. Not telling it of a turned pitch, put in by hand in its caller, was caught. Take's branches are the order letters wait in. |
| F54 | AltCover | src/Hamlet.RadioEngine/Cw/CwDeepPrinter.cs:137 | no test runs this line | Kept: Run by TurningThePitchLosesNothing and TheDeepReaderTests, which read real sound and were left out of this run; they pass. Not telling it of a turned pitch, put in by hand in its caller, was caught. Take's branches are the order letters wait in. |
