@echo off
setlocal
cd /d "%~dp0"
set "target=SotNRandomizerLauncher\bin\Release"
if not exist "%target%\SotNRandomizerLauncher.exe" (
  echo No existing local Release installation. Use build-launcher.cmd for a new build.
  exit /b 1
)
call build-launcher.cmd --quiet
if errorlevel 1 exit /b 1
if not exist "%target%\SotNRandomizerLauncher.exe.before-online" (
  copy /b "%target%\SotNRandomizerLauncher.exe" "%target%\SotNRandomizerLauncher.exe.before-online" >nul || exit /b 1
)
robocopy "artifacts\win-x64" "%target%" /E /R:1 /W:1 /XD apps files backup /XF user.settings.config
if errorlevel 8 exit /b 1
echo Updated. Open Matchmaking in the launcher.
exit /b 0
