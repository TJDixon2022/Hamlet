# todo.ps1 - a project's to-do list: Tim's phases with the items under each, and his one-off tasks (STD-DEC-036).
# Copied into every project as tools\standard\todo.ps1. The rule is STANDARD_RULES.md section 3.
#
#   todo.ps1 -Add "Put the signing keys in Bitwarden" [-How "steps, or a link"] [-Due 2026-12-31] [-Where QUIVERFULL]
#   todo.ps1 -AddPhase "Morse copy to 80%" -Goal "how he will know it is reached"
#   todo.ps1 -Add "Analyze the recordings" -Phase P-1 [-Who Claude]     (Tim, unless a unit will do it)
#   todo.ps1 -Done T-001 [-Note "what he said, or the unit"]            (P-1 too, once nothing under it is open)
#   todo.ps1 -Drop T-001 -Note "why"                                    (P-1 too)
#   todo.ps1 -Change T-001 [-What "..."] [-How "..."] [-Due "..."] [-Where "..."] [-Who "..."] [-Phase P-1]
#                                                                       (none clears -Due and -Phase; P-1 takes -What, -Goal)
#   todo.ps1 -List                                     this project's open items by phase, the most pressing first
#   todo.ps1 -All                                      every project's, from partners.txt
#   -Project "License Manager"                         work on that project's list instead of this one's
#
# The list is TODO.md on the branch todo of the project's own repository, and nothing else is on that branch. It is made
# the first time, never merged, and the checkout is left alone. A "## P-<n> [STATE] name" heading for each phase, one row
# for each item; a closed one stays, with its date.
# Never a key, password or token in it: name the thing and where it is. In a public repository, nothing private at all.
# Prints TODO: lines. Exit 0 when done, 1 when not.
[CmdletBinding(PositionalBinding = $false)]
param([string]$Add, [string]$AddPhase, [string]$Done, [string]$Drop, [string]$Change, [switch]$List, [switch]$All,
      [string]$What, [string]$How, [string]$Due, [string]$Where, [string]$Note,
      [string]$Phase, [string]$Goal, [string]$Who,
      [string]$Project, [string]$Root, [string]$Repo, [string]$Book)
$ErrorActionPreference = 'Stop'
$env:GIT_TERMINAL_PROMPT = '0'; $env:GCM_INTERACTIVE = 'never'   # a sign-in window would wait for ever
$utf8 = New-Object System.Text.UTF8Encoding($false)
try { [Console]::OutputEncoding = $utf8 } catch { }   # Windows PowerShell reads git's output in the console's code page
$columns = 'Id', 'State', 'Who', 'Since', 'Due', 'Where', 'What', 'How', 'Closed'

