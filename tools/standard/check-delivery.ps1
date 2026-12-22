# check-delivery.ps1 - refuses a script for Tim that does not report for itself (STD-DEC-017, standard 5.6).
# Copied into every project as tools\standard\check-delivery.ps1.
#
#   check-delivery.ps1 <zip or folder> [...]         the planner's gate: run it on every zip that holds a
#                                                    script for Tim, before the zip is handed over
#   check-delivery.ps1 -Stamp <zip> [...]           the same, and on OK writes <zip>.pass beside the zip: the
#                                                    DELIVERY line and the zip's SHA-256 (STD-DEC-027)
#   check-delivery.ps1 -Verify <zip> [...]          at handover: the zip has a .pass, the zip is unchanged
#                                                    since it, and it still passes. Prints HANDOVER: lines
#   check-delivery.ps1 -Sweep <folder>              every zip and loose script under a folder (a project's
#                                                    shared files), skipping any folder named retired
#   check-delivery.ps1                               the sync's pass: every tracked zip, and every tracked
#                                                    .bat or .cmd outside a templates folder and outside the
#                                                    NOT-HANDED: line of CLAUDE.md, in this repository
#
# Prints one line per delivery, which the planner quotes in the message that hands the zip over:
#   DELIVERY: OK <name> (<k> script(s): <names>)
#   DELIVERY: REFUSED <name> - <reason>; <reason>
#   DELIVERY: none in this repository
# Exit 0 when every delivery checked is OK (or there is none), 1 when any is refused.
#
# What it refuses, for each .bat or .cmd in the delivery other than an extraction gate:
#   1. a launcher that is not tools\templates\run-and-report.template.bat byte for byte, outside the
#      REPLACE block, or whose REPLACE block holds anything but set "REPO=..." and set "REPO_URL=...";
#   2. a run-and-report.ps1 missing from beside it, or differing from the standard's copy;
#   3. a <name>.steps.ps1 missing, not parsing, or holding at the top level anything but SecretPath,
#      Step and $variable assignments;
#   4. Read-Host, Pause, Start-Transcript, Out-GridView or Write-Host anywhere in it (Set-Clipboard is
#      allowed: putting the next prompt on the clipboard saves Tim a step),
#      or any text asking Tim to read, copy, paste or screenshot;
#   5. a Step not marked -Secret that names a SecretPath or looks at key material, a token or a password;
#   6. a literal secret in the steps file (a private-key block or a token);
#   7. any other .ps1 in the delivery that no steps file names.

[CmdletBinding(PositionalBinding = $false)]
param(
    [Parameter(ValueFromRemainingArguments = $true)][string[]]$Path,
    [string]$Root,
    [switch]$Stamp,
    [switch]$Verify,
    [string]$Sweep
)
$script:Exempt = @()
$ErrorActionPreference = 'Stop'
$std = Join-Path $PSScriptRoot '..\templates'
if (-not (Test-Path -LiteralPath (Join-Path $std 'run-and-report.ps1'))) { $std = Join-Path $PSScriptRoot 'templates' }   # in ProjectStandard itself: standard\
$wrapperStd = Join-Path $std 'run-and-report.ps1'
$launcherStd = Join-Path $std 'run-and-report.template.bat'
if (-not (Test-Path -LiteralPath $wrapperStd) -or -not (Test-Path -LiteralPath $launcherStd)) {
    Write-Host 'DELIVERY: UNCHECKED - tools\templates\run-and-report.ps1 or run-and-report.template.bat is missing; run the sync'
    exit 1
}
function Norm([string]$t) { ($t -replace "`r`n", "`n").TrimStart([char]0xFEFF).TrimEnd("`n") }
function Hash-File([string]$p) { (Get-FileHash -Algorithm SHA256 -LiteralPath $p).Hash }
function Outside-Replace([string]$t) {
    $lines = (Norm $t) -split "`n"
    $keep = @(); $inside = @(); $in = $false
    foreach ($l in $lines) {
        if ($l -match '<<<\s*END REPLACE') { $in = $false; $keep += '<<REPLACE>>'; continue }
        if ($l -match '<<<\s*REPLACE') { $in = $true; continue }
        if ($in) { $inside += $l } else { $keep += $l }
    }
    return [pscustomobject]@{ Outside = ($keep -join "`n"); Inside = $inside }
}
$launcherShape = (Outside-Replace ([IO.File]::ReadAllText($launcherStd))).Outside
function Text-Hash([string]$p) {
    # Line endings and a BOM are not differences: .gitattributes writes CRLF on Windows, a web planner LF.
    $sha = [Security.Cryptography.SHA256]::Create()
    ([BitConverter]::ToString($sha.ComputeHash([Text.Encoding]::UTF8.GetBytes((Norm ([IO.File]::ReadAllText($p)))))) -replace '-', '')
}
$wrapperHash = Text-Hash $wrapperStd

