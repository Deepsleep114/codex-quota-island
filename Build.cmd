@echo off
setlocal EnableExtensions DisableDelayedExpansion
pushd "%~dp0" || exit /b 1

node.exe -e "process.exit(Number(process.versions.node.split('.')[0]) >= 22 ? 0 : 1)" >nul 2>&1
if errorlevel 1 (
  echo Node.js 22 or later is required. Install it from https://nodejs.org/
  goto :failed
)

set "out=dist\quota"
set /a n=0
:next
if not exist "%out%" goto :build
set /a n+=1
set "out=dist\quota-%n%"
goto :next

:build
node.exe "src\quota\windows\build.mjs" "%out%"
if errorlevel 1 goto :failed
echo.
echo Built in "%out%". Open that folder and run the launcher.
popd
if /i not "%~1"=="--quiet" pause
exit /b 0

:failed
echo.
echo Build failed. See the message above.
popd
if /i not "%~1"=="--quiet" pause
exit /b 1
