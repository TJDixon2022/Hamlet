# split-log.ps1 - moves the decision log out of CLAUDE.md into DECISIONS.md, whole (STD-DEC-023).
# Copied into every project as tools\standard\split-log.ps1. A session runs it; Tim never does.
#
#   split-log.ps1          report: how big CLAUDE.md is, how many rulings its log holds, how many are sorted
#   split-log.ps1 -List    write rules\RULINGS-SORTED.md: one line per ruling, state "?"
#   split-log.ps1 -Move    move the log, once every ruling is sorted
#
# An old ruling can still be a live rule, and a rule nobody loads is a rule nobody follows. So the move is
# refused until rules\RULINGS-SORTED.md gives every ruling one state:
#   live       | <file>   the rule stands. <file> (CLAUDE.md, one under rules\, or one of the standard's documents)
#                         states it and cites its id
#   superseded | <id>     a later ruling replaced it
#   history    |          it decided one thing once, and nothing after it has to follow it
# The log is moved as it is: every character of the section goes to DECISIONS.md and nothing is reworded.
# It writes files and commits nothing. Exit 0 when done or reported, 1 when refused.

param([string]$Root, [switch]$List, [switch]$Move)
$ErrorActionPreference = 'Stop'
if (-not $Root) { $Root = (& git rev-parse --show-toplevel 2>$null) }
if (-not $Root) { Write-Host 'LOG: refused - not inside a git repository'; exit 1 }
$utf8 = New-Object System.Text.UTF8Encoding($false)
function Refuse([string]$why) { Write-Host "LOG: refused - $why"; exit 1 }

$claudePath = Join-Path $Root 'CLAUDE.md'
$decPath = Join-Path $Root 'DECISIONS.md'
$sortedPath = Join-Path $Root (Join-Path 'rules' 'RULINGS-SORTED.md')
if (-not (Test-Path -LiteralPath $claudePath)) { Refuse 'no CLAUDE.md' }
$raw = [IO.File]::ReadAllText($claudePath, $utf8)
$head = [IO.File]::ReadAllBytes($claudePath)   # ReadAllText drops the mark, so it is read from the bytes
$bom = $head.Length -ge 3 -and $head[0] -eq 0xEF -and $head[1] -eq 0xBB -and $head[2] -eq 0xBF
$crlf = $raw.Contains("`r`n")
$text = ($raw -replace "`r`n", "`n").TrimStart([char]0xFEFF)

# The section: from its "## ... Decision log" heading to the next "## " heading or "# " title outside a code fence.
$lines = $text.Split("`n")
$start = -1; $end = $lines.Count; $fence = $false
for ($i = 0; $i -lt $lines.Count; $i++) {
    if ($lines[$i] -match '^\s*(```|~~~)') { $fence = -not $fence; continue }
    if ($fence) { continue }
    if ($start -lt 0) { if ($lines[$i] -match ('^##\s+(' + [char]0xA7 + '?\d+(\.\d+)*[.)]?\s+)?Decision log\b')) { $start = $i } }
    elseif ($lines[$i] -match '^##?\s') { $end = $i; break }
}
$size = '{0} lines, {1:N0} characters' -f $lines.Count, $text.Length
$heading = $(if ($start -ge 0) { $lines[$start] } else { '' })
$body = $(if ($start -ge 0) { @($lines[$start..($end - 1)]) } else { @() })
if ($start -ge 0 -and (@($body | Where-Object { $_ -match '^\|' }).Count -eq 0)) {
    Write-Host "LOG: moved already - CLAUDE.md is $size; the log is in DECISIONS.md"; exit 0
}
if ($start -lt 0) { Write-Host "LOG: none - CLAUDE.md is $size and has no 'Decision log' section"; exit 0 }

# One entry per table row. Its id is the last cell where that is one (MURC's form), else the one its bold title
# opens with, else ROW- and the start of the row's hash. A second row with the same id gets #2, and so on.
$idRx = '[A-Z][A-Z0-9]{1,7}-DEC-\d+[a-z]?'
$sha = [Security.Cryptography.SHA256]::Create()
$rulings = @(); $seen = @{}
for ($i = 0; $i -lt $body.Count; $i++) {
    $l = $body[$i]
    if ($l -notmatch '^\|' -or $l -match '^\|[\s:|-]+$') { continue }
    if ($i + 1 -lt $body.Count -and $body[$i + 1] -match '^\|[\s:|-]*-[\s:|-]*$') { continue }   # a table's header row
    $cells = $l.Trim().Trim('|').Split('|')
    $last = $cells[$cells.Count - 1].Trim(' ', '*', '`')
    $m = [regex]::Match($last, "^$idRx")
    if (-not $m.Success) { $m = [regex]::Match($l, "\*\*\s*($idRx)"); $id = $m.Groups[1].Value } else { $id = $m.Value }
    if (-not $m.Success) { $id = 'ROW-' + ([BitConverter]::ToString($sha.ComputeHash($utf8.GetBytes($l))) -replace '-', '').Substring(0, 8).ToLower() }
    if ($seen.ContainsKey($id)) { $seen[$id]++; $id = $id + '#' + $seen[$id] } else { $seen[$id] = 1 }
    $t = [regex]::Match($l, '\*\*(.+?)\*\*')
    $title = $(if ($t.Success) { $t.Groups[1].Value } else { $l.Trim('|', ' ') })
    $title = ($title -replace '\|', '/').Trim()
    if ($title.Length -gt 110) { $title = $title.Substring(0, 107) + '...' }
    $rulings += [pscustomobject]@{ Id = $id; Title = $title }
}

