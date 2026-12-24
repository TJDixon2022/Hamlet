# Outside tools: unit-607

Written by `tools/standard/code-check.py` (STD-DEC-035). Not edited by hand.

CHECKED: aae05bf8c66db2793bd9ee998a54b7da05d301c4
BASE: 562bae0bdb9a652226931c93e1670d094508d886
WHEN: 2026-12-24 11:52 -0500 on LabMachine, 42 min
FILTER: only the tests matching (FullyQualifiedName~TheSortersRulesTests|FullyQualifiedName~TheParkedSoundIsAllThereTests|FullyQualifiedName~OnePressOnAndOnePressOffTests|FullyQualifiedName~WhatWasCaughtOvernightTests|FullyQualifiedName~WhichStretchesAreKept|FullyQualifiedName~EveryW1awSessionIsCapturedTests|FullyQualifiedName~TheClustersAreOnTheSheetTests|FullyQualifiedName~ParkAndRecordIsOnePressTests|FullyQualifiedName~TheMorningListTests)&FullyQualifiedName!~TheSpeedIsNearWhatWasSent
FILE: src/Hamlet.App/App.axaml
FILE: src/Hamlet.App/Controls/CaughtText.cs
FILE: src/Hamlet.App/Settings/AppSettings.cs
FILE: src/Hamlet.App/Telemetry/AppEvents.cs
FILE: src/Hamlet.App/ViewModels/CaughtViewModel.cs
FILE: src/Hamlet.App/ViewModels/MainWindowViewModel.AutoCapture.cs
FILE: src/Hamlet.App/ViewModels/MainWindowViewModel.CatchScan.cs
FILE: src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs
FILE: src/Hamlet.App/ViewModels/MainWindowViewModel.cs
FILE: src/Hamlet.App/Views/CaughtWindow.axaml
FILE: src/Hamlet.App/Views/CaughtWindow.axaml.cs
FILE: src/Hamlet.App/Views/MainWindow.axaml
FILE: src/Hamlet.RadioEngine/Capture/CaptureFeed.cs
FILE: src/Hamlet.RadioEngine/Capture/ContinuousCapture.cs
FILE: src/Hamlet.RadioEngine/Capture/CwAutoCapture.cs
FILE: src/Hamlet.RadioEngine/Capture/KeepAwake.cs
FILE: src/Hamlet.RadioEngine/Capture/ParkCatches.cs
FILE: src/Hamlet.RadioEngine/Capture/ParkDisk.cs
FILE: src/Hamlet.RadioEngine/Capture/ParkFiles.cs
FILE: src/Hamlet.RadioEngine/Capture/ParkRecorder.cs
FILE: src/Hamlet.RadioEngine/Capture/ParkSorter.cs
FILE: src/Hamlet.RadioEngine/Capture/ParkStation.cs
FILE: src/Hamlet.RadioEngine/Capture/ParkWindows.cs
FILE: src/Hamlet.RadioEngine/Capture/WavPieceWriter.cs
FILE: src/Hamlet.RadioEngine/Cw/CwBackedReader.cs
FILE: src/Hamlet.RadioEngine/Cw/CwSenderGate.cs
FILE: tests/Hamlet.App.Tests/Views/EveryControlSaysWhatItDoesTests.cs
FILE: tests/Hamlet.App.Tests/Views/HowMuchTheApplicationSaysTests.cs
FILE: tests/Hamlet.App.Tests/Views/ParkAndRecordIsOnePressTests.cs
FILE: tests/Hamlet.App.Tests/Views/TheMorningListTests.cs
FILE: tests/Hamlet.RadioEngine.Tests/Capture/EveryW1awSessionIsCapturedTests.cs
FILE: tests/Hamlet.RadioEngine.Tests/Capture/OnePressOnAndOnePressOffTests.cs
FILE: tests/Hamlet.RadioEngine.Tests/Capture/ParkFolder.cs
FILE: tests/Hamlet.RadioEngine.Tests/Capture/ParkPieces.cs
FILE: tests/Hamlet.RadioEngine.Tests/Capture/TheLongNightTrace.cs
FILE: tests/Hamlet.RadioEngine.Tests/Capture/TheMorseIsKeptAndTheRestIsNotTests.cs
FILE: tests/Hamlet.RadioEngine.Tests/Capture/TheParkedSoundIsAllThereTests.cs
FILE: tests/Hamlet.RadioEngine.Tests/Capture/TheSortersRulesTests.cs
FILE: tests/Hamlet.RadioEngine.Tests/Capture/WhatACrashLeavesIsSortedTests.cs
FILE: tests/Hamlet.RadioEngine.Tests/Capture/WhatIsDeletedLeavesATraceTests.cs
FILE: tests/Hamlet.RadioEngine.Tests/Capture/WhatWasCaughtOvernightTests.cs
FILE: tests/Hamlet.RadioEngine.Tests/Cw/TheClustersAreOnTheSheetTests.cs
NOT READ BY ANY OF THE FIVE: .axaml
OWED: Stryker.NET | src/Hamlet.RadioEngine/Capture/CaptureFeed.cs | 562bae0bdb9a652226931c93e1670d094508d886 | aae05bf8c66db2793bd9ee998a54b7da05d301c4
OWED: Stryker.NET | src/Hamlet.RadioEngine/Capture/ContinuousCapture.cs | 562bae0bdb9a652226931c93e1670d094508d886 | aae05bf8c66db2793bd9ee998a54b7da05d301c4
OWED: Stryker.NET | src/Hamlet.RadioEngine/Capture/CwAutoCapture.cs | 562bae0bdb9a652226931c93e1670d094508d886 | aae05bf8c66db2793bd9ee998a54b7da05d301c4
OWED: Stryker.NET | src/Hamlet.RadioEngine/Capture/KeepAwake.cs | 562bae0bdb9a652226931c93e1670d094508d886 | aae05bf8c66db2793bd9ee998a54b7da05d301c4
OWED: Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkCatches.cs | 562bae0bdb9a652226931c93e1670d094508d886 | aae05bf8c66db2793bd9ee998a54b7da05d301c4
OWED: Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkDisk.cs | 562bae0bdb9a652226931c93e1670d094508d886 | aae05bf8c66db2793bd9ee998a54b7da05d301c4
OWED: Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkFiles.cs | 562bae0bdb9a652226931c93e1670d094508d886 | aae05bf8c66db2793bd9ee998a54b7da05d301c4
OWED: Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs | 562bae0bdb9a652226931c93e1670d094508d886 | aae05bf8c66db2793bd9ee998a54b7da05d301c4
OWED: Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkSorter.cs | 562bae0bdb9a652226931c93e1670d094508d886 | aae05bf8c66db2793bd9ee998a54b7da05d301c4
OWED: Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkStation.cs | 562bae0bdb9a652226931c93e1670d094508d886 | aae05bf8c66db2793bd9ee998a54b7da05d301c4
OWED: Stryker.NET | src/Hamlet.RadioEngine/Capture/ParkWindows.cs | 562bae0bdb9a652226931c93e1670d094508d886 | aae05bf8c66db2793bd9ee998a54b7da05d301c4
OWED: Stryker.NET | src/Hamlet.RadioEngine/Capture/WavPieceWriter.cs | 562bae0bdb9a652226931c93e1670d094508d886 | aae05bf8c66db2793bd9ee998a54b7da05d301c4
OWED: Stryker.NET | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs | 562bae0bdb9a652226931c93e1670d094508d886 | aae05bf8c66db2793bd9ee998a54b7da05d301c4
OWED: Stryker.NET | src/Hamlet.RadioEngine/Cw/CwSenderGate.cs | 562bae0bdb9a652226931c93e1670d094508d886 | aae05bf8c66db2793bd9ee998a54b7da05d301c4

