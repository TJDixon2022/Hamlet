# Outside tools: unit-608

Written by `tools/standard/code-check.py` (STD-DEC-035). Not edited by hand.

CHECKED: 8c1d7cb7602a46f2bffbc530f539c9456ddc8d15
BASE: 9c7d91ab45a3a2b5a7a32582c79edc5f598ab663
WHEN: 2026-12-25 00:13 -0500 on LabMachine, 61 min
FILTER: only the tests matching (FullyQualifiedName~Capture.TheSortersRulesTests|FullyQualifiedName~Capture.TheParkedSoundIsAllThereTests|FullyQualifiedName~Capture.WhatWasCaughtOvernightTests|FullyQualifiedName~Capture.WhatIsDeletedLeavesATraceTests|FullyQualifiedName~Capture.OnePressOnAndOnePressOffTests|FullyQualifiedName~Capture.WhatACrashLeavesIsSortedTests|FullyQualifiedName~Capture.TheNightReachesTheLibraryTests|FullyQualifiedName~Capture.TheLibraryIsAskedWithoutALoginTests|FullyQualifiedName~Capture.TheDraftIsADraftTests|FullyQualifiedName~Capture.TheIndexKeepsOperatorsApartTests|FullyQualifiedName~Capture.HowStrongItWasTests|FullyQualifiedName~Capture.ANightInOneLineTests|FullyQualifiedName~Cw.TheCheckReadingsTests|FullyQualifiedName~TheLibraryInTheListTests|FullyQualifiedName~TheMorningListTests)&FullyQualifiedName!~WhatACrashLeftIsSortedNextTime&FullyQualifiedName!~APieceThatCannotBeReadIsKeptWhole&FullyQualifiedName!~ThePcIsHeldWhileItIsOn&FullyQualifiedName!~OneHamletAtATime&FullyQualifiedName!~SortingAPieceAgain&FullyQualifiedName!~TheSpeedIsNear&FullyQualifiedName!~NothingToRecoverAndStartingTwice&FullyQualifiedName!~AtALimitItStopsAndSaysSo&FullyQualifiedName!~TheSorterKeepsIt&FullyQualifiedName!~TheSorterWritesIt&FullyQualifiedName!~ReadingsThatFellBehind&FullyQualifiedName!~OnlyTheDimmingChanges&FullyQualifiedName!~InTheBackgroundTheyAnswer&FullyQualifiedName!~TheCountsAreWhatPrinted&FullyQualifiedName!~ReadingsThatFallBehind&FullyQualifiedName!~ACallAtAnyPitch&FullyQualifiedName!~APieceWaitsForTheLiveReading&FullyQualifiedName!~NoiseIsDeletedAndAnHourly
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
OWED: Stryker.NET | src/Hamlet.RadioEngine/Capture/LibraryGate.cs | 9c7d91ab45a3a2b5a7a32582c79edc5f598ab663 | 8c1d7cb7602a46f2bffbc530f539c9456ddc8d15
OWED: Stryker.NET | src/Hamlet.RadioEngine/Capture/LibraryGit.cs | 9c7d91ab45a3a2b5a7a32582c79edc5f598ab663 | 8c1d7cb7602a46f2bffbc530f539c9456ddc8d15
OWED: Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkAgreement.cs | 9c7d91ab45a3a2b5a7a32582c79edc5f598ab663 | 8c1d7cb7602a46f2bffbc530f539c9456ddc8d15
OWED: Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs | 9c7d91ab45a3a2b5a7a32582c79edc5f598ab663 | 8c1d7cb7602a46f2bffbc530f539c9456ddc8d15
OWED: Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkDraft.cs | 9c7d91ab45a3a2b5a7a32582c79edc5f598ab663 | 8c1d7cb7602a46f2bffbc530f539c9456ddc8d15
OWED: Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkFiles.cs | 9c7d91ab45a3a2b5a7a32582c79edc5f598ab663 | 8c1d7cb7602a46f2bffbc530f539c9456ddc8d15
OWED: Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkIndex.cs | 9c7d91ab45a3a2b5a7a32582c79edc5f598ab663 | 8c1d7cb7602a46f2bffbc530f539c9456ddc8d15
OWED: Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs | 9c7d91ab45a3a2b5a7a32582c79edc5f598ab663 | 8c1d7cb7602a46f2bffbc530f539c9456ddc8d15
OWED: Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs | 9c7d91ab45a3a2b5a7a32582c79edc5f598ab663 | 8c1d7cb7602a46f2bffbc530f539c9456ddc8d15
OWED: Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs | 9c7d91ab45a3a2b5a7a32582c79edc5f598ab663 | 8c1d7cb7602a46f2bffbc530f539c9456ddc8d15
OWED: Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStrength.cs | 9c7d91ab45a3a2b5a7a32582c79edc5f598ab663 | 8c1d7cb7602a46f2bffbc530f539c9456ddc8d15
OWED: Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs | 9c7d91ab45a3a2b5a7a32582c79edc5f598ab663 | 8c1d7cb7602a46f2bffbc530f539c9456ddc8d15
OWED: Stryker.NET | src/Hamlet.RadioEngine/Cw/CwCheckReadings.cs | 9c7d91ab45a3a2b5a7a32582c79edc5f598ab663 | 8c1d7cb7602a46f2bffbc530f539c9456ddc8d15
PAID: Stryker.NET | src/Hamlet.RadioEngine/Capture/CaptureFeed.cs | 562bae0bdb9a652226931c93e1670d094508d886 | d41b8f169f7a23d6336c22e9a515da9e7eeb3347
PAID: Stryker.NET | src/Hamlet.RadioEngine/Capture/ContinuousCapture.cs | 562bae0bdb9a652226931c93e1670d094508d886 | d41b8f169f7a23d6336c22e9a515da9e7eeb3347
PAID: Stryker.NET | src/Hamlet.RadioEngine/Capture/CwAutoCapture.cs | 562bae0bdb9a652226931c93e1670d094508d886 | d41b8f169f7a23d6336c22e9a515da9e7eeb3347
PAID: Stryker.NET | src/Hamlet.RadioEngine/Capture/KeepAwake.cs | 562bae0bdb9a652226931c93e1670d094508d886 | d41b8f169f7a23d6336c22e9a515da9e7eeb3347
PAID: Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkDisk.cs | 562bae0bdb9a652226931c93e1670d094508d886 | d41b8f169f7a23d6336c22e9a515da9e7eeb3347
PAID: Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs | 562bae0bdb9a652226931c93e1670d094508d886 | d41b8f169f7a23d6336c22e9a515da9e7eeb3347
PAID: Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkWindows.cs | 562bae0bdb9a652226931c93e1670d094508d886 | d41b8f169f7a23d6336c22e9a515da9e7eeb3347
PAID: Stryker.NET | src/Hamlet.RadioEngine/Capture/WavPieceWriter.cs | 562bae0bdb9a652226931c93e1670d094508d886 | d41b8f169f7a23d6336c22e9a515da9e7eeb3347
PAID: Stryker.NET | src/Hamlet.RadioEngine/Cw/CwSenderGate.cs | 562bae0bdb9a652226931c93e1670d094508d886 | d41b8f169f7a23d6336c22e9a515da9e7eeb3347

