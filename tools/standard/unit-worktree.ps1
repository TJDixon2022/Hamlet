# unit-worktree.ps1 - gives one unit its own checkout, so units can run side by side in one repository
# (STD-DEC-019). Copied into every project as tools\standard\unit-worktree.ps1. Claude Code runs it in
# place of switching branches when CLAUDE.md carries PARALLEL-UNITS: 2 or more:
#
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\standard\unit-worktree.ps1 -Unit 201
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\standard\unit-worktree.ps1 -Unit 201 -Remove
#
# Makes (or finds) <repo>.units\unit-<n> beside the repository, on branch unit/<n> tracking
# origin/unit/<n>, copies in the untracked files CLAUDE.md lists on its WORKTREE-COPY: line (local
# settings a build needs; never secrets the repository forbids), and prints one line:
#   WORKTREE: <path> on unit/<n> at <sha>
#   WORKTREE: refused - <why>
# The main checkout stays on the trunk, so the sync and the merge queue run there. -Remove takes the
# worktree away only when it has no uncommitted change; the branch is never deleted.

param(
    [Parameter(Mandatory = $true)][int]$Unit,
    [switch]$Remove,
    [string]$Root
)
$ErrorActionPreference = 'Stop'
if (-not $Root) { $Root = (& git rev-parse --show-toplevel 2>$null) }
if (-not $Root) { Write-Host 'WORKTREE: refused - not inside a git repository'; exit 1 }

function G([string]$dir, [string[]]$a) {
    $eap = $ErrorActionPreference; $ErrorActionPreference = 'Continue'
    $out = & git -C $dir @a 2>&1 | Out-String
    $code = $LASTEXITCODE
    $ErrorActionPreference = $eap
    return [pscustomobject]@{ Code = $code; Out = $out.Trim() }
}

$common = (G $Root @('rev-parse', '--path-format=absolute', '--git-common-dir')).Out
if (-not $common -or -not (Test-Path -LiteralPath $common)) { $common = Join-Path $Root '.git' }
$main = Split-Path $common -Parent
$unitsDir = Join-Path (Split-Path $main -Parent) ((Split-Path $main -Leaf) + '.units')
$path = Join-Path $unitsDir "unit-$Unit"
$branch = "unit/$Unit"

# Where the unit already has a worktree, that one is used.
$existing = $null
foreach ($blk in ((G $main @('worktree', 'list', '--porcelain')).Out -split "`r?`n`r?`n")) {
    if ($blk -match "(?m)^branch refs/heads/unit/$Unit$") { $existing = [regex]::Match($blk, '(?m)^worktree (.+)$').Groups[1].Value }
}

if ($Remove) {
    if (-not $existing) { Write-Host "WORKTREE: none for $branch"; exit 0 }
    $r = G $main @('worktree', 'remove', $existing)
    if ($r.Code -ne 0) { Write-Host "WORKTREE: kept $existing - it has uncommitted changes or untracked files: $($r.Out -replace '\s+', ' ')"; exit 1 }
    Write-Host "WORKTREE: removed $existing; branch $branch kept"
    exit 0
}

$f = G $main @('fetch', '-q', 'origin', "+refs/heads/$($branch):refs/remotes/origin/$branch")
if ($f.Code -ne 0) { Write-Host "WORKTREE: refused - origin has no $branch (the planning session pushes it first): $($f.Out -replace '\s+', ' ')"; exit 1 }

if (-not $existing) {
    if ((G $main @('rev-parse', '--abbrev-ref', 'HEAD')).Out -eq $branch) { Write-Host "WORKTREE: refused - the main checkout is on $branch; switch it back to the trunk first"; exit 1 }
    New-Item -ItemType Directory -Force -Path $unitsDir | Out-Null
    if ((G $main @('rev-parse', '-q', '--verify', "refs/heads/$branch")).Code -eq 0) {
        $a = G $main @('worktree', 'add', '-q', $path, $branch)
    } else {
        $a = G $main @('worktree', 'add', '-q', '--track', '-b', $branch, $path, "origin/$branch")
    }
    if ($a.Code -ne 0) { Write-Host "WORKTREE: refused - $($a.Out -replace '\s+', ' ')"; exit 1 }
    $existing = $path
}

# Untracked files a build needs, from CLAUDE.md's WORKTREE-COPY: line. Never overwrites.
$claude = Join-Path $main 'CLAUDE.md'
if (Test-Path -LiteralPath $claude) {
    $m = [regex]::Match([IO.File]::ReadAllText($claude), '(?m)^\s*\**WORKTREE-COPY\:\**\s*(.+?)\s*$')
    if ($m.Success -and $m.Groups[1].Value -notmatch '^(none|-)$') {
        foreach ($c in ($m.Groups[1].Value.Trim('`', ' ') -split '[,;]' | ForEach-Object { $_.Trim() } | Where-Object { $_ })) {
            $src = Join-Path $main $c; $dst = Join-Path $existing $c
            if ((Test-Path -LiteralPath $src) -and -not (Test-Path -LiteralPath $dst)) {
                New-Item -ItemType Directory -Force -Path (Split-Path $dst -Parent) | Out-Null
                Copy-Item -LiteralPath $src -Destination $dst -Recurse -Force
            }
        }
    }
}

$sha = (G $existing @('rev-parse', '--short=12', 'HEAD')).Out
Write-Host "WORKTREE: $existing on $branch at $sha"
exit 0
