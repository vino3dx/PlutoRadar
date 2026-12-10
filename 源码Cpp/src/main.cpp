#include "ui.h"

#include "config.h"
#include "matrix.h"

#include <cwchar>
#include <fstream>
#include <shellapi.h>

static void selfTest() {
    std::ofstream out("selftest.txt");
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

    MatrixMap matrices;
    bool okMatrix = LoadMatrices("Matrix.mz", matrices, err);
    out << "Matrix.mz: " << (okMatrix ? "OK" : "FAIL " + err) << "\n";
    out << "matrices=" << matrices.size() << "\n";
    for (const auto& kv : matrices) {
        const SaveData& d = kv.second;
        out << "  key=" << kv.first << " grid=" << d.rows << "x" << d.cols
            << " exclude=" << d.exclude.size() << "\n";
        for (size_t i = 0; i < d.radar.size(); ++i) {
            out << "    (" << d.radar[i].x << "," << d.radar[i].y << ")\n";
        }
    }
}

static void enableDpiAwareness() {
    HMODULE user32 = LoadLibraryW(L"user32.dll");
    if (!user32) return;
    using Fn = BOOL(WINAPI*)(DPI_AWARENESS_CONTEXT);
    Fn fn = reinterpret_cast<Fn>(GetProcAddress(user32, "SetProcessDpiAwarenessContext"));
    if (fn) fn(DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2);
    FreeLibrary(user32);
}

int WINAPI wWinMain(HINSTANCE hInstance, HINSTANCE, PWSTR, int) {
    enableDpiAwareness();
    int argc = 0;
    LPWSTR* argv = CommandLineToArgvW(GetCommandLineW(), &argc);
    if (argc > 1 && std::wcscmp(argv[1], L"--selftest") == 0) {
        selfTest();
        LocalFree(argv);
        return 0;
    }
    if (argv) LocalFree(argv);
    return RunUI(hInstance);
}
