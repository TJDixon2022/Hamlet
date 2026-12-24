# merge-queue.ps1 - lands finished units on the trunk one at a time (STD-DEC-020), and sends Tim only
# the ones the escalation rules name (STD-DEC-021). Copied into every project as
# tools\standard\merge-queue.ps1. Claude Code runs it as the last step of a unit, after the report
# commit is pushed:
#
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\standard\merge-queue.ps1
#
# For every branch unit/<n> on origin that is not in the trunk and whose last commit is
# "report: unit <n> complete", oldest unit first, one at a time:
#   1. merges it onto the newest origin/<trunk> in a throwaway worktree (<repo>.units\queue), so the
#      checkout you are in, its index and its branch are never touched;
#   2. reruns every check on the MERGED result: the QUEUE-CHECK: lines of CLAUDE.md, or else BUILD_CMD
#      and TEST_CMD of PROJECT_CARD.md, each stopped after QUEUE-LIMIT: <minutes> (CLAUDE.md; 20 where
#      absent, STD-DEC-026). A unit that passed alone and fails beside another is stopped;
#      Before that, once the project has done PC-003, the unit's record of the outside tools must be complete and
#      current (code-check.py --verify, STD-DEC-035), or the unit has FAILED;
#   3. reads what the unit changed against tools\standard\escalate.txt and the ESCALATE: lines of
#      CLAUDE.md, both read from the trunk, so a unit cannot loosen its own rules;
#   4. pushes the merge to the trunk only when the merge was clean, every check passed and nothing
#      escalated. A push refused because the trunk moved is retried from step 1 (three times);
#   5. records the outcome as queue/unit-<n>-<tip>.md on the branch merge-queue, which the planner reads
#      on Tim's next message. A tip that already has a record is not tried again.
# Prints one QUEUE: line per unit:
#   QUEUE: unit <n> MERGED into <trunk> at <sha>
#   QUEUE: unit <n> ESCALATED - <reasons>; checks <passed|none> on the merged result; Tim is asked, ...
#   (Tim merges nothing, STD-DEC-022: the planner puts each escalated unit to him as one question and, on
#   his yes, writes queue/approved-unit-<n>-<tip>.md on merge-queue; the next run lands it, checks rerun.)
#   QUEUE: unit <n> FAILED <check> on the merged result
#   QUEUE: unit <n> CONFLICT in <files>
#   QUEUE: unit <n> REFUSED push - <why>
#   QUEUE: unit <n> decided earlier at <tip>: <RESULT>
#   QUEUE: nothing to merge | QUEUE: off | QUEUE: busy
# It never force-pushes, never pushes a unit branch, never deletes a branch, and never merges a unit that
# is blocked, failed or stopped. The only conflicts it settles itself are in a unit's own records
# (PROJECT_STATUS.md, WORK_INSTRUCTIONS.md, the report, and CLAUDE.md's UNIT-FILES: line): the unit's copy
# wins. -DryRun does everything but push. Exit 0 unless the queue itself could not run.

param(
    [string]$Root,
    [switch]$DryRun
)
$ErrorActionPreference = 'Stop'
if (-not $Root) { $Root = (& git rev-parse --show-toplevel 2>$null) }
if (-not $Root) { Write-Host 'QUEUE: cannot run - not inside a git repository'; exit 2 }
$Root = (Resolve-Path -LiteralPath $Root).Path

# A git transfer that stalls for a minute is given up (STD-DEC-026).
if (-not $env:GIT_HTTP_LOW_SPEED_LIMIT) { $env:GIT_HTTP_LOW_SPEED_LIMIT = '1000'; $env:GIT_HTTP_LOW_SPEED_TIME = '60' }

function G([string]$dir, [string[]]$a) {
    # git with stderr folded in, without PowerShell 5.1 turning stderr into an error.
    $eap = $ErrorActionPreference; $ErrorActionPreference = 'Continue'
    $out = & git -C $dir @a 2>&1 | Out-String
    $code = $LASTEXITCODE
    $ErrorActionPreference = $eap
    return [pscustomobject]@{ Code = $code; Out = $out.Trim() }
}
function Lines([string]$s) { return @($s -split "`r?`n" | Where-Object { $_ -ne '' }) }

