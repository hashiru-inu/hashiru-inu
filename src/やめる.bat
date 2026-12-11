@echo off
chcp 932 >nul
if not exist "%~dp0system\setup.ps1" (
  echo.
  echo ZIPの中から直接開いています。
  echo ZIPを右クリックして「すべて展開」をしてから、もう一度押してください。
  echo.
  pause
  exit /b 1
)
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0system\setup.ps1" -Mode out
echo.
pause