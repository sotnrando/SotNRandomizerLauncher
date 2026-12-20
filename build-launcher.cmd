@echo off
setlocal
cd /d "%~dp0"
dotnet publish SotNRandomizerLauncher\SotNRandomizerLauncher.csproj -c Release -r win-x64 --self-contained -o artifacts\win-x64
if errorlevel 1 exit /b 1
echo Built "%CD%\artifacts\win-x64\SotNRandomizerLauncher.exe"
if /i not "%~1"=="--quiet" pause
