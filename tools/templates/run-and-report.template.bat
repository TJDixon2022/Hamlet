@echo off
rem ============================================================
rem  <n>-<name>.bat  -  one script Tim runs, that reports for itself
rem  (STD-DEC-017). Copied VERBATIM from
rem  tools\templates\run-and-report.template.bat: change only the two
rem  set lines between the REPLACE markers.
rem
rem  It ships in a zip beside run-and-report.ps1 (verbatim) and
rem  <n>-<name>.steps.ps1 (the work, as Step lines). Tim extracts the
rem  zip into Downloads and double-clicks this file. Nothing else.
rem  The log of the run goes to the branch script-runs of the
rem  repository below; the planner reads it from there.
rem ============================================================
setlocal
rem  <<< REPLACE: the repository this script reports to >>>
set "REPO=C:\Source\<Project>"
set "REPO_URL=https://github.com/TJDixon2022/<Project>.git"
rem  <<< END REPLACE >>>
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0run-and-report.ps1" -Steps "%~dp0%~n0.steps.ps1" -Repo "%REPO%" -RepoUrl "%REPO_URL%"
set "RC=%ERRORLEVEL%"
pause >nul
exit /b %RC%
