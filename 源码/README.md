# 雷达引擎（重建源码）

由 `雷达引擎.exe`（加壳 .NET WPF 程序）反推重建的工程。类型结构、字段名、
方法签名、DataContract 字段、界面控件、网络命令均来自对原程序的静态分析；
被加壳清除的方法体按签名与证据重建了等价实现。

详见上级目录 `还原报告.md`。

## 编译

```
dotnet build                      # .NET Framework 4.8
# 或 VS2022 打开 雷达引擎.sln
```

输出：`雷达引擎\bin\Debug\net48\雷达引擎.exe`（x86，Prefer32Bit）。

图标：`Assets/app.ico`、`32.ico`、`64.ico` 均由上级目录 `雷达卫星信号图标.png` 裁掉透明空白后生成，分别用于 exe、主窗口和托盘。

## 运行前提

- 同目录下的 `Config.xml`（雷达列表与运行参数），格式与原程序完全一致，可直接沿用。
- 同目录下的 `Matrix.mz`（标定数据，BinaryFormatter），首次运行可不存在。

## 数据流

```
雷达 (TCP, JSON-RPC scan/startStreaming)
        │  私有二进制帧
        ▼
RadarFrameParser.Parse  → 雷达平面坐标点
        │
        ▼
Correction.CorrectMatrix（5×5 网格双线性映射）
        │
        ▼
屏幕坐标 ──┬─→ UDP 广播 255.255.255.255:8088   （广播模式）
          ├─→ TUIO /tuio/2Dcur → 255.255.255.255:3333
          └─→ MzMouse.SetCursorPos / mouse_event  （触摸转发）
```

## 目录

| 文件 | 职责 |
|---|---|
| `MainWindow.xaml(.cs)` | 主界面、配置读写、雷达连接、标定、转发调度 |
| `CorrectionWindow.xaml(.cs)` | 全屏透明标定网格 |
| `Models/EngineConfig.cs` | `Config.xml` / `Matrix.mz` 数据契约、`Info` 运行时状态 |
| `Core/Correction.cs` | 射线法内点判断、线段求交、网格双线性映射、极坐标换算 |
| `Core/MzMouse.cs` | 系统鼠标注入（`SetCursorPos` / `mouse_event`）与折线拖拽命中 |
| `Core/Hotkey.cs` | 全局热键（Ctrl+Alt+R 启停采集） |
| `Core/MzDrawingVisual.cs` | 点云绘制层 |
| `Net/RadarClient.cs` | TCP 采集 + JSON-RPC 控制 + 帧解析（**唯一的协议适配点**） |
| `Net/TuioServer.cs` | TUIO 1.1 / 2Dcur 服务端 |
| `Net/Osc.cs` | OSC 1.0 报文打包与 UDP 发送 |

## 已知假设

1. `RadarFrameParser.Parse` 的帧格式是**假设**（4 字节计数 + 每点 4 字节），
   原始解析在 `Litra` / `SDKELI` 中且已被清除。拿到雷达手册后只需改这一个方法。
2. UDP 广播包体为 `2 字节点数 + 每点 (int32 X, int32 Y)`，同样是重建约定，
   需与接收端（妙展播放器侧）约定一致。
3. XAML 按恢复出的控件清单重写，像素级样式与原版不保证一致。
