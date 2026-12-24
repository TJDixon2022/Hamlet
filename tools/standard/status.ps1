# status.ps1 - writes a project's status and says where the project is, by one contract (STD-DEC-032).
# Copied into every project as tools\standard\status.ps1. The contract is STANDARD_RULES.md section 3.
#
# Claude Code, on its unit's branch:
#   status.ps1 -Write -State EXECUTING -Unit "106 - Review stages" -Task "2 of 5" -Note "building the reader, 4 of 11"
#   status.ps1 -End complete -Unit 106 -Note "all 5 tasks landed"      (complete, blocked, failed or stopped)
# The planning session, from any branch:
#   status.ps1 -Planner IN_REVIEW -Unit 106                            (before it reads the report; PLANNING before it plans)
#   status.ps1 -Planner REVIEWED -Unit 106 -NeedsTim "none"            (or PLAN_READY with -Next 107, or STANDBY)
# Anyone, read only:
#   status.ps1 -Check
#   status.ps1 -Cases tools\standard\state-cases.json                  (the examples every reader of the contract passes)
#
# -Write commits PROJECT_STATUS.md alone and pushes it. MACHINE comes from COMPUTERNAME and UPDATED from the clock, never
# from the caller; every line it does not own is kept. -End refuses without a new report, and refuses complete until the
# outside tools have been through the unit's code (code-check.py --verify, STD-DEC-035), then puts the report,
# README-FIRST.md and the last status in the one commit "report: unit <n> <outcome>", so they cannot disagree.
# -Planner makes one commit of PLANNING_STATUS.md on the branch planning and leaves the checkout alone.
# The board (STD-DEC-033) is one ref for each project, refs/board/<project>, in the ProjectStandard repository, holding one
# commit that is replaced each time: which unit, on which PC, and when it was last seen. While a unit runs, -Write keeps a
# small process going that posts it every 2 minutes for as long as the Claude session that started it lives, and not a
# minute longer; -End and -Planner post it once. It is a sign of life and a "look here", never the status itself. A post
# that fails is dropped: the next one replaces it.
# Prints one STATUS: line. Exit 0 when done, 1 when refused, 2 when committed but not pushed (carry on; say so).
[CmdletBinding(PositionalBinding = $false)]
param([switch]$Write, [string]$End, [string]$Planner, [switch]$Check, [string]$Cases, [string]$Root,
      [string]$State = 'EXECUTING', [string]$Unit, [string]$Task, [string]$Note, [string]$Ball, [string]$NextPaste,
      [string]$Next = 'none', [string]$NeedsTim = 'none', [string]$ChangesDone, [string]$Report, [string]$Trailer,
      [string]$Board = $env:STATUS_BOARD, [string]$Beat, [string]$Owner, [int]$Every = 120)
$ErrorActionPreference = 'Stop'
$env:GIT_TERMINAL_PROMPT = '0'; $env:GCM_INTERACTIVE = 'never'   # a sign-in window would wait for ever
$utf8 = New-Object System.Text.UTF8Encoding($false)
$Silent = 60       # minutes with nothing pushed on the unit's branch before a running unit is called silent
$SilentBeat = 10   # the same where the unit posts to the board, which is every 2 minutes
$Working = 60      # minutes a planner's IN_REVIEW or PLANNING is believed
if (-not $Board) { $Board = 'https://github.com/TJDixon2022/ProjectStandard.git' }

