@echo off
rem Starts Claude Code in this repository with permission prompts off, so a night does not stop to ask.
rem With prompts off, Claude can read and change any file under this repository without asking.
cd /d "%~dp0.."
where claude >nul 2>nul
if errorlevel 1 (
  echo Claude Code was not found on this machine. Install it, sign in once, and run this again.
  pause
  exit /b 1
)
claude --dangerously-skip-permissions
