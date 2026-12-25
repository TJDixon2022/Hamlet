# Outside tools: unit-608

Written by `tools/standard/code-check.py` (STD-DEC-035). Not edited by hand.

CHECKED: eb3fb59cc47a6bf9058b017df0d7ebb43d0a2b24
BASE: 9c7d91ab45a3a2b5a7a32582c79edc5f598ab663
WHEN: 2026-12-25 00:58 -0500 on LabMachine, 39 min
FILTER: only the tests matching (FullyQualifiedName~Capture.TheSortersRulesTests|FullyQualifiedName~Capture.TheParkedSoundIsAllThereTests|FullyQualifiedName~Capture.WhatWasCaughtOvernightTests|FullyQualifiedName~Capture.WhatIsDeletedLeavesATraceTests|FullyQualifiedName~Capture.OnePressOnAndOnePressOffTests|FullyQualifiedName~Capture.WhatACrashLeavesIsSortedTests|FullyQualifiedName~Capture.TheNightReachesTheLibraryTests|FullyQualifiedName~Capture.TheLibraryIsAskedWithoutALoginTests|FullyQualifiedName~Capture.TheDraftIsADraftTests|FullyQualifiedName~Capture.TheIndexKeepsOperatorsApartTests|FullyQualifiedName~Capture.HowStrongItWasTests|FullyQualifiedName~Capture.ANightInOneLineTests|FullyQualifiedName~Cw.TheCheckReadingsTests|FullyQualifiedName~TheLibraryInTheListTests|FullyQualifiedName~TheMorningListTests)&FullyQualifiedName!~WhatACrashLeftIsSortedNextTime&FullyQualifiedName!~APieceThatCannotBeReadIsKeptWhole&FullyQualifiedName!~ThePcIsHeldWhileItIsOn&FullyQualifiedName!~OneHamletAtATime&FullyQualifiedName!~SortingAPieceAgain&FullyQualifiedName!~TheSpeedIsNear&FullyQualifiedName!~NothingToRecoverAndStartingTwice&FullyQualifiedName!~AtALimitItStopsAndSaysSo&FullyQualifiedName!~TheSorterKeepsIt&FullyQualifiedName!~TheSorterWritesIt&FullyQualifiedName!~WhatEachReadingSaid&FullyQualifiedName!~ReadingsThatFellBehind&FullyQualifiedName!~OnlyTheDimmingChanges&FullyQualifiedName!~InTheBackgroundTheyAnswer&FullyQualifiedName!~TheCountsAreWhatPrinted&FullyQualifiedName!~ReadingsThatFallBehind&FullyQualifiedName!~ACallAtAnyPitch&FullyQualifiedName!~ReadingsThatFailHold&FullyQualifiedName!~ALetterTheNewStartCut&FullyQualifiedName!~AProsignIsBacked&FullyQualifiedName!~APieceWaitsForTheLiveReading&FullyQualifiedName!~TheLineSaysWhatIsMeasured&FullyQualifiedName!~WhatWasBeingWritten&FullyQualifiedName!~NoiseIsDeletedAndAnHourly&FullyQualifiedName!~NothingOutsideTheParkedFolderIsDeleted&FullyQualifiedName!~ASoundCardThatWentAway&FullyQualifiedName!~ASpunDialIsNot&FullyQualifiedName!~ADiaryThatCannot&FullyQualifiedName!~TheTrainingRadioIsNotRecorded&FullyQualifiedName!~ItGrowsWithTheLibrary&FullyQualifiedName!~TheLibraryHasALineASession&FullyQualifiedName!~ADayHasALimit&FullyQualifiedName!~AnothersPushIsNot&FullyQualifiedName!~AServerThatIsNotThere&FullyQualifiedName!~AnAddressTakenBack&FullyQualifiedName!~WhatHeDeletedIsNeverSent&FullyQualifiedName!~TheLibraryIsNotFetched&FullyQualifiedName!~WhatCannotGoStays&FullyQualifiedName!~AStretchAcrossPieces&FullyQualifiedName!~ASessionGoesOnce&FullyQualifiedName!~GitIsNotLetIn&FullyQualifiedName!~EveryCallHasALimit&FullyQualifiedName!~NothingIsSentTwice&FullyQualifiedName!~WithTheNetworkGoneItWaits&FullyQualifiedName!~HowStrongItWasTests&FullyQualifiedName!~OneQuietStretchAnHour
FILE: src/Hamlet.App/Settings/AppSettings.cs
FILE: src/Hamlet.App/Telemetry/AppEvents.cs
FILE: src/Hamlet.App/ViewModels/CaughtViewModel.cs
FILE: src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs
FILE: src/Hamlet.App/Views/CaughtWindow.axaml
FILE: src/Hamlet.App/Views/CaughtWindow.axaml.cs
FILE: src/Hamlet.RadioEngine/Capture/LibraryGate.cs
FILE: src/Hamlet.RadioEngine/Capture/LibraryGit.cs
FILE: src/Hamlet.RadioEngine/Capture/ParkAgreement.cs
FILE: src/Hamlet.RadioEngine/Capture/ParkCatches.cs
FILE: src/Hamlet.RadioEngine/Capture/ParkDraft.cs
FILE: src/Hamlet.RadioEngine/Capture/ParkFiles.cs
FILE: src/Hamlet.RadioEngine/Capture/ParkIndex.cs
FILE: src/Hamlet.RadioEngine/Capture/ParkLibrary.cs
FILE: src/Hamlet.RadioEngine/Capture/ParkSorter.cs
FILE: src/Hamlet.RadioEngine/Capture/ParkStation.cs
FILE: src/Hamlet.RadioEngine/Capture/ParkStrength.cs
FILE: src/Hamlet.RadioEngine/Cw/CwBackedReader.cs
FILE: src/Hamlet.RadioEngine/Cw/CwCheckReadings.cs
FILE: tests/Hamlet.App.Tests/Telemetry/CallsignPrivacyTests.cs
FILE: tests/Hamlet.App.Tests/Views/HowMuchTheApplicationSaysTests.cs
FILE: tests/Hamlet.App.Tests/Views/TheLibraryInTheListTests.cs
FILE: tests/Hamlet.App.Tests/Views/TheMorningListTests.cs
FILE: tests/Hamlet.RadioEngine.Tests/Capture/ANightInOneLineTests.cs
FILE: tests/Hamlet.RadioEngine.Tests/Capture/HowStrongItWasTests.cs
FILE: tests/Hamlet.RadioEngine.Tests/Capture/LibraryFolder.cs
FILE: tests/Hamlet.RadioEngine.Tests/Capture/OneNightInTheLibraryTrace.cs
FILE: tests/Hamlet.RadioEngine.Tests/Capture/TheDraftIsADraftTests.cs
FILE: tests/Hamlet.RadioEngine.Tests/Capture/TheIndexKeepsOperatorsApartTests.cs
FILE: tests/Hamlet.RadioEngine.Tests/Capture/TheLibraryIsAskedWithoutALoginTests.cs
FILE: tests/Hamlet.RadioEngine.Tests/Capture/TheNightReachesTheLibraryTests.cs
FILE: tests/Hamlet.RadioEngine.Tests/Capture/TheParkedSoundIsAllThereTests.cs
FILE: tests/Hamlet.RadioEngine.Tests/Capture/TheSortersRulesTests.cs
FILE: tests/Hamlet.RadioEngine.Tests/Capture/WhatACrashLeavesIsSortedTests.cs
FILE: tests/Hamlet.RadioEngine.Tests/Capture/WhatWasCaughtOvernightTests.cs
FILE: tests/Hamlet.RadioEngine.Tests/Cw/TheCheckReadingsTests.cs
NOT READ BY ANY OF THE FIVE: .axaml
PAID: Stryker.NET | src/Hamlet.RadioEngine/Capture/LibraryGate.cs | 9c7d91ab45a3a2b5a7a32582c79edc5f598ab663 | 8c1d7cb7602a46f2bffbc530f539c9456ddc8d15
PAID: Stryker.NET | src/Hamlet.RadioEngine/Capture/LibraryGit.cs | 9c7d91ab45a3a2b5a7a32582c79edc5f598ab663 | 8c1d7cb7602a46f2bffbc530f539c9456ddc8d15
PAID: Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkAgreement.cs | 9c7d91ab45a3a2b5a7a32582c79edc5f598ab663 | 8c1d7cb7602a46f2bffbc530f539c9456ddc8d15
PAID: Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs | 562bae0bdb9a652226931c93e1670d094508d886 | d41b8f169f7a23d6336c22e9a515da9e7eeb3347
PAID: Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs | 9c7d91ab45a3a2b5a7a32582c79edc5f598ab663 | 8c1d7cb7602a46f2bffbc530f539c9456ddc8d15
PAID: Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkDraft.cs | 9c7d91ab45a3a2b5a7a32582c79edc5f598ab663 | 8c1d7cb7602a46f2bffbc530f539c9456ddc8d15
PAID: Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkFiles.cs | 562bae0bdb9a652226931c93e1670d094508d886 | d41b8f169f7a23d6336c22e9a515da9e7eeb3347
PAID: Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkFiles.cs | 9c7d91ab45a3a2b5a7a32582c79edc5f598ab663 | 8c1d7cb7602a46f2bffbc530f539c9456ddc8d15
PAID: Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkIndex.cs | 9c7d91ab45a3a2b5a7a32582c79edc5f598ab663 | 8c1d7cb7602a46f2bffbc530f539c9456ddc8d15
PAID: Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs | 9c7d91ab45a3a2b5a7a32582c79edc5f598ab663 | 8c1d7cb7602a46f2bffbc530f539c9456ddc8d15
PAID: Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs | 562bae0bdb9a652226931c93e1670d094508d886 | d41b8f169f7a23d6336c22e9a515da9e7eeb3347
PAID: Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs | 9c7d91ab45a3a2b5a7a32582c79edc5f598ab663 | 8c1d7cb7602a46f2bffbc530f539c9456ddc8d15
PAID: Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs | 562bae0bdb9a652226931c93e1670d094508d886 | d41b8f169f7a23d6336c22e9a515da9e7eeb3347
PAID: Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs | 9c7d91ab45a3a2b5a7a32582c79edc5f598ab663 | 8c1d7cb7602a46f2bffbc530f539c9456ddc8d15
PAID: Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs | 9c7d91ab45a3a2b5a7a32582c79edc5f598ab663 | 8c1d7cb7602a46f2bffbc530f539c9456ddc8d15
PAID: Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs | 562bae0bdb9a652226931c93e1670d094508d886 | d41b8f169f7a23d6336c22e9a515da9e7eeb3347
PAID: Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs | 9c7d91ab45a3a2b5a7a32582c79edc5f598ab663 | 8c1d7cb7602a46f2bffbc530f539c9456ddc8d15
PAID: Stryker.NET | src/Hamlet.RadioEngine/Cw/CwCheckReadings.cs | 9c7d91ab45a3a2b5a7a32582c79edc5f598ab663 | 8c1d7cb7602a46f2bffbc530f539c9456ddc8d15

