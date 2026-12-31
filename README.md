# PlutoRadar

[![Standard](https://img.shields.io/badge/C%2B%2B-17-blue.svg)](https://isocpp.org/)
[![Platform](https://img.shields.io/badge/Platform-Windows%20x64-0078D6.svg)](https://learn.microsoft.com/windows/)
[![Build](https://img.shields.io/badge/Build-CMake-064F8C.svg)](https://cmake.org/)

基于 **C++17 + Win32 API + 原生 GDI+ 抗锯齿渲染** 的轻量级 2D 激光雷达空间互动引擎（`PlutoRadar v0.2`）。采用 **macOS 风格明暗双主题界面**，内置 **9 种主流雷达协议与多传输通道**，零 Qt / WPF / .NET 运行时依赖，编译产物为轻量级单 EXE，适合展厅与互动投影场景长期稳定运行。

## 支持的雷达协议

| 模式 ID | 协议 / 雷达品牌 | 传输方式 | 默认端口 | 说明 |
|---:|---|---|---:|---|
| `1` | **Litra 系** | TCP | `2112` | JSON-RPC 流控（`scan/startStreaming`）+ 4 字节长度前缀二进制帧 |
| `2` | **SDKELI 系** | TCP | `2112` | 兼容旧版二进制流，并自动识别 `STX/ETX` CoLa-A 报文 |
| `3` | **SICK TiM / LMS (CoLa-A)** | TCP | `2111` | 标准 SOPAS CoLa-A（`sEN LMDscandata`）ASCII `DIST1` 解析 |
| `4` | **Hokuyo UST / UTM (SCIP 2.0)** | TCP | `10940` | 标准 SCIP 2.0（`BM`/`MD`）3 字符距离编码解析（270° 视场） |
| `5` | **SLAMTEC RPLIDAR** | TCP | `8089` | 标准 5 字节扫描包流（支持 A2/A3/S1/S2/S3/T1 网络桥接） |
| `6` | **YDLIDAR** | TCP | `8000` | 标准 `0xAA 0x55` 三角测距包流（支持 TG/G2/G4/X4） |
| `7` | **Pavo / 通用 UDP 雷达** | UDP | `2368` | UDP 监听，自动识别 Pavo `0xFFEE`、二进制极坐标、CoLa-A 与 JSON 包 |
| `8` | **通用 JSON-Lines** | TCP | `2112` | 换行分隔 JSON（`{"polar":[[角,距],...]}` 或 `{"points":[[x,y],...]}`），便于 ROS/Python/自定义硬件接入 |
| `9` | **内置模拟雷达（免硬件演示）** | 本地 | `2112` | 无需实体设备，本地 30 FPS 生成 360° 空间轮廓与 3 个移动交互目标 |

## 核心功能

- **macOS 风格原生界面（GDI+ 抗锯齿）**：
  - 统一无边框 macOS 标题栏：可交互红/黄/绿三色交通灯按钮、设备与连接状态胶囊、转发启停切换、**深色 / 浅色外观一键切换**（Windows 11 原生大圆角与 DWM 阴影）。
  - 分段控制器（`设备` | `区域` | `输出` | `视图`）、System Settings 风格圆角分组卡片、苹果风胶囊开关（Toggle Switch）与自定义抗锯齿滑块。
  - 双缓冲 2D 扫描画布：实时毫米刻度环、30° 方位刻度、半透明标定区四边形投影、柔和发光点云、悬浮 HUD 与 4 格遥测指标卡。
- **标定与几何映射引擎**：
  - 极坐标到笛卡尔坐标变换（旋转角度、水平/上下翻转即时生效）。
  - 基于 Newton-Raphson 的精确逆双线性网格映射（支持 `2×2` 到 `5×5` 等任意尺寸网格互转）、四象限仿射映射、射线法多边形判定、排除半径过滤，以及画布右键四点标定采集。
  - 全屏逐像素透明 `16×9` 标定网格覆盖层（右键关闭或按 `Esc` 退出）。
- **多模式输出与系统集成**：
  - `1 - UDP 广播模式`（默认端口 `8088`）、`2 - 触摸转发`（`PerMonitorV2` DPI 感知的 `MzMouse` 鼠标控制 + 标准 **OSC 1.0 / TUIO 1.1** `/tuio/2Dcur`，默认端口 `3333`）、`3 - 仅调试显示`（仅预览不外发）。
  - 全局热键 `Ctrl + Alt + R` 一键启用/暂停转发、系统托盘图标与右键菜单、当前用户开机自动启动（`HKCU\...\Run`）、单实例运行保护。
- **配置兼容**：
  - 原样兼容 UTF-8 `Config.xml`（中文标签）。
  - 兼容读取旧版 `Matrix.mz` 标定矩阵，写回时使用轻量级小端 `MZMX` 二进制格式。

## 项目结构

```text
PlutoRadar/
├── CMakeLists.txt           # C++17 构建配置（/W4 /WX + CTest）
├── CMakePresets.json        # Visual Studio 2022 配置/构建/测试预设
├── build.bat                # Windows 一键编译与测试脚本
├── .clang-format            # C++17 代码格式化规范
├── .editorconfig            # 跨编辑器编码与换行规范
├── assets/                  # 多分辨率图标与 PerMonitorV2 清单
├── config/                  # 默认 Config.xml 与 Matrix.mz 标定数据
├── include/plutoradar/      # 公共 C++ 头文件（namespace plutoradar）
│   ├── common.h
│   ├── config.h
│   ├── engine.h
│   ├── geometry.h
│   ├── input.h
│   ├── matrix.h
│   ├── net.h
│   ├── protocol.h
│   └── ui.h
├── src/                     # 实现文件与 Win32 资源脚本
│   ├── app.rc
│   ├── config.cpp
│   ├── engine.cpp
│   ├── geometry.cpp
│   ├── input.cpp
│   ├── main.cpp
│   ├── matrix.cpp
│   ├── net.cpp
│   ├── protocol.cpp
│   └── ui.cpp
├── tests/                   # 自动化单元测试（103 项断言 + TCP/UDP 回环）
│   └── selftest.cpp
└── tools/                   # 可选独立 Python TCP 模拟雷达
    └── sim_lidar.py
```

## 构建与测试

环境要求：Windows 10/11、Visual Studio 2022（MSVC）、CMake 3.19+。

```bat
build.bat
```

或使用 CMake Presets：

```powershell
cmake --preset windows-vs2022
cmake --build --preset release
ctest --preset release
```

编译产物位于 `build\Release\RadarStudio.exe`（约 435 KB），构建后会自动复制 `Config.xml` 与 `Matrix.mz` 到同目录。

## 免硬件快速体验

启动 `RadarStudio.exe` 后，在左侧 **雷达协议 / 型号** 下拉框中选择 `9 - 内置模拟雷达 (免硬件演示)`，点击 **应用并连接雷达**，即可立即看到 360° 模拟扫描点云与标定区投影，并体验缩放、旋转、主题切换与四点标定流程。

如需命令行自检：

```powershell
.\build\Release\RadarStudio.exe --selftest
```
