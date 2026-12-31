#include "plutoradar/common.h"
#include "plutoradar/config.h"
#include "plutoradar/geometry.h"
#include "plutoradar/input.h"
#include "plutoradar/matrix.h"
#include "plutoradar/net.h"
#include "plutoradar/ui.h"

#include <cwchar>
#include <fstream>
#include <shellapi.h>

using namespace plutoradar;

static void enableDpiAwareness() {
    HMODULE user32 = LoadLibraryW(L"user32.dll");
    if (!user32) return;
    using Fn = BOOL(WINAPI*)(DPI_AWARENESS_CONTEXT);
    auto fn = reinterpret_cast<Fn>(GetProcAddress(user32, "SetProcessDpiAwarenessContext"));
    if (fn) fn(DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2);
    FreeLibrary(user32);
}

static int runSelfTest() {
    std::ofstream out("selftest.txt");
    int failures = 0;
    auto check = [&](bool cond, const char* name) {
        out << (cond ? "[PASS] " : "[FAIL] ") << name << "\n";
        if (!cond) ++failures;
    };

    Config cfg;
    std::vector<RadarSetting> radars;
    std::string err;
    bool okConfig = LoadConfig("Config.xml", cfg, radars, err);
    out << "Config.xml: " << (okConfig ? "OK" : "FAIL " + err) << "\n";
    out << "mode=" << cfg.mode << " minPoint=" << cfg.minPoint << " port=" << cfg.port << "\n";
    out << "radars=" << radars.size() << "\n";
    for (const RadarSetting& r : radars) {
        out << "  id=" << r.id << " ip=" << r.ip << ":" << r.port
            << " angle=" << r.angle << " flip=" << r.flipX << "," << r.flipY
            << " rect=" << r.rect.x << "," << r.rect.y << "," << r.rect.w << "," << r.rect.h << "\n";
    }
    check(okConfig && !radars.empty(), "LoadConfig");

    MatrixMap matrices;
    bool okMatrix = LoadMatrices("Matrix.mz", matrices, err);
    out << "Matrix.mz: " << (okMatrix ? "OK" : "FAIL " + err) << "\n";
    out << "matrices=" << matrices.size() << "\n";
    for (const auto& kv : matrices) {
        const SaveData& d = kv.second;
        out << "  key=" << kv.first << " grid=" << d.rows << "x" << d.cols
            << " exclude=" << d.exclude.size() << "\n";
        for (const PointF& p : d.radar) {
            out << "    (" << p.x << "," << p.y << ")\n";
        }
    }
    check(okMatrix && !matrices.empty(), "LoadMatrices");

    // 几何映射精度验证（含非零原点 RectGrid 与 2x2->5x5 CorrectMatrix）
    Rect rc{100, 200, 3840, 1440};
    Grid desktop = RectGrid(rc, 5);
    PointF topRight = At(desktop, 5, 5, 0, 4);
    check(std::fabs(topRight.x - 3940.0f) < 0.01f && std::fabs(topRight.y - 200.0f) < 0.01f,
          "RectGrid non-zero origin");

    std::array<PointF, 4> srcQuad = {
        PointF(-1000.0f, 0.0f),
        PointF(1000.0f, 0.0f),
        PointF(1000.0f, 2000.0f),
        PointF(-1000.0f, 2000.0f),
    };
    Grid radar = QuadGrid(srcQuad, 2);
    PointF mapped;
    bool hitTL = CorrectMatrix(PointF(-1000.0f, 0.0f), radar, 2, 2, desktop, 5, 5, mapped);
    check(hitTL && std::fabs(mapped.x - 100.0f) < 1.0f && std::fabs(mapped.y - 200.0f) < 1.0f,
          "CorrectMatrix top-left");
    bool hitCenter = CorrectMatrix(PointF(0.0f, 1000.0f), radar, 2, 2, desktop, 5, 5, mapped);
    check(hitCenter && std::fabs(mapped.x - 2020.0f) < 1.0f && std::fabs(mapped.y - 920.0f) < 1.0f,
          "CorrectMatrix center");

    // TUIO / OSC 打包验证
    TuioServer tuio("127.0.0.1", 3333);
    tuio.initFrame();
    tuio.addCursor(0.5f, 0.25f);
    std::vector<uint8_t> pkt = tuio.commitFrameBytes();
    std::string raw(reinterpret_cast<const char*>(pkt.data()), pkt.size());
    check(raw.find("#bundle") == 0 && raw.find("/tuio/2Dcur") != std::string::npos &&
              raw.find("alive") != std::string::npos && raw.find("set") != std::string::npos &&
              raw.find("fseq") != std::string::npos,
          "TUIO OSC bundle encoding");

    out << "RESULT: " << (failures == 0 ? "ALL PASS" : "FAILED (" + std::to_string(failures) + ")") << "\n";
    return failures == 0 ? 0 : 1;
}

int WINAPI wWinMain(HINSTANCE hInstance, HINSTANCE, PWSTR, int) {
    enableDpiAwareness();

    // 优先保证配置文件路径与 exe 同目录或 config/ 目录兼容
    if (GetFileAttributesW(L"Config.xml") == INVALID_FILE_ATTRIBUTES) {
        std::wstring exeDir = GetExeDir();
        if (GetFileAttributesW((exeDir + L"\\Config.xml").c_str()) != INVALID_FILE_ATTRIBUTES) {
            SetCurrentDirectoryW(exeDir.c_str());
        } else if (GetFileAttributesW(L"config\\Config.xml") != INVALID_FILE_ATTRIBUTES) {
            SetCurrentDirectoryW(L"config");
        }
    }

    int argc = 0;
    LPWSTR* argv = CommandLineToArgvW(GetCommandLineW(), &argc);
    bool selfTestMode = (argc > 1 && std::wcscmp(argv[1], L"--selftest") == 0);
    if (argv) LocalFree(argv);

    if (selfTestMode) {
        return runSelfTest();
    }

    // 单实例保护（与原 C# App.xaml.cs 行为一致）
    HANDLE singleInstance = CreateMutexW(nullptr, TRUE, L"雷达引擎_SingleInstance");
    if (singleInstance && GetLastError() == ERROR_ALREADY_EXISTS) {
        MessageBoxW(nullptr, L"雷达引擎已在运行!", L"提示", MB_OK | MB_ICONINFORMATION);
        CloseHandle(singleInstance);
        return 0;
    }

    int exitCode = RunUI(hInstance);
    if (singleInstance) {
        ReleaseMutex(singleInstance);
        CloseHandle(singleInstance);
    }
    return exitCode;
}