| Tool | State | Result |
|---|---|---|
| Lizard | ran | 275 functions touched |
| Roslynator | ran | 35 files in 4 projects |
| AltCover | ran | 842 of 975 changed lines run by tests |
| Stryker.NET | ran | 924 of 1547 mutants on the changed lines caught |
| Cppcheck | n/a | no C or C++ changed |

| Finding | Tool | Where | What | Answer |
|---|---|---|---|---|
| F1 | AltCover | src/Hamlet.RadioEngine/Capture/LibraryGate.cs:58 | no test runs lines 58 to 60 |  |
| F2 | AltCover | src/Hamlet.RadioEngine/Capture/LibraryGit.cs:38 | no test runs lines 38 to 40 |  |
| F3 | AltCover | src/Hamlet.RadioEngine/Capture/LibraryGit.cs:82 | no test runs lines 82 to 85 |  |
| F4 | AltCover | src/Hamlet.RadioEngine/Capture/LibraryGit.cs:87 | no test runs this line |  |
| F5 | AltCover | src/Hamlet.RadioEngine/Capture/LibraryGit.cs:140 | no test runs this line |  |
| F6 | AltCover | src/Hamlet.RadioEngine/Capture/LibraryGit.cs:142 | no test runs lines 142 to 147 |  |
| F7 | AltCover | src/Hamlet.RadioEngine/Capture/LibraryGit.cs:149 | no test runs lines 149 to 150 |  |
| F8 | AltCover | src/Hamlet.RadioEngine/Capture/ParkFiles.cs:208 | no test runs lines 208 to 210 |  |
| F9 | AltCover | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:159 | no test runs lines 159 to 160 |  |
| F10 | AltCover | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:222 | no test runs lines 222 to 223 |  |
| F11 | AltCover | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:225 | no test runs this line |  |
| F12 | AltCover | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:267 | no test runs lines 267 to 268 |  |
| F13 | AltCover | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:270 | no test runs this line |  |
| F14 | AltCover | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:321 | no test runs lines 321 to 323 |  |
| F15 | AltCover | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:343 | no test runs lines 343 to 344 |  |
| F16 | AltCover | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:471 | no test runs lines 471 to 472 |  |
| F17 | AltCover | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:480 | no test runs lines 480 to 481 |  |
| F18 | AltCover | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:508 | no test runs lines 508 to 511 |  |
| F19 | AltCover | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:528 | no test runs lines 528 to 529 |  |
| F20 | AltCover | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:547 | no test runs lines 547 to 548 |  |
| F21 | AltCover | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:562 | no test runs lines 562 to 563 |  |
| F22 | AltCover | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:591 | no test runs lines 591 to 593 |  |
| F23 | AltCover | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:623 | no test runs lines 623 to 624 |  |
| F24 | AltCover | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:655 | no test runs lines 655 to 656 |  |
| F25 | AltCover | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:658 | no test runs this line |  |
| F26 | AltCover | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:722 | no test runs lines 722 to 723 |  |
| F27 | AltCover | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:731 | no test runs this line |  |
| F28 | AltCover | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:733 | no test runs lines 733 to 735 |  |
| F29 | AltCover | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:738 | no test runs lines 738 to 739 |  |
| F30 | AltCover | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:741 | no test runs lines 741 to 743 |  |
| F31 | AltCover | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:746 | no test runs this line |  |
| F32 | AltCover | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:748 | no test runs lines 748 to 750 |  |
| F33 | AltCover | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:752 | no test runs lines 752 to 753 |  |
| F34 | AltCover | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:755 | no test runs this line |  |
| F35 | AltCover | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:773 | no test runs lines 773 to 774 |  |
| F36 | AltCover | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:788 | no test runs lines 788 to 789 |  |
| F37 | AltCover | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:797 | no test runs lines 797 to 798 |  |
| F38 | AltCover | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:805 | no test runs lines 805 to 806 |  |
| F39 | AltCover | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:478 | no test runs this line |  |
| F40 | AltCover | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:30 | no test runs lines 30 to 31 |  |
| F41 | AltCover | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:46 | no test runs lines 46 to 48 |  |
| F42 | AltCover | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:45 | no test runs lines 45 to 46 |  |
| F43 | AltCover | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:49 | no test runs this line |  |
| F44 | AltCover | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:52 | no test runs this line |  |
| F45 | AltCover | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:80 | no test runs this line |  |
| F46 | AltCover | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:82 | no test runs this line |  |
| F47 | AltCover | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:84 | no test runs this line |  |
| F48 | AltCover | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:95 | no test runs lines 95 to 96 |  |
| F49 | AltCover | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:101 | no test runs lines 101 to 103 |  |
| F50 | AltCover | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:105 | no test runs lines 105 to 106 |  |
| F51 | AltCover | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:110 | no test runs lines 110 to 111 |  |
| F52 | AltCover | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:113 | no test runs lines 113 to 115 |  |
| F53 | AltCover | src/Hamlet.RadioEngine/Cw/CwCheckReadings.cs:7 | no test runs this line |  |
| F54 | AltCover | src/Hamlet.RadioEngine/Cw/CwCheckReadings.cs:180 | no test runs lines 180 to 183 |  |
| F55 | AltCover | src/Hamlet.RadioEngine/Cw/CwCheckReadings.cs:185 | no test runs this line |  |
| F56 | AltCover | src/Hamlet.RadioEngine/Cw/CwCheckReadings.cs:192 | no test runs lines 192 to 200 |  |
| F57 | AltCover | src/Hamlet.RadioEngine/Cw/CwCheckReadings.cs:202 | no test runs this line |  |
| F58 | AltCover | src/Hamlet.RadioEngine/Cw/CwCheckReadings.cs:204 | no test runs this line |  |
| F59 | AltCover | src/Hamlet.RadioEngine/Cw/CwCheckReadings.cs:306 | no test runs this line |  |
| F60 | AltCover | src/Hamlet.RadioEngine/Cw/CwCheckReadings.cs:312 | no test runs lines 312 to 313 |  |
| F61 | AltCover | src/Hamlet.RadioEngine/Cw/CwCheckReadings.cs:315 | no test runs lines 315 to 318 |  |
| F62 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:124 | Null coalescing mutation (remove left): no test notices it as `string.Empty` |  |
| F63 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:124 | String mutation: no test notices it as `"Stryker was here!"` |  |
| F64 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:125 | Null coalescing mutation (remove left): no test notices it as `ParkLibrary.OffWords` |  |
| F65 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:132 | AddAssignmentExpression to SubtractAssignmentExpression mutation: no test reaches it as `library.Sending.Changed -= OnSendingChanged` |  |
| F66 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:137 | AddAssignmentExpression to SubtractAssignmentExpression mutation: no test reaches it as `row.PropertyChanged -= (_, e) => { if (e.PropertyName == nameof(CaughtRow.IsDele` |  |
| F67 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:139 | Equality mutation: no test reaches it as `e.PropertyName != nameof(CaughtRow.IsDeleted)` |  |
| F68 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:141 | Statement mutation: no test reaches it as `;` |  |
| F69 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:160 | Statement mutation: no test notices it as `;` |  |
| F70 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:164 | SubtractAssignmentExpression to AddAssignmentExpression mutation: no test reaches it as `_library.Sending.Changed += OnSendingChanged` |  |
| F71 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:173 | Logical mutation: no test notices it as `_library is null && LibraryAddress.Trim() == _kept` |  |
| F72 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:173 | Equality mutation: no test notices it as `_library is not null` |  |
| F73 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:173 | Equality mutation: no test reaches it as `LibraryAddress.Trim() != _kept` |  |
| F74 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:179 | Statement mutation: no test reaches it as `;` |  |
| F75 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:186 | Equality mutation: no test reaches it as `Math.Abs(newValue.Length - (oldValue?.Length ?? 0)) < 1` |  |
| F76 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:186 | Equality mutation: no test reaches it as `Math.Abs(newValue.Length - (oldValue?.Length ?? 0)) >= 1` |  |
| F77 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:186 | Negate expression: no test reaches it as `!(Math.Abs(newValue.Length - (oldValue?.Length ?? 0)) > 1)` |  |
| F78 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:186 | Arithmetic mutation: no test reaches it as `newValue.Length + (oldValue?.Length ?? 0)` |  |
| F79 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:186 | Null coalescing mutation (remove left): no test reaches it as `0` |  |
| F80 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:188 | Statement mutation: no test reaches it as `;` |  |
| F81 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:196 | LogicalNotExpression to un-LogicalNotExpression mutation: no test notices it as `gone` |  |
| F82 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:198 | Statement mutation: no test reaches it as `;` |  |
| F83 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:77 | CoalesceAssignmentExpression to SimpleAssignmentExpression mutation: no test reaches it as `_park = OpenStation()` |  |
| F84 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:81 | LogicalNotExpression to un-LogicalNotExpression mutation: no test reaches it as `_liveIsBehind` |  |
| F85 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:83 | AddAssignmentExpression to SubtractAssignmentExpression mutation: no test reaches it as `park.Library.Changed -= () => AppEvents.CwLibrary(_telemetry, park.Library.State` |  |
| F86 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:131 | Equality mutation: no test reaches it as `_settings.LibraryAddress.Length < 0` |  |
| F87 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:131 | Equality mutation: no test reaches it as `_settings.LibraryAddress.Length >= 0` |  |
| F88 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:131 | Negate expression: no test reaches it as `!(_settings.LibraryAddress.Length > 0)` |  |
| F89 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:133 | Statement mutation: no test reaches it as `;` |  |
| F90 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:285 | Boolean mutation: no test reaches it as `false` |  |
| F91 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:309 | Conditional (true) mutation: no test reaches it as `(true?address.Trim() :string.Empty)` |  |
| F92 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:309 | Conditional (false) mutation: no test reaches it as `(false?address.Trim() :string.Empty)` |  |
| F93 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:309 | String mutation: no test reaches it as `"Stryker was here!"` |  |
| F94 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:310 | Statement mutation: no test reaches it as `;` |  |
| F95 | Stryker.NET | src/Hamlet.App/Views/CaughtWindow.axaml.cs:20 | Equality mutation: no test reaches it as `e.Key != Key.Enter` |  |
| F96 | Stryker.NET | src/Hamlet.App/Views/CaughtWindow.axaml.cs:22 | Statement mutation: no test reaches it as `;` |  |
| F97 | Stryker.NET | src/Hamlet.RadioEngine/Capture/LibraryGate.cs:29 | Statement mutation: no test notices it as `;` |  |
| F98 | Stryker.NET | src/Hamlet.RadioEngine/Capture/LibraryGate.cs:46 | Object initializer mutation: no test notices it as `new SocketsHttpHandler {}` |  |
| F99 | Stryker.NET | src/Hamlet.RadioEngine/Capture/LibraryGate.cs:46 | Boolean mutation: no test notices it as `true` |  |
| F100 | Stryker.NET | src/Hamlet.RadioEngine/Capture/LibraryGate.cs:47 | Object initializer mutation: no test notices it as `new HttpClient(handler) {}` |  |
| F101 | Stryker.NET | src/Hamlet.RadioEngine/Capture/LibraryGate.cs:48 | String mutation: no test notices it as `""` |  |
| F102 | Stryker.NET | src/Hamlet.RadioEngine/Capture/LibraryGate.cs:50 | Statement mutation: no test notices it as `;` |  |
| F103 | Stryker.NET | src/Hamlet.RadioEngine/Capture/LibraryGate.cs:58 | Logical mutation: no test reaches it as `error is HttpRequestException or TaskCanceledException \|\| !closing.IsCancellatio` |  |
| F104 | Stryker.NET | src/Hamlet.RadioEngine/Capture/LibraryGate.cs:58 | Equality mutation: no test reaches it as `error is not HttpRequestException or TaskCanceledException` |  |
| F105 | Stryker.NET | src/Hamlet.RadioEngine/Capture/LibraryGate.cs:58 | LogicalNotExpression to un-LogicalNotExpression mutation: no test reaches it as `closing.IsCancellationRequested` |  |
| F106 | Stryker.NET | src/Hamlet.RadioEngine/Capture/LibraryGate.cs:59 | Block removal mutation: no test reaches it as `{}` |  |
| F107 | Stryker.NET | src/Hamlet.RadioEngine/Capture/LibraryGit.cs:39 | String mutation: no test notices it as `""` |  |
| F108 | Stryker.NET | src/Hamlet.RadioEngine/Capture/LibraryGit.cs:39 | String mutation: no test notices it as `""` |  |
| F109 | Stryker.NET | src/Hamlet.RadioEngine/Capture/LibraryGit.cs:39 | String mutation: no test notices it as `""` |  |
| F110 | Stryker.NET | src/Hamlet.RadioEngine/Capture/LibraryGit.cs:39 | String mutation: no test notices it as `""` |  |
| F111 | Stryker.NET | src/Hamlet.RadioEngine/Capture/LibraryGit.cs:39 | String mutation: no test notices it as `""` |  |
| F112 | Stryker.NET | src/Hamlet.RadioEngine/Capture/LibraryGit.cs:40 | String mutation: no test notices it as `""` |  |
| F113 | Stryker.NET | src/Hamlet.RadioEngine/Capture/LibraryGit.cs:40 | String mutation: no test notices it as `""` |  |
| F114 | Stryker.NET | src/Hamlet.RadioEngine/Capture/LibraryGit.cs:40 | String mutation: no test notices it as `""` |  |
| F115 | Stryker.NET | src/Hamlet.RadioEngine/Capture/LibraryGit.cs:40 | String mutation: no test notices it as `""` |  |
| F116 | Stryker.NET | src/Hamlet.RadioEngine/Capture/LibraryGit.cs:40 | String mutation: no test notices it as `""` |  |
| F117 | Stryker.NET | src/Hamlet.RadioEngine/Capture/LibraryGit.cs:50 | Statement mutation: no test notices it as `;` |  |
| F118 | Stryker.NET | src/Hamlet.RadioEngine/Capture/LibraryGit.cs:60 | String mutation: no test notices it as `"Stryker was here!"` |  |
| F119 | Stryker.NET | src/Hamlet.RadioEngine/Capture/LibraryGit.cs:65 | Statement mutation: no test notices it as `;` |  |
| F120 | Stryker.NET | src/Hamlet.RadioEngine/Capture/LibraryGit.cs:72 | String mutation: no test notices it as `"Stryker was here!"` |  |
| F121 | Stryker.NET | src/Hamlet.RadioEngine/Capture/LibraryGit.cs:74 | Statement mutation: no test notices it as `;` |  |
| F122 | Stryker.NET | src/Hamlet.RadioEngine/Capture/LibraryGit.cs:79 | Conditional (true) mutation: no test notices it as `(true?new LibrarySaid(LibraryFault.None, said) :new LibrarySaid(NotLetInWords.An` |  |
| F123 | Stryker.NET | src/Hamlet.RadioEngine/Capture/LibraryGit.cs:80 | Conditional (true) mutation: no test reaches it as `(true?LibraryFault.NotLetIn :LibraryFault.NoAnswer)` |  |
| F124 | Stryker.NET | src/Hamlet.RadioEngine/Capture/LibraryGit.cs:80 | Conditional (false) mutation: no test reaches it as `(false?LibraryFault.NotLetIn :LibraryFault.NoAnswer)` |  |
| F125 | Stryker.NET | src/Hamlet.RadioEngine/Capture/LibraryGit.cs:80 | Linq method mutation (Any() to All()): no test reaches it as `NotLetInWords.All` |  |
| F126 | Stryker.NET | src/Hamlet.RadioEngine/Capture/LibraryGit.cs:82 | Equality mutation: no test reaches it as `error is not OperationCanceledException or IOException` |  |
| F127 | Stryker.NET | src/Hamlet.RadioEngine/Capture/LibraryGit.cs:84 | Statement mutation: no test reaches it as `;` |  |
| F128 | Stryker.NET | src/Hamlet.RadioEngine/Capture/LibraryGit.cs:85 | Statement mutation: no test reaches it as `;` |  |
| F129 | Stryker.NET | src/Hamlet.RadioEngine/Capture/LibraryGit.cs:87 | String mutation: no test reaches it as `"Stryker was here!"` |  |
| F130 | Stryker.NET | src/Hamlet.RadioEngine/Capture/LibraryGit.cs:118 | String mutation: no test notices it as `""` |  |
| F131 | Stryker.NET | src/Hamlet.RadioEngine/Capture/LibraryGit.cs:118 | String mutation: no test notices it as `""` |  |
| F132 | Stryker.NET | src/Hamlet.RadioEngine/Capture/LibraryGit.cs:118 | String mutation: no test notices it as `""` |  |
| F133 | Stryker.NET | src/Hamlet.RadioEngine/Capture/LibraryGit.cs:118 | String mutation: no test notices it as `""` |  |
| F134 | Stryker.NET | src/Hamlet.RadioEngine/Capture/LibraryGit.cs:120 | Statement mutation: no test notices it as `;` |  |
| F135 | Stryker.NET | src/Hamlet.RadioEngine/Capture/LibraryGit.cs:126 | String mutation: no test notices it as `""` |  |
| F136 | Stryker.NET | src/Hamlet.RadioEngine/Capture/LibraryGit.cs:143 | Statement mutation: no test reaches it as `;` |  |
| F137 | Stryker.NET | src/Hamlet.RadioEngine/Capture/LibraryGit.cs:143 | Boolean mutation: no test reaches it as `false` |  |
| F138 | Stryker.NET | src/Hamlet.RadioEngine/Capture/LibraryGit.cs:144 | Statement mutation: no test reaches it as `;` |  |
| F139 | Stryker.NET | src/Hamlet.RadioEngine/Capture/LibraryGit.cs:146 | Equality mutation: no test reaches it as `error is not InvalidOperationException or Win32Exception or AggregateException` |  |
| F140 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkAgreement.cs:22 | Statement mutation: no test notices it as `;` |  |
| F141 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:15 | Linq method mutation (Sum() to Max()): no test notices it as `Parts.Max` |  |
| F142 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:21 | Linq method mutation (Sum() to Max()): no test notices it as `Parts.Max` |  |
| F143 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:27 | Linq method mutation (Order() to OrderDescending()): no test notices it as `Parts.Select(p => p.StrengthDb ?? ParkStrength.Of(Path.Combine(Folder, p.Name + ` |  |
| F144 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:27 | Null coalescing mutation (left to right): no test notices it as `ParkStrength.Of(Path.Combine(Folder, p.Name + ".wav"), p.Letters, p.FilterHz)?? ` |  |
| F145 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:27 | Null coalescing mutation (remove left): no test notices it as `ParkStrength.Of(Path.Combine(Folder, p.Name + ".wav"), p.Letters, p.FilterHz)` |  |
| F146 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:27 | Null coalescing mutation (remove right): no test notices it as `p.StrengthDb` |  |
| F147 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:27 | String mutation: no test notices it as `""` |  |
| F148 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:31 | Equality mutation: no test notices it as `l.T == " "` |  |
| F149 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:31 | String mutation: no test notices it as `""` |  |
| F150 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:35 | String mutation: no test notices it as `""` |  |
| F151 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:35 | String mutation: no test notices it as `"Stryker was here!"` |  |
| F152 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:46 | Linq method mutation (Order() to OrderDescending()): no test notices it as `Parts.SelectMany(p => p.Letters.Zip(p.Letters.Skip(1))) .Where(p => p.First.Back` |  |
| F153 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:47 | Logical mutation: no test notices it as `p.First.Backed && p.Second.Backed && Length(p.First.T) > 0 \|\| Length(p.Second.T)` |  |
| F154 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:47 | Logical mutation: no test notices it as `p.First.Backed && p.Second.Backed \|\| Length(p.First.T) > 0` |  |
| F155 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:47 | Logical mutation: no test notices it as `p.First.Backed \|\| p.Second.Backed` |  |
| F156 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:47 | Equality mutation: no test notices it as `Length(p.First.T) >= 0` |  |
| F157 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:47 | Equality mutation: no test notices it as `Length(p.Second.T) >= 0` |  |
| F158 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:53 | Equality mutation: no test notices it as `dits.Count <= 4` |  |
| F159 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:59 | Linq method mutation (FirstOrDefault() to First()): no test notices it as `MorseAlphabet.All.First` |  |
| F160 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:59 | Linq method mutation (Sum() to Max()): no test notices it as `pattern.Max` |  |
| F161 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:59 | Conditional (false) mutation: no test notices it as `(false?4 :2)` |  |
| F162 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:69 | String mutation: no test notices it as `"Stryker was here!"` |  |
| F163 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:77 | Equality mutation: no test notices it as `s.Session.Pieces.Count >= 0` |  |
| F164 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:78 | Equality mutation: no test notices it as `s.Session.Pieces.Max(p => p.StartUtc.AddSeconds(p.HeardSeconds)) >= seenUtc` |  |
| F165 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:78 | Linq method mutation (Max() to Min()): no test notices it as `s.Session.Pieces.Min` |  |
| F166 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:89 | Linq method mutation (Min() to Max()): no test notices it as `pieces.Max` |  |
| F167 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:101 | Equality mutation: no test notices it as `File.GetLastWriteTimeUtc(f) >= seenUtc` |  |
| F168 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:110 | Statement mutation: no test notices it as `;` |  |
| F169 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:146 | Linq method mutation (OrderBy() to OrderByDescending()): no test notices it as `Directory.GetFiles(folder, "kept-*.json").Select(f => ParkFiles.Load<ParkKept>(f` |  |
| F170 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:148 | Linq method mutation (First() to FirstOrDefault()): no test notices it as `g.FirstOrDefault` |  |
| F171 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:155 | Equality mutation: no test notices it as `parts.Count <= kept.Count` |  |
| F172 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkDraft.cs:22 | Statement mutation: no test notices it as `;` |  |
| F173 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkDraft.cs:62 | Equality mutation: no test notices it as `said.Count < reading` |  |
| F174 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkFiles.cs:28 | String mutation: no test notices it as `"Stryker was here!"` |  |
| F175 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkFiles.cs:106 | Linq method mutation (Sum() to Max()): no test notices it as `Pieces.Max` |  |
| F176 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkFiles.cs:109 | Linq method mutation (Sum() to Max()): no test notices it as `Pieces.Max` |  |
| F177 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkFiles.cs:126 | Boolean mutation: no test notices it as `false` |  |
| F178 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkFiles.cs:136 | String mutation: no test notices it as `""` |  |
| F179 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkFiles.cs:151 | Conditional (true) mutation: no test notices it as `(true?JsonSerializer.Deserialize<T>(File.ReadAllText(path), Json) :null)` |  |
| F180 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkFiles.cs:154 | Block removal mutation: no test notices it as `{}` |  |
| F181 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkFiles.cs:186 | Statement mutation: no test notices it as `;` |  |
| F182 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkFiles.cs:209 | Statement mutation: no test reaches it as `;` |  |
| F183 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkFiles.cs:210 | Statement mutation: no test reaches it as `;` |  |
| F184 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkFiles.cs:210 | String mutation: no test reaches it as `""` |  |
| F185 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkFiles.cs:213 | Boolean mutation: no test notices it as `false` |  |
| F186 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkFiles.cs:253 | Statement mutation: no test notices it as `;` |  |
| F187 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkIndex.cs:61 | Equality mutation: no test notices it as `at <= row.Count` |  |
| F188 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkIndex.cs:61 | String mutation: no test reaches it as `"Stryker was here!"` |  |
| F189 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkIndex.cs:87 | String mutation: no test notices it as `""` |  |
| F190 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkIndex.cs:123 | Equality mutation: no test notices it as `record.Length < 0` |  |
| F191 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkIndex.cs:125 | Statement mutation: no test notices it as `;` |  |
| F192 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkIndex.cs:154 | Equality mutation: no test notices it as `cell.Length >= 1` |  |
| F193 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkIndex.cs:154 | String mutation: no test notices it as `""` |  |
| F194 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkIndex.cs:178 | Linq method mutation (Order() to OrderDescending()): no test notices it as `calls.Select(Operator).Distinct(StringComparer.Ordinal).OrderDescending` |  |
| F195 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:78 | Boolean mutation: no test notices it as `false` |  |
| F196 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:158 | Equality mutation: no test notices it as `usable is null` |  |
| F197 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:160 | Boolean mutation: no test reaches it as `false` |  |
| F198 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:164 | Equality mutation: no test notices it as `_address.Length >= 0` |  |
| F199 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:168 | Statement mutation: no test notices it as `;` |  |
| F200 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:180 | Statement mutation: no test notices it as `;` |  |
| F201 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:180 | Boolean mutation: no test notices it as `false` |  |
| F202 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:194 | Statement mutation: no test notices it as `;` |  |
| F203 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:206 | Negate expression: no test notices it as `!(_never.Overlaps(KeysOf(caught)))` |  |
| F204 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:208 | Statement mutation: no test notices it as `;` |  |
| F205 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:209 | Statement mutation: no test notices it as `;` |  |
| F206 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:213 | Statement mutation: no test notices it as `;` |  |
| F207 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:220 | Linq method mutation (Order() to OrderDescending()): no test notices it as `_never.OrderDescending` |  |
| F208 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:222 | Equality mutation: no test reaches it as `error is not IOException or UnauthorizedAccessException` |  |
| F209 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:245 | Statement mutation: no test notices it as `;` |  |
| F210 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:248 | Object initializer mutation: no test notices it as `new Thread(Work) {}` |  |
| F211 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:248 | Boolean mutation: no test notices it as `false` |  |
| F212 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:248 | String mutation: no test notices it as `""` |  |
| F213 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:257 | Statement mutation: no test notices it as `;` |  |
| F214 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:290 | Statement mutation: no test notices it as `;` |  |
| F215 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:311 | Statement mutation: no test notices it as `;` |  |
| F216 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:316 | Arithmetic mutation: no test notices it as `DayLimit + ledger.Where(s => s.AtUtc > _clock().AddDays(-1)).Sum(s => s.Bytes)` |  |
| F217 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:316 | Equality mutation: no test reaches it as `s.AtUtc < _clock().AddDays(-1)` |  |
| F218 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:316 | Equality mutation: no test reaches it as `s.AtUtc >= _clock().AddDays(-1)` |  |
| F219 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:316 | UnaryMinusExpression to UnaryPlusExpression mutation: no test reaches it as `+1` |  |
| F220 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:318 | Equality mutation: no test notices it as `State.Doing is not "waiting" or "refused"` |  |
| F221 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:318 | String mutation: no test notices it as `""` |  |
| F222 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:318 | String mutation: no test notices it as `""` |  |
| F223 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:320 | Equality mutation: no test reaches it as `chosen.Count != 0` |  |
| F224 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:320 | LogicalNotExpression to un-LogicalNotExpression mutation: no test reaches it as `(trouble && waiting.Count > 0)` |  |
| F225 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:320 | Logical mutation: no test reaches it as `trouble \|\| waiting.Count > 0` |  |
| F226 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:320 | Equality mutation: no test reaches it as `waiting.Count < 0` |  |
| F227 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:320 | Equality mutation: no test reaches it as `waiting.Count >= 0` |  |
| F228 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:322 | Statement mutation: no test reaches it as `;` |  |
| F229 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:323 | Statement mutation: no test reaches it as `;` |  |
| F230 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:326 | Equality mutation: no test notices it as `chosen.Count < 0` |  |
| F231 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:326 | Equality mutation: no test notices it as `chosen.Count >= 0` |  |
| F232 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:326 | Negate expression: no test notices it as `!(chosen.Count > 0)` |  |
| F233 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:328 | Statement mutation: no test notices it as `;` |  |
| F234 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:328 | String mutation: no test notices it as `""` |  |
| F235 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:328 | String mutation: no test notices it as `""` |  |
| F236 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:344 | Statement mutation: no test reaches it as `;` |  |
| F237 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:353 | Boolean mutation: no test notices it as `true` |  |
| F238 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:357 | Linq method mutation (First() to FirstOrDefault()): no test reaches it as `g.Keys.FirstOrDefault` |  |
| F239 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:372 | Conditional (true) mutation: no test notices it as `(true?"sent" :"ready")` |  |
| F240 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:372 | String mutation: no test reaches it as `""` |  |
| F241 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:372 | Conditional (false) mutation: no test notices it as `(false?"day_full" :"all")` |  |
| F242 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:372 | Equality mutation: no test notices it as `waiting.Count < 0` |  |
| F243 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:372 | String mutation: no test reaches it as `""` |  |
| F244 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:400 | Linq method mutation (Any() to All()): no test notices it as `Directory.GetFiles(folder, "kept-*.wav").All` |  |
| F245 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:400 | String mutation: no test notices it as `""` |  |
| F246 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:400 | String mutation: no test notices it as `$""` |  |
| F247 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:402 | Logical mutation: no test notices it as `!fresh && !ParkSorter.IsSorted(folder)` |  |
| F248 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:404 | Statement mutation: no test notices it as `;` |  |
| F249 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:410 | Linq method mutation (All() to Any()): no test notices it as `g.Keys.Any` |  |
| F250 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:411 | Linq method mutation (All() to Any()): no test notices it as `FilesOf(g).Any` |  |
| F251 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:411 | Equality mutation: no test notices it as `new FileInfo(f).Length < FileLimit` |  |
| F252 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:413 | AddAssignmentExpression to SubtractAssignmentExpression mutation: no test notices it as `staying -= fit.Count < parts.Count ? 1 : 0` |  |
| F253 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:413 | Conditional (false) mutation: no test notices it as `(false?1 :0)` |  |
| F254 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:413 | Equality mutation: no test notices it as `fit.Count > parts.Count` |  |
| F255 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:425 | Linq method mutation (Any() to All()): no test notices it as `going.Keys.All` |  |
| F256 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:425 | Linq method mutation (All() to Any()): no test notices it as `FilesOf(going).Any` |  |
| F257 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:446 | Arithmetic mutation: no test notices it as `Extensions.Sum(e => new FileInfo(Path.Combine(part.Folder, file.Name + e)) is { ` |  |
| F258 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:449 | Linq method mutation (Sum() to Max()): no test notices it as `going.Part.Parts.Max` |  |
| F259 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:453 | Linq method mutation (ThenBy() to ThenByDescending()): no test notices it as `waiting.OrderByDescending(g => g.Part.AgreedShare).ThenByDescending` |  |
| F260 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:453 | Linq method mutation (OrderByDescending() to OrderBy()): no test notices it as `waiting.OrderBy` |  |
| F261 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:453 | Equality mutation: no test notices it as `(room -= BytesOf(g)) > 0` |  |
| F262 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:453 | SubtractAssignmentExpression to AddAssignmentExpression mutation: no test notices it as `room += BytesOf(g)` |  |
| F263 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:458 | Statement mutation: no test notices it as `;` |  |
| F264 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:459 | Statement mutation: no test notices it as `;` |  |
| F265 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:463 | String mutation: no test notices it as `""` |  |
| F266 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:471 | Block removal mutation: no test reaches it as `{}` |  |
| F267 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:476 | Null coalescing mutation (remove left): no test notices it as `"refs/heads/main"` |  |
| F268 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:505 | AddAssignmentExpression to SubtractAssignmentExpression mutation: no test notices it as `bytes -= BytesOf(going)` |  |
| F269 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:507 | Equality mutation: no test notices it as `bytes < PushBytes` |  |
| F270 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:507 | Equality mutation: no test notices it as `bytes > PushBytes` |  |
| F271 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:507 | Negate expression: no test notices it as `!(bytes >= PushBytes)` |  |
| F272 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:509 | Statement mutation: no test reaches it as `;` |  |
| F273 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:514 | Equality mutation: no test notices it as `batch.Count >= 0` |  |
| F274 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:529 | String mutation: no test reaches it as `""` |  |
| F275 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:536 | String mutation: no test notices it as `""` |  |
| F276 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:536 | Equality mutation: no test reaches it as `there == f.Id` |  |
| F277 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:538 | AddAssignmentExpression to SubtractAssignmentExpression mutation: no test notices it as `staying -= clashing.Count` |  |
| F278 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:539 | Statement mutation: no test notices it as `;` |  |
| F279 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:539 | Linq method mutation (First() to FirstOrDefault()): no test reaches it as `c.Going.Keys.FirstOrDefault` |  |
| F280 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:548 | String mutation: no test reaches it as `""` |  |
| F281 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:552 | Linq method mutation (Except() to Concat()): no test notices it as `stored.Concat` |  |
| F282 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:555 | Equality mutation: no test notices it as `fresh.Count >= 0` |  |
| F283 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:557 | Linq method mutation (ThenBy() to ThenByDescending()): no test notices it as `fresh.Select(s => RowOf(s.Going)).OrderBy(r => r.StartUtc).ThenByDescending` |  |
| F284 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:557 | Linq method mutation (OrderBy() to OrderByDescending()): no test notices it as `fresh.Select(s => RowOf(s.Going)).OrderByDescending` |  |
| F285 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:561 | String mutation: no test notices it as `$""` |  |
| F286 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:563 | String mutation: no test reaches it as `""` |  |
| F287 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:580 | Linq method mutation (Order() to OrderDescending()): no test notices it as `folders.Distinct(StringComparer.OrdinalIgnoreCase).OrderDescending` |  |
| F288 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:582 | String mutation: no test notices it as `""` |  |
| F289 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:586 | Equality mutation: no test notices it as `at <= 0` |  |
| F290 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:588 | Statement mutation: no test notices it as `;` |  |
| F291 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:591 | Block removal mutation: no test reaches it as `{}` |  |
| F292 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:596 | String mutation: no test notices it as `""` |  |
| F293 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:604 | Linq method mutation (First() to FirstOrDefault()): no test notices it as `going.Keys.FirstOrDefault` |  |
| F294 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:605 | Equality mutation: no test notices it as `l.T == " "` |  |
| F295 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:605 | String mutation: no test notices it as `""` |  |
| F296 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:617 | Logical mutation: no test notices it as `s.AtUtc == ledger[^1].AtUtc \|\| !s.GoesOn` |  |
| F297 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:624 | Statement mutation: no test reaches it as `;` |  |
| F298 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:627 | Equality mutation: no test notices it as `_last != last` |  |
| F299 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:629 | Statement mutation: no test notices it as `;` |  |
| F300 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:645 | Statement mutation: no test notices it as `;` |  |
| F301 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:648 | String mutation: no test notices it as `""` |  |
| F302 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:655 | Equality mutation: no test reaches it as `error is not IOException or UnauthorizedAccessException` |  |
| F303 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:664 | String mutation: no test reaches it as `""` |  |
| F304 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:665 | String mutation: no test reaches it as `""` |  |
| F305 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:674 | String mutation: no test notices it as `"Stryker was here!"` |  |
| F306 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:675 | String mutation: no test notices it as `""` |  |
| F307 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:723 | String mutation: no test reaches it as `""` |  |
| F308 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:731 | String mutation: no test reaches it as `""` |  |
| F309 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:731 | String mutation: no test reaches it as `""` |  |
| F310 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:731 | String mutation: no test reaches it as `""` |  |
| F311 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:731 | String mutation: no test reaches it as `""` |  |
| F312 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:731 | String mutation: no test reaches it as `""` |  |
| F313 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:731 | String mutation: no test reaches it as `""` |  |
| F314 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:733 | Equality mutation: no test reaches it as `fetched.Fault == LibraryFault.None` |  |
| F315 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:734 | Block removal mutation: no test reaches it as `{}` |  |
| F316 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:738 | String mutation: no test reaches it as `""` |  |
| F317 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:738 | String mutation: no test reaches it as `""` |  |
| F318 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:739 | String mutation: no test reaches it as `""` |  |
| F319 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:739 | String mutation: no test reaches it as `""` |  |
| F320 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:739 | String mutation: no test reaches it as `""` |  |
| F321 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:741 | Logical mutation: no test reaches it as `tip.Fault != LibraryFault.None \|\| list.Fault != LibraryFault.None && git.Run(Qui` |  |
| F322 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:741 | Negate expression: no test reaches it as `!(tip.Fault != LibraryFault.None \|\| list.Fault != LibraryFault.None \|\| git.Run(Q` |  |
| F323 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:741 | Logical mutation: no test reaches it as `tip.Fault != LibraryFault.None && list.Fault != LibraryFault.None` |  |
| F324 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:741 | Equality mutation: no test reaches it as `tip.Fault == LibraryFault.None` |  |
| F325 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:741 | Equality mutation: no test reaches it as `list.Fault == LibraryFault.None` |  |
| F326 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:741 | Equality mutation: no test reaches it as `git.Run(QuickLimit, null, "read-tree", "FETCH_HEAD").Fault == LibraryFault.None` |  |
| F327 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:741 | String mutation: no test reaches it as `""` |  |
| F328 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:741 | String mutation: no test reaches it as `""` |  |
| F329 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:743 | String mutation: no test reaches it as `""` |  |
| F330 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:749 | Block removal mutation: no test reaches it as `{}` |  |
| F331 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:764 | Conditional (true) mutation: no test notices it as `(true?files.Zip(ids, (f, id) => (f.Path, id.Trim())).ToList() :null)` |  |
| F332 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:764 | Logical mutation: no test notices it as `said.Fault == LibraryFault.None \|\| ids.Length == files.Count` |  |
| F333 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:770 | String mutation: no test reaches it as `""` |  |
| F334 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:770 | String mutation: no test reaches it as `""` |  |
| F335 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:770 | String mutation: no test notices it as `"Stryker was here!"` |  |
| F336 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:773 | Block removal mutation: no test reaches it as `{}` |  |
| F337 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:777 | String mutation: no test notices it as `""` |  |
| F338 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:789 | Boolean mutation: no test reaches it as `true` |  |
| F339 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:792 | String mutation: no test notices it as `""` |  |
| F340 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:793 | Conditional (true) mutation: no test notices it as `(true?[] :["-p", _tip])` |  |
| F341 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:793 | String mutation: no test reaches it as `""` |  |
| F342 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:794 | Conditional (false) mutation: no test notices it as `(false?tree :git.Run(QuickLimit, null, ["commit-tree", .. parent, "-m", message,` |  |
| F343 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:798 | Boolean mutation: no test reaches it as `true` |  |
| F344 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:803 | Logical mutation: no test notices it as `git.Run(PushLimit, null, "push", "-q", "--no-thin", "origin", $"{tip}:{branch}")` |  |
| F345 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:806 | Boolean mutation: no test reaches it as `true` |  |
| F346 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:810 | Statement mutation: no test notices it as `;` |  |
| F347 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:82 | Arithmetic mutation: no test notices it as `_queue.Count(q => q.Piece is not null) + _pending.Count - _busy` |  |
| F348 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:89 | Statement mutation: no test notices it as `;` |  |
| F349 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:102 | Statement mutation: no test reaches it as `;` |  |
| F350 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:105 | Linq method mutation (Order() to OrderDescending()): no test notices it as `Directory.GetDirectories(_root).OrderDescending` |  |
| F351 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:108 | Linq method mutation (Order() to OrderDescending()): no test notices it as `Directory.GetFiles(folder, "piece-*.wav") .Select(f => PieceName().Match(Path.Ge` |  |
| F352 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:108 | String mutation: no test notices it as `""` |  |
| F353 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:131 | Equality mutation: no test notices it as `left.Count >= 0` |  |
| F354 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:149 | Statement mutation: no test reaches it as `;` |  |
| F355 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:152 | Object initializer mutation: no test notices it as `new Thread(() => Work(untilEmpty: false)) {}` |  |
| F356 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:152 | Boolean mutation: no test notices it as `true` |  |
| F357 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:152 | Boolean mutation: no test notices it as `false` |  |
| F358 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:152 | String mutation: no test notices it as `""` |  |
| F359 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:162 | Statement mutation: no test notices it as `;` |  |
| F360 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:166 | Statement mutation: no test notices it as `;` |  |
| F361 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:169 | Statement mutation: no test notices it as `;` |  |
| F362 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:184 | String mutation: no test notices it as `""` |  |
| F363 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:185 | LogicalNotExpression to un-LogicalNotExpression mutation: no test notices it as `m.Success` |  |
| F364 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:193 | Statement mutation: no test notices it as `;` |  |
| F365 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:212 | Statement mutation: no test notices it as `;` |  |
| F366 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:217 | Conditional (false) mutation: no test notices it as `(false?0 :1)` |  |
| F367 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:234 | Statement mutation: no test reaches it as `;` |  |
| F368 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:261 | Statement mutation: no test notices it as `;` |  |
| F369 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:286 | Statement mutation: no test notices it as `;` |  |
| F370 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:287 | Statement mutation: no test notices it as `;` |  |
| F371 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:290 | Statement mutation: no test notices it as `;` |  |
| F372 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:316 | Logical mutation: no test notices it as `last.Folder == next.Folder \|\| last.EndSample > 0` |  |
| F373 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:316 | Equality mutation: no test notices it as `last.EndSample >= 0` |  |
| F374 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:338 | Statement mutation: no test notices it as `;` |  |
| F375 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:347 | Statement mutation: no test notices it as `;` |  |
| F376 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:352 | Statement mutation: no test notices it as `;` |  |
| F377 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:353 | Statement mutation: no test notices it as `;` |  |
| F378 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:355 | Equality mutation: no test notices it as `_pending.Count >= 0` |  |
| F379 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:361 | Statement mutation: no test notices it as `;` |  |
| F380 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:361 | Equality mutation: no test notices it as `l.Letter.Seconds <= heard.To - AfterSeconds` |  |
| F381 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:362 | Statement mutation: no test notices it as `;` |  |
| F382 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:362 | Equality mutation: no test reaches it as `m.Seconds > heard.To` |  |
| F383 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:362 | Equality mutation: no test reaches it as `m.Seconds <= heard.To` |  |
| F384 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:382 | Equality mutation: no test notices it as `k.To >= k.From` |  |
| F385 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:398 | Conditional (true) mutation: no test notices it as `(true?_goesOnFrom :null)` |  |
| F386 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:422 | Linq method mutation (Max() to Min()): no test notices it as `SessionOf(piece.Folder).Pieces.Where(p => p.QuietSeconds > 0).Min` |  |
| F387 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:422 | Equality mutation: no test notices it as `p.QuietSeconds >= 0` |  |
| F388 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:424 | Equality mutation: no test notices it as `(piece.StartUtc - before).TotalSeconds <= QuietEverySeconds` |  |
| F389 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:430 | Linq method mutation (MaxBy() to MinBy()): no test notices it as `edges.MinBy` |  |
| F390 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:430 | Arithmetic mutation: no test notices it as `e.To + e.From` |  |
| F391 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:432 | Equality mutation: no test notices it as `longest.To - longest.From <= ParkWindows.Seconds` |  |
| F392 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:437 | Arithmetic mutation: no test notices it as `longest.From + longest.To + ParkWindows.Seconds` |  |
| F393 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:437 | Arithmetic mutation: no test notices it as `longest.From - longest.To` |  |
| F394 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:438 | Linq method mutation (Max() to Min()): no test notices it as `Math.Min` |  |
| F395 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:441 | Statement mutation: no test notices it as `;` |  |
| F396 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:442 | Statement mutation: no test notices it as `;` |  |
| F397 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:442 | Arithmetic mutation: no test notices it as `ParkWindows.Seconds / heard.Rate` |  |
| F398 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:442 | String mutation: no test notices it as `""` |  |
| F399 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:442 | Arithmetic mutation: no test notices it as `from + heard.From` |  |
| F400 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:442 | String mutation: no test notices it as `""` |  |
| F401 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:451 | Equality mutation: no test notices it as `l.Letter.Seconds > from` |  |
| F402 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:451 | Equality mutation: no test notices it as `l.Letter.Seconds <= to` |  |
| F403 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:452 | Conditional (false) mutation: no test notices it as `(false?null :Math.Round(l.Letter.PitchHz))` |  |
| F404 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:452 | Conditional (true) mutation: no test notices it as `(true?null :Quote(l.Said))` |  |
| F405 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:454 | Object initializer mutation: no test notices it as `new ParkKept( Path.GetFileName(path), piece.StartUtc.AddSeconds(from - heard.Fro` |  |
| F406 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:458 | Logical mutation: no test reaches it as `m.Seconds >= from \|\| m.Seconds < to` |  |
| F407 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:458 | Equality mutation: no test reaches it as `m.Seconds < from` |  |
| F408 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:458 | Equality mutation: no test reaches it as `m.Seconds > from` |  |
| F409 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:458 | Equality mutation: no test reaches it as `m.Seconds > to` |  |
| F410 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:458 | Equality mutation: no test reaches it as `m.Seconds <= to` |  |
| F411 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:458 | Arithmetic mutation: no test reaches it as `m.Seconds + from` |  |
| F412 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:462 | String mutation: no test notices it as `""` |  |
| F413 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:484 | String mutation: no test notices it as `""` |  |
| F414 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:485 | String mutation: no test notices it as `$""` |  |
| F415 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:490 | String mutation: no test notices it as `"Stryker was here!"` |  |
| F416 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:494 | Conditional (true) mutation: no test notices it as `(true?File.ReadAllText(sheet) :"no sheet: Hamlet closed while the piece was bein` |  |
| F417 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:494 | String mutation: no test reaches it as `""` |  |
| F418 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:514 | Statement mutation: no test notices it as `;` |  |
| F419 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:519 | Block removal mutation: no test notices it as `{}` |  |
| F420 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:530 | Linq method mutation (Append() to Prepend()): no test notices it as `before.Prepend` |  |
| F421 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:532 | Equality mutation: no test reaches it as `sorted.KeptWhole is null` |  |
| F422 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:564 | String mutation: no test notices it as `$""` |  |
| F423 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:566 | String mutation: no test notices it as `""` |  |
| F424 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:61 | Null coalescing mutation (remove left): no test notices it as `new KeepAwake()` |  |
| F425 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:62 | Null coalescing mutation (remove left): no test notices it as `new ParkLibrary(parkedFolder, clock)` |  |
| F426 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:63 | Object initializer mutation: no test notices it as `new ParkSorter(parkedFolder, mayRead) {}` |  |
| F427 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:64 | Object initializer mutation: no test notices it as `new ParkRecorder(parkedFolder, clock, disk ?? new ParkDisk(parkedFolder), thread` |  |
| F428 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:64 | Null coalescing mutation (remove left): no test notices it as `new ParkDisk(parkedFolder)` |  |
| F429 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:93 | String mutation: no test reaches it as `""` |  |
| F430 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:94 | LogicalNotExpression to un-LogicalNotExpression mutation: no test reaches it as `_wanted` |  |
| F431 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:94 | String mutation: no test reaches it as `""` |  |
| F432 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:94 | Conditional (true) mutation: no test reaches it as `(true?"sorting" :"not_asked")` |  |
| F433 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:94 | Conditional (false) mutation: no test reaches it as `(false?"sorting" :"not_asked")` |  |
| F434 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:94 | Equality mutation: no test reaches it as `_sorter.Left < 0` |  |
| F435 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:94 | Equality mutation: no test reaches it as `_sorter.Left >= 0` |  |
| F436 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:94 | String mutation: no test reaches it as `""` |  |
| F437 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:94 | String mutation: no test reaches it as `""` |  |
| F438 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:95 | String mutation: no test reaches it as `""` |  |
| F439 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:96 | String mutation: no test reaches it as `""` |  |
| F440 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:96 | String mutation: no test reaches it as `""` |  |
| F441 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:106 | Conditional (true) mutation: no test reaches it as `(true?$"sorting · {_sorter.Left} left" :string.Empty)` |  |
| F442 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:106 | Conditional (false) mutation: no test reaches it as `(false?$"sorting · {_sorter.Left} left" :string.Empty)` |  |
| F443 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:106 | Equality mutation: no test reaches it as `_sorter.Left < 0` |  |
| F444 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:106 | Equality mutation: no test reaches it as `_sorter.Left >= 0` |  |
| F445 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:106 | String mutation: no test reaches it as `$""` |  |
| F446 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:106 | String mutation: no test reaches it as `"Stryker was here!"` |  |
| F447 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:108 | LogicalNotExpression to un-LogicalNotExpression mutation: no test reaches it as `_wanted` |  |
| F448 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:110 | Conditional (true) mutation: no test reaches it as `(true?sorting :$"recording stopped · {_stopped}" + (sorting.Length > 0 ? " · " +` |  |
| F449 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:110 | Conditional (false) mutation: no test reaches it as `(false?sorting :$"recording stopped · {_stopped}" + (sorting.Length > 0 ? " · " ` |  |
| F450 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:110 | Equality mutation: no test reaches it as `_stopped is not null` |  |
| F451 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:110 | String mutation: no test reaches it as `$""` |  |
| F452 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:110 | Conditional (true) mutation: no test reaches it as `(true?" · " + sorting :string.Empty)` |  |
| F453 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:110 | Conditional (false) mutation: no test reaches it as `(false?" · " + sorting :string.Empty)` |  |
| F454 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:110 | Equality mutation: no test reaches it as `sorting.Length < 0` |  |
| F455 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:110 | Equality mutation: no test reaches it as `sorting.Length >= 0` |  |
| F456 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:110 | String mutation: no test reaches it as `""` |  |
| F457 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:110 | String mutation: no test reaches it as `"Stryker was here!"` |  |
| F458 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:113 | Conditional (true) mutation: no test reaches it as `(true?string.Empty :" · this PC may still go to sleep")` |  |
| F459 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:113 | Conditional (false) mutation: no test reaches it as `(false?string.Empty :" · this PC may still go to sleep")` |  |
| F460 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:113 | String mutation: no test reaches it as `"Stryker was here!"` |  |
| F461 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:113 | String mutation: no test reaches it as `""` |  |
| F462 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:114 | String mutation: no test reaches it as `$""` |  |
| F463 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:114 | String mutation: no test reaches it as `$""` |  |
| F464 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:114 | String mutation: no test reaches it as `""` |  |
| F465 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:116 | String mutation: no test reaches it as `$""` |  |
| F466 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:120 | Conditional (true) mutation: no test reaches it as `(true?TrainingWords :Silent ? ParkRecorder.NoSoundWords + ", trying again every ` |  |
| F467 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:120 | Conditional (false) mutation: no test reaches it as `(false?TrainingWords :Silent ? ParkRecorder.NoSoundWords + ", trying again every` |  |
| F468 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:121 | Conditional (true) mutation: no test reaches it as `(true?ParkRecorder.NoSoundWords + ", trying again every minute" :_recorder.Waiti` |  |
| F469 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:121 | Conditional (false) mutation: no test reaches it as `(false?ParkRecorder.NoSoundWords + ", trying again every minute" :_recorder.Wait` |  |
| F470 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:121 | String mutation: no test reaches it as `""` |  |
| F471 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:124 | Equality mutation: no test reaches it as `_clock().Ticks - Interlocked.Read(ref _heardAt) < SilentAfter.Ticks` |  |
| F472 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:124 | Equality mutation: no test reaches it as `_clock().Ticks - Interlocked.Read(ref _heardAt) >= SilentAfter.Ticks` |  |
| F473 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:124 | Arithmetic mutation: no test reaches it as `_clock().Ticks + Interlocked.Read(ref _heardAt)` |  |
| F474 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:144 | Statement mutation: no test reaches it as `;` |  |
| F475 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:167 | Negate expression: no test reaches it as `!(_wanted)` |  |
| F476 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:168 | Block removal mutation: no test reaches it as `{}` |  |
| F477 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:172 | Conditional (true) mutation: no test reaches it as `(true?_recorder.Start() :TakenWords)` |  |
| F478 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:172 | Conditional (false) mutation: no test reaches it as `(false?_recorder.Start() :TakenWords)` |  |
| F479 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:174 | Equality mutation: no test reaches it as `_stopped is null` |  |
| F480 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:175 | Block removal mutation: no test reaches it as `{}` |  |
| F481 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:179 | Boolean mutation: no test reaches it as `false` |  |
| F482 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:182 | Statement mutation: no test reaches it as `;` |  |
| F483 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:183 | Statement mutation: no test reaches it as `;` |  |
| F484 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:192 | Boolean mutation: no test reaches it as `true` |  |
| F485 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:194 | Statement mutation: no test reaches it as `;` |  |
| F486 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:195 | Statement mutation: no test reaches it as `;` |  |
| F487 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:196 | Statement mutation: no test reaches it as `;` |  |
| F488 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:196 | String mutation: no test reaches it as `$""` |  |
| F489 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:205 | SubtractAssignmentExpression to AddAssignmentExpression mutation: no test reaches it as `_source.SamplesReady += OnSamples` |  |
| F490 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:208 | Equality mutation: no test notices it as `source?.IsSimulated != true` |  |
| F491 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:208 | Boolean mutation: no test notices it as `false` |  |
| F492 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:209 | Conditional (true) mutation: no test notices it as `(true?null :source)` |  |
| F493 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:209 | Conditional (false) mutation: no test notices it as `(false?null :source)` |  |
| F494 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:210 | Statement mutation: no test notices it as `;` |  |
| F495 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:214 | AddAssignmentExpression to SubtractAssignmentExpression mutation: no test reaches it as `_source.SamplesReady -= OnSamples` |  |
| F496 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:223 | Statement mutation: no test reaches it as `;` |  |
| F497 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:225 | LogicalNotExpression to un-LogicalNotExpression mutation: no test reaches it as `_wanted` |  |
| F498 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:227 | Boolean mutation: no test reaches it as `true` |  |
| F499 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:230 | Null coalescing mutation (left to right): no test reaches it as `_hz?? now.Radio.FrequencyHz` |  |
| F500 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:230 | Null coalescing mutation (remove left): no test reaches it as `_hz` |  |
| F501 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:230 | Null coalescing mutation (remove right): no test reaches it as `now.Radio.FrequencyHz` |  |
| F502 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:231 | Statement mutation: no test reaches it as `;` |  |
| F503 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:233 | LogicalNotExpression to un-LogicalNotExpression mutation: no test reaches it as `_recorder.On` |  |
| F504 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:236 | Boolean mutation: no test reaches it as `true` |  |
| F505 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:237 | Null coalescing mutation (remove left): no test reaches it as `ParkDisk.UnreadWords` |  |
| F506 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:238 | Statement mutation: no test reaches it as `;` |  |
| F507 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:239 | Statement mutation: no test reaches it as `;` |  |
| F508 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:239 | String mutation: no test reaches it as `$""` |  |
| F509 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:240 | Boolean mutation: no test reaches it as `true` |  |
| F510 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:243 | Statement mutation: no test reaches it as `;` |  |
| F511 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:243 | String mutation: no test reaches it as `$""` |  |
| F512 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:243 | String mutation: no test reaches it as `$""` |  |
| F513 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:243 | String mutation: no test reaches it as `""` |  |
| F514 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:245 | Logical mutation: no test reaches it as `_training \|\| !Silent && _clock() - _tried < TryEvery` |  |
| F515 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:245 | Negate expression: no test reaches it as `!(_training \|\| !Silent \|\| _clock() - _tried < TryEvery)` |  |
| F516 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:245 | Logical mutation: no test reaches it as `_training && !Silent` |  |
| F517 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:245 | LogicalNotExpression to un-LogicalNotExpression mutation: no test reaches it as `Silent` |  |
| F518 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:245 | Equality mutation: no test reaches it as `_clock() - _tried > TryEvery` |  |
| F519 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:245 | Equality mutation: no test reaches it as `_clock() - _tried <= TryEvery` |  |
| F520 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:247 | Boolean mutation: no test reaches it as `true` |  |
| F521 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:251 | Statement mutation: no test reaches it as `;` |  |
| F522 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:251 | String mutation: no test reaches it as `""` |  |
| F523 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:253 | Boolean mutation: no test reaches it as `false` |  |
| F524 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:259 | Statement mutation: no test notices it as `;` |  |
| F525 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:261 | Negate expression: no test notices it as `!(_wanted)` |  |
| F526 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:263 | Statement mutation: no test reaches it as `;` |  |
| F527 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:263 | String mutation: no test reaches it as `""` |  |
| F528 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:266 | Statement mutation: no test notices it as `;` |  |
| F529 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:267 | Statement mutation: no test notices it as `;` |  |
| F530 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:288 | String mutation: no test reaches it as `""` |  |
| F531 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:289 | String mutation: no test reaches it as `""` |  |
| F532 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:290 | String mutation: no test reaches it as `""` |  |
| F533 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:291 | String mutation: no test reaches it as `""` |  |
| F534 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:292 | String mutation: no test reaches it as `""` |  |
| F535 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:293 | String mutation: no test reaches it as `""` |  |
| F536 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:294 | String mutation: no test reaches it as `""` |  |
| F537 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:295 | String mutation: no test reaches it as `""` |  |
| F538 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:305 | Boolean mutation: no test reaches it as `false` |  |
| F539 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:318 | Statement mutation: no test notices it as `;` |  |
| F540 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:319 | Statement mutation: no test notices it as `;` |  |
| F541 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:322 | Boolean mutation: no test notices it as `false` |  |
| F542 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:328 | Equality mutation: no test reaches it as `_said != line` |  |
| F543 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:337 | Statement mutation: no test reaches it as `;` |  |
| F544 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:338 | Statement mutation: no test reaches it as `;` |  |
| F545 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:338 | String mutation: no test reaches it as `""` |  |
| F546 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs:338 | String mutation: no test reaches it as `$""` |  |
| F547 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:26 | Boolean mutation: no test notices it as `false` |  |
| F548 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:29 | Logical mutation: no test notices it as `agreed.Count == 0 && filterHz < 2 * NearestHz` |  |
| F549 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:29 | Negate expression: no test notices it as `!(agreed.Count == 0 \|\| filterHz < 2 * NearestHz)` |  |
| F550 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:29 | Equality mutation: no test notices it as `agreed.Count != 0` |  |
| F551 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:29 | Equality mutation: no test notices it as `filterHz > 2 * NearestHz` |  |
| F552 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:29 | Equality mutation: no test notices it as `filterHz <= 2 * NearestHz` |  |
| F553 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:29 | Arithmetic mutation: no test notices it as `2 / NearestHz` |  |
| F554 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:30 | Block removal mutation: no test reaches it as `{}` |  |
| F555 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:34 | Arithmetic mutation: no test notices it as `0.4 / (filterHz ?? double.PositiveInfinity)` |  |
| F556 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:34 | Null coalescing mutation (remove left): no test notices it as `double.PositiveInfinity` |  |
| F557 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:40 | Linq method mutation (Order() to OrderDescending()): no test notices it as `agreed.Select(l => Loudest(sound, rate, look, l, letters)).OrderDescending` |  |
| F558 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:41 | Linq method mutation (Order() to OrderDescending()): no test notices it as `agreed.Select(l => l.Hz!.Value).OrderDescending` |  |
| F559 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:42 | Linq method mutation (Min() to Max()): no test notices it as `Math.Max` |  |
| F560 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:42 | Arithmetic mutation: no test notices it as `middle + beside` |  |
| F561 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:42 | Arithmetic mutation: no test notices it as `middle - beside` |  |
| F562 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:44 | Conditional (false) mutation: no test notices it as `(false?10 * Math.Log10((peaks[peaks.Count / 2] / noise) - 1) :null)` |  |
| F563 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:44 | Equality mutation: no test notices it as `noise < 0` |  |
| F564 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:44 | Equality mutation: no test notices it as `peaks[peaks.Count / 2] < noise` |  |
| F565 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:44 | Equality mutation: no test notices it as `peaks[peaks.Count / 2] >= noise` |  |
| F566 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:44 | Arithmetic mutation: no test notices it as `10 / Math.Log10((peaks[peaks.Count / 2] / noise) - 1)` |  |
| F567 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:44 | Arithmetic mutation: no test notices it as `(peaks[peaks.Count / 2] / noise) + 1` |  |
| F568 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:44 | Arithmetic mutation: no test notices it as `peaks[peaks.Count / 2] * noise` |  |
| F569 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:46 | Equality mutation: no test reaches it as `error is not IOException or InvalidDataException or UnauthorizedAccessException` |  |
| F570 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:47 | Block removal mutation: no test reaches it as `{}` |  |
| F571 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:60 | Statement mutation: no test notices it as `;` |  |
| F572 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:62 | Arithmetic mutation: no test notices it as `BitConverter.ToInt16(bytes, 2 * i) * 32768f` |  |
| F573 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:70 | Linq method mutation (Min() to Max()): no test notices it as `letters.Where(l => l.At > letter.At && l.T != " ").Select(l => l.At).DefaultIfEm` |  |
| F574 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:70 | Logical mutation: no test notices it as `l.At > letter.At \|\| l.T != " "` |  |
| F575 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:70 | Equality mutation: no test notices it as `l.At < letter.At` |  |
| F576 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:70 | Equality mutation: no test notices it as `l.At >= letter.At` |  |
| F577 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:70 | Equality mutation: no test notices it as `l.T == " "` |  |
| F578 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:70 | String mutation: no test notices it as `""` |  |
| F579 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:71 | Arithmetic mutation: no test notices it as `Math.Min(next, letter.At + LongestLetterSeconds) / rate` |  |
| F580 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:71 | Linq method mutation (Min() to Max()): no test notices it as `Math.Max` |  |
| F581 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:71 | Arithmetic mutation: no test notices it as `letter.At - LongestLetterSeconds` |  |
| F582 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:74 | Arithmetic mutation: no test notices it as `letter.At / rate` |  |
| F583 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:74 | Equality mutation: no test notices it as `at > to` |  |
| F584 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:74 | Equality mutation: no test notices it as `at <= to` |  |
| F585 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:74 | Equality mutation: no test notices it as `at + look.Length > sound.Length` |  |
| F586 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:74 | Equality mutation: no test notices it as `at + look.Length < sound.Length` |  |
| F587 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:74 | Arithmetic mutation: no test notices it as `look.Length * 2` |  |
| F588 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:78 | Linq method mutation (Max() to Min()): no test notices it as `Math.Min` |  |
| F589 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:78 | Arithmetic mutation: no test notices it as `(one + two + three) * 3` |  |
| F590 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:78 | Arithmetic mutation: no test notices it as `one + two - three` |  |
| F591 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:78 | Arithmetic mutation: no test notices it as `one - two` |  |
| F592 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:90 | Equality mutation: no test notices it as `at + look.Length > sound.Length` |  |
| F593 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:90 | Equality mutation: no test notices it as `at + look.Length < sound.Length` |  |
| F594 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:90 | Arithmetic mutation: no test notices it as `rate * 10` |  |
| F595 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:92 | Statement mutation: no test notices it as `;` |  |
| F596 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:95 | Statement mutation: no test notices it as `;` |  |
| F597 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:97 | Conditional (true) mutation: no test notices it as `(true?0 :looks[looks.Count / 2] / Math.Log(2))` |  |
| F598 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:97 | Conditional (false) mutation: no test notices it as `(false?0 :looks[looks.Count / 2] / Math.Log(2))` |  |
| F599 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:97 | Equality mutation: no test notices it as `looks.Count != 0` |  |
| F600 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:97 | Arithmetic mutation: no test notices it as `looks[looks.Count / 2] * Math.Log(2)` |  |
| F601 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:102 | Arithmetic mutation: no test notices it as `0.5 + (0.5 * Math.Cos(2 * Math.PI * (i + 0.5) / length))` |  |
| F602 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:102 | Arithmetic mutation: no test notices it as `0.5 / Math.Cos(2 * Math.PI * (i + 0.5) / length)` |  |
| F603 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:102 | Arithmetic mutation: no test notices it as `2 * Math.PI * (i + 0.5) * length` |  |
| F604 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:102 | Arithmetic mutation: no test notices it as `2 * Math.PI / (i + 0.5)` |  |
| F605 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:102 | Arithmetic mutation: no test notices it as `2 / Math.PI` |  |
| F606 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:102 | Arithmetic mutation: no test notices it as `i - 0.5` |  |
| F607 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:110 | Equality mutation: no test notices it as `i > length` |  |
| F608 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:112 | Arithmetic mutation: no test notices it as `2 * Math.PI * hz * i * rate` |  |
| F609 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:112 | Arithmetic mutation: no test notices it as `2 * Math.PI * hz / i` |  |
| F610 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:112 | Arithmetic mutation: no test notices it as `2 * Math.PI / hz` |  |
| F611 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:112 | Arithmetic mutation: no test notices it as `2 / Math.PI` |  |
| F612 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:114 | AddAssignmentExpression to SubtractAssignmentExpression mutation: no test notices it as `re -= _window[i] * sound[at + i] * cos` |  |
| F613 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:114 | Arithmetic mutation: no test notices it as `_window[i] * sound[at + i] / cos` |  |
| F614 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:114 | Arithmetic mutation: no test notices it as `_window[i] / sound[at + i]` |  |
| F615 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:115 | AddAssignmentExpression to SubtractAssignmentExpression mutation: no test notices it as `im -= _window[i] * sound[at + i] * sin` |  |
| F616 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:115 | Arithmetic mutation: no test notices it as `_window[i] * sound[at + i] / sin` |  |
| F617 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:115 | Arithmetic mutation: no test notices it as `_window[i] / sound[at + i]` |  |
| F618 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:118 | Arithmetic mutation: no test notices it as `(re * re) - (im * im)` |  |
| F619 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:118 | Arithmetic mutation: no test notices it as `re / re` |  |
| F620 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs:118 | Arithmetic mutation: no test notices it as `im / im` |  |
| F621 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:62 | Statement mutation: no test reaches it as `;` |  |
| F622 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:63 | Statement mutation: no test reaches it as `;` |  |
| F623 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:66 | Statement mutation: no test reaches it as `;` |  |
| F624 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:72 | Statement mutation: no test reaches it as `;` |  |
| F625 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:73 | Statement mutation: no test reaches it as `;` |  |
| F626 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:74 | Statement mutation: no test reaches it as `;` |  |
| F627 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:80 | Statement mutation: no test reaches it as `;` |  |
| F628 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:80 | Equality mutation: no test reaches it as `s > _missedTo - KeptSeconds` |  |
| F629 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:80 | Equality mutation: no test reaches it as `s <= _missedTo - KeptSeconds` |  |
| F630 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:80 | Arithmetic mutation: no test reaches it as `_missedTo + KeptSeconds` |  |
| F631 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:81 | Statement mutation: no test reaches it as `;` |  |
| F632 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:82 | Statement mutation: no test reaches it as `;` |  |
| F633 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:82 | LogicalNotExpression to un-LogicalNotExpression mutation: no test reaches it as `l.IsSpace` |  |
| F634 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:83 | Statement mutation: no test reaches it as `;` |  |
| F635 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:84 | Statement mutation: no test reaches it as `;` |  |
| F636 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:86 | Negate expression: no test reaches it as `!(_waiting.TryPeek(out var next))` |  |
| F637 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:88 | Conditional (true) mutation: no test reaches it as `(true?false :_checks.Backed(next))` |  |
| F638 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:88 | Conditional (false) mutation: no test reaches it as `(false?false :_checks.Backed(next))` |  |
| F639 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:88 | Boolean mutation: no test reaches it as `true` |  |
| F640 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:90 | Equality mutation: no test reaches it as `backed is not null` |  |
| F641 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:92 | Statement mutation: no test reaches it as `;` |  |
| F642 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:95 | Statement mutation: no test reaches it as `;` |  |
| F643 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:96 | Statement mutation: no test reaches it as `;` |  |
| F644 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:96 | Conditional (true) mutation: no test reaches it as `(true?null :Said(next))` |  |
| F645 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:96 | Conditional (false) mutation: no test reaches it as `(false?null :Said(next))` |  |
| F646 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:96 | Logical mutation: no test reaches it as `next.IsSpace && backed.Value` |  |
| F647 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:102 | Equality mutation: no test reaches it as `s > letter.Seconds` |  |
| F648 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:102 | Equality mutation: no test reaches it as `s <= letter.Seconds` |  |
| F649 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:103 | Equality mutation: no test reaches it as `s < letter.Seconds` |  |
| F650 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:103 | Equality mutation: no test reaches it as `s >= letter.Seconds` |  |
| F651 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:113 | Statement mutation: no test reaches it as `;` |  |
| F652 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:113 | LogicalNotExpression to un-LogicalNotExpression mutation: no test reaches it as `_own.Exists(s => Math.Abs(s - l.Seconds) <= CwCheckReadings.NearSeconds)` |  |
| F653 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:113 | Equality mutation: no test reaches it as `Math.Abs(s - l.Seconds) > CwCheckReadings.NearSeconds` |  |
| F654 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:113 | Equality mutation: no test reaches it as `Math.Abs(s - l.Seconds) < CwCheckReadings.NearSeconds` |  |
| F655 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:113 | Arithmetic mutation: no test reaches it as `s + l.Seconds` |  |
| F656 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:114 | Linq method mutation (Max() to Min()): no test reaches it as `Math.Min` |  |
| F657 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwCheckReadings.cs:182 | Block removal mutation: no test reaches it as `{}` |  |
| F658 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwCheckReadings.cs:195 | Arithmetic mutation: no test reaches it as `Math.Min(upTo, _readings.Min(r => r.FinalToSeconds)) + NearSeconds` |  |
| F659 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwCheckReadings.cs:195 | Linq method mutation (Min() to Max()): no test reaches it as `Math.Max` |  |
| F660 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwCheckReadings.cs:195 | Linq method mutation (Min() to Max()): no test reaches it as `_readings.Max` |  |
| F661 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwCheckReadings.cs:196 | Logical mutation: no test reaches it as `l.Seconds > after \|\| l.Seconds <= to` |  |
| F662 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwCheckReadings.cs:196 | Equality mutation: no test reaches it as `l.Seconds < after` |  |
| F663 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwCheckReadings.cs:196 | Equality mutation: no test reaches it as `l.Seconds >= after` |  |
| F664 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwCheckReadings.cs:196 | Equality mutation: no test reaches it as `l.Seconds > to` |  |
| F665 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwCheckReadings.cs:196 | Equality mutation: no test reaches it as `l.Seconds < to` |  |
| F666 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwCheckReadings.cs:198 | Equality mutation: no test reaches it as `l.Other is null` |  |
| F667 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwCheckReadings.cs:199 | Boolean mutation: no test reaches it as `false` |  |
| F668 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwCheckReadings.cs:199 | Boolean mutation: no test reaches it as `false` |  |
| F669 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwCheckReadings.cs:306 | Arithmetic mutation: no test reaches it as `times * (double)over` |  |
| F670 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwCheckReadings.cs:313 | Equality mutation: no test reaches it as `Math.Abs(l.Seconds - seconds) > NearSeconds` |  |
| F671 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwCheckReadings.cs:313 | Equality mutation: no test reaches it as `Math.Abs(l.Seconds - seconds) < NearSeconds` |  |
| F672 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwCheckReadings.cs:313 | Arithmetic mutation: no test reaches it as `l.Seconds + seconds` |  |
| F673 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwCheckReadings.cs:315 | Conditional (true) mutation: no test reaches it as `(true?text :near.Where(l => Math.Abs(l.Seconds - seconds) <= Math.Min(Math.Abs(l` |  |
| F674 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwCheckReadings.cs:315 | Conditional (false) mutation: no test reaches it as `(false?text :near.Where(l => Math.Abs(l.Seconds - seconds) <= Math.Min(Math.Abs(` |  |
| F675 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwCheckReadings.cs:315 | Equality mutation: no test reaches it as `l.Text != text` |  |
| F676 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwCheckReadings.cs:316 | Linq method mutation (FirstOrDefault() to First()): no test reaches it as `near.Where(l => Math.Abs(l.Seconds - seconds) <= Math.Min(Math.Abs(l.Seconds - b` |  |
| F677 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwCheckReadings.cs:316 | Linq method mutation (OrderBy() to OrderByDescending()): no test reaches it as `near.Where(l => Math.Abs(l.Seconds - seconds) <= Math.Min(Math.Abs(l.Seconds - b` |  |
| F678 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwCheckReadings.cs:316 | Equality mutation: no test reaches it as `Math.Abs(l.Seconds - seconds) > Math.Min(Math.Abs(l.Seconds - before), Math.Abs(` |  |
| F679 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwCheckReadings.cs:316 | Equality mutation: no test reaches it as `Math.Abs(l.Seconds - seconds) < Math.Min(Math.Abs(l.Seconds - before), Math.Abs(` |  |
| F680 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwCheckReadings.cs:316 | Arithmetic mutation: no test reaches it as `l.Seconds + seconds` |  |
| F681 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwCheckReadings.cs:316 | Linq method mutation (Min() to Max()): no test reaches it as `Math.Max` |  |
| F682 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwCheckReadings.cs:316 | Arithmetic mutation: no test reaches it as `l.Seconds + before` |  |
| F683 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwCheckReadings.cs:316 | Arithmetic mutation: no test reaches it as `l.Seconds + after` |  |
| F684 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwCheckReadings.cs:317 | Arithmetic mutation: no test reaches it as `l.Seconds + seconds` |  |