function Stop-With($text, $code = 1) { Write-Host "STATUS: $text"; exit $code }
function Git-Run {   # quote '--' in a call: PowerShell takes a bare one for itself
    $eap = $ErrorActionPreference; $ErrorActionPreference = 'Continue'
    $out = & git -C $script:Root @args 2>&1 | ForEach-Object { "$_" }
    $script:GitOk = ($LASTEXITCODE -eq 0); $ErrorActionPreference = $eap
    return @($out)
}
function Unit-Id([string]$text) {   # "106 - polish", "unit 032" and "unit/EU" are 106, 32 and EU; none is empty
    $m = [regex]::Match($text.Trim(), '^(?:unit[ /]*)?([A-Za-z0-9]+)', 'IgnoreCase')
    if (-not $m.Success -or $m.Groups[1].Value -eq 'none') { return '' }
    $id = $m.Groups[1].Value.TrimStart('0').ToUpper(); if ($id) { return $id }; return '0'
}
function Header($text) {   # the leading run of KEY: value lines
    $h = @{}
    foreach ($line in ($text.TrimStart([char]0xFEFF) -split '\r?\n')) {
        if ($line -notmatch '^([A-Z][A-Z_]*):[ \t]*(.*?)\s*$') { break }
        $h[$Matches[1]] = $Matches[2]
    }
    return $h
}

# The contract. Times are minutes on one clock. $f: now; statuses (t, state, unit, machine, alive: the last push on that
# branch; beat: its last post on the board, where there is one), newest first; ends (t, unit, outcome) from the "report: unit" commits, newest first; plan (t, stage, unit,
# next) or null; ready (t, unit): pushed instructions of units that have written no status, newest first.
function Get-Where($f) {
    $wrong = @()
    $running = $null
    $quiet = { param($s) if ($s.beat) { ($f.now - [math]::Max($s.alive, $s.beat)) -ge $SilentBeat } else { ($f.now - $s.alive) -ge $Silent } }
    foreach ($s in @($f.statuses)) {
        if ($s.state -ne 'EXECUTING') { continue }
        $over = @($f.ends | Where-Object { (-not $s.unit -or $_.unit -eq $s.unit) -and $_.t -ge $s.t }) | Select-Object -First 1
        if ($over) { if ($s -eq @($f.statuses)[0]) { $wrong += "PROJECT_STATUS.md says EXECUTING, but unit $($over.unit) has ended ($($over.outcome))" }; continue }
        if ($s -eq @($f.statuses)[0] -or -not (& $quiet $s)) { $running = $s; break }
    }
    if ($running) {
        if (-not $running.machine) { $wrong += 'no MACHINE line, so nothing says which PC is running it' }
        $where = 'RUNNING'; if (& $quiet $running) { $where = 'SILENT' }
        return @{ where = $where; unit = $running.unit; wrong = $wrong }
    }
    $last = @($f.statuses) | Select-Object -First 1
    $end = @($f.ends) | Select-Object -First 1
    if (-not $end -and (-not $last -or $last.state -notin 'COMPLETED', 'BLOCKED')) { return @{ where = 'NOT KNOWN'; unit = ''; wrong = $wrong } }
    if ($last -and $last.state -in 'COMPLETED', 'BLOCKED' -and $last.unit -and -not (@($f.ends) | Where-Object { $_.unit -eq $last.unit })) {
        $wrong += "PROJECT_STATUS.md says $($last.state), but unit $($last.unit) has no 'report: unit' commit"
        if (-not $end -or $last.t -gt $end.t) { $end = @{ t = $last.t; unit = $last.unit; outcome = 'no report' } }
    }
    $p = $f.plan; $where = 'NEEDS REVIEW'
    if ($p -and $p.t -ge $end.t) {
        $now = ($f.now - $p.t) -lt $Working
        if ($p.stage -eq 'IN_REVIEW' -and $now) { return @{ where = 'IN REVIEW'; unit = $end.unit; wrong = $wrong } }
        if ($p.stage -eq 'PLANNING' -and $now) { return @{ where = 'PLANNING'; unit = $end.unit; wrong = $wrong } }
        if ($p.stage -eq 'PLAN_READY') { $where = 'PLAN READY' }
        elseif ($p.stage -eq 'STANDBY') { $where = 'STANDBY' }
        elseif ($p.stage -in 'REVIEWED', 'PLANNING' -and $p.unit -eq $end.unit) { $where = 'REVIEWED' }
    }
    if ($where -ne 'STANDBY' -and (@($f.ready) | Where-Object { $_ -and $_.t -gt $end.t -and $_.unit -ne $end.unit })) { $where = 'PLAN READY' }
    return @{ where = $where; unit = $end.unit; wrong = $wrong }
}

