@echo off
setlocal
cd /d "%~dp0"

set "BUILD_DIR=build"
set "CONFIG=Release"
if not "%~1"=="" set "CONFIG=%~1"

where cmake >nul 2>&1
if errorlevel 1 (
    echo [ERROR] cmake not found in PATH.
    exit /b 1
)

cmake -S . -B "%BUILD_DIR%"
if errorlevel 1 exit /b 1

cmake --build "%BUILD_DIR%" --config "%CONFIG%" --parallel
if errorlevel 1 exit /b 1

ctest --test-dir "%BUILD_DIR%" -C "%CONFIG%" --output-on-failure
if errorlevel 1 exit /b 1

echo.
echo [OK] Build and tests passed: %BUILD_DIR%\%CONFIG%\RadarStudio.exe
