# <n>-<name>.steps.ps1 - the work of <n>-<name>.bat, run by run-and-report.ps1 (STD-DEC-017).
# Copied from tools\templates\run-and-report.steps.template.ps1.
#
# Only two kinds of line at the top level (tools\standard\check-delivery.ps1 refuses anything else,
# apart from plain $variable = value assignments):
#   SecretPath '<folder or file>'            a place that holds key material; declare it first
#   Step '<what it does, in plain words>' { <commands> }
#   Step '<what it does>' -Secret { <commands> }   output thrown away unread; required for any step
#                                                 that names a SecretPath, a key, a token or a password
# A step fails when it throws, when its last native command exits non-zero, or when a cmdlet in it
# reports an error. After the first failure every later step is skipped, and the log says which.
# Full paths only. Never Read-Host, Pause, Write-Host or Start-Transcript, and never a line that
# asks Tim to read, copy, paste or screenshot anything: the log on GitHub is the report.

SecretPath 'C:\Keys\<Project>'

Step 'Build <the tool>' {
    dotnet build 'C:\Source\<Project>\tools\<Tool>\<Tool>.csproj' -c Release
}

Step 'Make <the key>' -Secret {
    & 'C:\Source\<Project>\tools\<Tool>\bin\Release\<Tool>.exe' make --out 'C:\Keys\<Project>'
}

Step 'Check <the result>' {
    if (-not (Test-Path 'C:\Source\<Project>\<public output>')) { throw 'the public key file was not written' }
}
