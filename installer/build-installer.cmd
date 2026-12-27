@echo off
rem Builds a Release version of Gibberish and the installer (dist\Gibberish-Setup-<version>.exe).
rem Requirements: Visual Studio / Build Tools 2017 or newer, Inno Setup 6 or 7.
rem MSBuild and Inno Setup are located automatically; nothing has to be on PATH.
setlocal
set "ROOT=%~dp0.."

echo === Locating MSBuild ===
rem vswhere.exe is installed with Visual Studio, always in this folder.
set "VSWHERE=%ProgramFiles(x86)%\Microsoft Visual Studio\Installer\vswhere.exe"
if not exist "%VSWHERE%" goto :nomsbuild
set "MSBUILD="
for /f "usebackq delims=" %%i in (`call "%VSWHERE%" -latest -prerelease -products * -requires Microsoft.Component.MSBuild -find MSBuild\**\Bin\MSBuild.exe`) do if not defined MSBUILD set "MSBUILD=%%i"
if not defined MSBUILD goto :nomsbuild
echo %MSBUILD%

echo === Restoring packages ===
"%MSBUILD%" "%ROOT%\Gibberish.sln" /t:Restore /p:RestorePackagesConfig=true /v:minimal || goto :fail

echo === Building Release ===
"%MSBUILD%" "%ROOT%\Gibberish.sln" /t:Rebuild /p:Configuration=Release /v:minimal || goto :fail

echo === Building installer ===
rem Prefer Inno Setup 7, then 6; all-users or per-user installation.
set "ISCC="
for %%v in (7 6) do for %%d in ("%ProgramFiles%" "%ProgramFiles(x86)%" "%LOCALAPPDATA%\Programs") do if not defined ISCC if exist "%%~d\Inno Setup %%v\ISCC.exe" set "ISCC=%%~d\Inno Setup %%v\ISCC.exe"
if not defined ISCC goto :noinno
echo %ISCC%
"%ISCC%" "%~dp0Gibberish.iss" || goto :fail

echo.
echo Done. The installer is in "%ROOT%\dist".
if not defined NOPAUSE pause
exit /b 0

:nomsbuild
echo MSBuild was not found. Install Visual Studio or the Visual Studio Build Tools.
goto :fail

:noinno
echo The program was built, but Inno Setup was not found, so no installer was created.
echo Install it from https://jrsoftware.org/isdl.php and run this file again.
goto :fail

:fail
echo.
echo BUILD FAILED.
if not defined NOPAUSE pause
exit /b 1
