@echo off
setlocal
rem Opens the nightshift results page for this repository: what the nights found and did. Does not start Claude.
cd /d "%~dp0.."
set "PY="
where py >nul 2>nul && set "PY=py -3"
if not defined PY where python >nul 2>nul && set "PY=python"
if not defined PY (
  echo Python was not found on this machine.
  pause
  exit /b 1
)
%PY% "%~dp0skill\scripts\open_atlas.py" --view results --repo "%~dp0.."
if errorlevel 1 pause
