@echo off
cd /d "%~dp0"
set "VER="
set /p "VER=Enter version (example v.1.2.3): "
echo(%VER%| findstr /r "^v\.[0-9][0-9]*\.[0-9][0-9]*\.[0-9][0-9]*$" >nul || (set "ERR=Invalid version." & goto fail)
set "NUM=%VER:~2%"
rem Use any installed Inno Setup, newest first, then fall back to PATH.
set "ISCC="
for %%v in (7 6) do for %%d in ("%ProgramFiles%" "%ProgramW6432%" "%ProgramFiles(x86)%" "%LOCALAPPDATA%\Programs") do if not defined ISCC if exist "%%~d\Inno Setup %%v\ISCC.exe" set "ISCC=%%~d\Inno Setup %%v\ISCC.exe"
if not defined ISCC for %%i in (ISCC.exe) do set "ISCC=%%~$PATH:i"
if not defined ISCC (set "ERR=Install Inno Setup first: jrsoftware.org/isdl.php" & goto fail)
call build.cmd norun || (set "ERR=Build failed." & goto fail)
if not exist installer\vc_redist.x64.exe curl -fL -o installer\vc_redist.x64.exe https://aka.ms/vs/17/release/vc_redist.x64.exe || (set "ERR=VC++ download failed." & goto fail)
if not exist installer\vbcable.zip curl -fL -o installer\vbcable.zip https://download.vb-audio.com/Download_CABLE/VBCABLE_Driver_Pack46.zip || (set "ERR=VB-CABLE download failed. Save the pack from vb-audio.com/Cable as installer\vbcable.zip" & goto fail)
powershell -NoProfile -Command "Expand-Archive -Force installer\vbcable.zip installer\vbcable" || (set "ERR=VB-CABLE unzip failed." & goto fail)
"%ISCC%" /DAppVer=%NUM% installer\IrisEQ.iss || (set "ERR=Installer failed." & goto fail)
powershell -NoProfile -Command "Compress-Archive -Force -Path bin\out\* -DestinationPath setup-bin\IrisEQ-%NUM%-portable.zip" || (set "ERR=Zip failed." & goto fail)
echo Done. See setup-bin\
pause
exit /b 0
:fail
echo %ERR%
pause
exit /b 1