$askTim = '(?i)screen\s*shot|\bpaste\b|\bcopy (this|the|it|what)|tell claude|what (this|the) window says|send (this|it|that|the \w+) to|read (this|the) (window|screen|output) (to|back)'
$keyish = '(?i)\\keys?\\|/keys?/|\.pem\b|\.pfx\b|\.p12\b|\.key\b|\.snk\b|private|token|secret|password|passphrase|credential'
$literalSecret = '-----BEGIN [A-Z0-9 ]*PRIVATE KEY-----|gh[pousr]_[A-Za-z0-9]{20,}|github_pat_[A-Za-z0-9_]{20,}|\bAKIA[0-9A-Z]{16}\b|\bsk-[A-Za-z0-9_-]{20,}'
$banned = @('Read-Host', 'Pause', 'Start-Transcript', 'Stop-Transcript', 'Out-GridView', 'Write-Host')

function Check-Steps([string]$file) {
    $why = @()
    $tokens = $null; $errs = $null
    $ast = [System.Management.Automation.Language.Parser]::ParseFile($file, [ref]$tokens, [ref]$errs)
    if ($errs -and $errs.Count -gt 0) { return @("$([IO.Path]::GetFileName($file)) does not parse: " + $errs[0].Message) }
    $leaf = [IO.Path]::GetFileName($file)
    $secretPaths = @()
    foreach ($st in $ast.EndBlock.Statements) {
        if ($st -is [System.Management.Automation.Language.AssignmentStatementAst]) { continue }
        $cmd = $null
        if ($st -is [System.Management.Automation.Language.PipelineAst] -and $st.PipelineElements.Count -eq 1 -and $st.PipelineElements[0] -is [System.Management.Automation.Language.CommandAst]) { $cmd = $st.PipelineElements[0] }
        $nm = $(if ($cmd) { $cmd.GetCommandName() } else { $null })
        if ($nm -eq 'SecretPath') {
            $arg = $cmd.CommandElements | Select-Object -Skip 1 -First 1
            if ($arg -is [System.Management.Automation.Language.StringConstantExpressionAst]) { $secretPaths += $arg.Value }
            continue
        }
        if ($nm -ne 'Step') { $why += "$leaf line $($st.Extent.StartLineNumber): only Step, SecretPath and assignments at the top level"; continue }
        $name = $cmd.CommandElements | Select-Object -Skip 1 -First 1
        $isSecret = @($cmd.CommandElements | Where-Object { $_ -is [System.Management.Automation.Language.CommandParameterAst] -and $_.ParameterName -eq 'Secret' }).Count -gt 0
        $block = @($cmd.CommandElements | Where-Object { $_ -is [System.Management.Automation.Language.ScriptBlockExpressionAst] })
        if ($block.Count -ne 1) { $why += "$leaf line $($st.Extent.StartLineNumber): a Step needs a name and one { } block"; continue }
        if (-not $isSecret) {
            $text = $block[0].Extent.Text
            $hit = $null
            foreach ($sp in $secretPaths) { if ($text.IndexOf($sp, [StringComparison]::OrdinalIgnoreCase) -ge 0) { $hit = $sp } }
            if (-not $hit) { $m = [regex]::Match($text, $keyish); if ($m.Success) { $hit = $m.Value } }
            $label = $name.Extent.Text.Trim([char[]]@([char]39, [char]34))
            if ($hit) { $why += "$leaf step '$label' names '$hit' and is not marked -Secret" }
        }
    }
    foreach ($c in $ast.FindAll({ param($a) $a -is [System.Management.Automation.Language.CommandAst] }, $true)) {
        $cn = $c.GetCommandName()
        if ($cn -and (($banned -contains $cn) -or ($cn -eq 'echo') -or (($cn -eq 'cmd') -and ($c.Extent.Text -match '(?i)pause')))) { $why += "$leaf line $($c.Extent.StartLineNumber): $cn talks to Tim's window; the log is the report" }
    }
    foreach ($s in $ast.FindAll({ param($a) $a -is [System.Management.Automation.Language.StringConstantExpressionAst] -or $a -is [System.Management.Automation.Language.ExpandableStringExpressionAst] }, $true)) {
        if ($s.Extent.Text -match $askTim) { $why += "$leaf line $($s.Extent.StartLineNumber): asks Tim to read, copy, paste or screenshot" }
    }
    $raw = [IO.File]::ReadAllText($file)
    if ($raw -match $literalSecret) { $why += "$leaf holds a literal key or token" }
    return $why
}