function Stop-With($text) { Write-Host "TODO: $text"; exit 1 }
function Git-Run {   # quote '--' in a call: PowerShell takes a bare one for itself
    $eap = $ErrorActionPreference; $ErrorActionPreference = 'Continue'
    $out = & git -C $script:Root -c http.lowSpeedLimit=1000 -c http.lowSpeedTime=60 @args 2>&1 | ForEach-Object { "$_" }
    $script:GitOk = ($LASTEXITCODE -eq 0); $ErrorActionPreference = $eap
    return @($out)
}
function Cell([string]$s) {   # one line, no bar: a row is split at its bars
    $s = ($s -replace '\s+', ' ').Trim() -replace '\|', '/'
    if ($s) { return $s }; return '-'
}
function Assert-NoSecret([string]$s) {
    $shapes = '-----BEGIN', '\b(ghp|gho|ghs|github_pat)_\w{16,}', '\b(sk|xai|pk)-[\w-]{16,}', '\bAKIA[0-9A-Z]{12,}', '\beyJ[\w-]{16,}',
        '(?i)\b(password|passwd|pwd|token|secret|api[ _-]?key|recovery code)\s*[:=]\s*\S', '(?<![\w/.\\-])(?=[A-Za-z+/]*\d)[A-Za-z0-9+/]{40,}={0,2}(?![\w/.\\-])'
    foreach ($p in $shapes) { if ($s -match $p) { Stop-With 'REFUSED that looks like a key, password or token; say what it is and where it is, never the thing itself' } }
}
function Read-Due([string]$s) {
    if (-not $s -or $s -eq 'none' -or $s -eq '-') { return '-' }
    $d = [datetime]::MinValue
    if (-not [datetime]::TryParseExact($s, 'yyyy-MM-dd', [Globalization.CultureInfo]::InvariantCulture, 'None', [ref]$d)) { Stop-With "REFUSED -Due $s; it is a day like 2026-12-31, or none" }
    return $s
}
function Get-Items([string]$url) {   # sets $Tip: the branch's commit, empty where there is no list yet, null when out of reach
    $script:Tip = $null; $script:Phases = @(); $items = @(); $in = ''
    $have = "$(Git-Run ls-remote --refs $url refs/heads/todo)"
    if (-not $GitOk) { return @() }
    $script:Tip = ''; if ($have -notmatch '^([0-9a-f]{40,})\s') { return @() }
    $sha = $Matches[1]
    Git-Run fetch -q --no-tags $url $sha | Out-Null
    if (-not $GitOk) { $script:Tip = $null; return @() }
    $script:Tip = $sha
    foreach ($line in (Git-Run show "${sha}:TODO.md")) {
        if ($line -match '^## (P-\d+) \[(\w+)\] (.+)$') {
            $in = $Matches[1]; $script:Phases += [pscustomobject]@{ Id = $in; State = $Matches[2]; Name = $Matches[3].Trim(); Goal = '-'; Closed = '-' }; continue
        }
        if ($line -match '^## ') { $in = ''; continue }
        if ($in -and $line -match '^(GOAL|CLOSED): (.+)$') { $script:Phases[-1].$($Matches[1]) = $Matches[2].Trim(); continue }
        if ($line -notmatch '^\| T-\d+ \|') { continue }
        $c = @($line.Trim().Trim('|') -split '\|' | ForEach-Object { $_.Trim() })
        $i = [ordered]@{}; for ($n = 0; $n -lt $columns.Count; $n++) { $i[$columns[$n]] = $(if ($n -lt $c.Count) { $c[$n] } else { '-' }) }
        $i['Phase'] = $in; $items += [pscustomobject]$i
    }
    return $items
}
function Show-Items([string]$name, $items) {
    $today = (Get-Date).Date; $open = @($items | Where-Object { $_.State -eq 'OPEN' }); $live = @($Phases | Where-Object { $_.State -eq 'OPEN' })
    if (-not $open.Count -and -not $live.Count) { Write-Host "TODO: $name - nothing open"; return }
    Write-Host "TODO: $name - $($open.Count) open"
    foreach ($p in ($live + @([pscustomobject]@{ Id = ''; Name = 'One-offs'; Goal = '-' }))) {
        $its = @($items | Where-Object { $_.Phase -eq $p.Id }); $mine = @($its | Where-Object { $_.State -eq 'OPEN' })
        if ($p.Id) {
            Write-Host "TODO:  $($p.Id) $($p.Name): $(@($its | Where-Object { $_.State -eq 'DONE' }).Count) of $(@($its | Where-Object { $_.State -ne 'DROPPED' }).Count) done"
            if ($p.Goal -ne '-') { Write-Host "TODO:     goal: $($p.Goal)" }
        } elseif ($mine.Count -and $live.Count) { Write-Host 'TODO:  One-offs' }
        foreach ($i in ($mine | Sort-Object @{ e = { if ($_.Due -eq '-') { '9999' } else { $_.Due } } }, Since, Id)) {
            $age = ($today - [datetime]$i.Since).Days
            $s = "$($i.Id) $($i.What) ($(if ($age -lt 1) { 'since today' } elseif ($age -eq 1) { '1 day' } else { "$age days" })"
            if ($i.Who -ne 'Tim') { $s += "; $($i.Who)'s" }
            if ($i.Due -ne '-') { $s += "; due $($i.Due)$(if ([datetime]$i.Due -lt $today) { ', LATE' })" }
            if ($i.Where -ne '-') { $s += "; on $($i.Where)" }
            Write-Host "TODO:   $s)"
            if ($i.How -ne '-') { Write-Host "TODO:        how: $($i.How)" }
        }
    }
}
function Next-Id($all, [string]$form) {
    $top = 0; foreach ($i in $all) { $n = [int]($i.Id -replace '\D'); if ($n -gt $top) { $top = $n } }
    return $form -f ($top + 1)
}
function Assert-Phase([string]$id) {
    if (-not ($Phases | Where-Object { $_.Id -eq $id -and $_.State -eq 'OPEN' })) { Stop-With "REFUSED $id is not an open phase of $name" }
}
function Format-List($items) {
    $row = { param($i) "| $(@($columns | ForEach-Object { $i.$_ }) -join ' | ') |" }
    $isOpen = { $_.State -eq 'OPEN' }; $isShut = { $_.State -ne 'OPEN' }
    $text = @("# To do: $name", '', "Tim's phases with the items under each, and his one-off tasks. Written by ``tools\standard\todo.ps1``, never by hand",
        '(STD-DEC-036). He says a thing is done in any chat of the project. Never a key, password or token here.', '',
        "PROJECT: $name", "OPEN: $(@($items | Where-Object $isOpen).Count)", "UPDATED: $((Get-Date).ToString('yyyy-MM-ddTHH:mm:sszzz'))")
    foreach ($p in (@($Phases | Where-Object $isOpen) + @([pscustomobject]@{ Id = '' }) + @($Phases | Where-Object $isShut))) {
        $its = @($items | Where-Object { $_.Phase -eq $p.Id })
        if ($p.Id) {
            $text += '', "## $($p.Id) [$($p.State)] $($p.Name)", '', "GOAL: $($p.Goal)"
            if ($p.Closed -ne '-') { $text += "CLOSED: $($p.Closed)" }
        } elseif ($its.Count) { $text += '', '## One-offs' }
        if ($its.Count) { $text += '', "| $($columns -join ' | ') |", "|$('---|' * $columns.Count)" }
        foreach ($i in (@($its | Where-Object $isOpen) + @($its | Where-Object $isShut))) { $text += (& $row $i) }
    }
    return ($text -join "`n") + "`n"
}

