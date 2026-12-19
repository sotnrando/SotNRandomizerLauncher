@echo off
cd /d "%~dp0"
set "launcher=SotNRandomizerLauncher\bin\Debug\SotNRandomizerLauncher.exe"
if not exist "%launcher%" (
  echo Build SotNRandomizerLauncher in Debug first. See ONLINE-RACES.md.
  pause
  exit /b 1
)
start "" "%launcher%" --online
