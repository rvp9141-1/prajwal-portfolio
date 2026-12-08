@echo off
setlocal
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0tools\run-portfolio.ps1" %*
if errorlevel 1 (
  echo.
  echo Portfolio startup failed. See the message above.
  pause
  exit /b 1
)
