# run-and-report.ps1 - every script Tim runs reports for itself (STD-DEC-017, standard 5.6).
#
# THIS FILE IS COPIED VERBATIM into every zip that holds a script for Tim, beside the launcher
# (tools\templates\run-and-report.template.bat) and its steps file (<n>-<name>.steps.ps1).
# tools\standard\check-delivery.ps1 refuses a zip whose copy differs from the standard's by one byte.
#
# What it does, rule by rule:
#   1. Runs the steps file and writes a transcript of the whole run: every command, its output,
#      its exit code, MACHINE (from COMPUTERNAME), the time, and a last line
#      RESULT: OK  or  RESULT: FAILED at step <n>: <name>.
#   2. Pushes that log, on success and on failure, to the branch script-runs of the project's
#      GitHub repository, as runs/<yyyy-MM-dd_HHmmss>_<script>_<MACHINE>.log. It builds the commit in
#      a throwaway bare repository in TEMP, so it never touches the project's working tree, index,
#      HEAD, main or any unit branch, and the only ref it pushes is refs/heads/script-runs.
#   3. The window's last line says only whether it worked and that the report is on GitHub.
#   5. The log never holds a secret (see SECRETS below).
#   6. If the push fails, the log stays beside this file in Downloads, and the last line says so.
#      That is the only case in which the window asks Tim for anything.
#
# SECRETS - four layers, each enough on its own for the case it covers:
#   a. A step marked -Secret has its output thrown away unread: the log gets its command, its exit
#      code and its line count, never a line of what it printed, nor an exception's message.
#   b. A step not marked -Secret that names a path declared with SecretPath is refused before it runs.
#   c. Every line written to the log first passes Protect-Line: private-key blocks, GitHub, AWS,
#      Slack, Anthropic and OpenAI tokens, bearer and basic auth, password=/token=/secret= values,
#      credentials inside URLs, long mixed-case base64 runs, and the value of every environment
#      variable whose name says TOKEN, SECRET, PASSWORD, KEY or CREDENTIAL are replaced by [redacted].
#   d. Before the push, the leak gate compares the log with every line of 16 or more characters in
#      every file of 64 KB or less under a SecretPath. On any match the log is cut down to its
#      header, its step lines and its RESULT line, says LEAK-GATE: output withheld, and only that
#      is pushed. Key material is read for that comparison in memory and never written anywhere.
#
# Started by the launcher, never by hand:
#   powershell.exe -NoProfile -ExecutionPolicy Bypass -File run-and-report.ps1 -Steps <file> -Repo <path> -RepoUrl <url>
# Runs in Windows PowerShell 5.1 and PowerShell 7. Exit 0 when every step passed and the log is on
# GitHub; 1 when a step failed and the log is on GitHub; 2 when the log could not be pushed.

param(
    [Parameter(Mandatory = $true)][string]$Steps,
    [string]$Repo,
    [string]$RepoUrl
)

$WrapperVersion = '1.0'
$LogBranch = 'script-runs'          # a constant: no caller can point the push anywhere else
$ErrorActionPreference = 'Continue'

# ---- the run's identity ------------------------------------------------------------------------
$here = Split-Path -Parent $Steps
if (-not $here) { $here = (Get-Location).Path }
$script:ScriptName = ([IO.Path]::GetFileName($Steps)) -replace '\.steps\.ps1$', '' -replace '\.ps1$', ''
$machine = $env:COMPUTERNAME
if (-not $machine) { $machine = [Environment]::MachineName }
$started = Get-Date
$stamp = $started.ToString('yyyy-MM-dd_HHmmss')
$safeName = ($script:ScriptName -replace '[^A-Za-z0-9._-]', '_')
$safeMachine = ($machine -replace '[^A-Za-z0-9._-]', '_')
$LogName = "${stamp}_${safeName}_${safeMachine}.log"
$LogPath = Join-Path $here $LogName
$utf8 = New-Object System.Text.UTF8Encoding($false)
$script:Lines = New-Object System.Collections.Generic.List[string]
$script:StepLines = New-Object System.Collections.Generic.List[string]
$script:SecretPaths = New-Object System.Collections.Generic.List[string]
$script:StepCount = 0
$script:Failed = $null
$script:InPem = $false