| Tool | State | Result |
|---|---|---|
| Lizard | ran | 272 functions touched |
| Roslynator | ran | 35 files in 4 projects |
| AltCover | ran | 935 of 975 changed lines run by tests |
| Stryker.NET | owed | src/Hamlet.RadioEngine/Hamlet.RadioEngine.csproj: stopped: under 400 MB of memory left; 233 of 353 mutants on the changed lines caught in the rest |
| Cppcheck | n/a | no C or C++ changed |

| Finding | Tool | Where | What | Answer |
|---|---|---|---|---|
| F1 | AltCover | src/Hamlet.RadioEngine/Capture/LibraryGit.cs:146 | no test runs lines 146 to 147 |  |
| F2 | AltCover | src/Hamlet.RadioEngine/Capture/LibraryGit.cs:149 | no test runs this line |  |
| F3 | AltCover | src/Hamlet.RadioEngine/Capture/ParkFiles.cs:208 | no test runs lines 208 to 210 |  |
| F4 | AltCover | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:159 | no test runs lines 159 to 160 |  |
| F5 | AltCover | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:222 | no test runs lines 222 to 223 |  |
| F6 | AltCover | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:225 | no test runs this line |  |
| F7 | AltCover | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:267 | no test runs lines 267 to 268 |  |
| F8 | AltCover | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:270 | no test runs this line |  |
| F9 | AltCover | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:480 | no test runs lines 480 to 481 |  |
| F10 | AltCover | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:508 | no test runs lines 508 to 511 |  |
| F11 | AltCover | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:528 | no test runs lines 528 to 529 |  |
| F12 | AltCover | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:623 | no test runs lines 623 to 624 |  |
| F13 | AltCover | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:655 | no test runs lines 655 to 656 |  |
| F14 | AltCover | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:658 | no test runs this line |  |
| F15 | AltCover | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:722 | no test runs lines 722 to 723 |  |
| F16 | AltCover | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:734 | no test runs lines 734 to 735 |  |
| F17 | AltCover | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:742 | no test runs lines 742 to 743 |  |
| F18 | AltCover | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:773 | no test runs lines 773 to 774 |  |
| F19 | AltCover | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:788 | no test runs lines 788 to 789 |  |
| F20 | AltCover | src/Hamlet.RadioEngine/Capture/ParkLibrary.cs:797 | no test runs lines 797 to 798 |  |
| F21 | AltCover | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:478 | no test runs this line |  |
| F22 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:124 | Null coalescing mutation (remove left): no test notices it as `string.Empty` |  |
| F23 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:124 | String mutation: no test notices it as `"Stryker was here!"` |  |
| F24 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:125 | Null coalescing mutation (remove left): no test notices it as `ParkLibrary.OffWords` |  |
| F25 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:132 | AddAssignmentExpression to SubtractAssignmentExpression mutation: no test reaches it as `library.Sending.Changed -= OnSendingChanged` |  |
| F26 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:137 | AddAssignmentExpression to SubtractAssignmentExpression mutation: no test reaches it as `row.PropertyChanged -= (_, e) => { if (e.PropertyName == nameof(CaughtRow.IsDele` |  |
| F27 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:139 | Equality mutation: no test reaches it as `e.PropertyName != nameof(CaughtRow.IsDeleted)` |  |
| F28 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:141 | Statement mutation: no test reaches it as `;` |  |
| F29 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:160 | Statement mutation: no test notices it as `;` |  |
| F30 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:164 | SubtractAssignmentExpression to AddAssignmentExpression mutation: no test reaches it as `_library.Sending.Changed += OnSendingChanged` |  |
| F31 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:173 | Logical mutation: no test notices it as `_library is null && LibraryAddress.Trim() == _kept` |  |
| F32 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:173 | Equality mutation: no test notices it as `_library is not null` |  |
| F33 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:173 | Equality mutation: no test reaches it as `LibraryAddress.Trim() != _kept` |  |
| F34 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:179 | Statement mutation: no test reaches it as `;` |  |
| F35 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:186 | Equality mutation: no test reaches it as `Math.Abs(newValue.Length - (oldValue?.Length ?? 0)) < 1` |  |
| F36 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:186 | Equality mutation: no test reaches it as `Math.Abs(newValue.Length - (oldValue?.Length ?? 0)) >= 1` |  |
| F37 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:186 | Negate expression: no test reaches it as `!(Math.Abs(newValue.Length - (oldValue?.Length ?? 0)) > 1)` |  |
| F38 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:186 | Arithmetic mutation: no test reaches it as `newValue.Length + (oldValue?.Length ?? 0)` |  |
| F39 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:186 | Null coalescing mutation (remove left): no test reaches it as `0` |  |
| F40 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:188 | Statement mutation: no test reaches it as `;` |  |
| F41 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:196 | LogicalNotExpression to un-LogicalNotExpression mutation: no test notices it as `gone` |  |
| F42 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:198 | Statement mutation: no test reaches it as `;` |  |
| F43 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:77 | CoalesceAssignmentExpression to SimpleAssignmentExpression mutation: no test reaches it as `_park = OpenStation()` |  |
| F44 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:81 | LogicalNotExpression to un-LogicalNotExpression mutation: no test reaches it as `_liveIsBehind` |  |
| F45 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:83 | AddAssignmentExpression to SubtractAssignmentExpression mutation: no test reaches it as `park.Library.Changed -= () => AppEvents.CwLibrary(_telemetry, park.Library.State` |  |
| F46 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:131 | Equality mutation: no test reaches it as `_settings.LibraryAddress.Length < 0` |  |
| F47 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:131 | Equality mutation: no test reaches it as `_settings.LibraryAddress.Length >= 0` |  |
| F48 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:131 | Negate expression: no test reaches it as `!(_settings.LibraryAddress.Length > 0)` |  |
| F49 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:133 | Statement mutation: no test reaches it as `;` |  |
| F50 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:285 | Boolean mutation: no test reaches it as `false` |  |
| F51 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:309 | Conditional (true) mutation: no test reaches it as `(true?address.Trim() :string.Empty)` |  |
| F52 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:309 | Conditional (false) mutation: no test reaches it as `(false?address.Trim() :string.Empty)` |  |
| F53 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:309 | String mutation: no test reaches it as `"Stryker was here!"` |  |
| F54 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:310 | Statement mutation: no test reaches it as `;` |  |
| F55 | Stryker.NET | src/Hamlet.App/Views/CaughtWindow.axaml.cs:20 | Equality mutation: no test reaches it as `e.Key != Key.Enter` |  |
| F56 | Stryker.NET | src/Hamlet.App/Views/CaughtWindow.axaml.cs:22 | Statement mutation: no test reaches it as `;` |  |
| F57 | Stryker.NET | src/Hamlet.RadioEngine/Capture/CwAutoCapture.cs:28 | Logical mutation: no test reaches it as `Listening && InCw && !Scanning \|\| !Parked` |  |
| F58 | Stryker.NET | src/Hamlet.RadioEngine/Capture/CwAutoCapture.cs:28 | Logical mutation: no test reaches it as `Listening && InCw \|\| !Scanning` |  |
| F59 | Stryker.NET | src/Hamlet.RadioEngine/Capture/CwAutoCapture.cs:28 | Logical mutation: no test reaches it as `Listening \|\| InCw` |  |
| F60 | Stryker.NET | src/Hamlet.RadioEngine/Capture/CwAutoCapture.cs:28 | LogicalNotExpression to un-LogicalNotExpression mutation: no test reaches it as `Scanning` |  |
| F61 | Stryker.NET | src/Hamlet.RadioEngine/Capture/CwAutoCapture.cs:28 | LogicalNotExpression to un-LogicalNotExpression mutation: no test reaches it as `Parked` |  |
| F62 | Stryker.NET | src/Hamlet.RadioEngine/Capture/CwAutoCapture.cs:221 | String mutation: no test reaches it as `""` |  |
| F63 | Stryker.NET | src/Hamlet.RadioEngine/Capture/CwAutoCapture.cs:241 | Logical mutation: no test reaches it as `_w1aw is null && now.MayBegin && session is not null \|\| row is not null` |  |
| F64 | Stryker.NET | src/Hamlet.RadioEngine/Capture/CwAutoCapture.cs:241 | Logical mutation: no test reaches it as `_w1aw is null && now.MayBegin \|\| session is not null` |  |
| F65 | Stryker.NET | src/Hamlet.RadioEngine/Capture/CwAutoCapture.cs:241 | Logical mutation: no test reaches it as `_w1aw is null \|\| now.MayBegin` |  |
| F66 | Stryker.NET | src/Hamlet.RadioEngine/Capture/CwAutoCapture.cs:241 | Equality mutation: no test reaches it as `_w1aw is not null` |  |
| F67 | Stryker.NET | src/Hamlet.RadioEngine/Capture/CwAutoCapture.cs:241 | Equality mutation: no test reaches it as `session is null` |  |
| F68 | Stryker.NET | src/Hamlet.RadioEngine/Capture/CwAutoCapture.cs:241 | Equality mutation: no test reaches it as `row is null` |  |
| F69 | Stryker.NET | src/Hamlet.RadioEngine/Capture/CwAutoCapture.cs:269 | LogicalNotExpression to un-LogicalNotExpression mutation: no test reaches it as `now.MayBegin` |  |
| F70 | Stryker.NET | src/Hamlet.RadioEngine/Capture/KeepAwake.cs:55 | Bitwise mutation: no test notices it as `Continuous & SystemRequired` |  |
| F71 | Stryker.NET | src/Hamlet.RadioEngine/Capture/KeepAwake.cs:73 | Boolean mutation: no test notices it as `true` |  |
| F72 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkDisk.cs:42 | String mutation: no test notices it as `""` |  |
| F73 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkDisk.cs:45 | Equality mutation: no test notices it as `used + bytes >= cap` |  |
| F74 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:61 | Boolean mutation: no test notices it as `true` |  |
| F75 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:63 | String mutation: no test notices it as `"Stryker was here!"` |  |
| F76 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:111 | Conditional (true) mutation: no test notices it as `(true?$"the radio is in {_now.Radio.Mode}, not CW" :"the radio is not in CW")` |  |
| F77 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:111 | Equality mutation: no test notices it as `_now.Radio.Mode.Length >= 0` |  |
| F78 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:111 | String mutation: no test reaches it as `""` |  |
| F79 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:132 | Block removal mutation: no test reaches it as `{}` |  |
| F80 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:147 | PostIncrementExpression to PostDecrementExpression mutation: no test notices it as `again--` |  |
| F81 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:153 | Statement mutation: no test notices it as `;` |  |
| F82 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:169 | Statement mutation: no test notices it as `;` |  |
| F83 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:178 | Statement mutation: no test notices it as `;` |  |
| F84 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:185 | Equality mutation: no test notices it as `_capture is not { Ended: false }` |  |
| F85 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:185 | Boolean mutation: no test notices it as `true` |  |
| F86 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:191 | Conditional (true) mutation: no test notices it as `(true?Full() :null)` |  |
| F87 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:191 | Conditional (false) mutation: no test notices it as `(false?Full() :null)` |  |
| F88 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:194 | Statement mutation: no test notices it as `;` |  |
| F89 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:223 | Statement mutation: no test notices it as `;` |  |
| F90 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:236 | Null coalescing mutation (left to right): no test notices it as `before.Radio.FilterHz?? now.Radio.FilterHz` |  |
| F91 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:262 | Equality mutation: no test notices it as `_clock() - _cutAt > TimeSpan.FromSeconds(1)` |  |
| F92 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:265 | Conditional (true) mutation: no test notices it as `(true?"the dial moved" :"the radio's mode or filter changed")` |  |
| F93 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:265 | String mutation: no test notices it as `""` |  |
| F94 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:301 | Statement mutation: no test notices it as `;` |  |
| F95 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:302 | Statement mutation: no test notices it as `;` |  |
| F96 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:302 | String mutation: no test notices it as `""` |  |
| F97 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:308 | Null coalescing mutation (remove left): no test notices it as `true` |  |
| F98 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:308 | Boolean mutation: no test reaches it as `false` |  |
| F99 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:341 | Equality mutation: no test notices it as `_held.Count >= Held` |  |
| F100 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:392 | Logical mutation: no test notices it as `goesOn && rate == _inputRate \|\| first > _inputNext` |  |
| F101 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:392 | Logical mutation: no test notices it as `goesOn \|\| rate == _inputRate` |  |
| F102 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:392 | Equality mutation: no test notices it as `first >= _inputNext` |  |
| F103 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:428 | Logical mutation: no test notices it as `count <= 0 && _capture is null` |  |
| F104 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:428 | Equality mutation: no test notices it as `count < 0` |  |
| F105 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:441 | Statement mutation: no test notices it as `;` |  |
| F106 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:448 | Statement mutation: no test notices it as `;` |  |
| F107 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:460 | Statement mutation: no test notices it as `;` |  |
| F108 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:460 | String mutation: no test notices it as `""` |  |
| F109 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:472 | String mutation: no test notices it as `""` |  |
| F110 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:473 | String mutation: no test notices it as `$""` |  |
| F111 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:474 | String mutation: no test notices it as `$""` |  |
| F112 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:475 | String mutation: no test notices it as `""` |  |
| F113 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:476 | String mutation: no test notices it as `$""` |  |
| F114 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:477 | String mutation: no test reaches it as `""` |  |
| F115 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:478 | Conditional (true) mutation: no test notices it as `(true?_pieceRadio.Mode :"not read from the radio")` |  |
| F116 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:478 | Equality mutation: no test notices it as `_pieceRadio.Mode.Length >= 0` |  |
| F117 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:478 | String mutation: no test reaches it as `""` |  |
| F118 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:479 | String mutation: no test notices it as `""` |  |
| F119 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:479 | String mutation: no test reaches it as `""` |  |
| F120 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:494 | Equality mutation: no test notices it as `piece.CutReason is not null` |  |
| F121 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:496 | Statement mutation: no test notices it as `;` |  |
| F122 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:496 | String mutation: no test notices it as `$""` |  |
| F123 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:496 | Arithmetic mutation: no test notices it as `piece.Number - 1` |  |
| F124 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:499 | Equality mutation: no test notices it as `_sheet.Length >= 0` |  |
| F125 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:501 | Statement mutation: no test notices it as `;` |  |
| F126 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:501 | String mutation: no test notices it as `"Stryker was here!"` |  |
| F127 | Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkWindows.cs:27 | Statement mutation: no test notices it as `;` |  |
| F128 | Stryker.NET | src/Hamlet.RadioEngine/Capture/WavPieceWriter.cs:82 | Statement mutation: no test reaches it as `;` |  |
| F129 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwSenderGate.cs:336 | String mutation: no test reaches it as `$""` |  |
| F130 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwSenderGate.cs:336 | Arithmetic mutation: no test reaches it as `w.Average() / 1000` |  |
| F131 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwSenderGate.cs:336 | Linq method mutation (Average() to Min()): no test reaches it as `w.Min` |  |
| F132 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwSenderGate.cs:336 | Arithmetic mutation: no test reaches it as `CwPatternGate.Percentile(w, CwPatternGate.WordBottomShare) / 1000` |  |
| F133 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwSenderGate.cs:339 | String mutation: no test reaches it as `$""` |  |
| F134 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwSenderGate.cs:339 | Arithmetic mutation: no test reaches it as `letter.Average() / 1000` |  |
| F135 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwSenderGate.cs:339 | Linq method mutation (Average() to Min()): no test reaches it as `letter.Min` |  |
| F136 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwSenderGate.cs:339 | Arithmetic mutation: no test reaches it as `CwPatternGate.Percentile(letter, CwPatternGate.LetterTopShare) / 1000` |  |
| F137 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwSenderGate.cs:339 | Arithmetic mutation: no test reaches it as `lines.WordSeconds / 1000` |  |
| F138 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwSenderGate.cs:339 | Conditional (true) mutation: no test reaches it as `(true?$"; dah over dit {dahOverDit:0.00}" :string.Empty)` |  |
| F139 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwSenderGate.cs:339 | Conditional (false) mutation: no test reaches it as `(false?$"; dah over dit {dahOverDit:0.00}" :string.Empty)` |  |
| F140 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwSenderGate.cs:339 | String mutation: no test reaches it as `$""` |  |
| F141 | Stryker.NET | src/Hamlet.RadioEngine/Cw/CwSenderGate.cs:339 | String mutation: no test reaches it as `"Stryker was here!"` |  |