if ($Cases) {
    $bad = 0; $all = @(([IO.File]::ReadAllText((Resolve-Path $Cases), $utf8) | ConvertFrom-Json).cases)
    foreach ($c in $all) {
        $r = Get-Where $c.facts
        if ($r.where -ne $c.where -or $r.unit -ne $c.unit -or ([bool]$r.wrong.Count) -ne [bool]$c.disagrees) {
            $bad++; Write-Host "STATUS: case '$($c.name)' gave $($r.where), unit '$($r.unit)', disagrees $([bool]$r.wrong.Count)"
        }
    }
    Write-Host "STATUS: $($all.Count - $bad) of $($all.Count) cases agree"; if ($bad) { exit 1 }; exit 0
}

if (-not $Root) { $Root = (& git rev-parse --show-toplevel 2>$null) }
if (-not $Root) { Stop-With 'REFUSED not inside a git repository' }
$card = Join-Path $Root 'PROJECT_CARD.md'; $trunk = 'main'; $project = ''
if (Test-Path -LiteralPath $card) {
    $t = [IO.File]::ReadAllText($card, $utf8)
    if ($t -match '(?m)^TRUNK:[ \t]*(\S+)') { $trunk = $Matches[1] }
    if ($t -match '(?m)^PROJECT:[ \t]*(.+?)[ \t]*\r?$') { $project = $Matches[1] }
}
$stamp = (Get-Date).ToString('yyyy-MM-ddTHH:mm:sszzz')
$tmp = Join-Path ([IO.Path]::GetTempPath()) ('status-' + [guid]::NewGuid().ToString('N'))
function Commit-Message($subject) {   # a file, because Windows PowerShell breaks quotes in arguments
    $body = $subject + "`n"; if ($Trailer) { $body += "`n" + $Trailer.Trim() + "`n" }
    [IO.File]::WriteAllText($tmp, $body, $utf8); return $tmp
}
function One-Line([string]$s) { return ($s -replace '\s+', ' ').Trim() }

