@echo off
REM Package-Player.bat - Create PLAYER distribution package
echo Creating PLAYER distribution package...

REM Clean previous package
if exist "PLAYER" rmdir /s /q "PLAYER"

mkdir PLAYER
mkdir PLAYER\Assets\Icons
mkdir PLAYER\Assets\Images
mkdir PLAYER\Documentation

REM Copy executables and configs
copy "SOURCE_CODE\ProcessHuntCTF.Player\bin\Release\net8.0-windows\win-x64\publish\ProcessHunt.exe" "PLAYER\ProcessHunt.exe"
copy "SOURCE_CODE\ProcessHuntCTF.Player\bin\Release\net8.0-windows\win-x64\publish\PlayerConfig.json" "PLAYER\PlayerConfig.json"
copy "SOURCE_CODE\ProcessHuntCTF.Worker\bin\Release\net8.0\win-x64\publish\Worker.exe" "PLAYER\Worker.exe"

REM Copy documentation
copy "DOCUMENTATION\Player-Instructions.pdf" "PLAYER\Documentation\" 2>nul

echo PLAYER package created in PLAYER\ directory