# The main checkout: worktrees share its .git, and <repo>.units sits beside it.
$common = (G $Root @('rev-parse', '--path-format=absolute', '--git-common-dir')).Out
if (-not $common -or -not (Test-Path -LiteralPath $common)) { $common = Join-Path $Root '.git' }
$main = Split-Path $common -Parent
$unitsDir = Join-Path (Split-Path $main -Parent) ((Split-Path $main -Leaf) + '.units')
$qpath = Join-Path $unitsDir 'queue'
$machine = $env:COMPUTERNAME; if (-not $machine) { $machine = [Environment]::MachineName }

# Trunk: PROJECT_CARD.md's TRUNK line, else origin/HEAD, else main (as the sync does).
$trunk = $null
$cardPath = Join-Path $main 'PROJECT_CARD.md'
if (Test-Path -LiteralPath $cardPath) {
    $m = [regex]::Match([IO.File]::ReadAllText($cardPath), '(?m)^TRUNK:\s*([A-Za-z0-9._/-]+)\s*$')
    if ($m.Success) { $trunk = $m.Groups[1].Value }
}
if (-not $trunk) { $r = G $main @('symbolic-ref', '--short', 'refs/remotes/origin/HEAD'); if ($r.Code -eq 0 -and $r.Out) { $trunk = $r.Out -replace '^origin/', '' } }
if (-not $trunk) { $trunk = 'main' }

$f = G $main @('fetch', '-q', '--prune', 'origin')
if ($f.Code -ne 0) { Write-Host ('QUEUE: cannot run - fetch failed: ' + ($f.Out -replace '\s+', ' ')); exit 2 }
$trunkRef = "refs/remotes/origin/$trunk"
if ((G $main @('rev-parse', '-q', '--verify', $trunkRef)).Code -ne 0) { Write-Host "QUEUE: cannot run - origin has no $trunk"; exit 2 }

# Rules are read from the trunk, never from the unit or the working tree.
function Trunk-File([string]$path) {
    $r = G $main @('show', "$($trunkRef):$path")
    if ($r.Code -eq 0) { return $r.Out } else { return '' }
}
$claudeText = Trunk-File 'CLAUDE.md'
$cardText = Trunk-File 'PROJECT_CARD.md'
function Claude-Lines([string]$key) {
    return @([regex]::Matches($claudeText, "(?m)^\s*\**$key\:\**\s*(.+?)\s*$") | ForEach-Object { $_.Groups[1].Value.Trim('`', ' ') })
}
$mode = @(Claude-Lines 'MERGE-QUEUE') | Select-Object -First 1
if ($mode -match '^off\b') { Write-Host 'QUEUE: off (CLAUDE.md says MERGE-QUEUE: off; merges are as CLAUDE.md says)'; exit 0 }

