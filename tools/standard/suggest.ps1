# suggest.ps1 - posts a suggestion for the standard to its repository, so nobody carries it to Tim (STD-DEC-034).
# Copied into every project as tools\standard\suggest.ps1. The rule is STANDARD_RULES.md section 3.
#
#   suggest.ps1 -Title "one line" -Wrong "what went wrong, where and when" -Rule "the rule or change proposed"
#               [-Said "Tim's own words on it, with their date"] [-Fault]
#   suggest.ps1 -List      what waits in the standard's repository; this project's own, with their answers
#
# -Fault: a tool or file of the standard does not do what its rule says. It is repaired without asking Tim.
# Anything else is a rule, and is not one until Tim rules on it.
# Makes the branch request/<FROM>-<nnn> there, holding requests/<FROM>-<nnn>.md, and touches nothing here. Nothing
# private goes in it: no key, password, customer's name or price; the standard is copied into a public repository.
# Prints SUGGEST: lines. Exit 0 when posted or listed, 1 when not.
[CmdletBinding(PositionalBinding = $false)]
param([string]$Title, [string]$Wrong, [string]$Rule, [string]$Said, [switch]$Fault, [switch]$List,
      [string]$Root, [string]$Repo = 'https://github.com/TJDixon2022/ProjectStandard.git')
$ErrorActionPreference = 'Stop'
$env:GIT_TERMINAL_PROMPT = '0'; $env:GCM_INTERACTIVE = 'never'
$utf8 = New-Object System.Text.UTF8Encoding($false)
if (-not $Root) { $Root = (& git rev-parse --show-toplevel 2>$null) }
if (-not $Root) { Write-Host 'SUGGEST: NOT POSTED not inside a git repository'; exit 1 }
function Git-Run {   # quote '--' in a call: PowerShell takes a bare one for itself
    $eap = $ErrorActionPreference; $ErrorActionPreference = 'Continue'
    $out = & git -C $script:Root @args 2>&1 | ForEach-Object { "$_" }
    $script:GitOk = ($LASTEXITCODE -eq 0); $ErrorActionPreference = $eap
    return @($out)
}
# FROM is this project's name in the address book, else its PROJECT line.
$from = ''; $card = Join-Path $Root 'PROJECT_CARD.md'
if ((Test-Path -LiteralPath $card) -and [IO.File]::ReadAllText($card, $utf8) -match '(?m)^PROJECT:[ \t]*(.+?)[ \t]*\r?$') { $from = $Matches[1] }
$self = [regex]::Match("$(Git-Run remote get-url origin)", '([^/:\\]+[/\\][^/\\]+?)(\.git)?/?$').Groups[1].Value
$book = Join-Path $PSScriptRoot 'partners.txt'
if (Test-Path -LiteralPath $book) {
    foreach ($line in [IO.File]::ReadAllLines($book)) { $f = $line -split '\|'; if ($line -notmatch '^\s*#' -and $f.Count -eq 2 -and $f[1].Trim() -eq $self) { $from = $f[0].Trim() } }
}
$tag = $from -replace '[^A-Za-z0-9]', ''
if (-not $tag) { Write-Host 'SUGGEST: NOT POSTED PROJECT_CARD.md has no PROJECT line'; exit 1 }

if ($List) {
    Git-Run fetch -q --no-tags --prune $Repo '+refs/heads/request/*:refs/suggest/*' | Out-Null
    if (-not $GitOk) { Write-Host 'SUGGEST: UNREACHABLE the standard''s repository'; exit 1 }
    $n = 0
    foreach ($r in (Git-Run for-each-ref --sort=committerdate '--format=%(refname:lstrip=2)' refs/suggest)) {
        $t = (Git-Run show "refs/suggest/${r}:requests/$r.md") -join "`n"
        $status = [regex]::Match($t, '(?m)^STATUS:[ \t]*(\S+)').Groups[1].Value
        if ($status -ne 'OPEN' -and $r -notlike "$tag-*") { continue }
        $kind = [regex]::Match($t, '(?m)^KIND:[ \t]*(\w+)').Groups[1].Value; if (-not $kind) { $kind = 'request' }
        $n++; Write-Host "SUGGEST: $r $status ($kind) - $([regex]::Match($t, '(?m)^# \w+ \S+?: *(.+)$').Groups[1].Value)"
    }
    if (-not $n) { Write-Host 'SUGGEST: nothing waits' }
    exit 0
}
if (-not $Title -or -not $Wrong -or -not $Rule) { Write-Host 'SUGGEST: NOT POSTED -Title, -Wrong and -Rule are needed: one line, what went wrong, and what you propose'; exit 1 }
$tmp = [IO.Path]::GetTempFileName()
for ($try = 1; $try -le 5; $try++) {
    $have = Git-Run ls-remote --refs $Repo "refs/heads/request/$tag-*"
    if (-not $GitOk) { Write-Host 'SUGGEST: NOT POSTED the standard''s repository cannot be reached; put it, whole, in section 4 of the report'; exit 1 }
    $top = 0; foreach ($h in $have) { if ($h -match '-(\d+)$' -and [int]$Matches[1] -gt $top) { $top = [int]$Matches[1] } }
    $id = '{0}-{1:000}' -f $tag, ($top + 1)
    $kind = $(if ($Fault) { 'fault: the standard does not do what its rule says' } else { 'suggestion: a rule is proposed; it is not one until Tim rules on it' })
    $words = $(if ($Said) { $Said } else { 'Nothing recorded; this is the project''s own suggestion.' })
    $text = @("# Suggestion ${id}: $($Title -replace '\s+', ' ')", '', '```', "FROM:     $from", 'TO:       ProjectStandard', "NUMBER:   $id", "KIND:     $kind",
        "OPENED:   $((Get-Date).ToString('yyyy-MM-dd HH:mm zzz'))", "BRANCH:   request/$id, in the receiving repository", 'STATUS:   OPEN', 'ANSWERED: -', '```', '',
        '## What went wrong', '', $Wrong, '', '## The rule proposed', '', $Rule, '', '## What Tim said', '', $words, '', '## Response', '',
        '<Written by the Conductor. STATUS becomes DONE, DECLINED or QUESTION, ANSWERED the date; this says what was ruled, by whom, and the release it is in.>') -join "`n"
    [IO.File]::WriteAllText($tmp, $text + "`n", $utf8)
    $blob = "$(Git-Run hash-object -w --no-filters '--' $tmp)"
    $env:GIT_INDEX_FILE = "$tmp.index"
    Git-Run update-index --add --cacheinfo "100644,$blob,requests/$id.md" | Out-Null
    $tree = "$(Git-Run write-tree)"; Remove-Item Env:GIT_INDEX_FILE; Remove-Item -LiteralPath "$tmp.index" -ErrorAction SilentlyContinue
    [IO.File]::WriteAllText($tmp, "request: $id - $($Title -replace '\s+', ' ')`n", $utf8)
    $c = "$(Git-Run commit-tree $tree -F $tmp)"
    if ($GitOk) { Git-Run push -q --no-verify $Repo "${c}:refs/heads/request/$id" | Out-Null }
    if ($GitOk) { Remove-Item -LiteralPath $tmp; Write-Host "SUGGEST: posted $id; the answer comes in the same file, and the sync names it"; exit 0 }
}
Remove-Item -LiteralPath $tmp -ErrorAction SilentlyContinue
Write-Host 'SUGGEST: NOT POSTED the push was refused; put it, whole, in section 4 of the report'; exit 1