if (-not $Root) { $Root = (& git rev-parse --show-toplevel 2>$null) }
if (-not $Root) { Stop-With 'REFUSED not inside a git repository' }
if (-not $Book) { $Book = Join-Path $PSScriptRoot 'partners.txt' }
$partners = @()
if (Test-Path -LiteralPath $Book) {
    foreach ($line in [IO.File]::ReadAllLines($Book)) { $f = $line -split '\|'; if ($line -notmatch '^\s*#' -and $f.Count -eq 2) { $partners += [pscustomobject]@{ Name = $f[0].Trim(); Where = $f[1].Trim() } } }
}
function Get-Url([string]$where) { if ($where -match '^[^/:\\]+/[^/:\\]+$') { return "https://github.com/$where.git" }; return $where }

if ($All) {
    $missed = 0
    foreach ($p in $partners) {
        $items = @(Get-Items (Get-Url $p.Where))
        if ($null -eq $Tip) { $missed++; Write-Host "TODO: $($p.Name) - UNREACHABLE" }
        elseif (-not $Tip) { Write-Host "TODO: $($p.Name) - no list yet" }
        else { Show-Items $p.Name $items }
    }
    if ($missed) { exit 1 }; exit 0
}

# Which list: the named project's, or this repository's.
$name = $Project; $origin = "$(Git-Run remote get-url origin)"
if ($Project) {
    $p = $partners | Where-Object { $_.Name -eq $Project } | Select-Object -First 1
    if (-not $p) { Stop-With "REFUSED $Project is not in partners.txt" }
    if (-not $Repo) { $Repo = Get-Url $p.Where }
} else {
    $self = [regex]::Match($origin, '([^/:\\]+[/\\][^/\\]+?)(\.git)?/?$').Groups[1].Value
    $p = $partners | Where-Object { $_.Where -eq $self } | Select-Object -First 1
    $card = Join-Path $Root 'PROJECT_CARD.md'
    if ($p) { $name = $p.Name } elseif ((Test-Path -LiteralPath $card) -and [IO.File]::ReadAllText($card, $utf8) -match '(?m)^PROJECT:[ \t]*(.+?)[ \t]*\r?$') { $name = $Matches[1] }
    if (-not $name) { Stop-With 'REFUSED PROJECT_CARD.md has no PROJECT line' }
    if (-not $Repo) { $Repo = 'origin' }
}

