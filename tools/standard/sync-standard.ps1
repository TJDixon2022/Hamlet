# sync-standard.ps1 - brings THIS repository to the newest released standard, and lists its requests.
# Copied into every project as tools\standard\sync-standard.ps1. A session runs it on the trunk before
# it writes or executes a work instruction, and a night runs it before it starts:
#
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\standard\sync-standard.ps1
#
# A release is a branch release/vMAJOR.MINOR.PATCH (or a tag vMAJOR.MINOR.PATCH) on
# github.com/TJDixon2022/ProjectStandard. Work on main that is not released is a draft and is never pulled.
# Prints one line a session quotes:
#   STANDARD: <version> current
#   STANDARD: <old> -> <new> updated, pushed to <trunk>
#   STANDARD: <old> -> <new> on branch standard/v<new>, pushed; <trunk> unchanged until it is merged
#   STANDARD: <old>, <new> not applied - <why>
#   STANDARD: UNREACHABLE <why>
# then a CLAUDE.md line (its size, and whether the decision log is still in it: STD-DEC-023),
# then REQUESTS lines (CLAUDE_CODE.md §0, messages between projects), then DELIVERY lines (STD-DEC-017:
# every tracked script for Tim that does not report for itself is named REFUSED), and before them CHANGES lines
# (STD-DEC-031: posted process changes this repository has not done) and STATUS lines (STD-DEC-032: where the
# project is by its commits, and what in its status file says otherwise), both printed by check-delivery.ps1.
#
# Rules (standard 5.0, MURC unit 198's fault 4): it writes only on the trunk with no unit open and no
# uncommitted change to a standard file; it commits only the standard files; it pushes what it commits;
# and it never leaves a commit that origin does not have.
# Exit 0 when current or updated, 1 when the standard was not applied or could not be checked.

param(
    [string]$Repo = 'https://github.com/TJDixon2022/ProjectStandard.git',
    [string]$Root
)
$ErrorActionPreference = 'Stop'
if (-not $Root) { $Root = (& git rev-parse --show-toplevel 2>$null) }
if (-not $Root) { Write-Host 'STANDARD: UNREACHABLE not inside a git repository'; exit 1 }

function Git-Quiet {
    # Runs git with stderr folded in, without PowerShell 5.1 turning stderr into an error.
    $eap = $ErrorActionPreference; $ErrorActionPreference = 'Continue'
    $out = & git -C $Root @args 2>&1 | Out-String
    $code = $LASTEXITCODE
    $ErrorActionPreference = $eap
    return [pscustomobject]@{ Code = $code; Out = $out.Trim() }
}

function Claude-Line([string]$key) {
    $p = Join-Path $Root 'CLAUDE.md'
    if (-not (Test-Path -LiteralPath $p)) { return $null }
    $m = [regex]::Match([IO.File]::ReadAllText($p), "(?m)^\s*\**$key\:\**\s*(.+?)\s*$")
    if ($m.Success) { return $m.Groups[1].Value.Trim('`', ' ') } else { return $null }
}

function Show-Deliveries {
    # Scripts for Tim that do not report for themselves (STD-DEC-017). Informational: never changes the exit code.
    $cd = Join-Path $Root 'tools\standard\check-delivery.ps1'
    if (-not (Test-Path -LiteralPath $cd)) { Write-Host 'DELIVERY: UNCHECKED - tools\standard\check-delivery.ps1 is not installed yet'; return }
    & (Get-Process -Id $PID).Path -NoProfile -ExecutionPolicy Bypass -File $cd -Root $Root | ForEach-Object { Write-Host $_ }
}

function Show-Size {
    # CLAUDE.md is loaded by every session, so it stays a map (STD-DEC-023). Informational: never changes the exit code.
    $p = Join-Path $Root 'CLAUDE.md'
    if (-not (Test-Path -LiteralPath $p)) { Write-Host 'CLAUDE.md: missing'; return }
    $t = [IO.File]::ReadAllText($p) -replace "`r`n", "`n"
    $n = $t.TrimEnd("`n").Split("`n").Count
    $size = '{0} lines, {1:N0} characters' -f $n, $t.Length
    $why = @()
    if ($n -gt 200) { $why += 'over 200 lines' }
    if ($t.Length -gt 20000) { $why += 'over 20,000 characters' }
    if (-not (Test-Path -LiteralPath (Join-Path $Root 'DECISIONS.md'))) { $why += 'the decision log is still in it (tools\standard\split-log.ps1)' }
    if ($why.Count) { Write-Host "CLAUDE.md: $size - TOO BIG: $($why -join '; ')" } else { Write-Host "CLAUDE.md: $size - ok" }
}

function Show-Rest { Show-Size; Show-Requests; Show-Deliveries }

