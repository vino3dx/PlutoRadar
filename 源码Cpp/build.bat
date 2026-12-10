@echo off
setlocal
cd /d "%~dp0"

set "MSVC=C:\Program Files\Microsoft Visual Studio\2022\Community\VC\Tools\MSVC\14.44.35207"
set "SDK=C:\Program Files (x86)\Windows Kits\10"
set "SDKVER=10.0.26100.0"

set "INCLUDE=%MSVC%\include;%SDK%\Include\%SDKVER%\um;%SDK%\Include\%SDKVER%\shared;%SDK%\Include\%SDKVER%\ucrt;%SDK%\Include\%SDKVER%\winrt"
set "LIB=%MSVC%\lib\x64;%SDK%\Lib\%SDKVER%\um\x64;%SDK%\Lib\%SDKVER%\ucrt\x64"

if not exist bin mkdir bin
"%SDK%\bin\%SDKVER%\x64\rc.exe" /nologo /fo bin\app.res src\app.rc
if errorlevel 1 exit /b 1
"%MSVC%\bin\HostX64\x64\cl.exe" /nologo /utf-8 /std:c++17 /EHsc /O2 /DUNICODE /D_UNICODE /DNOMINMAX /Isrc ^
   src\main.cpp src\ui.cpp src\engine.cpp src\config.cpp src\matrix.cpp src\geometry.cpp src\net.cpp bin\app.res ^
   /Febin\RadarEngine.exe ^
   /link /SUBSYSTEM:WINDOWS user32.lib gdi32.lib comctl32.lib ws2_32.lib shell32.lib
if errorlevel 1 exit /b 1
echo BUILD OK: bin\RadarEngine.exe
