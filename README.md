# PlutoRadar

[![Standard](https://img.shields.io/badge/C%2B%2B-17-blue.svg)](https://isocpp.org/)
[![Platform](https://img.shields.io/badge/Platform-Windows%20x64-0078D6.svg)](https://learn.microsoft.com/windows/)
[![Build](https://img.shields.io/badge/Build-CMake-064F8C.svg)](https://cmake.org/)

Lightweight **C++17 + Win32 API + double-buffered GDI** 2D LiDAR spatial touch & interactive projection engine (`Radar Studio v0.0.1`), with zero Qt/WPF/.NET runtime dependencies.

纯 C++17 + Win32 API + 双缓冲 GDI 实现的 2D 激光雷达空间互动引擎，零外部界面库与运行时依赖，编译产物为轻量级单 EXE。

## Features

- **Multi-LiDAR Ingestion**: Non-blocking asynchronous TCP client with JSON-RPC stream control (`scan/startStreaming` / `scan/stopStreaming`) and automatic reconnect keep-alive.
- **Calibration & Geometry Engine**: Polar-to-Cartesian transform (rotation + X/Y flip), exact Newton-Raphson inverse bilinear grid mapping supporting arbitrary radar/desktop grid sizes (`2x2` → `5x5`), four-quadrant affine mapping, polygon hit-testing, exclusion radius filtering, and interactive 4-point canvas calibration.
- **Multi-Protocol Output**:
  - **Mode 1 — UDP Broadcast**: Packs mapped screen coordinates to broadcast port (default `8088`).
  - **Mode 2 — Touch Forwarding**: PerMonitorV2 DPI-aware Windows cursor control (`MzMouse` polyline drag engine) + standards-compliant **OSC 1.0 / TUIO 1.1** (`/tuio/2Dcur`, default `255.255.255.255:3333`).
  - **Mode 3 — Debug Only**: Visualizes real-time point clouds without emitting mouse, TUIO, or UDP events.
- **Dark-Themed Native UI**:
  - 4-tab control sidebar (`设备` / `交互区域` / `输出` / `视图`), real-time double-buffered 2D scan canvas, log console, and FPS/point-count telemetry.
  - Fullscreen per-pixel transparent `16x9` calibration grid overlay (right-click close / `Esc`).
  - Global hotkey (`Ctrl + Alt + R`), system tray icon & context menu, current-user Windows autostart (`HKCU\...\Run`), and single-instance mutex protection.
- **Configuration Compatibility**: Reads/writes UTF-8 `Config.xml` and supports both legacy `Matrix.mz` and compact little-endian `MZMX` calibration storage.

## Project Structure

```text
PlutoRadar/
├── CMakeLists.txt           # C++17 CMake configuration (/W4 /WX + CTest)
├── CMakePresets.json        # Visual Studio 2022 configure/build/test presets
├── build.bat                # One-click Windows build & test script
├── .clang-format            # C++17 code formatting specification
├── .editorconfig            # Cross-editor charset & line-ending rules
├── assets/                  # Multi-resolution app icons & PerMonitorV2 manifest
├── config/                  # Default Config.xml & Matrix.mz calibration data
├── include/plutoradar/      # Public C++ headers (namespace plutoradar)
│   ├── common.h
│   ├── config.h
│   ├── engine.h
│   ├── geometry.h
│   ├── input.h
│   ├── matrix.h
│   ├── net.h
│   └── ui.h
├── src/                     # Implementation files & Win32 resource script
│   ├── app.rc
│   ├── config.cpp
│   ├── engine.cpp
│   ├── geometry.cpp
│   ├── input.cpp
│   ├── main.cpp
│   ├── matrix.cpp
│   ├── net.cpp
│   └── ui.cpp
├── tests/                   # Automated unit tests (93 assertions + TCP loopback)
│   └── selftest.cpp
└── tools/                   # Local LiDAR simulator for hardware-free testing
    └── sim_lidar.py
```

## Build & Test

**Requirements**: Windows 10/11, Visual Studio 2022 (MSVC), CMake 3.19+.

```bat
build.bat
```

Or using CMake Presets:

```powershell
cmake --preset windows-vs2022
cmake --build --preset release
ctest --preset release
```

The executable is emitted to `build\Release\RadarStudio.exe` with `Config.xml` and `Matrix.mz` automatically copied beside it.

### CLI Self-Test & Local Simulator

```powershell
.\build\Release\RadarStudio.exe --selftest
```

To test without physical LiDAR hardware, start the included TCP simulator and point a radar entry to `127.0.0.1:2112`:

```powershell
python tools\sim_lidar.py
```

## Custom LiDAR Protocol Integration

`plutoradar::ParseFrame()` in [src/geometry.cpp](src/geometry.cpp) currently decodes a length-prefixed test frame (`int32 count + N * (uint16 angle*0.01°, uint16 distance_mm)`). To integrate a specific vendor frame specification (e.g., Litra / SDKELI), update `ParseFrame()` by `mode` without modifying calibration, rendering, or output layers.
