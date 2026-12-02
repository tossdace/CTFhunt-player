@echo off
REM Player-Cleanup.bat - Clean PLAYER build artifacts
echo Cleaning PLAYER build artifacts...

if exist "SOURCE_CODE\ProcessHuntCTF.Player\bin" rmdir /s /q "SOURCE_CODE\ProcessHuntCTF.Player\bin"
if exist "SOURCE_CODE\ProcessHuntCTF.Player\obj" rmdir /s /q "SOURCE_CODE\ProcessHuntCTF.Player\obj"
if exist "SOURCE_CODE\ProcessHuntCTF.Worker\bin" rmdir /s /q "SOURCE_CODE\ProcessHuntCTF.Worker\bin"
if exist "SOURCE_CODE\ProcessHuntCTF.Worker\obj" rmdir /s /q "SOURCE_CODE\ProcessHuntCTF.Worker\obj"

echo PLAYER cleanup completed.