# --- the board
$Refused = ''
function Post-Board($unit, $where, $tip) {
    $name = ($project -replace '[^A-Za-z0-9._-]+', '-').Trim('-'); if (-not $name) { return }
    $f = [IO.Path]::GetTempFileName()
    $pc = $env:COMPUTERNAME; if (-not $pc) { $pc = 'web' }
    $seen = (Get-Date).ToString('yyyy-MM-ddTHH:mm:sszzz')
    [IO.File]::WriteAllText($f, "PROJECT: $project`nWHERE: $where`nUNIT: $unit`nMACHINE: $pc`nBRANCH: $($tip[0])`nTIP: $($tip[1])`nSEEN: $seen`n", $utf8)
    $blob = "$(Git-Run hash-object -w --no-filters '--' $f)"
    $idx = $env:GIT_INDEX_FILE; $env:GIT_INDEX_FILE = "$f.index"
    Git-Run update-index --add --cacheinfo "100644,$blob,BOARD.md" | Out-Null
    $tree = "$(Git-Run write-tree)"; $env:GIT_INDEX_FILE = $idx
    [IO.File]::WriteAllText($f, "board: $name $where [skip ci]`n", $utf8)
    $c = "$(Git-Run commit-tree $tree -F $f)"
    if ($GitOk) { Git-Run -c http.lowSpeedLimit=1000 -c http.lowSpeedTime=60 push -q --no-verify --force $Board "${c}:refs/board/$name" | ForEach-Object { if ($_ -match 'error|fatal|denied') { $script:Refused = $_ } } }
    if ($GitOk) { $script:Refused = '' }
    Remove-Item -LiteralPath $f, "$f.index" -ErrorAction SilentlyContinue
}
function Beat-File { $d = "$(Git-Run rev-parse --absolute-git-dir)"; return (Join-Path $d 'status-beat') }
function Find-Owner {   # the Claude session this script was started by: its process id and start time, or nothing
    $up = $PID
    for ($i = 0; $i -lt 12 -and $up; $i++) {
        $p = Get-Process -Id $up -ErrorAction SilentlyContinue; if (-not $p) { return '' }
        if ($p.ProcessName -match '^(claude|node)') { return "$($p.Id)@$($p.StartTime.ToUniversalTime().Ticks)" }
        if ($env:OS -eq 'Windows_NT') { $up = (Get-CimInstance Win32_Process -Filter "ProcessId=$up" -ErrorAction SilentlyContinue).ParentProcessId }
        else { $up = "$(& ps -o ppid= -p $up)".Trim() }
    }
    return ''
}
function Is-Alive([string]$owner) {
    $a = $owner -split '@'; $p = Get-Process -Id $a[0] -ErrorAction SilentlyContinue
    return ($p -and [math]::Abs($p.StartTime.ToUniversalTime().Ticks - [long]$a[1]) -lt 50000000)   # 5 s: Linux works the start time out anew each time
}
function Start-Beat($unit) {   # one process for this checkout; a running one is only told that something changed
    try {
        $o = $Owner; if (-not $o) { $o = Find-Owner }; if (-not $o) { return }
        $file = Beat-File; $id = "$unit $(($o -split '@')[0])"
        if ((Test-Path -LiteralPath $file) -and [IO.File]::ReadAllText($file).StartsWith("$id|")) {
            $was = [IO.File]::ReadAllText($file).Split('|')
            if ($was.Count -gt 1 -and $was[1] -and (Is-Alive $was[1])) {
                if ($was.Count -gt 2 -and $was[2]) { Write-Host "STATUS: the sign of life is NOT reaching the board ($($was[2])); say so in the report" }
                (Get-Item -LiteralPath $file).LastWriteTimeUtc = [datetime]::UtcNow; return
            }
        }
        [IO.File]::WriteAllText($file, "$id|")
        $exe = (Get-Process -Id $PID).Path; $me = $PSCommandPath
        if ($env:OS -eq 'Windows_NT') {
            $a = '-NoProfile -ExecutionPolicy Bypass -File "{0}" -Beat "{1}" -Owner "{2}" -Root "{3}" -Board "{4}" -Every {5}' -f $me, $unit, $o, $Root, $Board, $Every
            Start-Process -FilePath $exe -ArgumentList $a -WindowStyle Hidden | Out-Null
        } else {
            & sh -c 'nohup "$0" -NoProfile -File "$1" -Beat "$2" -Owner "$3" -Root "$4" -Board "$5" -Every "$6" >/dev/null 2>&1 </dev/null &' $exe $me $unit $o $Root $Board $Every
        }
    } catch { Write-Host "STATUS: no sign of life is being sent ($($_.Exception.Message)); the status itself is not affected" }
}
if ($Beat) {   # the process itself
    $file = Beat-File; $id = "$Beat $(($Owner -split '@')[0])"; $self = Get-Process -Id $PID
    if (-not (Test-Path -LiteralPath $file) -or -not [IO.File]::ReadAllText($file).StartsWith("$id|")) { exit 0 }
    [IO.File]::WriteAllText($file, "$id|$PID@$($self.StartTime.ToUniversalTime().Ticks)")
    $last = [datetime]::MinValue; $until = [datetime]::UtcNow.AddHours(24)
    while ([datetime]::UtcNow -lt $until -and (Is-Alive $Owner)) {
        if (-not (Test-Path -LiteralPath $file) -or -not [IO.File]::ReadAllText($file).StartsWith("$id|")) { exit 0 }   # ended, or another unit
        $told = (Get-Item -LiteralPath $file).LastWriteTimeUtc
        if ($told -gt $last -or ([datetime]::UtcNow - $last).TotalSeconds -ge $Every) {
            $last = [datetime]::UtcNow
            $b = "$(Git-Run symbolic-ref -q --short HEAD)"; Post-Board $Beat 'RUNNING' @($b, "$(Git-Run rev-parse -q --verify "refs/remotes/origin/$b")")
            if (Test-Path -LiteralPath $file) { [IO.File]::WriteAllText($file, "$id|$PID@$($self.StartTime.ToUniversalTime().Ticks)|$($Refused -replace '[|\s]+', ' ')"); $last = [datetime]::UtcNow }
        }
        Start-Sleep -Seconds ([math]::Min(5, $Every))
    }
    Remove-Item -LiteralPath $file -ErrorAction SilentlyContinue
    exit 0
}