function Check-Folder([string]$dir, [bool]$deep) {
    $why = @()
    $scripts = @(Get-ChildItem -LiteralPath $dir -Recurse:$deep -File | Where-Object { $_.Extension -in '.bat', '.cmd' })
    $launchers = @($scripts | Where-Object { $_.Name -notmatch '(?i)extract-gate' -and $script:Exempt -notcontains $_.FullName })
    $names = @()
    $stepsTexts = ''
    $allowedPs1 = @()
    foreach ($b in $launchers) {
        $names += $b.Name
        $rel = $b.Name
        $shape = Outside-Replace ([IO.File]::ReadAllText($b.FullName))
        if ($shape.Outside -ne $launcherShape) { $why += "$rel is not tools\templates\run-and-report.template.bat verbatim" }
        $bad = @($shape.Inside | Where-Object { $_.Trim() -and $_ -notmatch '^\s*set "(REPO|REPO_URL)=[^"%&|<>^]+"\s*$' -and $_ -notmatch '^\s*rem\b' })
        if ($bad.Count -gt 0 -or @($shape.Inside | Where-Object { $_ -match 'set "REPO' }).Count -lt 1) { $why += "$rel REPLACE block must hold only set ""REPO=..."" and set ""REPO_URL=...""" }
        if (@($shape.Inside | Where-Object { $_ -match '<Project>' }).Count -gt 0) { $why += "$rel REPLACE block still says <Project>" }
        $w = Join-Path $b.DirectoryName 'run-and-report.ps1'
        if (-not (Test-Path -LiteralPath $w)) { $why += "run-and-report.ps1 is missing beside $rel" }
        elseif ((Text-Hash $w) -ne $wrapperHash) { $why += "run-and-report.ps1 beside $rel differs from the standard's copy" }
        $s = Join-Path $b.DirectoryName ($b.BaseName + '.steps.ps1')
        if (-not (Test-Path -LiteralPath $s)) { $why += "$($b.BaseName).steps.ps1 is missing beside $rel" }
        else { $why += Check-Steps $s; $stepsTexts += [IO.File]::ReadAllText($s); $allowedPs1 += $s }
    }
    foreach ($p in @(Get-ChildItem -LiteralPath $dir -Recurse:$deep -File -Filter '*.ps1')) {
        if ($p.Name -eq 'run-and-report.ps1' -or $allowedPs1 -contains $p.FullName -or $script:Exempt -contains $p.FullName) { continue }
        if ($p.Name -like '*.steps.ps1') { $why += "$($p.Name) has no launcher of its own name" ; continue }
        if ($stepsTexts.IndexOf($p.Name, [StringComparison]::OrdinalIgnoreCase) -lt 0) { $why += "$($p.Name) is in the delivery but no steps file runs it" }
    }
    return [pscustomobject]@{ Why = $why; Names = $names }
}

