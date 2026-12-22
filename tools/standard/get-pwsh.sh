#!/usr/bin/env bash
# get-pwsh.sh - puts PowerShell 7 in /tmp/pwsh so a web session can run tools/standard/check-delivery.ps1
# (STD-DEC-027). A container has no PowerShell, and "I could not run the check" is how an unchecked script
# reaches Tim. Downloads the Linux release from github.com/PowerShell/PowerShell; prints the pwsh path.
set -euo pipefail
v=7.4.6
d=/tmp/pwsh
if [ ! -x "$d/pwsh" ]; then
  mkdir -p "$d"
  curl -sSL -o "$d/p.tgz" "https://github.com/PowerShell/PowerShell/releases/download/v$v/powershell-$v-linux-x64.tar.gz"
  tar xzf "$d/p.tgz" -C "$d" && rm -f "$d/p.tgz" && chmod +x "$d/pwsh"
fi
export POWERSHELL_TELEMETRY_OPTOUT=1
echo "$d/pwsh"