function Show-Requests {
    # Open requests are branches request/<FROM>-<nnn>. Into this repository: on origin.
    # From this repository: on every other project in tools\standard\partners.txt (STD-DEC-024), and on any
    # further owner/repository or address on the PARTNERS line of CLAUDE.md.
    $project = $null
    $card = Join-Path $Root 'PROJECT_CARD.md'
    if (Test-Path -LiteralPath $card) {
        $m = [regex]::Match([IO.File]::ReadAllText($card), '(?m)^PROJECT:\s*(.+?)\s*$')
        if ($m.Success -and $m.Groups[1].Value -notlike '*FILL IN*') { $project = $m.Groups[1].Value }
    }
    if (-not $project) { $project = Split-Path $Root -Leaf }
    $tag = ($project -replace '[^A-Za-z0-9]', '')
    $in = Git-Quiet ls-remote --refs origin 'refs/heads/request/*'
    if ($in.Code -ne 0) { Write-Host 'REQUESTS: UNREACHABLE origin'; }
    else {
        $names = @($in.Out -split "`n" | Where-Object { $_ -match 'refs/heads/(request/\S+)' } | ForEach-Object { [regex]::Match($_, 'refs/heads/(request/\S+)').Groups[1].Value })
        if ($names.Count -eq 0) { Write-Host 'REQUESTS: inbox empty' } else { Write-Host ("REQUESTS: inbox " + $names.Count + " open: " + ($names -join ', ')) }
    }
    $tags = @("refs/heads/request/$tag-*")
    $self = [regex]::Match((Git-Quiet remote get-url origin).Out, '([^/:\\]+[/\\][^/\\]+?)(\.git)?/?$').Groups[1].Value
    $targets = @()
    $book = Join-Path $Root 'tools/standard/partners.txt'
    if (Test-Path -LiteralPath $book) {
        foreach ($line in [IO.File]::ReadAllLines($book)) {
            if ($line -match '^\s*#' -or $line -notmatch '\|') { continue }
            $f = $line -split '\|'
            $targets += [pscustomobject]@{ Name = $f[0].Trim(); Where = $f[1].Trim() }
            # <FROM> is this project's name in the address book; its PROJECT line was used before 8.1.
            if ($f[1].Trim() -eq $self) { $tags += 'refs/heads/request/' + ($f[0] -replace '[^A-Za-z0-9]', '') + '-*' }
        }
    } else { Write-Host 'REQUESTS: tools\standard\partners.txt is not installed yet' }
    foreach ($p in ("$(Claude-Line 'PARTNERS')" -split '[,; ]+')) {
        # A bare name is a project in the address book already; only an address adds one.
        if ($p -match '[/\\]' -and @($targets | Where-Object { $_.Where -eq $p }).Count -eq 0) { $targets += [pscustomobject]@{ Name = $p; Where = $p } }
    }
    $tags = @($tags | Select-Object -Unique)
    $sent = 0; $missed = @()
    foreach ($t in $targets) {
        if ($t.Where -eq $self) { continue }
        $url = $t.Where
        if ($url -notmatch '[:/\\].*[:/\\]|^https?:') { $url = "https://github.com/$url.git" }
        $out = Git-Quiet ls-remote --refs $url @tags
        if ($out.Code -ne 0) { $missed += $t.Name; continue }
        $names = @($out.Out -split "`n" | Where-Object { $_ -match 'refs/heads/(request/\S+)' } | ForEach-Object { [regex]::Match($_, 'refs/heads/(request/\S+)').Groups[1].Value })
        if ($names.Count) { $sent += $names.Count; Write-Host ("REQUESTS: sent to $($t.Name), " + $names.Count + " open: " + ($names -join ', ') + ' (read each file for its STATUS)') }
    }
    if ($sent -eq 0) { Write-Host 'REQUESTS: sent, none open' }
    if ($missed.Count) { Write-Host ('REQUESTS: UNREACHABLE ' + ($missed -join ', ')) }
}

# Newest release.
$tags = & git ls-remote --refs $Repo 'refs/tags/v*' 'refs/heads/release/v*' 2>$null
if ($LASTEXITCODE -ne 0 -or -not $tags) { Write-Host "STANDARD: UNREACHABLE cannot list releases of $Repo"; Show-Rest; exit 1 }
$versions = @()
foreach ($line in $tags) {
    $m = [regex]::Match($line, 'refs/(?:tags|heads/release)/v(\d+)\.(\d+)\.(\d+)$')
    if ($m.Success) { $versions += [pscustomobject]@{ Ref = $(if ($line -match 'refs/heads/') { 'release/' } else { '' }); Tag = 'v' + $m.Groups[1].Value + '.' + $m.Groups[2].Value + '.' + $m.Groups[3].Value; Key = [int]$m.Groups[1].Value * 1000000 + [int]$m.Groups[2].Value * 1000 + [int]$m.Groups[3].Value } }
}
if ($versions.Count -eq 0) { Write-Host 'STANDARD: UNREACHABLE no release yet'; Show-Rest; exit 1 }
$pick = ($versions | Sort-Object Key | Select-Object -Last 1)
$latestVersion = $pick.Tag.Substring(1)
$latest = $pick.Ref + $pick.Tag