function Check-One([string]$item, [string]$label) {
    $tmp = $null
    try {
        $dir = $item
        $deep = $false
        if ((Test-Path -LiteralPath $item -PathType Leaf) -and $item -match '(?i)\.zip$') {
            $tmp = Join-Path ([IO.Path]::GetTempPath()) ('check-delivery-' + [guid]::NewGuid().ToString('N'))
            Add-Type -AssemblyName System.IO.Compression.FileSystem
            [IO.Compression.ZipFile]::ExtractToDirectory((Resolve-Path -LiteralPath $item).Path, $tmp)
            $dir = $tmp
            $deep = $true
        } elseif (-not (Test-Path -LiteralPath $item -PathType Container)) {
            Write-Host "DELIVERY: REFUSED $label - not a zip or a folder"; return $false
        }
        $r = Check-Folder $dir $deep
        if ($r.Names.Count -eq 0) { $script:LastOk = "DELIVERY: OK $label (no script for Tim in it)"; Write-Host $script:LastOk; return $true }
        if ($r.Why.Count -gt 0) { Write-Host ("DELIVERY: REFUSED $label - " + (($r.Why | Select-Object -Unique) -join '; ')); return $false }
        $script:LastOk = ("DELIVERY: OK $label (" + $r.Names.Count + " script(s): " + ($r.Names -join ', ') + ')')
        Write-Host $script:LastOk
        return $true
    } catch {
        Write-Host "DELIVERY: REFUSED $label - cannot be read: $($_.Exception.Message)"; return $false
    } finally {
        if ($tmp) { Remove-Item -LiteralPath $tmp -Recurse -Force -ErrorAction SilentlyContinue }
    }
}

function Zip-Hash([string]$p) { (Get-FileHash -Algorithm SHA256 -LiteralPath $p).Hash.ToLower() }
function Std-Version {
    foreach ($c in @((Join-Path $PSScriptRoot '..\..\STANDARD_VERSION.txt'), (Join-Path $PSScriptRoot '..\STANDARD_VERSION.txt'), (Join-Path $PSScriptRoot '..\..\STANDARD.md'))) {
        if (Test-Path -LiteralPath $c) { $m = [regex]::Match([IO.File]::ReadAllText($c), '(\d+\.\d+\.\d+)'); if ($m.Success) { return $m.Groups[1].Value } }
    }
    return 'unknown'
}
function Write-Pass([string]$zip) {
    # The pass a handover checks (STD-DEC-027). It names the zip's bytes, so a zip changed after it has no pass.
    $lines = @(
        $script:LastOk,
        ('SHA256: ' + (Zip-Hash $zip)),
        ('CHECKED: ' + (Get-Date).ToString('yyyy-MM-ddTHH:mm:sszzz')),
        ('CHECKER: check-delivery.ps1 sha256 ' + (Get-FileHash -Algorithm SHA256 -LiteralPath $PSCommandPath).Hash.ToLower() + ', standard ' + (Std-Version))
    )
    [IO.File]::WriteAllText($zip + '.pass', (($lines -join "`r`n") + "`r`n"), (New-Object System.Text.UTF8Encoding($false)))
    Write-Host ('PASS: written ' + [IO.Path]::GetFileName($zip) + '.pass')
}