function Write-Status($set) {
    $file = Join-Path $Root 'PROJECT_STATUS.md'; $text = ''
    if (Test-Path -LiteralPath $file) { $text = [IO.File]::ReadAllText($file, $utf8).TrimStart([char]0xFEFF) }
    $nl = "`n"; if ($text.Contains("`r`n")) { $nl = "`r`n" }
    $lines = New-Object System.Collections.Generic.List[string]
    if ($text) { $lines.AddRange([string[]]($text -split '\r?\n')) }
    $end = 0; while ($end -lt $lines.Count -and $lines[$end] -match '^[A-Z][A-Z_]*:') { $end++ }
    foreach ($k in $set.Keys) {
        $at = -1; for ($i = 0; $i -lt $end; $i++) { if ($lines[$i].StartsWith("${k}:")) { $at = $i; break } }
        if ($null -eq $set[$k]) { if ($at -ge 0) { $lines.RemoveAt($at); $end-- } }
        elseif ($at -ge 0) { $lines[$at] = "${k}: $($set[$k])" }
        else { $lines.Insert($end, "${k}: $($set[$k])"); $end++ }
    }
    [IO.File]::WriteAllText($file, ($lines -join $nl).TrimEnd() + $nl, $utf8)
}
function Push-Branch($what) {
    Git-Run push -q origin "HEAD:refs/heads/$branch" | Out-Null
    if (-not $GitOk) { Stop-With "$what committed, NOT PUSHED; push $branch as soon as you can and say so in the report" 2 }
    if ($End) { Post-Board $id 'ENDED' @($branch, "$(Git-Run rev-parse HEAD)") }
    Write-Host "STATUS: $what, pushed to $branch"; exit 0
}

