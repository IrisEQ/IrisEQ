@echo off
cd /d "%~dp0"
call :build || (echo BUILD FAILED & pause & exit /b 1)
if "%~1"=="" start "" "bin\out\IrisEQ.exe"
exit /b 0
:build
set "VSWHERE=%ProgramFiles(x86)%\Microsoft Visual Studio\Installer\vswhere.exe"
if not exist "%VSWHERE%" (echo Visual Studio not found. & exit /b 1)
set "MSBUILD="
for /f "usebackq delims=" %%i in (`"%VSWHERE%" -latest -prerelease -requires Microsoft.Component.MSBuild -find MSBuild\**\Bin\MSBuild.exe`) do set "MSBUILD=%%i"
if not defined MSBUILD (echo MSBuild not found. & exit /b 1)
if exist bin\out rmdir /s /q bin\out
"%MSBUILD%" IrisEQ.csproj -restore -t:Build -p:Configuration=Release -p:Platform=x64 -v:m
exit /b %errorlevel%
