@echo off
setlocal
rem nightshift pre-check for a C or C++ repository. Double-click it. It lives in the repository's NightShift folder.
cd /d "%~dp0.."
set "PY="
where py >nul 2>nul && set "PY=py -3"
if not defined PY where python >nul 2>nul && set "PY=python"
if not defined PY (
  echo nightshift pre-check: Python was not found on this machine.
  echo Install Python 3.8 or later from python.org, tick "Add python.exe to PATH",
  echo open a new window, and run this again.
  echo.
  pause
  exit /b 1
)
if not exist "%~dp0skill\scripts\precheck.py" (
  echo nightshift pre-check: the skill folder is missing from %~dp0
  echo Extract the nightshift package again over the root of the repository.
  echo.
  pause
  exit /b 1
)
%PY% "%~dp0skill\scripts\precheck.py" --language c --repo "%~dp0.."
set "RC=%ERRORLEVEL%"
echo.
pause
exit /b %RC%