if ($Write -or $End) {
    $branch = "$(Git-Run symbolic-ref -q --short HEAD)"
    if (-not $branch) { Stop-With 'REFUSED no branch is checked out' }
    $statusFile = Join-Path $Root 'PROJECT_STATUS.md'; $old = @{}
    if (Test-Path -LiteralPath $statusFile) { $old = Header ([IO.File]::ReadAllText($statusFile, $utf8)) }
    if (-not $Unit) { $Unit = $old['WORK_INSTRUCTION'] }
    $id = Unit-Id "$Unit"
    if (-not $id) { Stop-With 'REFUSED -Unit is needed: the number and title of the unit' }
    if ($branch -eq $trunk) {
        $theirs = Git-Run for-each-ref --format='%(refname:short)' refs/remotes/origin/unit | Where-Object { (Unit-Id ($_ -replace '^origin/')) -eq $id }
        if ($theirs) { Stop-With "REFUSED unit $id has a branch of its own, and $branch is checked out" }
    }
    if ((Unit-Id "$($old['WORK_INSTRUCTION'])") -eq $id -and $Unit -notmatch '[ ]') { $Unit = $old['WORK_INSTRUCTION'] }   # keep its title
    $set = [ordered]@{}
    if ($project) { $set['PROJECT'] = $project }
    $set['STATE'] = $State; $set['WORK_INSTRUCTION'] = One-Line $Unit
    if ($old.ContainsKey('UNIT')) { $set['UNIT'] = $id }
    if ($Task) { $set['TASK'] = One-Line $Task }
    $set['BALL'] = 'code'; $set['NEXT_PASTE'] = 'none'
    $set['MACHINE'] = $(if ($env:COMPUTERNAME) { $env:COMPUTERNAME } else { $null })   # a web session runs on no PC of Tim's
    if ($Note) { $set['NOTE'] = One-Line $Note }
    $set['UPDATED'] = $stamp
}
if ($Write) {
    if ($State -notin 'EXECUTING', 'BLOCKED') { Stop-With "REFUSED -State $State; a unit is EXECUTING or BLOCKED, and it ends with -End" }
    if ($State -eq 'BLOCKED') { $set['BALL'] = 'tim' }
    if ($Ball) { $set['BALL'] = $Ball }; if ($NextPaste) { $set['NEXT_PASTE'] = One-Line $NextPaste }
    Write-Status $set
    Git-Run add '--' PROJECT_STATUS.md | Out-Null
    Git-Run commit -q -F (Commit-Message "status: $State $(One-Line $Task)".Trim()) '--' PROJECT_STATUS.md | Out-Null
    $ok = $GitOk; Remove-Item -LiteralPath $tmp -ErrorAction SilentlyContinue
    if (-not $ok) { Stop-With 'REFUSED the commit failed; run git status' }
    if ($State -eq 'EXECUTING') { Start-Beat $id }
    Push-Branch "unit $id $State"
}
if ($End) {
    if ($End -notin 'complete', 'blocked', 'failed', 'stopped') { Stop-With 'REFUSED -End is complete, blocked, failed or stopped' }
    if (-not $Report) { $Report = @('output.md', 'OUTPUT.md') | Where-Object { Test-Path -LiteralPath (Join-Path $Root $_) } | Select-Object -First 1 }
    if (-not $Report -or -not (Test-Path -LiteralPath (Join-Path $Root $Report))) { Stop-With 'REFUSED there is no report; write output.md first' }
    $before = "$(Git-Run log -1 --format=%H --extended-regexp '--grep=^report: unit ' HEAD)"
    if ($before) {
        $was = "$(Git-Run rev-parse -q --verify "${before}:$Report")"
        if ($GitOk -and $was -eq "$(Git-Run hash-object '--' $Report)") { Stop-With "REFUSED $Report is still the last unit's report" }
    }
    # A unit is not complete until its code has been through the outside tools (STD-DEC-035), once PC-003 has set them up.
    $done = Join-Path $Root 'PROCESS_DONE.md'
    if ($End -eq 'complete' -and (Test-Path -LiteralPath $done) -and [IO.File]::ReadAllText($done) -match '(?m)^PC-003 \|') {
        $eap = $ErrorActionPreference; $ErrorActionPreference = 'Continue'   # the Store's stand-in for python writes to stderr
        $py = @('python', 'py', 'python3') | Where-Object { (Get-Command $_ -ErrorAction SilentlyContinue) -and "$(& $_ --version 2>&1)" -match '^Python 3' } | Select-Object -First 1
        $ErrorActionPreference = $eap
        if (-not $py) { Stop-With 'REFUSED Python is not on this PC, and the outside tools need it: install it, or end the unit blocked' }
        Push-Location -LiteralPath $Root
        $said = @(& $py (Join-Path $PSScriptRoot 'code-check.py') --verify | ForEach-Object { "$_" }); $code = $LASTEXITCODE
        Pop-Location
        $said | ForEach-Object { Write-Host $_ }
        if ($code) { Stop-With 'REFUSED the outside tools are not done; see the CODE-CHECK line above' }
    }
    $set['STATE'] = $(if ($End -eq 'complete') { 'COMPLETED' } else { 'BLOCKED' }); $set['BALL'] = 'web'
    if ($Ball) { $set['BALL'] = $Ball }; if ($NextPaste) { $set['NEXT_PASTE'] = One-Line $NextPaste }
    Write-Status $set
    $files = @($Report, 'README-FIRST.md', 'PROCESS_DONE.md', 'PROJECT_STATUS.md') | Where-Object { Test-Path -LiteralPath (Join-Path $Root $_) }
    Git-Run add -f '--' $files | Out-Null
    Git-Run commit -q -F (Commit-Message "report: unit $id $End") '--' $files | Out-Null
    $ok = $GitOk; Remove-Item -LiteralPath $tmp -ErrorAction SilentlyContinue
    if (-not $ok) { Stop-With 'REFUSED the commit failed; run git status' }
    Remove-Item -LiteralPath (Beat-File) -ErrorAction SilentlyContinue   # the sign of life stops with the unit
    $left = @(Git-Run status --porcelain --untracked-files=no)
    if ($left.Count) { Write-Host "STATUS: $($left.Count) changed file(s) are in no commit; nothing may be pushed after this one, so say so" }
    Push-Branch "unit $id ended $End"
}
if ($Planner) {
    if ($Planner -notin 'IN_REVIEW', 'REVIEWED', 'PLANNING', 'PLAN_READY', 'STANDBY') { Stop-With 'REFUSED -Planner is IN_REVIEW, REVIEWED, PLANNING, PLAN_READY or STANDBY' }
    if (-not (Unit-Id $Unit)) { Stop-With 'REFUSED -Unit is needed: the last unit you analysed' }
    if ($Planner -eq 'PLAN_READY' -and -not (Unit-Id $Next)) { Stop-With 'REFUSED -Next is needed: the unit whose instruction is pushed' }
    for ($try = 1; $try -le 3; $try++) {
        Git-Run fetch -q origin "+refs/heads/${trunk}:refs/remotes/origin/$trunk" | Out-Null
        if (-not $GitOk) { Stop-With 'REFUSED GitHub could not be read' }
        Git-Run fetch -q origin '+refs/heads/planning:refs/remotes/origin/planning' | Out-Null
        $parent = "refs/remotes/origin/planning"; $was = @{}
        Git-Run rev-parse -q --verify $parent | Out-Null
        if ($GitOk) { $was = Header ((Git-Run show "${parent}:PLANNING_STATUS.md") -join "`n") } else { $parent = "refs/remotes/origin/$trunk" }
        $done = $was['CHANGES_DONE']; if ($ChangesDone) { $done = $ChangesDone }; if (-not $done) { $done = 'none' }
        $text = @("PROJECT: $project", "STAGE: $Planner", "UNIT: $(One-Line $Unit)", "NEXT_UNIT: $(One-Line $Next)", "NEEDS_TIM: $(One-Line $NeedsTim)", "CHANGES_DONE: $done", "UPDATED: $stamp") -join "`n"
        [IO.File]::WriteAllText($tmp, $text + "`n", $utf8)
        $blob = "$(Git-Run hash-object -w --no-filters '--' $tmp)"; $env:GIT_INDEX_FILE = "$tmp.index"
        Git-Run read-tree $parent | Out-Null
        Git-Run update-index --add --cacheinfo "100644,$blob,PLANNING_STATUS.md" | Out-Null
        $tree = "$(Git-Run write-tree)"; Remove-Item Env:GIT_INDEX_FILE; Remove-Item -LiteralPath "$tmp.index" -ErrorAction SilentlyContinue
        $commit = "$(Git-Run commit-tree $tree -p $parent -F (Commit-Message "planning: unit $(Unit-Id $Unit) $Planner"))"; $made = $GitOk
        Remove-Item -LiteralPath $tmp -ErrorAction SilentlyContinue
        if (-not $made) { Stop-With 'REFUSED the commit failed' }
        Git-Run push -q origin "${commit}:refs/heads/planning" | Out-Null
        if ($GitOk) { Post-Board (Unit-Id $Unit) $Planner @('planning', $commit); Write-Host "STATUS: unit $(Unit-Id $Unit) $Planner, pushed to planning"; exit 0 }
    }
    Stop-With 'REFUSED planning could not be pushed'
}

