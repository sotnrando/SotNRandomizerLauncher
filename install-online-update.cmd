@echo off
setlocal
cd /d "%~dp0SotNRandomizerLauncher" || exit /b 1
set "target=bin\Release\SotNRandomizerLauncher.exe"
if not exist "%target%" goto missing
if not exist "obj\Release\SotNRandomizerLauncher.exe" goto missing
if not exist "baseFiles\OnlineRace.lua" goto missing
if not exist "bin\Release\baseFiles\" goto missing
echo Updating the local Release launcher. Close both launcher windows first.
copy /b /y "obj\Release\SotNRandomizerLauncher.exe" "%target%.new" >nul || goto failed
if not exist "%target%.before-online" (
    copy /b "%target%" "%target%.before-online" >nul || goto failed
)
move /y "%target%.new" "%target%" >nul || goto failed
copy /b /y "baseFiles\OnlineRace.lua" "bin\Release\baseFiles\OnlineRace.lua" >nul || goto failed
echo Updated. Open Matchmaking in the launcher.
pause
exit /b 0
:missing
echo Build the Release launcher first. See ONLINE-RACES.md.
pause
exit /b 1
:failed
echo Update incomplete. Close all launcher windows, check folder permissions and run this again.
pause
exit /b 1