if ($List) {
    $items = @(Get-Items $Repo)
    if ($null -eq $Tip) { Stop-With 'UNREACHABLE the list could not be read' }
    Show-Items $name $items; exit 0
}
$asked = @(@($Add, $AddPhase, $Done, $Drop, $Change) | Where-Object { $_ })
if ($asked.Count -ne 1) { Stop-With 'REFUSED one of -Add, -AddPhase, -Done, -Drop, -Change, -List or -All is needed' }
if ($Drop -and -not $Note) { Stop-With 'REFUSED -Note is needed: why it no longer matters' }
Assert-NoSecret "$Add $AddPhase $Goal $What $How $Note $Where"
if ($AddPhase -and -not $Goal) { Stop-With 'REFUSED -Goal is needed: how he will know the phase is reached' }
if ($Who -and $Who -notin 'Tim', 'Claude') { Stop-With 'REFUSED -Who is Tim or Claude' }
if ($Who) { $Who = (Get-Culture).TextInfo.ToTitleCase($Who.ToLower()) }
$day = Read-Due $Due; $Phase = $Phase.Trim().ToUpper(); $today = (Get-Date).ToString('yyyy-MM-dd')
$tmp = [IO.Path]::GetTempFileName()
for ($try = 1; $try -le 5; $try++) {   # another session may write between the read and the push; then read again
    $items = @(Get-Items $Repo)
    if ($null -eq $Tip) { Stop-With 'NOT WRITTEN the repository cannot be reached; put the item in the report or tell Tim' }
    if ($Phase -and $Phase -ne 'NONE') { Assert-Phase $Phase }
    if ($AddPhase) {
        $same = $Phases | Where-Object { $_.State -eq 'OPEN' -and $_.Name -eq (Cell $AddPhase) } | Select-Object -First 1
        if ($same) { Write-Host "TODO: $($same.Id) is already open: $($same.Name)"; exit 0 }
        $id = Next-Id $Phases 'P-{0}'; $did = 'added'
        $Phases += [pscustomobject]@{ Id = $id; State = 'OPEN'; Name = (Cell $AddPhase); Goal = (Cell $Goal); Closed = '-' }
    } elseif ($Add) {
        $same = $items | Where-Object { $_.State -eq 'OPEN' -and $_.What -eq (Cell $Add) } | Select-Object -First 1
        if ($same) { Write-Host "TODO: $($same.Id) is already open: $($same.What)"; exit 0 }
        $id = Next-Id $items 'T-{0:000}'; $did = 'added'
        $items += [pscustomobject]@{ Id = $id; State = 'OPEN'; Who = $(if ($Who) { $Who } else { 'Tim' }); Since = $today; Due = $day; Where = (Cell $Where)
            What = (Cell $Add); How = (Cell $How); Closed = '-'; Phase = ($Phase -replace 'NONE') }
    } else {
        $id = $asked[0].Trim().ToUpper(); $it = @($items) + @($Phases) | Where-Object { $_.Id -eq $id } | Select-Object -First 1
        if (-not $it) { Stop-With "REFUSED $id is not on the list of $name" }
        if ($it.State -ne 'OPEN') { Stop-With "REFUSED $id was already closed ($($it.State), $($it.Closed)); add a new one if it is back" }
        $under = @($items | Where-Object { $_.Phase -eq $id -and $_.State -eq 'OPEN' })
        if ($Change) {
            if ($id -like 'P-*') { if ($What) { $it.Name = Cell $What }; if ($Goal) { $it.Goal = Cell $Goal } }
            else {
                if ($What) { $it.What = Cell $What }; if ($How) { $it.How = Cell $How }; if ($Where) { $it.Where = Cell $Where }; if ($Due) { $it.Due = $day }
                if ($Who) { $it.Who = $Who }; if ($Phase) { $it.Phase = $Phase -replace 'NONE' }
            }
            $did = 'changed'
        } elseif ($under.Count) { Stop-With "REFUSED $id still has open items: $(@($under | ForEach-Object { $_.Id }) -join ', '); close or move them first" }
        else {
            $it.State = $(if ($Done) { 'DONE' } else { 'DROPPED' }); $did = $it.State.ToLower()
            $it.Closed = $today; if ($Note) { $it.Closed = "$today, $(Cell $Note)" }
        }
    }
    $open = @($items | Where-Object { $_.State -eq 'OPEN' })
    [IO.File]::WriteAllText($tmp, (Format-List $items), $utf8)
    $blob = "$(Git-Run hash-object -w --no-filters '--' $tmp)"
    $was = $env:GIT_INDEX_FILE; $env:GIT_INDEX_FILE = "$tmp.index"
    Git-Run update-index --add --cacheinfo "100644,$blob,TODO.md" | Out-Null
    $tree = "$(Git-Run write-tree)"; $env:GIT_INDEX_FILE = $was; Remove-Item -LiteralPath "$tmp.index" -ErrorAction SilentlyContinue
    [IO.File]::WriteAllText($tmp, "todo: $id $did [skip ci]`n", $utf8)
    if ($Tip) { $c = "$(Git-Run commit-tree $tree -p $Tip -F $tmp)" } else { $c = "$(Git-Run commit-tree $tree -F $tmp)" }
    if (-not $GitOk) { Remove-Item -LiteralPath $tmp; Stop-With "NOT WRITTEN the commit failed: $c" }
    Git-Run push -q --no-verify $Repo "${c}:refs/heads/todo" | Out-Null
    if ($GitOk) { Remove-Item -LiteralPath $tmp; Write-Host "TODO: $name $id $did, pushed; $($open.Count) open"; exit 0 }
}
Remove-Item -LiteralPath $tmp -ErrorAction SilentlyContinue
Stop-With 'NOT WRITTEN the push was refused; put the item in the report or tell Tim'