# ---- SECRETS layer c: every line is cleaned before it is kept ---------------------------------
$script:EnvSecrets = @()
foreach ($e in Get-ChildItem Env:) {
    if ($e.Name -match '(?i)TOKEN|SECRET|PASSWORD|PASSWD|CREDENTIAL|API_?KEY|PRIVATE|(^|_)KEY($|_)|(^|_)PAT($|_)' -and $e.Value -and $e.Value.Length -ge 8) {
        $script:EnvSecrets += $e.Value
    }
}
$script:Patterns = @(
    @('gh[pousr]_[A-Za-z0-9]{20,}', '[redacted]'),
    @('github_pat_[A-Za-z0-9_]{20,}', '[redacted]'),
    @('\bAKIA[0-9A-Z]{16}\b', '[redacted]'),
    @('\bxox[abprs]-[A-Za-z0-9-]{10,}', '[redacted]'),
    @('\bsk-[A-Za-z0-9_-]{20,}', '[redacted]'),
    @('(?i)\b(bearer|basic)\s+[A-Za-z0-9._~+/=-]{8,}', '$1 [redacted]'),
    @('(?i)(authorization\s*[:=]\s*)\S.*$', '$1[redacted]'),
    @('(?i)\b((?:password|passwd|pwd|passphrase|secret|token|api[_-]?key|client[_-]?secret|access[_-]?key)\s*[:=]\s*)("[^"]*"|''[^'']*''|\S+)', '$1[redacted]'),
    @('(?i)(-(?:password|passphrase|token|secret|apikey)\s+)("[^"]*"|''[^'']*''|\S+)', '$1[redacted]'),
    @('://[^/\s:@]+:[^/\s@]+@', '://[redacted]@'),
    @('://[^/\s@]{20,}@', '://[redacted]@')
)
function Protect-Line([string]$line) {
    if ($null -eq $line) { return '' }
    if ($script:InPem) {
        if ($line -match '-----END [A-Z0-9 ]*-----') { $script:InPem = $false }
        return '[redacted: key block]'
    }
    if ($line -match '-----BEGIN [A-Z0-9 ]*(PRIVATE KEY|ENCRYPTED|OPENSSH|PGP PRIVATE|SECRET)[A-Z0-9 ]*-----') {
        if ($line -notmatch '-----END [A-Z0-9 ]*-----') { $script:InPem = $true }
        return '[redacted: key block]'
    }
    $out = $line
    foreach ($p in $script:Patterns) { $out = [regex]::Replace($out, $p[0], $p[1]) }
    foreach ($v in $script:EnvSecrets) { $out = $out.Replace($v, '[redacted]') }
    # Long base64 with both cases is key material or a token; hex hashes and git ids are one case.
    $out = [regex]::Replace($out, '[A-Za-z0-9+/_-]{60,}={0,2}', {
            param($m)
            if ($m.Value -cmatch '[a-z]' -and $m.Value -cmatch '[A-Z]') { '[redacted]' } else { $m.Value }
        })
    return $out
}

function Add-Log([string]$text) {
    foreach ($l in ($text -split "`r?`n")) {
        $clean = Protect-Line $l
        $script:Lines.Add($clean)
        [IO.File]::AppendAllText($LogPath, $clean + "`r`n", $utf8)
    }
}
function Add-StepLog([string]$text) { $script:StepLines.Add((Protect-Line $text)); Add-Log $text }
function Say([string]$text) { Write-Host $text }