# -Check, and the default: what GitHub's commits say, and where the status file says otherwise.
Git-Run fetch -q --prune origin '+refs/heads/*:refs/remotes/origin/*' | Out-Null
if (-not $GitOk) { Stop-With 'UNCHECKED GitHub could not be read' }
$minutes = { param($s) [math]::Floor([double]$s / 60) }
$statuses = @(); $ready = @(); $seen = @{}
$refs = @("origin/$trunk") + @(Git-Run for-each-ref --format='%(refname:short)' refs/remotes/origin/unit)
foreach ($r in $refs) {
    $c = "$(Git-Run log -1 '--format=%H %ct' $r '--' PROJECT_STATUS.md)" -split ' '
    $h = @{}
    if ($c.Count -eq 2 -and -not $seen[$c[0]]) {
        $seen[$c[0]] = $true; $h = Header ((Git-Run show "$($c[0]):PROJECT_STATUS.md") -join "`n")
        $u = Unit-Id "$($h['WORK_INSTRUCTION'])"; if (-not $u) { $u = Unit-Id "$($h['UNIT'])" }
        $statuses += [pscustomobject]@{ t = (& $minutes $c[1]); state = $h['STATE']; unit = $u; machine = $h['MACHINE']; alive = (& $minutes "$(Git-Run log -1 --format=%ct $r)") }
    }
    if ($r -like 'origin/unit/*') {
        $i = "$(Git-Run log -1 --format=%ct "origin/$trunk..$r" '--' WORK_INSTRUCTIONS.md)"
        if ($i -match '^\d+$') { $ready += [pscustomobject]@{ t = (& $minutes $i); unit = (Unit-Id ($r -replace '^origin/')) } }
    }
}
$ends = @(Git-Run log '--format=%ct %s' --extended-regexp '--grep=^report: unit ' @refs | ForEach-Object {
    if ($_ -match '^(\d+) report: unit (\S+) (complete|blocked|failed|stopped)\b') { [pscustomobject]@{ t = (& $minutes $Matches[1]); unit = (Unit-Id $Matches[2]); outcome = $Matches[3] } } } | Sort-Object t -Descending)
