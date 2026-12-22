# process-changes.ps1 - the posted process changes this repository has not done yet (STD-DEC-031).
# Copied into every project as tools\standard\process-changes.ps1. The sync prints its lines; a session also runs it.
#
#   process-changes.ps1                                          list what is open
#   process-changes.ps1 -Done PC-001 -By "unit 106" -What "..."  record that a unit did it, in PROCESS_DONE.md; the
#                                                                session commits that file with the work
#
# A unit's changes are recorded in PROCESS_DONE.md at the repository root, one line each:
#   <id> | <date> | <by> | <what was changed, or: nothing to change - why>
# A planner's are recorded on the CHANGES_DONE: line of PLANNING_STATUS.md, on the branch planning.
# Prints:
#   CHANGES: none open
#   CHANGES: PC-001 to do by <this unit | the planner>: <title> (tools\standard\PROCESS_CHANGES.md)
# Exit 0 when it could tell, 1 when it could not. Never commits or pushes.
[CmdletBinding(PositionalBinding = $false)]
param([string]$Root, [string]$Done, [string]$By, [string]$What)
$ErrorActionPreference = 'Stop'
if (-not $Root) { $Root = (& git rev-parse --show-toplevel 2>$null) }
if (-not $Root) { Write-Host 'CHANGES: UNCHECKED - not inside a git repository'; exit 1 }
$list = Join-Path $PSScriptRoot 'PROCESS_CHANGES.md'
if (-not (Test-Path -LiteralPath $list)) { Write-Host 'CHANGES: UNCHECKED - PROCESS_CHANGES.md is not beside this script; run the sync'; exit 1 }
$utf8 = New-Object System.Text.UTF8Encoding($false)
$changes = @()
foreach ($m in [regex]::Matches([IO.File]::ReadAllText($list, $utf8), '(?m)^## (PC-\d+) \| (\S+) \| (unit|planner|both) \| (.+?)\s*$')) {
    $changes += [pscustomobject]@{ Id = $m.Groups[1].Value; Who = $m.Groups[3].Value; Title = $m.Groups[4].Value }
}
$record = Join-Path $Root 'PROCESS_DONE.md'
$text = ''
if (Test-Path -LiteralPath $record) { $text = [IO.File]::ReadAllText($record, $utf8) }
$byUnit = @([regex]::Matches($text, '(?m)^(PC-\d+) \|') | ForEach-Object { $_.Groups[1].Value })

if ($Done) {
    $c = $changes | Where-Object { $_.Id -eq $Done } | Select-Object -First 1
    if (-not $c) { Write-Host "CHANGES: REFUSED $Done is not in PROCESS_CHANGES.md"; exit 1 }
    if ($c.Who -eq 'planner') { Write-Host "CHANGES: REFUSED $Done is the planner's; it goes on the CHANGES_DONE: line of PLANNING_STATUS.md"; exit 1 }
    if ($byUnit -contains $Done) { Write-Host "CHANGES: $Done was already recorded"; exit 0 }
    if (-not $By -or -not $What) { Write-Host 'CHANGES: REFUSED -By and -What are needed: who did it, and what was changed'; exit 1 }
    if (-not $text) { $text = "# PROCESS_DONE.md`n`nPosted process changes this project has done (STANDARD_RULES.md section 1). One line each, written by`ntools\standard\process-changes.ps1.`n`n" }
    $line = '{0} | {1} | {2} | {3}' -f $Done, (Get-Date -Format 'yyyy-MM-dd'), ($By -replace '\s+', ' '), ($What -replace '\s+', ' ')
    [IO.File]::WriteAllText($record, $text.TrimEnd() + "`n" + $(if ($byUnit.Count) { '' } else { "`n" }) + $line + "`n", $utf8)
    Write-Host "CHANGES: $Done recorded in PROCESS_DONE.md; commit it with the work"
    exit 0
}

$eap = $ErrorActionPreference; $ErrorActionPreference = 'Continue'
& git -C $Root fetch -q origin '+refs/heads/planning:refs/remotes/origin/planning' 2>&1 | Out-Null
$plan = (& git -C $Root show 'refs/remotes/origin/planning:PLANNING_STATUS.md' 2>$null | Out-String)
$ErrorActionPreference = $eap
$byPlanner = @()
$m = [regex]::Match($plan, '(?m)^CHANGES_DONE:[ \t]*(.*?)\s*$')
if ($m.Success) { $byPlanner = @([regex]::Matches($m.Groups[1].Value, 'PC-\d+') | ForEach-Object { $_.Value }) }
$open = 0
foreach ($c in $changes) {
    if ($c.Who -ne 'planner' -and $byUnit -notcontains $c.Id) { $open++; Write-Host "CHANGES: $($c.Id) to do by this unit: $($c.Title) (tools\standard\PROCESS_CHANGES.md)" }
    if ($c.Who -ne 'unit' -and $byPlanner -notcontains $c.Id) { $open++; Write-Host "CHANGES: $($c.Id) to do by the planner: $($c.Title) (tools\standard\PROCESS_CHANGES.md)" }
}
if ($open -eq 0) { Write-Host 'CHANGES: none open' }
exit 0