# What this repository has.
$have = 'none'
$rec = Join-Path $Root 'STANDARD.md'
if (Test-Path -LiteralPath $rec) {
    $m = [regex]::Match([IO.File]::ReadAllText($rec), '(?m)^STANDARD:\s*(\S+)')
    if ($m.Success) { $have = $m.Groups[1].Value }
}
# A rule trial (STD-DEC-025) that trial.txt asks for and STANDARD.md does not record yet, or the reverse, is not current.
$trialHave = 'none'; $trialWant = 'none'
if (Test-Path -LiteralPath $rec) {
    $m = [regex]::Match([IO.File]::ReadAllText($rec), '(?m)^TRIAL:\s*(.+?)\s*$')
    if ($m.Success) { $trialHave = $m.Groups[1].Value }
}
$trialPath = Join-Path (Join-Path (Join-Path $Root 'tools') 'standard') 'trial.txt'
if (Test-Path -LiteralPath $trialPath) {
    $t = [IO.File]::ReadAllText($trialPath)
    $trialWant = [regex]::Match($t, '(?m)^TRIAL:\s*([A-Za-z0-9-]+)\s*$').Groups[1].Value
    $back = @([regex]::Match($t, '(?m)^PUT-BACK:[ \t]*(.*?)\s*$').Groups[1].Value -split '[ ,]+' | Where-Object { $_ } | Sort-Object -Unique)
    if ($back.Count) { $trialWant += ', put back ' + ($back -join ' ') }
}
$trialNote = $(if ($trialWant -ne 'none') { " (rule trial $trialWant)" } else { '' })
if ($have -eq $latestVersion -and $trialHave -eq $trialWant) { Write-Host "STANDARD: $have current$trialNote"; Show-Rest; exit 0 }

function Not-Applied([string]$why) { Write-Host "STANDARD: $have, $latestVersion not applied - $why"; Show-Rest; exit 1 }

# Only on the trunk, with no unit open.
$trunk = $null
$cardPath = Join-Path $Root 'PROJECT_CARD.md'
if (Test-Path -LiteralPath $cardPath) {
    $m = [regex]::Match([IO.File]::ReadAllText($cardPath), '(?m)^TRUNK:\s*([A-Za-z0-9._/-]+)\s*$')
    if ($m.Success) { $trunk = $m.Groups[1].Value }
}
if (-not $trunk) {
    $r = Git-Quiet symbolic-ref --short refs/remotes/origin/HEAD
    if ($r.Code -eq 0 -and $r.Out) { $trunk = $r.Out -replace '^origin/', '' }
}
if (-not $trunk) { $trunk = 'main' }
$branch = (Git-Quiet rev-parse --abbrev-ref HEAD).Out
if ($branch -ne $trunk) { Not-Applied "on '$branch', not the trunk '$trunk'; the sync writes only on the trunk" }
if (Test-Path -LiteralPath (Join-Path $Root 'NightShift\running.json')) { Not-Applied 'a night is running' }
$statusPath = Join-Path $Root 'PROJECT_STATUS.md'
if ((Test-Path -LiteralPath $statusPath) -and (Select-String -LiteralPath $statusPath -Pattern '^STATE:\s*EXECUTING' -Quiet)) { Not-Applied 'a unit is EXECUTING' }
# A unit running in its own worktree (STD-DEC-019) is a unit open, though this checkout is on the trunk.
$wtl = Git-Quiet worktree list --porcelain
foreach ($blk in ($wtl.Out -split "`r?`n`r?`n")) {
    $wb = [regex]::Match($blk, '(?m)^branch refs/heads/(unit/\S+)$')
    if ($wb.Success) { Not-Applied ("$($wb.Groups[1].Value) is open in the worktree " + [regex]::Match($blk, '(?m)^worktree (.+)$').Groups[1].Value) }
}
$stdPaths = @('CLAUDE_CODE.md', 'AI_CODE_GUARDRAILS.md', 'README-FIRST-RULES.md', 'STANDARD_RULES.md', 'CLAUDE.md', 'STANDARD.md', 'README-FIRST.md', 'PLANNING_PROMPT.md', 'tools/standard', 'tools/templates')
$dirty = Git-Quiet status --porcelain --untracked-files=no -- @stdPaths
if ($dirty.Out) { Not-Applied ('uncommitted changes to standard files: ' + (($dirty.Out -split "`n" | ForEach-Object { $_.Trim() }) -join '; ')) }
$f = Git-Quiet fetch -q origin $trunk
if ($f.Code -ne 0) { Not-Applied "cannot fetch origin/$trunk" }
$ahead = (Git-Quiet rev-list --count "origin/$trunk..HEAD").Out
$behind = (Git-Quiet rev-list --count "HEAD..origin/$trunk").Out
if ($ahead -ne '0') { Not-Applied "$trunk has $ahead local commit(s) origin does not have" }
if ($behind -ne '0') {
    $ff = Git-Quiet merge -q --ff-only "origin/$trunk"
    if ($ff.Code -ne 0) { Not-Applied "$trunk is $behind behind origin and cannot fast-forward" }
}