# ---- what a steps file may call --------------------------------------------------------------------
function SecretPath([Parameter(Mandatory = $true)][string]$Path) {
    # Declares a folder or file that holds key material. Only a -Secret step may name it.
    $full = $Path
    try { $full = [IO.Path]::GetFullPath($Path) } catch { }
    $script:SecretPaths.Add($full.TrimEnd('\', '/'))
    Add-Log ("SECRET-PATH: " + $full + " (declared; its contents never enter this log)")
}

function Step {
    param(
        [Parameter(Mandatory = $true, Position = 0)][string]$Name,
        [Parameter(Mandatory = $true, Position = 1)][scriptblock]$Do,
        [switch]$Secret
    )
    $script:StepCount++
    $n = $script:StepCount
    if ($script:Failed) {
        Add-StepLog ("STEP ${n}: $Name - SKIPPED (an earlier step failed)")
        Say ("  Step ${n}: $Name - skipped")
        return
    }
    Say ("  Step ${n}: $Name ...")
    Add-Log ''
    Add-StepLog ("STEP ${n}: $Name" + $(if ($Secret) { '   (secret step, output withheld)' } else { '' }))
    Add-Log ("STARTED: " + (Get-Date).ToString('yyyy-MM-ddTHH:mm:sszzz'))
    foreach ($c in ($Do.ToString().Trim() -split "`r?`n")) { Add-Log ("COMMAND: " + $c.TrimEnd()) }

    # SECRETS layer b.
    if (-not $Secret) {
        $text = $Do.ToString()
        foreach ($sp in $script:SecretPaths) {
            if ($text.IndexOf($sp, [StringComparison]::OrdinalIgnoreCase) -ge 0) {
                $script:Failed = "step ${n}: $Name"
                Add-StepLog ("STEP ${n}: FAILED - names the secret path $sp but is not marked -Secret; not run")
                Say ("  Step ${n}: FAILED")
                return
            }
        }
    }

    $t0 = Get-Date
    $global:LASTEXITCODE = 0
    $threw = $null
    $errors = 0
    $count = 0
    try {
        if ($Secret) {
            # SECRETS layer a: counted, never read into the log.
            & $Do 2>&1 | ForEach-Object { $count++ }
        } else {
            & $Do 2>&1 | ForEach-Object {
                $count++
                if ($_ -is [System.Management.Automation.ErrorRecord]) {
                    if ($_.FullyQualifiedErrorId -like 'NativeCommandError*') { Add-Log ("STDERR: " + $_.ToString()) }
                    else { $errors++; Add-Log ("ERROR: " + $_.ToString()) }
                } else { Add-Log ("OUT: " + ($_ | Out-String).TrimEnd()) }
            }
        }
    } catch {
        $threw = $_
    }
    $code = $global:LASTEXITCODE
    if ($null -eq $code) { $code = 0 }
    $secs = [math]::Round(((Get-Date) - $t0).TotalSeconds, 1)
    Add-Log ("EXIT: $code")
    Add-Log ("TIME: ${secs}s, $count line(s) of output" + $(if ($Secret) { ', withheld' } else { '' }))
    $why = $null
    if ($threw) {
        if ($Secret) { $why = 'threw ' + $threw.Exception.GetType().FullName + ' (message withheld: secret step)' }
        else { $why = 'threw: ' + $threw.ToString() }
    } elseif ($code -ne 0) { $why = "exit code $code" }
    elseif ($errors -gt 0) { $why = "$errors error(s) reported" }
    if ($why) {
        $script:Failed = "step ${n}: $Name"
        Add-StepLog ("STEP ${n}: FAILED - $why")
        Say ("  Step ${n}: FAILED")
    } else {
        Add-StepLog ("STEP ${n}: OK")
        Say ("  Step ${n}: ok")
    }
}

# ---- rule 2: push the log to script-runs, from a throwaway repository -------------------------------
function Git-In([string]$dir, [string[]]$GitArgs) {
    $eap = $ErrorActionPreference; $ErrorActionPreference = 'Continue'
    $out = & git -C $dir @GitArgs 2>&1 | Out-String
    $code = $LASTEXITCODE
    $ErrorActionPreference = $eap
    return [pscustomobject]@{ Code = $code; Out = $out.Trim() }
}

function Push-Log {
    if (-not $RepoUrl -and $Repo) {
        $r = Git-In $Repo @('remote', 'get-url', 'origin')
        if ($r.Code -eq 0) { $script:RepoUrl = $r.Out } else { return 'the repository ' + $Repo + ' has no origin' }
    } else { $script:RepoUrl = $RepoUrl }
    if (-not $script:RepoUrl) { return 'no repository named for the report' }
    $name = 'run-and-report'
    $mail = 'run-and-report@users.noreply.github.com'
    if ($Repo) {
        $u = Git-In $Repo @('config', 'user.email'); if ($u.Code -eq 0 -and $u.Out) { $mail = $u.Out }
    }
    $env:GIT_TERMINAL_PROMPT = '0'
    $env:GIT_AUTHOR_NAME = $name; $env:GIT_COMMITTER_NAME = $name
    $env:GIT_AUTHOR_EMAIL = $mail; $env:GIT_COMMITTER_EMAIL = $mail
    $tmp = Join-Path ([IO.Path]::GetTempPath()) ('run-and-report-' + [guid]::NewGuid().ToString('N'))
    $result = 'unknown'
    try {
        $i = Git-In '.' @('init', '-q', '--bare', $tmp)
        if ($i.Code -ne 0) { return 'git is not installed or cannot make a temporary repository' }
        $idx = Join-Path $tmp 'run-index'
        for ($attempt = 1; $attempt -le 4; $attempt++) {
            $parent = $null
            $f = Git-In $tmp @('fetch', '-q', '--depth', '1', $script:RepoUrl, "+refs/heads/${LogBranch}:refs/remotes/log/$LogBranch")
            if ($f.Code -eq 0) {
                $parent = (Git-In $tmp @('rev-parse', "refs/remotes/log/$LogBranch")).Out
            } else {
                $ls = Git-In $tmp @('ls-remote', $script:RepoUrl, 'HEAD')
                if ($ls.Code -ne 0) { $result = 'cannot reach ' + (Protect-Line $script:RepoUrl); Start-Sleep -Seconds ([math]::Pow(2, $attempt)); continue }
            }
            $blob = (Git-In $tmp @('hash-object', '-w', $LogPath)).Out
            $env:GIT_INDEX_FILE = $idx
            if ($parent) { $rt = Git-In $tmp @('read-tree', $parent) } else { $rt = Git-In $tmp @('read-tree', '--empty') }
            $ui = Git-In $tmp @('update-index', '--add', '--cacheinfo', "100644,$blob,runs/$LogName")
            $tree = (Git-In $tmp @('write-tree')).Out
            Remove-Item Env:GIT_INDEX_FILE -ErrorAction SilentlyContinue
            if ($rt.Code -ne 0 -or $ui.Code -ne 0 -or -not $tree) { $result = 'could not build the report commit'; break }
            $msg = "run: $($script:ScriptName) $(if ($script:Failed) { 'FAILED' } else { 'OK' }) on $machine $stamp"
            if ($parent) { $c = Git-In $tmp @('commit-tree', $tree, '-p', $parent, '-m', $msg) }
            else { $c = Git-In $tmp @('commit-tree', $tree, '-m', $msg) }
            if ($c.Code -ne 0) { $result = 'could not build the report commit'; break }
            # The only ref this script ever pushes.
            $p = Git-In $tmp @('-c', 'push.negotiate=false', 'push', '-q', $script:RepoUrl, "$($c.Out):refs/heads/$LogBranch")
            if ($p.Code -eq 0) {
                $v = Git-In $tmp @('ls-remote', $script:RepoUrl, "refs/heads/$LogBranch")
                if ($v.Out -like "$($c.Out)*") { return $null }
                $result = 'the push did not read back'
            } else {
                $result = 'push refused: ' + (Protect-Line (($p.Out -split "`r?`n" | Select-Object -Last 1)))
            }
            Start-Sleep -Seconds ([math]::Pow(2, $attempt))
        }
        return $result
    } finally {
        Remove-Item Env:GIT_INDEX_FILE -ErrorAction SilentlyContinue
        Remove-Item -LiteralPath $tmp -Recurse -Force -ErrorAction SilentlyContinue
    }
}

# ---- SECRETS layer d: the leak gate -----------------------------------------------------------------
function Test-Leak {
    $needles = New-Object System.Collections.Generic.HashSet[string]
    foreach ($sp in $script:SecretPaths) {
        $files = @()
        if (Test-Path -LiteralPath $sp -PathType Leaf) { $files = @(Get-Item -LiteralPath $sp) }
        elseif (Test-Path -LiteralPath $sp -PathType Container) { $files = @(Get-ChildItem -LiteralPath $sp -Recurse -File -ErrorAction SilentlyContinue) }
        foreach ($f in $files) {
            if ($f.Length -gt 65536) { continue }
            try { $text = [IO.File]::ReadAllText($f.FullName) } catch { continue }
            foreach ($l in ($text -split "`r?`n")) { $t = $l.Trim(); if ($t.Length -ge 16) { [void]$needles.Add($t) } }
            $text = $null
        }
    }
    if ($needles.Count -eq 0) { return $false }
    foreach ($line in $script:Lines) { foreach ($nd in $needles) { if ($line.Contains($nd)) { return $true } } }
    return $false
}

# ---- the run ------------------------------------------------------------------------------------------
[IO.File]::WriteAllText($LogPath, '', $utf8)
$wrapperHash = (Get-FileHash -Algorithm SHA256 -LiteralPath $PSCommandPath).Hash.ToLower()
$stepsHash = 'missing'
if (Test-Path -LiteralPath $Steps) { $stepsHash = (Get-FileHash -Algorithm SHA256 -LiteralPath $Steps).Hash.ToLower() }
$header = @(
    "RUN: $($script:ScriptName)",
    "MACHINE: $machine",
    ("STARTED: " + $started.ToString('yyyy-MM-ddTHH:mm:sszzz')),
    "WRAPPER: run-and-report.ps1 $WrapperVersion sha256 $wrapperHash",
    "STEPS: $([IO.Path]::GetFileName($Steps)) sha256 $stepsHash",
    ("POWERSHELL: " + $PSVersionTable.PSVersion.ToString()),
    "REPORT: $LogBranch runs/$LogName"
)
foreach ($h in $header) { Add-StepLog $h }

Say ''
Say ("Running " + $script:ScriptName + " on " + $machine)
if (-not (Test-Path -LiteralPath $Steps)) {
    $script:Failed = 'the steps file ' + [IO.Path]::GetFileName($Steps) + ' is missing'
    Add-StepLog ("STEPS: missing - " + $Steps)
} else {
    try { . $Steps }
    catch {
        if (-not $script:Failed) { $script:Failed = 'the steps file itself' }
        Add-StepLog ('STEPS: stopped outside any step - ' + $_.ToString())
    }
    if ($script:StepCount -eq 0 -and -not $script:Failed) { $script:Failed = 'the steps file has no Step' ; Add-StepLog 'STEPS: no Step in the file' }
}
$ended = Get-Date
Add-Log ''
Add-StepLog ("ENDED: " + $ended.ToString('yyyy-MM-ddTHH:mm:sszzz') + ", " + [math]::Round(($ended - $started).TotalSeconds, 1) + "s")
if ($script:Failed) { Add-StepLog ("RESULT: FAILED at " + $script:Failed) } else { Add-StepLog 'RESULT: OK' }

if (Test-Leak) {
    $keep = @($script:StepLines)
    $script:Lines.Clear()
    [IO.File]::WriteAllText($LogPath, '', $utf8)
    foreach ($l in $keep) {
        if ($l -like 'RESULT:*') { $script:Lines.Add('LEAK-GATE: output withheld - a line matched the contents of a secret path') ; [IO.File]::AppendAllText($LogPath, "LEAK-GATE: output withheld - a line matched the contents of a secret path`r`n", $utf8) }
        $script:Lines.Add($l); [IO.File]::AppendAllText($LogPath, $l + "`r`n", $utf8)
    }
}

$pushProblem = Push-Log
$outcome = $(if ($script:Failed) { "It failed at $($script:Failed)." } else { 'It worked.' })
Say ''
if ($null -eq $pushProblem) {
    Remove-Item -LiteralPath $LogPath -Force -ErrorAction SilentlyContinue
    Say "$outcome The report is on GitHub. Press any key to close."
    if ($script:Failed) { exit 1 } else { exit 0 }
} else {
    Say "$outcome The report could not reach GitHub ($pushProblem); it is in Downloads as $LogName - give that file to Claude. Press any key to close."
    exit 2
}
