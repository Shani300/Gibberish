@echo off
rem Builds a Release version of Gibberish and the installer (dist\Gibberish-Setup-<version>.exe).
rem Requirements: Visual Studio / Build Tools (msbuild), nuget.exe on PATH, Inno Setup 6.
setlocal
set ROOT=%~dp0..

echo === Restoring packages ===
nuget restore "%ROOT%\Gibberish.sln" || goto :fail

echo === Building Release ===
msbuild "%ROOT%\Gibberish.sln" /p:Configuration=Release /v:minimal || goto :fail

echo === Building installer ===
set ISCC="%ProgramFiles(x86)%\Inno Setup 6\ISCC.exe"
if not exist %ISCC% set ISCC="%ProgramFiles%\Inno Setup 6\ISCC.exe"
%ISCC% "%~dp0Gibberish.iss" || goto :fail

echo.
echo Done. The installer is in "%ROOT%\dist".
exit /b 0

:fail
echo.
echo BUILD FAILED.
exit /b 1