# Fetch that release and let its own update script apply it to this repository only.
$tmp = Join-Path ([IO.Path]::GetTempPath()) ('standard-' + [guid]::NewGuid().ToString('N'))
& git clone -q --depth 1 --branch $latest $Repo $tmp 2>$null
if ($LASTEXITCODE -ne 0) { Write-Host "STANDARD: UNREACHABLE cannot fetch $latest"; Show-Rest; exit 1 }
try {
    Remove-Item -LiteralPath (Join-Path $tmp 'DRAFT.txt') -ErrorAction SilentlyContinue
    # The tag is the version. A release whose STANDARD_VERSION.txt disagrees with its tag is refused.
    $fileVersion = (Get-Content -LiteralPath (Join-Path $tmp 'STANDARD_VERSION.txt') -TotalCount 1).Trim()
    if ($fileVersion -ne $latestVersion) { Write-Host "STANDARD: UNREACHABLE release $latest says $fileVersion inside; fix the release"; Show-Rest; exit 1 }
    $list = Join-Path $tmp 'this-repo.txt'
    $name = Split-Path $Root -Leaf
    $originUrl = (Git-Quiet remote get-url origin).Out
    $repoName = 'self'
    $mm = [regex]::Match($originUrl, 'github\.com[:/](.+?)(\.git)?$')
    if ($mm.Success) { $repoName = $mm.Groups[1].Value }
    "$name | $Root | $repoName | $trunk" | Set-Content -LiteralPath $list -Encoding UTF8
    $before = (Git-Quiet rev-parse HEAD).Out
    $out = & (Get-Process -Id $PID).Path -NoProfile -ExecutionPolicy Bypass -File (Join-Path $tmp 'update-standard.ps1') -Commit -ProjectsFile $list
    $applyCode = $LASTEXITCODE
    $result = ($out | Where-Object { $_ -like "$name *" } | Select-Object -First 1)
    $after = (Git-Quiet rev-parse HEAD).Out
    if ($applyCode -ne 0 -or $after -eq $before) {
        if ($after -ne $before) { Git-Quiet reset -q --keep $before | Out-Null }
        $out | ForEach-Object { Write-Host $_ }
        if ($result -like '*SKIPPED*') { Not-Applied $result.Substring($name.Length).Trim() }
        Not-Applied "$latest did not apply"
    }

    # Push. Where the trunk cannot be pushed, or CLAUDE.md says STANDARD-PUSH: branch, use our own branch.
    if (-not (Test-Path -LiteralPath $trialPath)) { $trialNote = '' }   # this release ended the trial
    $mode = Claude-Line 'STANDARD-PUSH'
    if ($mode -ne 'branch') {
        $p = Git-Quiet push -q origin "HEAD:refs/heads/$trunk"
        if ($p.Code -eq 0) { Write-Host "STANDARD: $have -> $latestVersion updated, pushed to $trunk$trialNote"; Show-Rest; exit 0 }
    }
    $sb = "standard/v$latestVersion"
    Git-Quiet branch -f $sb $after | Out-Null
    $reset = Git-Quiet reset -q --keep $before
    $p = Git-Quiet push -q -f origin "refs/heads/$($sb):refs/heads/$sb"
    if ($p.Code -ne 0) {
        Git-Quiet branch -D $sb | Out-Null
        Not-Applied ('cannot push ' + $trunk + ' or ' + $sb + ': ' + ($p.Out -replace '\s+', ' '))
    }
    if ($reset.Code -ne 0) { Write-Host "STANDARD: $have -> $latestVersion on branch $sb, pushed; $trunk still holds the commit locally: $($reset.Out)"; Show-Rest; exit 1 }
    Write-Host "STANDARD: $have -> $latestVersion on branch $sb, pushed; $trunk unchanged until it is merged$trialNote"
    Show-Rest
    exit 0
} finally {
    Remove-Item -LiteralPath $tmp -Recurse -Force -ErrorAction SilentlyContinue
}