# The escalation rules: the standard's list and the project's additions.
$rules = @()
$ruleText = Trunk-File 'tools/standard/escalate.txt'
if (-not $ruleText) {
    $local = Join-Path $PSScriptRoot 'escalate.txt'
    if (Test-Path -LiteralPath $local) { $ruleText = [IO.File]::ReadAllText($local) }
}
$ruleLines = @(Lines $ruleText) + @(Claude-Lines 'ESCALATE')
function Glob-Regex([string]$g) {
    $g = $g.Trim().Replace('\', '/')
    $sb = New-Object System.Text.StringBuilder
    $i = 0
    while ($i -lt $g.Length) {
        $c = $g[$i]
        if ($c -eq '*' -and $i + 1 -lt $g.Length -and $g[$i + 1] -eq '*') {
            if ($i + 2 -lt $g.Length -and $g[$i + 2] -eq '/') { [void]$sb.Append('(?:.*/)?'); $i += 3 } else { [void]$sb.Append('.*'); $i += 2 }
            continue
        }
        if ($c -eq '*') { [void]$sb.Append('[^/]*') }
        elseif ($c -eq '?') { [void]$sb.Append('[^/]') }
        else { [void]$sb.Append([regex]::Escape([string]$c)) }
        $i++
    }
    if ($g.Contains('/')) { return '^' + $sb.ToString() + '$' } else { return '(?:^|/)' + $sb.ToString() + '$' }
}
foreach ($l in $ruleLines) {
    $t = $l.Trim()
    if (-not $t -or $t.StartsWith('#')) { continue }
    $p = $t.Split([char[]]'|', 3)
    if ($p.Count -lt 2) { continue }
    $content = $null
    if ($p.Count -eq 3 -and $p[2].Trim()) { $content = $p[2].Trim() }
    $rules += [pscustomobject]@{ Reason = $p[0].Trim(); Glob = $p[1].Trim(); Rx = (Glob-Regex $p[1]); Content = $content }
}
$maxLines = 1000
$ml = @(Claude-Lines 'ESCALATE-LINES') | Select-Object -First 1
if ($ml -match '^\d+') { $maxLines = [int]$Matches[0] }
if ($rules.Count -eq 0) { Write-Host 'QUEUE: cannot run - no escalation rules (tools\standard\escalate.txt is missing); nothing merges without them'; exit 2 }

# The outside tools are asked for once the project has set them up (PC-003 in PROCESS_DONE.md, on the trunk).
$toolsRule = (Trunk-File 'PROCESS_DONE.md') -match '(?m)^PC-003 \|'

# The checks run on the merged result.
$checks = @(Claude-Lines 'QUEUE-CHECK')
if ($checks.Count -eq 0) {
    foreach ($k in @('BUILD_CMD', 'TEST_CMD')) {
        $m = [regex]::Match($cardText, "(?m)^$k\:\s*(.+?)\s*$")
        if ($m.Success) {
            $v = $m.Groups[1].Value.Trim('`', ' ')
            if ($v -and $v -notmatch '^(none|n/a|-)$' -and $v -notmatch '^\[') { $checks += $v }
        }
    }
}
# Every check has a time limit (STD-DEC-026).
$limitMin = 20
$ql = @(Claude-Lines 'QUEUE-LIMIT') | Select-Object -First 1
if ($ql -match '^\d+' -and [int]$Matches[0] -gt 0) { $limitMin = [int]$Matches[0] }
# A unit's own records: each unit writes its own, so where two collide the unit being landed wins
# (the earlier unit's copy stays on its branch). Any other conflict stops the merge.
$unitFiles = @('PROJECT_STATUS.md', 'WORK_INSTRUCTIONS.md', 'output.md', 'OUTPUT.md') + @(Claude-Lines 'UNIT-FILES' | ForEach-Object { $_ -split '[,;]' } | ForEach-Object { $_.Trim().Replace('\', '/') } | Where-Object { $_ })
$copyPaths = @(Claude-Lines 'WORKTREE-COPY' | ForEach-Object { $_ -split '[,;]' } | ForEach-Object { $_.Trim() } | Where-Object { $_ })

# Who commits: the repository's identity, or the queue's own where none is set.
$ident = @()
if (-not (G $main @('config', 'user.email')).Out) { $ident = @('-c', 'user.name=Merge queue', '-c', 'user.email=merge-queue@localhost') }

$compareBase = $null
$origin = (G $main @('remote', 'get-url', 'origin')).Out
$mm = [regex]::Match($origin, 'github\.com[:/](.+?)(\.git)?$')
if ($mm.Success) { $compareBase = 'https://github.com/' + $mm.Groups[1].Value }

# One queue at a time on this PC. Across PCs the push decides: a trunk that moved refuses it.
$lock = Join-Path $common 'merge-queue.lock'
if ((Test-Path -LiteralPath $lock) -and ((Get-Item -LiteralPath $lock).LastWriteTime -gt (Get-Date).AddHours(-2))) { Write-Host "QUEUE: busy - another queue run holds $lock"; exit 0 }
Set-Content -LiteralPath $lock -Value ("$machine " + (Get-Date -Format o)) -Encoding UTF8

function Remove-QueueTree {
    if (Test-Path -LiteralPath $qpath) { G $main @('worktree', 'remove', '--force', $qpath) | Out-Null }
    if (Test-Path -LiteralPath $qpath) { Remove-Item -LiteralPath $qpath -Recurse -Force -ErrorAction SilentlyContinue }
    G $main @('worktree', 'prune') | Out-Null
}

function Escalations([string]$unitRef) {
    $base = (G $main @('merge-base', $trunkRef, $unitRef)).Out
    $found = @()
    $names = @()
    foreach ($row in (Lines (G $main @('diff', '--name-status', '-M', $base, $unitRef)).Out)) {
        $cols = $row -split "`t"
        $st = $cols[0]
        foreach ($n in $cols[1..($cols.Count - 1)]) {
            $n = $n.Replace('\', '/')
            if ($unitFiles -contains $n -or $n -like 'code-check/*') { continue }
            $names += $n
            if ($st -like 'D*' -and $n -match '(?i)test') { $found += "tests: $n deleted" }
        }
    }
    foreach ($n in ($names | Select-Object -Unique)) {
        foreach ($r in $rules) {
            if (-not [regex]::IsMatch($n, $r.Rx, 'IgnoreCase')) { continue }
            if ($r.Content) {
                $d = (G $main @('diff', '-U0', $base, $unitRef, '--', $n)).Out
                $hit = Lines $d | Where-Object { $_ -match '^[+-]' -and $_ -notmatch '^(\+\+\+|---) ' -and $_ -match $r.Content }
                if (-not $hit) { continue }
            }
            $found += "$($r.Reason): $n"
            break
        }
    }
    $total = 0
    foreach ($row in (Lines (G $main @('diff', '--numstat', $base, $unitRef)).Out)) {
        $c = $row -split "`t"
        if ($c.Count -ge 3 -and ($unitFiles -contains $c[2].Replace('\', '/') -or $c[2] -like 'code-check/*')) { continue }
        if ($c[0] -match '^\d+$') { $total += [int]$c[0] }
        if ($c[1] -match '^\d+$') { $total += [int]$c[1] }
    }
    if ($total -gt $maxLines) { $found += "size: $total changed lines, over $maxLines" }
    if ($checks.Count -eq 0) { $found += 'no check: PROJECT_CARD.md has no BUILD_CMD or TEST_CMD and CLAUDE.md no QUEUE-CHECK' }
    return ,@($found)
}

function Redact([string]$s) {
    $s = $s -replace '(?i)(gh[pousr]_|github_pat_)[A-Za-z0-9_]{10,}', '[REDACTED]'
    $s = $s -replace '(?i)(sk-ant-|sk-)[A-Za-z0-9_-]{16,}', '[REDACTED]'
    $s = $s -replace 'AKIA[0-9A-Z]{16}', '[REDACTED]'
    $s = $s -replace '(?i)(password|passwd|secret|token|apikey|api_key)(\s*[=:]\s*)\S+', '$1$2[REDACTED]'
    $s = $s -replace '-----BEGIN [A-Z ]*PRIVATE KEY-----[\s\S]*?-----END [A-Z ]*PRIVATE KEY-----', '[REDACTED KEY]'
    return $s
}

function Run-Check([string]$cmd) {
    $log = Join-Path ([IO.Path]::GetTempPath()) ('queue-check-' + [guid]::NewGuid().ToString('N') + '.log')
    $err = $log + '.err'; $sh = $log + '.sh'
    $timedOut = $false
    if ($env:OS -eq 'Windows_NT') {
        # /s strips only the outer quotes, so the command keeps its own.
        $p = Start-Process -FilePath cmd.exe -ArgumentList ('/d /s /c "' + $cmd + '"') -WorkingDirectory $qpath -NoNewWindow -PassThru -RedirectStandardOutput $log -RedirectStandardError $err
    } else {
        [IO.File]::WriteAllText($sh, "exec > '$log' 2>&1`n$cmd`n")
        $p = Start-Process -FilePath /bin/sh -ArgumentList $sh -WorkingDirectory $qpath -PassThru
    }
    $null = $p.Handle   # PowerShell 5.1 reads ExitCode only when the handle was taken while it ran.
    if ($p.WaitForExit($limitMin * 60000)) { $code = $p.ExitCode }
    else {
        # The whole tree goes: a test host left running would hold the worktree.
        $timedOut = $true; $code = 124
        if ($env:OS -eq 'Windows_NT') { & taskkill.exe /PID $p.Id /T /F *> $null } else { $p.Kill($true) }
        $null = $p.WaitForExit(10000)
    }
    $tail = @()
    foreach ($f in @($log, $err)) { if (Test-Path -LiteralPath $f) { $tail += @(Get-Content -LiteralPath $f -Tail 40) } }
    Remove-Item -LiteralPath $log, $err, $sh -Force -ErrorAction SilentlyContinue
    return [pscustomobject]@{ Cmd = $cmd; Code = $code; TimedOut = $timedOut; Tail = (Redact ($tail -join "`n")) }
}

function Try-Unit([int]$n, [string]$unitRef, [string]$tip, [string]$approved) {
    $res = [ordered]@{ Result = ''; Detail = ''; Escalate = @(); Checks = @(); Conflicts = @(); TrunkBefore = (G $main @('rev-parse', $trunkRef)).Out; TrunkAfter = ''; Tail = ''; Approved = '' }
    if ($toolsRule) {
        # The unit's code must have been through the outside tools (STD-DEC-035); the record on its branch says so.
        $eap = $ErrorActionPreference; $ErrorActionPreference = 'Continue'   # the Store's stand-in for python writes to stderr
        $py = @('python', 'py', 'python3') | Where-Object { (Get-Command $_ -ErrorAction SilentlyContinue) -and "$(& $_ --version 2>&1)" -match '^Python 3' } | Select-Object -First 1
        $ErrorActionPreference = $eap
        $said = 'CODE-CHECK: CANNOT RUN - Python is not on this PC'; $code = 2
        if ($py) {
            Push-Location -LiteralPath $main
            $said = (& $py (Join-Path $PSScriptRoot 'code-check.py') --verify --base $trunkRef --head $tip | Out-String).Trim(); $code = $LASTEXITCODE
            Pop-Location
        }
        if ($code) { $res.Result = 'FAILED'; $res.Detail = $said; return $res }
    }
    $res.Escalate = Escalations $unitRef
    Remove-QueueTree
    New-Item -ItemType Directory -Force -Path $unitsDir | Out-Null
    $a = G $main @('worktree', 'add', '-q', '--detach', $qpath, $trunkRef)
    if ($a.Code -ne 0) { $res.Result = 'REFUSED'; $res.Detail = 'cannot make the queue worktree: ' + ($a.Out -replace '\s+', ' '); return $res }
    try {
        foreach ($c in $copyPaths) {
            $src = Join-Path $main $c; $dst = Join-Path $qpath $c
            if ((Test-Path -LiteralPath $src) -and -not (Test-Path -LiteralPath $dst)) {
                New-Item -ItemType Directory -Force -Path (Split-Path $dst -Parent) | Out-Null
                Copy-Item -LiteralPath $src -Destination $dst -Recurse -Force
            }
        }
        $msg = "merge: unit $n by the merge queue on $machine"
        $mg = G $qpath ($ident + @('merge', '--no-ff', '--no-edit', '-m', $msg, $tip))
        if ($mg.Code -ne 0) {
            $un = @(Lines (G $qpath @('diff', '--name-only', '--diff-filter=U')).Out)
            if ($un.Count -gt 0 -and @($un | Where-Object { $unitFiles -notcontains $_ }).Count -eq 0) {
                foreach ($uf in $un) {
                    $co = G $qpath @('checkout', '--theirs', '--', $uf)
                    if ($co.Code -eq 0) { G $qpath @('add', '--', $uf) | Out-Null } else { G $qpath @('rm', '-q', '--', $uf) | Out-Null }
                }
                $cm = G $qpath ($ident + @('commit', '-q', '--no-edit'))
                if ($cm.Code -ne 0) { $res.Result = 'CONFLICT'; $res.Conflicts = $un; return $res }
            } else {
                G $qpath @('merge', '--abort') | Out-Null
                $res.Result = 'CONFLICT'; $res.Conflicts = @($un | Where-Object { $unitFiles -notcontains $_ })
                if ($un.Count -eq 0) { $res.Detail = ($mg.Out -replace '\s+', ' ') }
                return $res
            }
        }
        foreach ($c in $checks) {
            $r = Run-Check $c
            $res.Checks += $r
            if ($r.Code -ne 0) { $res.Result = 'FAILED'; $res.Detail = $c + $(if ($r.TimedOut) { " (stopped at its limit of $limitMin min)" } else { '' }); $res.Tail = $r.Tail; return $res }
        }
        if ($res.Escalate.Count -gt 0 -and -not $approved) { $res.Result = 'ESCALATED'; return $res }
        if ($approved) { $res.Approved = $approved }
        if ($DryRun) { $res.Result = 'WOULD-MERGE'; $res.TrunkAfter = (G $qpath @('rev-parse', 'HEAD')).Out; return $res }
        $p = G $qpath @('push', '-q', 'origin', "HEAD:refs/heads/$trunk")
        if ($p.Code -ne 0) {
            if ($p.Out -match '(?i)non-fast-forward|fetch first|rejected') { $res.Result = 'RETRY'; return $res }
            $res.Result = 'REFUSED'; $res.Detail = ($p.Out -replace '\s+', ' '); return $res
        }
        $res.TrunkAfter = (G $qpath @('rev-parse', 'HEAD')).Out
        $res.Result = 'MERGED'
        return $res
    } finally { Remove-QueueTree }
}

function Write-Record([int]$n, [string]$tip, $res, [string]$path) {
    $now = Get-Date -Format 'yyyy-MM-ddTHH:mm:sszzz'
    $t = New-Object System.Collections.Generic.List[string]
    $t.Add("UNIT: $n"); $t.Add("RESULT: $($res.Result)"); $t.Add("TIP: $tip")
    $t.Add("TRUNK: $trunk at $($res.TrunkBefore)" + $(if ($res.TrunkAfter) { " -> $($res.TrunkAfter)" } else { '' }))
    $t.Add("MACHINE: $machine"); $t.Add("TIME: $now")
    if ($res.Detail) { $t.Add("DETAIL: $($res.Detail)") }
    foreach ($c in $res.Checks) { $t.Add("CHECK: exit $($c.Code) <- $($c.Cmd)") }
    if ($checks.Count -eq 0) { $t.Add('CHECK: none') }
    foreach ($e in $res.Escalate) { $t.Add("ESCALATE: $e") }
    if ($res.Approved) { $t.Add("APPROVED: $($res.Approved)") }
    foreach ($c in $res.Conflicts) { $t.Add("CONFLICT: $c") }
    if ($res.Result -eq 'ESCALATED') {
        $link = "unit/$n into $trunk"
        if ($compareBase) { $link = "$compareBase/compare/$trunk...unit/$n" + '?expand=1' }
        $t.Add("TIM: one question for Tim, put by the planner: the reasons above, and whether this unit may land. Diff: $link")
        $t.Add("ON YES: the planner writes queue/approved-unit-$n-$($tip.Substring(0, 12)).md on merge-queue with APPROVED: <Tim's words>, and the next queue run lands it")
    }
    if ($res.Result -eq 'FAILED' -or $res.Result -eq 'CONFLICT') { $t.Add("NEXT: a unit brings unit/$n up to $trunk and fixes it; this one is not merged") }
    if ($res.Tail) { $t.Add(''); $t.Add('--- last lines of the failed check'); $t.Add($res.Tail) }
    return ($t -join "`n") + "`n"
}

function Push-Record([string]$path, [string]$text, [string]$subject) {
    if ($DryRun) { return 'dry run' }
    $tmpIndex = Join-Path ([IO.Path]::GetTempPath()) ('queue-index-' + [guid]::NewGuid().ToString('N'))
    $tmpFile = $tmpIndex + '.md'
    [IO.File]::WriteAllText($tmpFile, $text, (New-Object System.Text.UTF8Encoding($false)))
    try {
        for ($try = 1; $try -le 3; $try++) {
            G $main @('fetch', '-q', 'origin', '+refs/heads/merge-queue:refs/remotes/origin/merge-queue') | Out-Null
            $parent = (G $main @('rev-parse', '-q', '--verify', 'refs/remotes/origin/merge-queue')).Out
            $env:GIT_INDEX_FILE = $tmpIndex
            try {
                if ($parent) { G $main @('read-tree', $parent) | Out-Null } else { G $main @('read-tree', '--empty') | Out-Null }
                $blob = (G $main @('hash-object', '-w', $tmpFile)).Out
                G $main @('update-index', '--add', '--cacheinfo', "100644,$blob,$path") | Out-Null
                $tree = (G $main @('write-tree')).Out
            } finally { Remove-Item Env:\GIT_INDEX_FILE -ErrorAction SilentlyContinue; Remove-Item -LiteralPath $tmpIndex -ErrorAction SilentlyContinue }
            if ($parent) { $c = G $main ($ident + @('commit-tree', $tree, '-p', $parent, '-m', $subject)) } else { $c = G $main ($ident + @('commit-tree', $tree, '-m', $subject)) }
            if ($c.Code -ne 0) { return 'cannot commit the record: ' + $c.Out }
            $p = G $main @('push', '-q', 'origin', "$($c.Out):refs/heads/merge-queue")
            if ($p.Code -eq 0) { return $null }
        }
        return 'the record could not be pushed to merge-queue'
    } finally { Remove-Item -LiteralPath $tmpFile -ErrorAction SilentlyContinue }
}

$exit = 0
try {
    G $main @('fetch', '-q', 'origin', '+refs/heads/merge-queue:refs/remotes/origin/merge-queue') | Out-Null
    $units = @()
    foreach ($ref in (Lines (G $main @('for-each-ref', '--format=%(refname)', 'refs/remotes/origin/unit/')).Out)) {
        $m = [regex]::Match($ref, 'refs/remotes/origin/unit/(\d+)$')
        if ($m.Success) { $units += [pscustomobject]@{ N = [int]$m.Groups[1].Value; Ref = $ref } }
    }
    $any = $false
    foreach ($u in ($units | Sort-Object N)) {
        if ((G $main @('merge-base', '--is-ancestor', $u.Ref, $trunkRef)).Code -eq 0) { continue }
        $any = $true
        $tip = (G $main @('rev-parse', $u.Ref)).Out
        $subject = (G $main @('log', '-1', '--format=%s', $u.Ref)).Out
        if ($subject -notmatch "^report: unit 0*$($u.N) complete\b") { Write-Host "QUEUE: unit $($u.N) waits - its last commit is not 'report: unit $($u.N) complete' ($subject)"; continue }
        $recPath = "queue/unit-$($u.N)-$($tip.Substring(0, 12)).md"
        $earlier = G $main @('show', "refs/remotes/origin/merge-queue:$recPath")
        $approved = $null
        $ap = G $main @('show', "refs/remotes/origin/merge-queue:queue/approved-unit-$($u.N)-$($tip.Substring(0, 12)).md")
        if ($ap.Code -eq 0) { $approved = [regex]::Match($ap.Out, '(?m)^APPROVED:\s*(.+)$').Groups[1].Value.Trim(); if (-not $approved) { $approved = 'yes' } }
        $r = ''
        if ($earlier.Code -eq 0) { $r = [regex]::Match($earlier.Out, '(?m)^RESULT:\s*(\S+)').Groups[1].Value }
        if ($earlier.Code -eq 0 -and -not ($approved -and $r -eq 'ESCALATED')) {
            Write-Host "QUEUE: unit $($u.N) decided earlier at $($tip.Substring(0, 12)): $r (record $recPath on merge-queue)"
            continue
        }
        $res = $null
        for ($try = 1; $try -le 3; $try++) {
            $res = Try-Unit $u.N $u.Ref $tip $approved
            if ($res.Result -ne 'RETRY') { break }
            G $main @('fetch', '-q', 'origin') | Out-Null
        }
        if ($res.Result -eq 'RETRY') { $res.Result = 'REFUSED'; $res.Detail = "$trunk kept moving; three tries" }
        switch ($res.Result) {
            'MERGED' { $line = "QUEUE: unit $($u.N) MERGED into $trunk at $($res.TrunkAfter.Substring(0, 12))" + $(if ($res.Approved) { " (escalated; approved by Tim: $($res.Approved))" } else { '' }) }
            'WOULD-MERGE' { $line = "QUEUE: unit $($u.N) WOULD-MERGE into $trunk (dry run; checks passed on the merged result)" }
            'ESCALATED' {
                $chk = 'passed'; if ($checks.Count -eq 0) { $chk = 'none' }
                $link = "unit/$($u.N)"; if ($compareBase) { $link = "$compareBase/compare/$trunk...unit/$($u.N)?expand=1" }
                $line = "QUEUE: unit $($u.N) ESCALATED - " + ($res.Escalate -join '; ') + "; checks $chk on the merged result; Tim is asked, Claude lands it on his yes: $link"
            }
            'FAILED' { $line = "QUEUE: unit $($u.N) FAILED $($res.Detail) on the merged result" }
            'CONFLICT' { $line = "QUEUE: unit $($u.N) CONFLICT in " + $(if ($res.Conflicts.Count) { $res.Conflicts -join ', ' } else { $res.Detail }) }
            default { $line = "QUEUE: unit $($u.N) REFUSED push - $($res.Detail)" }
        }
        Write-Host $line
        if ($res.Result -eq 'MERGED') {
            # The unit's own worktree, if it has one here, goes once it is clean; the branch stays.
            $wt = $null
            foreach ($blk in ((G $main @('worktree', 'list', '--porcelain')).Out -split "`r?`n`r?`n")) {
                if ($blk -match "(?m)^branch refs/heads/unit/$($u.N)$") { $wt = [regex]::Match($blk, '(?m)^worktree (.+)$').Groups[1].Value }
            }
            if ($wt) {
                $rm = G $main @('worktree', 'remove', $wt)
                if ($rm.Code -eq 0) { Write-Host "QUEUE: unit $($u.N) worktree $wt removed" } else { Write-Host "QUEUE: unit $($u.N) worktree $wt kept - it has changes" }
            }
        }
        if ($res.Result -ne 'REFUSED' -or $res.Detail -notmatch 'cannot make') {
            $why = Push-Record $recPath (Write-Record $u.N $tip $res $recPath) "queue: unit $($u.N) $($res.Result) on $machine"
            if ($why -and $why -ne 'dry run') { Write-Host "QUEUE: unit $($u.N) record not pushed - $why" }
        }
    }
    if (-not $any) { Write-Host 'QUEUE: nothing to merge' }
} catch {
    Write-Host ('QUEUE: cannot run - ' + $_.Exception.Message); $exit = 2
} finally {
    Remove-Item -LiteralPath $lock -ErrorAction SilentlyContinue
}
exit $exit
