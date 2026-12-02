@echo off
REM Build-Player.bat - Build the PLAYER application
echo Building PLAYER application...

dotnet publish SOURCE_CODE/ProcessHuntCTF.Player/ProcessHuntCTF.Player.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:PublishReadyToRun=true -p:IncludeNativeLibrariesForSelfExtract=true

if %errorlevel% neq 0 (
    echo ERROR: PLAYER build failed!
    exit /b 1
)

echo PLAYER build completed successfully.
echo Output: SOURCE_CODE/ProcessHuntCTF.Player/bin/Release/net8.0-windows/win-x64/publish/ProcessHunt.exe