if ($List) {
    if (Test-Path -LiteralPath $sortedPath) { Refuse 'rules\RULINGS-SORTED.md exists already; it is not overwritten' }
    $o = @('# RULINGS-SORTED.md', '',
        'Where every ruling in the decision log went when the log left `CLAUDE.md` (STD-DEC-023). Written once, by',
        '`tools\standard\split-log.ps1 -List`, and filled in by a session that read every ruling. Not kept up afterwards.', '',
        '`live` names the file that states the rule and cites its id; `superseded` names the ruling that replaced it;',
        '`history` decided one thing once.', '', '| Ruling | Title | State | Where |', '|---|---|---|---|')
    foreach ($r in $rulings) { $o += ('| {0} | {1} | ? |  |' -f $r.Id, $r.Title) }
    New-Item -ItemType Directory -Force -Path (Split-Path $sortedPath -Parent) | Out-Null
    [IO.File]::WriteAllText($sortedPath, (($o -join "`n") + "`n"), $utf8)
    Write-Host "LOG: $($rulings.Count) rulings listed in rules\RULINGS-SORTED.md, each to be sorted"
    exit 0
}

# What is not sorted yet, or is sorted to a file that does not hold it.
$state = @{}
if (Test-Path -LiteralPath $sortedPath) {
    foreach ($l in ([IO.File]::ReadAllText($sortedPath, $utf8) -split "`r?`n")) {
        if ($l -notmatch '^\|') { continue }
        $c = @($l.Trim().Trim('|').Split('|') | ForEach-Object { $_.Trim(' ', '`') })
        if ($c.Count -ge 4) { $state[$c[0]] = @($c[2].ToLower(), $c[3]) }
    }
}
$rest = ($(if ($start -gt 0) { $lines[0..($start - 1)] } else { @() }) + $(if ($end -lt $lines.Count) { $lines[$end..($lines.Count - 1)] } else { @() })) -join "`n"
$bad = @(); $count = @{ live = 0; superseded = 0; history = 0 }
foreach ($r in $rulings) {
    if (-not $state.ContainsKey($r.Id)) { $bad += "$($r.Id) not listed"; continue }
    $s, $where = $state[$r.Id]
    if (-not $count.ContainsKey($s)) { $bad += "$($r.Id) not sorted"; continue }
    $bare = $r.Id -replace '#\d+$', ''
    if ($s -eq 'superseded' -and -not $where) { $bad += "$($r.Id) superseded, by nothing named"; continue }
    if ($s -eq 'live') {
        $rel = $where.Replace('\', '/')
        if ($rel -notmatch '^(CLAUDE|STANDARD_RULES|CLAUDE_CODE|AI_CODE_GUARDRAILS|rules/[^/]+)\.md$' -or $rel -eq 'rules/RULINGS-SORTED.md') { $bad += "$($r.Id) live, but '$where' is not a file sessions read for rules"; continue }
        $hold = $(if ($rel -eq 'CLAUDE.md') { $rest } else { $p = Join-Path $Root $rel; if (Test-Path -LiteralPath $p) { [IO.File]::ReadAllText($p, $utf8) } else { '' } })
        if ($hold -notmatch ('(?<![\w-])' + [regex]::Escape($bare) + '(?!\d)')) { $bad += "$($r.Id) live, but $where does not cite it"; continue }
    }
    $count[$s]++
}
$sum = "$($rulings.Count) rulings: $($count.live) live, $($count.superseded) superseded, $($count.history) history, $($bad.Count) not settled"
if (-not $Move) { Write-Host "LOG: in CLAUDE.md, which is $size; $sum"; $bad | Select-Object -First 20 | ForEach-Object { Write-Host "  $_" }; exit 0 }
if ($bad.Count) { Write-Host "LOG: refused - $sum"; $bad | Select-Object -First 20 | ForEach-Object { Write-Host "  $_" }; exit 1 }
if (Test-Path -LiteralPath $decPath) { Refuse 'DECISIONS.md exists already; it is not overwritten' }

$section = $body -join "`n"
$dec = "# DECISIONS.md`n`nEvery ruling, whole, moved here from ``CLAUDE.md`` with nothing changed (STD-DEC-023). Search it by word or id;`ndo not read it whole. A new ruling is added here. Rules that work must follow are in ``CLAUDE.md`` and ``rules\``,`neach with its ruling's id.`n`n" + $section
$newLines = @($(if ($start -gt 0) { $lines[0..($start - 1)] } else { @() })) + @($heading, '', 'The log is in `DECISIONS.md` (STD-DEC-023). Search it by word or id; do not read it whole.', '') + @($(if ($end -lt $lines.Count) { $lines[$end..($lines.Count - 1)] } else { @() }))
$new = $newLines -join "`n"
function Save([string]$path, [string]$t) {
    if ($crlf) { $t = $t -replace "`n", "`r`n" }
    if ($bom) { $t = [string][char]0xFEFF + $t }
    [IO.File]::WriteAllText($path, $t, $utf8)
}
if (-not $dec.EndsWith("`n")) { $dec += "`n" }
Save $decPath $dec
# Read back before CLAUDE.md is touched: the section must be in DECISIONS.md character for character.
$back = ([IO.File]::ReadAllText($decPath, $utf8) -replace "`r`n", "`n")
if (-not $back.Contains($section)) { Remove-Item -LiteralPath $decPath -Force; Refuse 'DECISIONS.md did not read back the same; nothing was moved' }
Save $claudePath $new
Write-Host ("LOG: moved - $sum; CLAUDE.md $size -> {0} lines, {1:N0} characters" -f $newLines.Count, $new.Length)
exit 0