| Tool | State | Result |
|---|---|---|
| Lizard | ran | 361 functions touched; 27 already over 15, not made worse |
| Roslynator | ran | 39 files in 4 projects |
| AltCover | ran | 1242 of 1380 changed lines run by tests |
| Stryker.NET | owed | src/Hamlet.RadioEngine/Hamlet.RadioEngine.csproj: stopped at its time limit; 4 of 258 mutants on the changed lines caught in the rest |
| Cppcheck | n/a | no C or C++ changed |

| Finding | Tool | Where | What | Answer |
|---|---|---|---|---|
| F1 | Lizard | src/Hamlet.RadioEngine/Capture/CwAutoCapture.cs:209 | complexity 22, over 15, was 20: CwAutoCapture::RowAt( _table , hz , now . FilterWidthHz) |  |
| F2 | Roslynator | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:185 | RCS1146 Use conditional access |  |
| F3 | Roslynator | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:239 | RCS1075 Avoid empty catch clause that catches System.Exception |  |
| F4 | Roslynator | src/Hamlet.RadioEngine/Capture/KeepAwake.cs:78 | SYSLIB1054 Use 'LibraryImportAttribute' instead of 'DllImportAttribute' to generate P/Invoke marshalling code at compile time |  |
| F5 | Roslynator | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:462 | RCS1075 Avoid empty catch clause that catches System.Exception |  |
| F6 | Roslynator | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:406 | RCS1077 Optimize LINQ method call |  |
| F7 | Roslynator | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:531 | RCS1075 Avoid empty catch clause that catches System.Exception |  |
| F8 | Roslynator | src/Hamlet.RadioEngine/Capture/ParkStation.cs:318 | RCS1075 Avoid empty catch clause that catches System.Exception |  |
| F9 | Roslynator | tests/Hamlet.RadioEngine.Tests/Capture/TheLongNightTrace.cs:140 | RCS1077 Optimize LINQ method call |  |
| F10 | Roslynator | tests/Hamlet.RadioEngine.Tests/Capture/TheParkedSoundIsAllThereTests.cs:153 | RCS1077 Optimize LINQ method call |  |
| F11 | Roslynator | tests/Hamlet.RadioEngine.Tests/Capture/TheParkedSoundIsAllThereTests.cs:353 | SYSLIB1054 Use 'LibraryImportAttribute' instead of 'DllImportAttribute' to generate P/Invoke marshalling code at compile time |  |
| F12 | AltCover | src/Hamlet.App/Controls/CaughtText.cs:32 | no test runs this line |  |
| F13 | AltCover | src/Hamlet.App/Controls/CaughtText.cs:39 | no test runs this line |  |
| F14 | AltCover | src/Hamlet.App/Controls/CaughtText.cs:89 | no test runs lines 89 to 91 |  |
| F15 | AltCover | src/Hamlet.App/Settings/AppSettings.cs:1024 | no test runs this line |  |
| F16 | AltCover | src/Hamlet.App/Settings/AppSettings.cs:1032 | no test runs this line |  |
| F17 | AltCover | src/Hamlet.App/Settings/AppSettings.cs:1035 | no test runs this line |  |
| F18 | AltCover | src/Hamlet.App/ViewModels/CaughtViewModel.cs:88 | no test runs lines 88 to 90 |  |
| F19 | AltCover | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:71 | no test runs this line |  |
| F20 | AltCover | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:74 | no test runs this line |  |
| F21 | AltCover | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:108 | no test runs lines 108 to 110 |  |
| F22 | AltCover | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:192 | no test runs lines 192 to 193 |  |
| F23 | AltCover | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:199 | no test runs lines 199 to 201 |  |
| F24 | AltCover | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:204 | no test runs this line |  |
| F25 | AltCover | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:206 | no test runs lines 206 to 208 |  |
| F26 | AltCover | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:239 | no test runs lines 239 to 240 |  |
| F27 | AltCover | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:242 | no test runs this line |  |
| F28 | AltCover | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:248 | no test runs lines 248 to 249 |  |
| F29 | AltCover | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:251 | no test runs lines 251 to 253 |  |
| F30 | AltCover | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:256 | no test runs lines 256 to 257 |  |
| F31 | AltCover | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:259 | no test runs lines 259 to 261 |  |
| F32 | AltCover | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:273 | no test runs lines 273 to 274 |  |
| F33 | AltCover | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:276 | no test runs this line |  |
| F34 | AltCover | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:309 | no test runs lines 309 to 312 |  |
| F35 | AltCover | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:315 | no test runs this line |  |
| F36 | AltCover | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:318 | no test runs lines 318 to 320 |  |
| F37 | AltCover | src/Hamlet.App/ViewModels/MainWindowViewModel.cs:9887 | no test runs this line |  |
| F38 | AltCover | src/Hamlet.App/Views/CaughtWindow.axaml.cs:12 | no test runs this line |  |
| F39 | AltCover | src/Hamlet.RadioEngine/Capture/KeepAwake.cs:57 | no test runs lines 57 to 59 |  |
| F40 | AltCover | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:120 | no test runs lines 120 to 121 |  |
| F41 | AltCover | src/Hamlet.RadioEngine/Capture/ParkCatches.cs:123 | no test runs this line |  |
| F42 | AltCover | src/Hamlet.RadioEngine/Capture/ParkFiles.cs:131 | no test runs lines 131 to 132 |  |
| F43 | AltCover | src/Hamlet.RadioEngine/Capture/ParkFiles.cs:134 | no test runs this line |  |
| F44 | AltCover | src/Hamlet.RadioEngine/Capture/ParkFiles.cs:156 | no test runs lines 156 to 157 |  |
| F45 | AltCover | src/Hamlet.RadioEngine/Capture/ParkFiles.cs:162 | no test runs lines 162 to 165 |  |
| F46 | AltCover | src/Hamlet.RadioEngine/Capture/ParkFiles.cs:201 | no test runs lines 201 to 203 |  |
| F47 | AltCover | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:132 | no test runs lines 132 to 133 |  |
| F48 | AltCover | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:462 | no test runs lines 462 to 463 |  |
| F49 | AltCover | src/Hamlet.RadioEngine/Capture/ParkRecorder.cs:465 | no test runs this line |  |
| F50 | AltCover | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:100 | no test runs lines 100 to 101 |  |
| F51 | AltCover | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:147 | no test runs lines 147 to 148 |  |
| F52 | AltCover | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:315 | no test runs lines 315 to 322 |  |
| F53 | AltCover | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:371 | no test runs lines 371 to 373 |  |
| F54 | AltCover | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:395 | no test runs lines 395 to 399 |  |
| F55 | AltCover | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:495 | no test runs lines 495 to 497 |  |
| F56 | AltCover | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:509 | no test runs lines 509 to 510 |  |
| F57 | AltCover | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:512 | no test runs this line |  |
| F58 | AltCover | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:523 | no test runs lines 523 to 524 |  |
| F59 | AltCover | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:531 | no test runs lines 531 to 532 |  |
| F60 | AltCover | src/Hamlet.RadioEngine/Capture/ParkSorter.cs:534 | no test runs this line |  |
| F61 | AltCover | src/Hamlet.RadioEngine/Capture/ParkStation.cs:254 | no test runs this line |  |
| F62 | AltCover | src/Hamlet.RadioEngine/Capture/ParkStation.cs:260 | no test runs this line |  |
| F63 | AltCover | src/Hamlet.RadioEngine/Capture/ParkStation.cs:318 | no test runs lines 318 to 319 |  |
| F64 | AltCover | src/Hamlet.RadioEngine/Capture/ParkStation.cs:321 | no test runs this line |  |
| F65 | AltCover | src/Hamlet.RadioEngine/Capture/WavPieceWriter.cs:81 | no test runs lines 81 to 82 |  |
| F66 | AltCover | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:36 | no test runs this line |  |
| F67 | AltCover | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:40 | no test runs lines 40 to 45 |  |
| F68 | AltCover | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:47 | no test runs lines 47 to 48 |  |
| F69 | AltCover | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:52 | no test runs lines 52 to 56 |  |
| F70 | AltCover | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:59 | no test runs lines 59 to 61 |  |
| F71 | AltCover | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:63 | no test runs lines 63 to 65 |  |
| F72 | AltCover | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:67 | no test runs lines 67 to 69 |  |
| F73 | AltCover | src/Hamlet.RadioEngine/Cw/CwBackedReader.cs:72 | no test runs lines 72 to 74 |  |
| F74 | Stryker.NET | src/Hamlet.App/Controls/CaughtText.cs:55 | String mutation: no test reaches it as `"Stryker was here!"` |  |
| F75 | Stryker.NET | src/Hamlet.App/Controls/CaughtText.cs:56 | Boolean mutation: no test reaches it as `false` |  |
| F76 | Stryker.NET | src/Hamlet.App/Controls/CaughtText.cs:60 | Equality mutation: no test reaches it as `text.Length < 0` |  |
| F77 | Stryker.NET | src/Hamlet.App/Controls/CaughtText.cs:60 | Equality mutation: no test reaches it as `text.Length >= 0` |  |
| F78 | Stryker.NET | src/Hamlet.App/Controls/CaughtText.cs:60 | Negate expression: no test reaches it as `!(text.Length > 0)` |  |
| F79 | Stryker.NET | src/Hamlet.App/Controls/CaughtText.cs:64 | LogicalNotExpression to un-LogicalNotExpression mutation: no test reaches it as `solid` |  |
| F80 | Stryker.NET | src/Hamlet.App/Controls/CaughtText.cs:65 | Block removal mutation: no test reaches it as `{}` |  |
| F81 | Stryker.NET | src/Hamlet.App/Controls/CaughtText.cs:69 | Statement mutation: no test reaches it as `;` |  |
| F82 | Stryker.NET | src/Hamlet.App/Controls/CaughtText.cs:72 | String mutation: no test reaches it as `"Stryker was here!"` |  |
| F83 | Stryker.NET | src/Hamlet.App/Controls/CaughtText.cs:75 | Null coalescing mutation (remove left): no test reaches it as `[]` |  |
| F84 | Stryker.NET | src/Hamlet.App/Controls/CaughtText.cs:75 | Null coalescing mutation (remove right): no test reaches it as `Letters` |  |
| F85 | Stryker.NET | src/Hamlet.App/Controls/CaughtText.cs:77 | Logical mutation: no test reaches it as `letter.T != " " \|\| letter.Backed != solid` |  |
| F86 | Stryker.NET | src/Hamlet.App/Controls/CaughtText.cs:77 | Negate expression: no test reaches it as `!(letter.T != " " && letter.Backed != solid)` |  |
| F87 | Stryker.NET | src/Hamlet.App/Controls/CaughtText.cs:77 | Equality mutation: no test reaches it as `letter.T == " "` |  |
| F88 | Stryker.NET | src/Hamlet.App/Controls/CaughtText.cs:77 | String mutation: no test reaches it as `""` |  |
| F89 | Stryker.NET | src/Hamlet.App/Controls/CaughtText.cs:77 | Equality mutation: no test reaches it as `letter.Backed == solid` |  |
| F90 | Stryker.NET | src/Hamlet.App/Controls/CaughtText.cs:79 | Statement mutation: no test reaches it as `;` |  |
| F91 | Stryker.NET | src/Hamlet.App/Controls/CaughtText.cs:86 | Statement mutation: no test reaches it as `;` |  |
| F92 | Stryker.NET | src/Hamlet.App/Controls/CaughtText.cs:88 | Negate expression: no test reaches it as `!(GoesOn)` |  |
| F93 | Stryker.NET | src/Hamlet.App/Controls/CaughtText.cs:90 | Statement mutation: no test reaches it as `;` |  |
| F94 | Stryker.NET | src/Hamlet.App/Controls/CaughtText.cs:90 | String mutation: no test reaches it as `""` |  |
| F95 | Stryker.NET | src/Hamlet.App/Settings/AppSettings.cs:1032 | Statement mutation: no test reaches it as `;` |  |
| F96 | Stryker.NET | src/Hamlet.App/Telemetry/AppEvents.cs:1950 | String mutation: no test reaches it as `""` |  |
| F97 | Stryker.NET | src/Hamlet.App/Telemetry/AppEvents.cs:1951 | Object initializer mutation: no test reaches it as `new Dictionary<string, object?> {}` |  |
| F98 | Stryker.NET | src/Hamlet.App/Telemetry/AppEvents.cs:1953 | String mutation: no test reaches it as `""` |  |
| F99 | Stryker.NET | src/Hamlet.App/Telemetry/AppEvents.cs:1954 | String mutation: no test reaches it as `""` |  |
| F100 | Stryker.NET | src/Hamlet.App/Telemetry/AppEvents.cs:1955 | String mutation: no test reaches it as `""` |  |
| F101 | Stryker.NET | src/Hamlet.App/Telemetry/AppEvents.cs:1955 | Object initializer mutation: no test reaches it as `new Dictionary<string, object?> {}` |  |
| F102 | Stryker.NET | src/Hamlet.App/Telemetry/AppEvents.cs:1957 | String mutation: no test reaches it as `""` |  |
| F103 | Stryker.NET | src/Hamlet.App/Telemetry/AppEvents.cs:1958 | String mutation: no test reaches it as `""` |  |
| F104 | Stryker.NET | src/Hamlet.App/Telemetry/AppEvents.cs:1959 | String mutation: no test reaches it as `""` |  |
| F105 | Stryker.NET | src/Hamlet.App/Telemetry/AppEvents.cs:1960 | String mutation: no test reaches it as `""` |  |
| F106 | Stryker.NET | src/Hamlet.App/Telemetry/AppEvents.cs:1963 | Conditional (true) mutation: no test reaches it as `(true?TelemetryLevel.Warn :TelemetryLevel.Info)` |  |
| F107 | Stryker.NET | src/Hamlet.App/Telemetry/AppEvents.cs:1963 | Conditional (false) mutation: no test reaches it as `(false?TelemetryLevel.Warn :TelemetryLevel.Info)` |  |
| F108 | Stryker.NET | src/Hamlet.App/Telemetry/AppEvents.cs:1963 | Equality mutation: no test reaches it as `state.Doing != "stopped"` |  |
| F109 | Stryker.NET | src/Hamlet.App/Telemetry/AppEvents.cs:1963 | String mutation: no test reaches it as `""` |  |
| F110 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:26 | Linq method mutation (SkipWhile() to TakeWhile()): no test reaches it as `caught.Letters.TakeWhile` |  |
| F111 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:26 | Equality mutation: no test reaches it as `l.T != " "` |  |
| F112 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:26 | String mutation: no test reaches it as `""` |  |
| F113 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:28 | String mutation: no test reaches it as `""` |  |
| F114 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:29 | String mutation: no test reaches it as `""` |  |
| F115 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:31 | String mutation: no test reaches it as `""` |  |
| F116 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:33 | String mutation: no test reaches it as `$""` |  |
| F117 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:33 | String mutation: no test reaches it as `""` |  |
| F118 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:34 | String mutation: no test reaches it as `$""` |  |
| F119 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:36 | Conditional (true) mutation: no test reaches it as `(true?string.Join(", ", calls) :"no callsign heard clearly")` |  |
| F120 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:36 | Conditional (false) mutation: no test reaches it as `(false?string.Join(", ", calls) :"no callsign heard clearly")` |  |
| F121 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:36 | Equality mutation: no test reaches it as `calls.Count < 0` |  |
| F122 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:36 | Equality mutation: no test reaches it as `calls.Count >= 0` |  |
| F123 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:36 | String mutation: no test reaches it as `""` |  |
| F124 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:36 | String mutation: no test reaches it as `""` |  |
| F125 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:37 | Linq method mutation (Take() to Skip()): no test reaches it as `letters.Skip` |  |
| F126 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:38 | Equality mutation: no test reaches it as `letters.Count < LettersShown` |  |
| F127 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:38 | Equality mutation: no test reaches it as `letters.Count >= LettersShown` |  |
| F128 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:65 | Conditional (true) mutation: no test reaches it as `(true?"Undo" :"Delete")` |  |
| F129 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:65 | Conditional (false) mutation: no test reaches it as `(false?"Undo" :"Delete")` |  |
| F130 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:65 | String mutation: no test reaches it as `""` |  |
| F131 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:65 | String mutation: no test reaches it as `""` |  |
| F132 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:68 | Conditional (true) mutation: no test reaches it as `(true?0.4 :1)` |  |
| F133 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:68 | Conditional (false) mutation: no test reaches it as `(false?0.4 :1)` |  |
| F134 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:74 | LogicalNotExpression to un-LogicalNotExpression mutation: no test reaches it as `IsDeleted` |  |
| F135 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:77 | Conditional (true) mutation: no test reaches it as `(true?$"{seconds:0} s" :$"{(int)(seconds / 60)} min {(int)seconds % 60} s")` |  |
| F136 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:77 | Conditional (false) mutation: no test reaches it as `(false?$"{seconds:0} s" :$"{(int)(seconds / 60)} min {(int)seconds % 60} s")` |  |
| F137 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:77 | Equality mutation: no test reaches it as `seconds > 60` |  |
| F138 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:77 | Equality mutation: no test reaches it as `seconds <= 60` |  |
| F139 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:77 | String mutation: no test reaches it as `$""` |  |
| F140 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:77 | String mutation: no test reaches it as `$""` |  |
| F141 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:77 | Arithmetic mutation: no test reaches it as `seconds * 60` |  |
| F142 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:77 | Arithmetic mutation: no test reaches it as `(int)seconds * 60` |  |
| F143 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:88 | String mutation: no test reaches it as `"Stryker was here!"` |  |
| F144 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:99 | Statement mutation: no test reaches it as `;` |  |
| F145 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:119 | Conditional (true) mutation: no test reaches it as `(true?string.Empty :left == 1 ? " One piece is still being sorted." : $" {left} ` |  |
| F146 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:119 | Conditional (false) mutation: no test reaches it as `(false?string.Empty :left == 1 ? " One piece is still being sorted." : $" {left}` |  |
| F147 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:119 | Equality mutation: no test reaches it as `left != 0` |  |
| F148 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:119 | String mutation: no test reaches it as `"Stryker was here!"` |  |
| F149 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:119 | Conditional (true) mutation: no test reaches it as `(true?" One piece is still being sorted." :$" {left} pieces are still being sort` |  |
| F150 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:119 | Conditional (false) mutation: no test reaches it as `(false?" One piece is still being sorted." :$" {left} pieces are still being sor` |  |
| F151 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:119 | Equality mutation: no test reaches it as `left != 1` |  |
| F152 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:119 | String mutation: no test reaches it as `""` |  |
| F153 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:119 | String mutation: no test reaches it as `$""` |  |
| F154 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:123 | Conditional (true) mutation: no test reaches it as `(true?"Nothing has been sorted yet." + sorting :"Nothing has been recorded yet. ` |  |
| F155 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:123 | Conditional (false) mutation: no test reaches it as `(false?"Nothing has been sorted yet." + sorting :"Nothing has been recorded yet.` |  |
| F156 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:123 | Equality mutation: no test reaches it as `left < 0` |  |
| F157 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:123 | Equality mutation: no test reaches it as `left >= 0` |  |
| F158 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:123 | String mutation: no test reaches it as `""` |  |
| F159 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:123 | String mutation: no test reaches it as `""` |  |
| F160 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:126 | String mutation: no test reaches it as `""` |  |
| F161 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:127 | Conditional (true) mutation: no test reaches it as `(true?string.Join(" and ", where) :$"{where.Count} frequencies")` |  |
| F162 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:127 | Conditional (false) mutation: no test reaches it as `(false?string.Join(" and ", where) :$"{where.Count} frequencies")` |  |
| F163 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:127 | Equality mutation: no test reaches it as `where.Count > 3` |  |
| F164 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:127 | Equality mutation: no test reaches it as `where.Count < 3` |  |
| F165 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:127 | String mutation: no test reaches it as `""` |  |
| F166 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:127 | String mutation: no test reaches it as `$""` |  |
| F167 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:128 | String mutation: no test reaches it as `""` |  |
| F168 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:129 | Conditional (true) mutation: no test reaches it as `(true?$" {ParkStation.Length(TimeSpan.FromSeconds(night.KeptWholeSeconds))} coul` |  |
| F169 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:129 | Conditional (false) mutation: no test reaches it as `(false?$" {ParkStation.Length(TimeSpan.FromSeconds(night.KeptWholeSeconds))} cou` |  |
| F170 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:129 | Equality mutation: no test reaches it as `night.KeptWholeSeconds < 0` |  |
| F171 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:129 | Equality mutation: no test reaches it as `night.KeptWholeSeconds >= 0` |  |
| F172 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:129 | String mutation: no test reaches it as `$""` |  |
| F173 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:129 | String mutation: no test reaches it as `"Stryker was here!"` |  |
| F174 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:131 | Negate expression: no test reaches it as `!(night.Pieces.All(p => p.Kept.Count == 0))` |  |
| F175 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:131 | Linq method mutation (All() to Any()): no test reaches it as `night.Pieces.Any` |  |
| F176 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:131 | Equality mutation: no test reaches it as `p.Kept.Count != 0` |  |
| F177 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:133 | String mutation: no test reaches it as `$""` |  |
| F178 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:136 | String mutation: no test reaches it as `$""` |  |
| F179 | Stryker.NET | src/Hamlet.App/ViewModels/CaughtViewModel.cs:137 | String mutation: no test reaches it as `$""` |  |
| F180 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.AutoCapture.cs:102 | Statement mutation: no test reaches it as `;` |  |
| F181 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.AutoCapture.cs:102 | String mutation: no test reaches it as `"Stryker was here!"` |  |
| F182 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.AutoCapture.cs:102 | String mutation: no test reaches it as `"Stryker was here!"` |  |
| F183 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.AutoCapture.cs:157 | Null coalescing mutation (remove left): no test reaches it as `0` |  |
| F184 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.AutoCapture.cs:169 | Statement mutation: no test reaches it as `;` |  |
| F185 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.CatchScan.cs:98 | Negate expression: no test reaches it as `!(ParkIsOn)` |  |
| F186 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.CatchScan.cs:100 | Statement mutation: no test reaches it as `;` |  |
| F187 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.CatchScan.cs:101 | Statement mutation: no test reaches it as `;` |  |
| F188 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:45 | String mutation: no test reaches it as `"Stryker was here!"` |  |
| F189 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:45 | String mutation: no test reaches it as `"Stryker was here!"` |  |
| F190 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:46 | String mutation: no test reaches it as `"Stryker was here!"` |  |
| F191 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:62 | Conditional (true) mutation: no test reaches it as `(true?$"Caught · {CaughtNew} new" :"Caught")` |  |
| F192 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:62 | Conditional (false) mutation: no test reaches it as `(false?$"Caught · {CaughtNew} new" :"Caught")` |  |
| F193 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:62 | Equality mutation: no test reaches it as `CaughtNew < 0` |  |
| F194 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:62 | Equality mutation: no test reaches it as `CaughtNew >= 0` |  |
| F195 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:62 | String mutation: no test reaches it as `$""` |  |
| F196 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:62 | String mutation: no test reaches it as `""` |  |
| F197 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:65 | Conditional (true) mutation: no test reaches it as `(true?"Stop recording" :"Park & record")` |  |
| F198 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:65 | Conditional (false) mutation: no test reaches it as `(false?"Stop recording" :"Park & record")` |  |
| F199 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:65 | String mutation: no test reaches it as `""` |  |
| F200 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:65 | String mutation: no test reaches it as `""` |  |
| F201 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:68 | String mutation: no test reaches it as `""` |  |
| F202 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:77 | CoalesceAssignmentExpression to SimpleAssignmentExpression mutation: no test reaches it as `_park = MakePark(() => !_liveIsBehind)` |  |
| F203 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:77 | LogicalNotExpression to un-LogicalNotExpression mutation: no test reaches it as `_liveIsBehind` |  |
| F204 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:83 | Negate expression: no test reaches it as `!(ParkIsOn)` |  |
| F205 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:85 | Statement mutation: no test reaches it as `;` |  |
| F206 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:86 | Statement mutation: no test reaches it as `;` |  |
| F207 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:89 | Negate expression: no test reaches it as `!(IsCatchScanning)` |  |
| F208 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:91 | Statement mutation: no test reaches it as `;` |  |
| F209 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:91 | String mutation: no test reaches it as `""` |  |
| F210 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:92 | Statement mutation: no test reaches it as `;` |  |
| F211 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:96 | Logical mutation: no test reaches it as `!IsConnected \|\| !string.IsNullOrWhiteSpace(SelectedPort)` |  |
| F212 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:96 | Negate expression: no test reaches it as `!(!IsConnected && !string.IsNullOrWhiteSpace(SelectedPort))` |  |
| F213 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:96 | LogicalNotExpression to un-LogicalNotExpression mutation: no test reaches it as `IsConnected` |  |
| F214 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:96 | LogicalNotExpression to un-LogicalNotExpression mutation: no test reaches it as `string.IsNullOrWhiteSpace(SelectedPort)` |  |
| F215 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:96 | String mutation: no test reaches it as `(SelectedPort!=null)` |  |
| F216 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:96 | String mutation: no test reaches it as `(SelectedPort!="")` |  |
| F217 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:96 | String mutation: no test reaches it as `(SelectedPort.Trim()!="")` |  |
| F218 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:98 | Statement mutation: no test reaches it as `;` |  |
| F219 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:101 | LogicalNotExpression to un-LogicalNotExpression mutation: no test reaches it as `IsConnected` |  |
| F220 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:103 | Statement mutation: no test reaches it as `;` |  |
| F221 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:103 | String mutation: no test reaches it as `""` |  |
| F222 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:104 | Statement mutation: no test reaches it as `;` |  |
| F223 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:107 | LogicalNotExpression to un-LogicalNotExpression mutation: no test reaches it as `IsDecoding` |  |
| F224 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:109 | Statement mutation: no test reaches it as `;` |  |
| F225 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:113 | String mutation: no test reaches it as `"Stryker was here!"` |  |
| F226 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:114 | Statement mutation: no test reaches it as `;` |  |
| F227 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:120 | Statement mutation: no test reaches it as `;` |  |
| F228 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:122 | Logical mutation: no test reaches it as `_settings.ParkAndRecord \|\| TurnParkOn()` |  |
| F229 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:122 | Negate expression: no test reaches it as `!(_settings.ParkAndRecord && TurnParkOn())` |  |
| F230 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:124 | Statement mutation: no test reaches it as `;` |  |
| F231 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:124 | String mutation: no test reaches it as `""` |  |
| F232 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:127 | Statement mutation: no test reaches it as `;` |  |
| F233 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:132 | Equality mutation: no test reaches it as `Park.TurnOn() is not null` |  |
| F234 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:134 | Statement mutation: no test reaches it as `;` |  |
| F235 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:136 | Negate expression: no test reaches it as `!(on)` |  |
| F236 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:139 | String mutation: no test reaches it as `"Stryker was here!"` |  |
| F237 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:140 | Statement mutation: no test reaches it as `;` |  |
| F238 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:143 | Statement mutation: no test reaches it as `;` |  |
| F239 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:144 | Statement mutation: no test reaches it as `;` |  |
| F240 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:151 | Statement mutation: no test reaches it as `;` |  |
| F241 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:151 | String mutation: no test reaches it as `""` |  |
| F242 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:152 | Statement mutation: no test reaches it as `;` |  |
| F243 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:153 | Statement mutation: no test reaches it as `;` |  |
| F244 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:153 | Boolean mutation: no test reaches it as `true` |  |
| F245 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:154 | Statement mutation: no test reaches it as `;` |  |
| F246 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:162 | Equality mutation: no test reaches it as `_rigMonitor is null` |  |
| F247 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:164 | Logical mutation: no test reaches it as `_windowVisible && on` |  |
| F248 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:168 | Statement mutation: no test reaches it as `;` |  |
| F249 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:175 | LogicalNotExpression to un-LogicalNotExpression mutation: no test reaches it as `ParkIsOn` |  |
| F250 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:177 | Statement mutation: no test reaches it as `;` |  |
| F251 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:180 | Logical mutation: no test reaches it as `source is { IsSimulated: false } \|\| _settings.ParkedDevice.Length == 0` |  |
| F252 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:180 | Negate expression: no test reaches it as `!(source is { IsSimulated: false } && _settings.ParkedDevice.Length == 0)` |  |
| F253 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:180 | Equality mutation: no test reaches it as `source is not { IsSimulated: false }` |  |
| F254 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:180 | Boolean mutation: no test reaches it as `true` |  |
| F255 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:180 | Equality mutation: no test reaches it as `_settings.ParkedDevice.Length != 0` |  |
| F256 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:181 | Block removal mutation: no test reaches it as `{}` |  |
| F257 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:185 | Statement mutation: no test reaches it as `;` |  |
| F258 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:185 | Conditional (true) mutation: no test reaches it as `(true?source :null)` |  |
| F259 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:185 | Conditional (false) mutation: no test reaches it as `(false?source :null)` |  |
| F260 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:185 | Logical mutation: no test reaches it as `source is null \|\| source.IsSimulated && source.DeviceName == _settings.ParkedDev` |  |
| F261 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:185 | Logical mutation: no test reaches it as `source is null && source.IsSimulated` |  |
| F262 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:185 | Equality mutation: no test reaches it as `source is not null` |  |
| F263 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:185 | Equality mutation: no test reaches it as `source.DeviceName != _settings.ParkedDevice` |  |
| F264 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:196 | Equality mutation: no test reaches it as `_envelope?.DimmingInForce != CwDimming.ChecksBehind` |  |
| F265 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:198 | Negate expression: no test reaches it as `!(park.Tick(ParkConditionsNow()))` |  |
| F266 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:200 | Statement mutation: no test reaches it as `;` |  |
| F267 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:203 | Logical mutation: no test reaches it as `ParkIsOn \|\| !park.On` |  |
| F268 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:203 | Negate expression: no test reaches it as `!(ParkIsOn && !park.On)` |  |
| F269 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:203 | LogicalNotExpression to un-LogicalNotExpression mutation: no test reaches it as `park.On` |  |
| F270 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:206 | Statement mutation: no test reaches it as `;` |  |
| F271 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:207 | Statement mutation: no test reaches it as `;` |  |
| F272 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:207 | Boolean mutation: no test reaches it as `true` |  |
| F273 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:210 | Equality mutation: no test reaches it as `park.State == _parkSaid` |  |
| F274 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:213 | Statement mutation: no test reaches it as `;` |  |
| F275 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:216 | Statement mutation: no test reaches it as `;` |  |
| F276 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:218 | Equality mutation: no test reaches it as `_caughtCounted == (park.Kept, park.Left)` |  |
| F277 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:219 | Block removal mutation: no test reaches it as `{}` |  |
| F278 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:224 | Logical mutation: no test reaches it as `!park.On \|\| park.Left == 0` |  |
| F279 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:224 | Negate expression: no test reaches it as `!(!park.On && park.Left == 0)` |  |
| F280 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:224 | LogicalNotExpression to un-LogicalNotExpression mutation: no test reaches it as `park.On` |  |
| F281 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:224 | Equality mutation: no test reaches it as `park.Left != 0` |  |
| F282 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:226 | Statement mutation: no test reaches it as `;` |  |
| F283 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:237 | Boolean mutation: no test reaches it as `false` |  |
| F284 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:251 | Equality mutation: no test reaches it as `owner is not null` |  |
| F285 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:253 | Statement mutation: no test reaches it as `;` |  |
| F286 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:259 | Object initializer mutation: no test reaches it as `new Views.CaughtWindow {}` |  |
| F287 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:260 | Statement mutation: no test reaches it as `;` |  |
| F288 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:267 | Null coalescing mutation (remove left): no test reaches it as `0` |  |
| F289 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:271 | Boolean mutation: no test reaches it as `false` |  |
| F290 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:274 | Block removal mutation: no test reaches it as `{}` |  |
| F291 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:285 | Statement mutation: no test reaches it as `;` |  |
| F292 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:287 | Statement mutation: no test reaches it as `;` |  |
| F293 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:299 | Logical mutation: no test reaches it as `DecodingIsSuspended && sending is { IsKnown: true, Number: 1 }` |  |
| F294 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:299 | Equality mutation: no test reaches it as `sending is not { IsKnown: true, Number: 1 }` |  |
| F295 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:299 | Boolean mutation: no test reaches it as `false` |  |
| F296 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:302 | Conditional (true) mutation: no test reaches it as `(true?mode.Text :string.Empty)` |  |
| F297 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:302 | Conditional (false) mutation: no test reaches it as `(false?mode.Text :string.Empty)` |  |
| F298 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:302 | String mutation: no test reaches it as `"Stryker was here!"` |  |
| F299 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:310 | LogicalNotExpression to un-LogicalNotExpression mutation: no test reaches it as `SoundCards().Any(c => c.Name == _settings.ParkedDevice)` |  |
| F300 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:310 | Linq method mutation (Any() to All()): no test reaches it as `SoundCards().All` |  |
| F301 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:310 | Equality mutation: no test reaches it as `c.Name != _settings.ParkedDevice` |  |
| F302 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:315 | Statement mutation: no test reaches it as `;` |  |
| F303 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:315 | Boolean mutation: no test reaches it as `false` |  |
| F304 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:318 | Statement mutation: no test reaches it as `;` |  |
| F305 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:319 | Statement mutation: no test reaches it as `;` |  |
| F306 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:323 | String mutation: no test reaches it as `""` |  |
| F307 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:328 | Arithmetic mutation: no test reaches it as `DateTime.UtcNow - RefusalStands` |  |
| F308 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:329 | Statement mutation: no test reaches it as `;` |  |
| F309 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:330 | Statement mutation: no test reaches it as `;` |  |
| F310 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:340 | Conditional (true) mutation: no test reaches it as `(true?_parkRefusal :_park?.Line ?? string.Empty)` |  |
| F311 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:340 | Conditional (false) mutation: no test reaches it as `(false?_parkRefusal :_park?.Line ?? string.Empty)` |  |
| F312 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:340 | Equality mutation: no test reaches it as `DateTime.UtcNow > _parkRefusalUntil` |  |
| F313 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:340 | Equality mutation: no test reaches it as `DateTime.UtcNow <= _parkRefusalUntil` |  |
| F314 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:340 | Null coalescing mutation (remove left): no test reaches it as `string.Empty` |  |
| F315 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:340 | String mutation: no test reaches it as `"Stryker was here!"` |  |
| F316 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:342 | Conditional (true) mutation: no test reaches it as `(true?park :auto)` |  |
| F317 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:342 | Conditional (false) mutation: no test reaches it as `(false?park :auto)` |  |
| F318 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:342 | Equality mutation: no test reaches it as `park.Length < 0` |  |
| F319 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:342 | Equality mutation: no test reaches it as `park.Length >= 0` |  |
| F320 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:343 | Conditional (true) mutation: no test reaches it as `(true?$"What is kept goes in {_park?.Folder ?? ParkedFolder}, each stretch a .wa` |  |
| F321 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:343 | Conditional (false) mutation: no test reaches it as `(false?$"What is kept goes in {_park?.Folder ?? ParkedFolder}, each stretch a .w` |  |
| F322 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:343 | Equality mutation: no test reaches it as `park.Length < 0` |  |
| F323 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:343 | Equality mutation: no test reaches it as `park.Length >= 0` |  |
| F324 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:343 | String mutation: no test reaches it as `$""` |  |
| F325 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:343 | Null coalescing mutation (remove left): no test reaches it as `ParkedFolder` |  |
| F326 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:349 | Statement mutation: no test reaches it as `;` |  |
| F327 | Stryker.NET | src/Hamlet.App/ViewModels/MainWindowViewModel.Park.cs:350 | Statement mutation: no test reaches it as `;` |  |
