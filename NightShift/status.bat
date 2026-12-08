@echo off
setlocal
rem Shows the status of the nightshift night in this repository, without starting Claude.
cd /d "%~dp0.."
set "PY="
where py >nul 2>nul && set "PY=py -3"
if not defined PY where python >nul 2>nul && set "PY=python"
if not defined PY (
  echo Python was not found on this machine.
  pause
  exit /b 1
)
%PY% "%~dp0skill\scripts\progress.py" --repo "%~dp0.." --watch 30