$plan = $null; $c = "$(Git-Run log -1 --format=%ct origin/planning '--' PLANNING_STATUS.md)"
if ($GitOk -and $c) {
    $h = Header ((Git-Run show 'origin/planning:PLANNING_STATUS.md') -join "`n")
    $plan = [pscustomobject]@{ t = (& $minutes $c); stage = $h['STAGE']; unit = (Unit-Id "$($h['UNIT'])"); next = (Unit-Id "$($h['NEXT_UNIT'])") }
}
$name = ($project -replace '[^A-Za-z0-9._-]+', '-').Trim('-')
Git-Run fetch -q --no-tags $Board "+refs/board/${name}:refs/status/board" | Out-Null
if ($GitOk) {   # no board, or no reach to it: the project's own commits still answer
    $h = Header ((Git-Run show 'refs/status/board:BOARD.md') -join "`n"); $t = & $minutes "$(Git-Run log -1 --format=%ct refs/status/board)"
    foreach ($s in $statuses) { if ($h['WHERE'] -eq 'RUNNING' -and $s.unit -eq $h['UNIT']) { $s | Add-Member beat $t } }
}
$statuses = @($statuses | Sort-Object t -Descending); $started = @($statuses | ForEach-Object { $_.unit })
$ready = @($ready | Where-Object { $started -notcontains $_.unit } | Sort-Object t -Descending)
$r = Get-Where ([pscustomobject]@{ now = [math]::Floor(((Get-Date).ToUniversalTime() - [datetime]'1970-01-01').TotalMinutes); statuses = $statuses; ends = $ends; plan = $plan; ready = $ready })
Write-Host "STATUS: $($r.where), unit $(if ($r.unit) { $r.unit } else { '-' })"
foreach ($w in $r.wrong) { Write-Host "STATUS: DISAGREES - $w" }
exit 0
