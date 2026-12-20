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
# then REQUESTS lines (CLAUDE_CODE.md §0, requests between projects).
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

function Show-Requests {
    # Open requests are branches request/<FROM>-<nnn>. Into this repository: on origin.
    # From this repository: on each partner named on the PARTNERS line of CLAUDE.md.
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
    $partners = Claude-Line 'PARTNERS'
    if ($partners -and $partners -notmatch '^(none|-)$') {
        foreach ($p in ($partners -split '[,; ]+' | Where-Object { $_ })) {
            $url = $p
            if ($p -notmatch '[:/\\].*[:/\\]|^https?:') { $url = "https://github.com/$p.git" }
            $out = Git-Quiet ls-remote --refs $url "refs/heads/request/$tag-*"
            if ($out.Code -ne 0) { Write-Host "REQUESTS: sent to $p UNREACHABLE"; continue }
            $names = @($out.Out -split "`n" | Where-Object { $_ -match 'refs/heads/(request/\S+)' } | ForEach-Object { [regex]::Match($_, 'refs/heads/(request/\S+)').Groups[1].Value })
            if ($names.Count -eq 0) { Write-Host "REQUESTS: sent to $p, none open" } else { Write-Host ("REQUESTS: sent to $p, " + $names.Count + " open: " + ($names -join ', ') + ' (read each file for its STATUS)') }
        }
    }
}

# Newest release.
$tags = & git ls-remote --refs $Repo 'refs/tags/v*' 'refs/heads/release/v*' 2>$null
if ($LASTEXITCODE -ne 0 -or -not $tags) { Write-Host "STANDARD: UNREACHABLE cannot list releases of $Repo"; Show-Requests; exit 1 }
$versions = @()
foreach ($line in $tags) {
    $m = [regex]::Match($line, 'refs/(?:tags|heads/release)/v(\d+)\.(\d+)\.(\d+)$')
    if ($m.Success) { $versions += [pscustomobject]@{ Ref = $(if ($line -match 'refs/heads/') { 'release/' } else { '' }); Tag = 'v' + $m.Groups[1].Value + '.' + $m.Groups[2].Value + '.' + $m.Groups[3].Value; Key = [int]$m.Groups[1].Value * 1000000 + [int]$m.Groups[2].Value * 1000 + [int]$m.Groups[3].Value } }
}
if ($versions.Count -eq 0) { Write-Host 'STANDARD: UNREACHABLE no release yet'; Show-Requests; exit 1 }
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
if ($have -eq $latestVersion) { Write-Host "STANDARD: $have current"; Show-Requests; exit 0 }

function Not-Applied([string]$why) { Write-Host "STANDARD: $have, $latestVersion not applied - $why"; Show-Requests; exit 1 }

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
$stdPaths = @('CLAUDE_CODE.md', 'AI_CODE_GUARDRAILS.md', 'README-FIRST-RULES.md', 'CLAUDE.md', 'STANDARD.md', 'README-FIRST.md', 'PLANNING_PROMPT.md', 'tools/standard', 'tools/templates')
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
if ($LASTEXITCODE -ne 0) { Write-Host "STANDARD: UNREACHABLE cannot fetch $latest"; Show-Requests; exit 1 }
try {
    Remove-Item -LiteralPath (Join-Path $tmp 'DRAFT.txt') -ErrorAction SilentlyContinue
    # The tag is the version. A release whose STANDARD_VERSION.txt disagrees with its tag is refused.
    $fileVersion = (Get-Content -LiteralPath (Join-Path $tmp 'STANDARD_VERSION.txt') -TotalCount 1).Trim()
    if ($fileVersion -ne $latestVersion) { Write-Host "STANDARD: UNREACHABLE release $latest says $fileVersion inside; fix the release"; Show-Requests; exit 1 }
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
    $mode = Claude-Line 'STANDARD-PUSH'
    if ($mode -ne 'branch') {
        $p = Git-Quiet push -q origin "HEAD:refs/heads/$trunk"
        if ($p.Code -eq 0) { Write-Host "STANDARD: $have -> $latestVersion updated, pushed to $trunk"; Show-Requests; exit 0 }
    }
    $sb = "standard/v$latestVersion"
    Git-Quiet branch -f $sb $after | Out-Null
    $reset = Git-Quiet reset -q --keep $before
    $p = Git-Quiet push -q -f origin "refs/heads/$($sb):refs/heads/$sb"
    if ($p.Code -ne 0) {
        Git-Quiet branch -D $sb | Out-Null
        Not-Applied ('cannot push ' + $trunk + ' or ' + $sb + ': ' + ($p.Out -replace '\s+', ' '))
    }
    if ($reset.Code -ne 0) { Write-Host "STANDARD: $have -> $latestVersion on branch $sb, pushed; $trunk still holds the commit locally: $($reset.Out)"; Show-Requests; exit 1 }
    Write-Host "STANDARD: $have -> $latestVersion on branch $sb, pushed; $trunk unchanged until it is merged"
    Show-Requests
    exit 0
} finally {
    Remove-Item -LiteralPath $tmp -Recurse -Force -ErrorAction SilentlyContinue
}
