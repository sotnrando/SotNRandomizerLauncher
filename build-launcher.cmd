@echo off
setlocal
cd /d "%~dp0"
set "msbuild=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\MSBuild.exe"
set "refs=%CD%\packages\net48\build\.NETFramework\v4.8"
set "compiler=%CD%\packages\compiler\tasks\net472"
for %%F in ("%msbuild%" "%refs%\mscorlib.dll" "%compiler%\csc.exe" "packages\Newtonsoft.Json.13.0.3\lib\net45\Newtonsoft.Json.dll") do if not exist "%%~F" (
  echo Missing %%~F
  goto failed
)
for %%P in (LauncherUpdater SotNRandomizerLauncher) do (
  "%msbuild%" "%%P\%%P.csproj" /nologo /v:minimal /tv:4.0 /t:Rebuild /p:Configuration=Release /p:SignManifests=false /p:GenerateManifests=false "/p:FrameworkPathOverride=%refs%" "/p:TargetFrameworkRootPath=%CD%\packages\net48\build" "/p:CscToolPath=%compiler%" "/p:CustomAfterMicrosoftCommonTargets=%CD%\build-local.targets"
  if errorlevel 1 goto failed
)
echo Built "%CD%\SotNRandomizerLauncher\bin\Release\SotNRandomizerLauncher.exe"
if /i not "%~1"=="--quiet" pause
exit /b 0
:failed
echo Build failed.
if /i not "%~1"=="--quiet" pause
exit /b 1