$ok = $true
if ($Sweep) {
    if (-not (Test-Path -LiteralPath $Sweep -PathType Container)) { Write-Host "SWEEP: $Sweep is not a folder"; exit 1 }
    $base = (Resolve-Path -LiteralPath $Sweep).Path
    $all = @(Get-ChildItem -LiteralPath $base -Recurse -File -ErrorAction SilentlyContinue | Where-Object { $_.FullName -notmatch '(?i)[\\/]retired[\\/]' })
    $n = 0
    foreach ($f in $all) {
        $rel = $f.FullName.Substring($base.Length).TrimStart('\', '/')
        if ($f.Extension -ieq '.zip') {
            $n++
            if (-not (Check-One $f.FullName $rel)) { $ok = $false }
            elseif ($script:LastOk -notlike '*no script for Tim*' -and -not (Test-Path -LiteralPath ($f.FullName + '.pass'))) { Write-Host "HANDOVER: NO PASS $rel - passes the check but has never been stamped; run -Stamp before it is handed over" }
        } elseif ($f.Extension -in '.bat', '.cmd', '.ps1', '.vbs', '.exe', '.msi') {
            $n++; $ok = $false
            Write-Host "DELIVERY: REFUSED $rel - a loose script; Tim is handed only checked zips (STD-DEC-006, STD-DEC-027)"
        }
    }
    if ($n -eq 0) { Write-Host "SWEEP: nothing to hand Tim under $Sweep" }
} elseif ($Path -and $Verify) {
    foreach ($p in $Path) {
        $leaf = Split-Path $p -Leaf
        $pass = $p + '.pass'
        if (-not (Test-Path -LiteralPath $pass)) { Write-Host "HANDOVER: REFUSED $leaf - no $leaf.pass; run check-delivery.ps1 -Stamp"; $ok = $false; continue }
        $m = [regex]::Match([IO.File]::ReadAllText($pass), '(?m)^SHA256:\s*([0-9a-f]{64})')
        if (-not $m.Success -or $m.Groups[1].Value -ne (Zip-Hash $p)) { Write-Host "HANDOVER: REFUSED $leaf - the zip changed after its pass"; $ok = $false; continue }
        if (Check-One $p $leaf) { Write-Host "HANDOVER: OK $leaf" } else { Write-Host "HANDOVER: REFUSED $leaf - it no longer passes the check"; $ok = $false }
    }
} elseif ($Path) {
    foreach ($p in $Path) {
        if (Check-One $p (Split-Path $p -Leaf)) { if ($Stamp -and $p -match '(?i)\.zip$') { Write-Pass $p } }
        else { $ok = $false; if (Test-Path -LiteralPath ($p + '.pass')) { Remove-Item -LiteralPath ($p + '.pass') -Force; Write-Host ('PASS: removed ' + (Split-Path $p -Leaf) + '.pass') } }
    }
} else {
    if (-not $Root) { $Root = (& git rev-parse --show-toplevel 2>$null) }
    if (-not $Root) { Write-Host 'DELIVERY: UNCHECKED - not inside a git repository'; exit 1 }
    # The posted process changes (STD-DEC-031). Called from here, not from sync-standard.ps1, because a sync script
    # from before 8.8 runs this file from the release it has just applied: the first sync already shows the lines.
    $pc = Join-Path $PSScriptRoot 'process-changes.ps1'
    if (Test-Path -LiteralPath $pc) { & (Get-Process -Id $PID).Path -NoProfile -ExecutionPolicy Bypass -File $pc -Root $Root | ForEach-Object { Write-Host $_ } }
    $st = Join-Path $PSScriptRoot 'status.ps1'   # what the commits say, beside what the status file says (STD-DEC-032)
    if (Test-Path -LiteralPath $st) { & (Get-Process -Id $PID).Path -NoProfile -ExecutionPolicy Bypass -File $st -Check -Root $Root | ForEach-Object { Write-Host $_ } }
    # Scripts a session runs and Tim is never handed are named on CLAUDE.md's NOT-HANDED: line (STD-DEC-027).
    $notHanded = @()
    $cm = Join-Path $Root 'CLAUDE.md'
    if (Test-Path -LiteralPath $cm) {
        $m = [regex]::Match([IO.File]::ReadAllText($cm), '(?m)^\s*NOT-HANDED:\s*(.+?)\s*$')
        if ($m.Success) { $notHanded = @($m.Groups[1].Value -split '\s*,\s*' | ForEach-Object { $_.Trim('`', ' ') -replace '\\', '/' } | Where-Object { $_ }) }
    }
    $tracked = @(& git -C $Root ls-files 2>$null)
    $items = @()
    foreach ($t in $tracked) {
        $skip = $false
        foreach ($nh in $notHanded) { if ($t -eq $nh -or $t.StartsWith($nh.TrimEnd('/') + '/')) { $skip = $true } }
        if ($skip) { $script:Exempt += (Join-Path $Root $t); continue }
        if ($t -match '(?i)\.zip$') { $items += $t }
        elseif ($t -match '(?i)\.(bat|cmd)$' -and $t -notmatch '(?i)(^|/)templates?/|^kickstarter/template/|extract-gate') {
            $d = Split-Path $t -Parent; if (-not $d) { $d = '.' }
            if ($items -notcontains $d) { $items += $d }
        }
    }
    $script:Exempt = @($script:Exempt | ForEach-Object { [IO.Path]::GetFullPath($_) })
    if ($items.Count -eq 0) { Write-Host 'DELIVERY: none in this repository'; exit 0 }
    foreach ($i in $items) { if (-not (Check-One (Join-Path $Root $i) $i)) { $ok = $false } }
}
if ($ok) { exit 0 } else { exit 1 }
