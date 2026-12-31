#include "plutoradar/ui.h"

#include "plutoradar/common.h"
#include "plutoradar/engine.h"
#include "plutoradar/input.h"

#include <commctrl.h>
#include <shellapi.h>
#include <windowsx.h>

#include <algorithm>
#include <chrono>
#include <cmath>
#include <ctime>
#include <cwchar>
#include <memory>
#include <string>
#include <vector>

#pragma comment(lib, "comctl32.lib")
#pragma comment(lib, "shell32.lib")

namespace plutoradar {
namespace {

// ==================== 消息与控件 ID ====================

constexpr UINT WM_APP_LOG    = WM_APP + 1;
constexpr UINT WM_APP_STATUS = WM_APP + 2;
constexpr UINT WM_APP_TRAY   = WM_APP + 3;

constexpr UINT_PTR TIMER_RENDER = 1;

constexpr UINT TRAY_UID = 1;
constexpr UINT IDM_TRAY_SHOW   = 4001;
constexpr UINT IDM_TRAY_TOGGLE = 4002;
constexpr UINT IDM_TRAY_EXIT   = 4003;
constexpr UINT IDM_CALIB_CLOSE = 4010;

enum CtrlId {
    ID_SELECT_RADAR = 101,
    ID_ADD_RADAR,
    ID_DELETE_RADAR,
    ID_NAME,
    ID_IP,
    ID_PORT,
    ID_MODE,
    ID_APPLY_RADAR,

    ID_RECT_X,
    ID_RECT_Y,
    ID_RECT_W,
    ID_RECT_H,
    ID_APPLY_RECT,
    ID_CORRECT_X,
    ID_CORRECT_Y,

    ID_RUN_MODE,
    ID_AUTORUN,

    ID_ROTATE,
    ID_ROTATE_TEXT,
    ID_SCALE,
    ID_SCALE_TEXT,
    ID_FLIP_X,
    ID_FLIP_Y,
    ID_RESET_VIEW,

    ID_CALIB,
    ID_SAVE,
    ID_CLEAR_LOG,
    ID_LOG,

    // 静态标签（仅用于按 Tab 分页显隐）
    ID_LBL_BASE = 200
};

enum class BtnStyle {
    Accent,
    Ghost,
    Icon,
    Link,
    Check
};

// ==================== 深色主题色板（与原 Themes/Dark.xaml 一致） ====================

constexpr COLORREF COL_BG          = RGB(0x0C, 0x0F, 0x14);
constexpr COLORREF COL_TOPBAR      = RGB(0x11, 0x15, 0x1B);
constexpr COLORREF COL_PANEL       = RGB(0x0E, 0x12, 0x18);
constexpr COLORREF COL_FOOTER      = RGB(0x10, 0x15, 0x1C);
constexpr COLORREF COL_CARD        = RGB(0x15, 0x1B, 0x24);
constexpr COLORREF COL_INPUT       = RGB(0x17, 0x1D, 0x27);
constexpr COLORREF COL_INPUT_HOVER = RGB(0x1E, 0x26, 0x32);
constexpr COLORREF COL_LINE        = RGB(0x23, 0x2B, 0x37);
constexpr COLORREF COL_LINE_SOFT   = RGB(0x1A, 0x21, 0x2B);
constexpr COLORREF COL_TEXT        = RGB(0xE7, 0xEB, 0xF2);
constexpr COLORREF COL_MUTED       = RGB(0x8A, 0x94, 0xA4);
constexpr COLORREF COL_DIM         = RGB(0x5F, 0x6A, 0x7A);
constexpr COLORREF COL_ACCENT      = RGB(0x5B, 0x6C, 0xF6);
constexpr COLORREF COL_ACCENT_HOV  = RGB(0x75, 0x83, 0xFF);
constexpr COLORREF COL_ACCENT_PRS  = RGB(0x48, 0x58, 0xDA);
constexpr COLORREF COL_SUCCESS     = RGB(0x35, 0xD0, 0x7F);
constexpr COLORREF COL_DANGER      = RGB(0xEF, 0x5B, 0x5B);
constexpr COLORREF COL_CANVAS_BG   = RGB(0x07, 0x0A, 0x0E);
constexpr COLORREF COL_LOG_BG      = RGB(0x09, 0x0C, 0x11);
constexpr COLORREF COL_POINT_RED   = RGB(0xFF, 0x5A, 0x5A);
constexpr COLORREF COL_RING        = RGB(0x1A, 0x20, 0x2A);
constexpr COLORREF COL_AXIS        = RGB(0x22, 0x2A, 0x36);

struct StatusPayload {
    bool online = false;
    std::wstring text;
};

struct UiState {
    HWND main = nullptr;
    HWND canvas = nullptr;
    HWND calib = nullptr;
    HINSTANCE hInst = nullptr;
    HICON iconBig = nullptr;
    HICON iconSmall = nullptr;

    UINT dpi = 96;
    int activeTab = 0;      // 0=设备 1=交互区域 2=输出 3=视图
    int hoverTab = -1;
    HWND hoverBtn = nullptr;

    // GDI 资源
    HFONT fontUi = nullptr;
    HFONT fontBold = nullptr;
    HFONT fontTitle = nullptr;
    HFONT fontSmall = nullptr;
    HFONT fontHint = nullptr;
    HFONT fontMono = nullptr;
    HFONT fontMonoSmall = nullptr;
    HBRUSH brBg = nullptr;
    HBRUSH brPanel = nullptr;
    HBRUSH brInput = nullptr;
    HBRUSH brLog = nullptr;

    // 控件表与分页分组
    std::map<int, HWND> ctrls;
    std::map<int, BtnStyle> btnStyles;
    std::map<int, bool> checkStates;
    std::vector<HWND> tabCtrls[4];
    std::vector<HWND> dimLabels;
    std::vector<HWND> mutedLabels;
    std::vector<HWND> monoLabels;

    // 引擎与热键/托盘
    std::unique_ptr<Engine> engine;
    HotkeyManager hotkeys;
    bool trayAdded = false;

    // 状态与遥测
    bool statusOnline = false;
    std::wstring statusText = L"未连接";
    std::wstring deviceText = L"未配置";
    size_t lastPointCount = 0;
    int currentFps = 0;
    int frameCounter = 0;
    std::chrono::steady_clock::time_point fpsStart = std::chrono::steady_clock::now();

    // 画布交互
    bool draggingCanvas = false;

    int S(int px) const { return MulDiv(px, static_cast<int>(dpi), 96); }
};

UiState g_ui;

// ==================== 辅助函数 ====================

void ApplyDarkTitleBar(HWND hwnd) {
    HMODULE dwm = LoadLibraryW(L"dwmapi.dll");
    if (!dwm) return;
    using Fn = HRESULT(WINAPI*)(HWND, DWORD, LPCVOID, DWORD);
    auto fn = reinterpret_cast<Fn>(GetProcAddress(dwm, "DwmSetWindowAttribute"));
    if (fn) {
        BOOL enabled = TRUE;
        if (FAILED(fn(hwnd, 20, &enabled, sizeof(enabled)))) {
            fn(hwnd, 19, &enabled, sizeof(enabled));
        }
    }
    FreeLibrary(dwm);
}

void ApplyDarkThemeToControl(HWND hwnd, const wchar_t* themeName) {
    HMODULE uxt = LoadLibraryW(L"uxtheme.dll");
    if (!uxt) return;
    using Fn = HRESULT(WINAPI*)(HWND, LPCWSTR, LPCWSTR);
    auto fn = reinterpret_cast<Fn>(GetProcAddress(uxt, "SetWindowTheme"));
    if (fn) fn(hwnd, themeName, nullptr);
    FreeLibrary(uxt);
}

HFONT CreateUiFont(const wchar_t* face, int pxHeight, int weight = FW_NORMAL) {
    return CreateFontW(-g_ui.S(pxHeight), 0, 0, 0, weight, FALSE, FALSE, FALSE,
                       DEFAULT_CHARSET, OUT_DEFAULT_PRECIS, CLIP_DEFAULT_PRECIS,
                       CLEARTYPE_QUALITY, DEFAULT_PITCH | FF_DONTCARE, face);
}

void InitResources() {
    g_ui.fontUi        = CreateUiFont(L"Microsoft YaHei UI", 13, FW_NORMAL);
    g_ui.fontBold      = CreateUiFont(L"Microsoft YaHei UI", 13, FW_SEMIBOLD);
    g_ui.fontTitle     = CreateUiFont(L"Microsoft YaHei UI", 15, FW_SEMIBOLD);
    g_ui.fontSmall     = CreateUiFont(L"Microsoft YaHei UI", 12, FW_NORMAL);
    g_ui.fontHint      = CreateUiFont(L"Microsoft YaHei UI", 11, FW_NORMAL);
    g_ui.fontMono      = CreateUiFont(L"Consolas", 13, FW_NORMAL);
    g_ui.fontMonoSmall = CreateUiFont(L"Consolas", 11, FW_NORMAL);

    g_ui.brBg    = CreateSolidBrush(COL_BG);
    g_ui.brPanel = CreateSolidBrush(COL_PANEL);
    g_ui.brInput = CreateSolidBrush(COL_INPUT);
    g_ui.brLog   = CreateSolidBrush(COL_LOG_BG);
}

void CleanupResources() {
    auto delObj = [](auto& obj) {
        if (obj) { DeleteObject(obj); obj = nullptr; }
    };
    delObj(g_ui.fontUi);
    delObj(g_ui.fontBold);
    delObj(g_ui.fontTitle);
    delObj(g_ui.fontSmall);
    delObj(g_ui.fontHint);
    delObj(g_ui.fontMono);
    delObj(g_ui.fontMonoSmall);
    delObj(g_ui.brBg);
    delObj(g_ui.brPanel);
    delObj(g_ui.brInput);
    delObj(g_ui.brLog);
}

HWND Ctrl(int id) {
    auto it = g_ui.ctrls.find(id);
    return it == g_ui.ctrls.end() ? nullptr : it->second;
}

std::wstring GetCtrlText(int id) {
    HWND h = Ctrl(id);
    if (!h) return std::wstring();
    int n = GetWindowTextLengthW(h);
    std::wstring s(static_cast<size_t>(n), L'\0');
    if (n > 0) GetWindowTextW(h, s.data(), n + 1);
    return s;
}

void SetCtrlText(int id, const std::wstring& text) {
    HWND h = Ctrl(id);
    if (h) SetWindowTextW(h, text.c_str());
}

void InvalidateTopBar() {
    if (!g_ui.main) return;
    RECT rc{};
    GetClientRect(g_ui.main, &rc);
    rc.bottom = g_ui.S(54);
    InvalidateRect(g_ui.main, &rc, FALSE);
}

void InvalidateStatsPanel() {
    if (!g_ui.main) return;
    RECT rc{};
    GetClientRect(g_ui.main, &rc);
    rc.left = std::max(0L, rc.right - g_ui.S(252));
    rc.top = std::max(0L, rc.bottom - g_ui.S(182));
    InvalidateRect(g_ui.main, &rc, FALSE);
}

void InvalidateTabHeader() {
    if (!g_ui.main) return;
    RECT rc{0, g_ui.S(54), g_ui.S(326), g_ui.S(96)};
    InvalidateRect(g_ui.main, &rc, FALSE);
}

void AppendLogLine(const std::wstring& text) {
    HWND logBox = Ctrl(ID_LOG);
    if (!logBox) return;

    time_t now = std::time(nullptr);
    tm localTm{};
    localtime_s(&localTm, &now);
    wchar_t ts[32] = {};
    std::wcsftime(ts, 32, L"%m-%d %H:%M:%S ", &localTm);

    std::wstring line = std::wstring(ts) + text + L"\r\n";
    int len = GetWindowTextLengthW(logBox);
    if (len > 20000) {
        std::wstring all = GetCtrlText(ID_LOG);
        if (all.size() > 10000) {
            std::wstring tail = all.substr(all.size() - 10000);
            SetWindowTextW(logBox, tail.c_str());
            len = static_cast<int>(tail.size());
        }
    }
    SendMessageW(logBox, EM_SETSEL, len, len);
    SendMessageW(logBox, EM_REPLACESEL, FALSE, reinterpret_cast<LPARAM>(line.c_str()));
    SendMessageW(logBox, EM_SCROLLCARET, 0, 0);
}

// ==================== 输入框过滤（IP / 端口） ====================

LRESULT CALLBACK IpEditSubclassProc(HWND hwnd, UINT msg, WPARAM wp, LPARAM lp,
                                    UINT_PTR /*uid*/, DWORD_PTR /*ref*/) {
    if (msg == WM_CHAR) {
        wchar_t ch = static_cast<wchar_t>(wp);
        if (ch == L' ') return 0;
        if (ch >= 32 && !((ch >= L'0' && ch <= L'9') || ch == L'.')) return 0;
    } else if (msg == WM_KILLFOCUS) {
        std::string ip = Trim(ToUtf8(GetCtrlText(ID_IP)));
        if (!ip.empty() && !IsValidIp(ip)) {
            AppendLogLine(L"IP地址错误! " + ToWide(ip));
        }
    }
    return DefSubclassProc(hwnd, msg, wp, lp);
}

LRESULT CALLBACK PortEditSubclassProc(HWND hwnd, UINT msg, WPARAM wp, LPARAM lp,
                                      UINT_PTR /*uid*/, DWORD_PTR /*ref*/) {
    if (msg == WM_CHAR) {
        wchar_t ch = static_cast<wchar_t>(wp);
        if (ch == L' ') return 0;
        if (ch >= 32 && !(ch >= L'0' && ch <= L'9')) return 0;
    } else if (msg == WM_KILLFOCUS) {
        int port = 0;
        std::string txt = Trim(ToUtf8(GetCtrlText(ID_PORT)));
        if (!txt.empty() && (!TryParseInt(txt, port) || port <= 0 || port > 65535)) {
            AppendLogLine(L"端口错误! " + ToWide(txt));
        }
    }
    return DefSubclassProc(hwnd, msg, wp, lp);
}

LRESULT CALLBACK HoverButtonSubclassProc(HWND hwnd, UINT msg, WPARAM wp, LPARAM lp,
                                         UINT_PTR /*uid*/, DWORD_PTR /*ref*/) {
    if (msg == WM_MOUSEMOVE) {
        if (g_ui.hoverBtn != hwnd) {
            HWND prev = g_ui.hoverBtn;
            g_ui.hoverBtn = hwnd;
            if (prev) InvalidateRect(prev, nullptr, FALSE);
            InvalidateRect(hwnd, nullptr, FALSE);
            TRACKMOUSEEVENT tme{sizeof(tme), TME_LEAVE, hwnd, 0};
            TrackMouseEvent(&tme);
        }
    } else if (msg == WM_MOUSELEAVE) {
        if (g_ui.hoverBtn == hwnd) {
            g_ui.hoverBtn = nullptr;
            InvalidateRect(hwnd, nullptr, FALSE);
        }
    }
    return DefSubclassProc(hwnd, msg, wp, lp);
}

// ==================== 系统托盘 ====================

void InitTray(HWND hwnd) {
    NOTIFYICONDATAW nid{};
    nid.cbSize = sizeof(nid);
    nid.hWnd = hwnd;
    nid.uID = TRAY_UID;
    nid.uFlags = NIF_MESSAGE | NIF_ICON | NIF_TIP;
    nid.uCallbackMessage = WM_APP_TRAY;
    nid.hIcon = g_ui.iconSmall ? g_ui.iconSmall : LoadIconW(nullptr, IDI_APPLICATION);
    wcscpy_s(nid.szTip, L"Radar Studio - 雷达引擎");
    if (Shell_NotifyIconW(NIM_ADD, &nid)) {
        g_ui.trayAdded = true;
    }
}

void RemoveTray(HWND hwnd) {
    if (!g_ui.trayAdded) return;
    NOTIFYICONDATAW nid{};
    nid.cbSize = sizeof(nid);
    nid.hWnd = hwnd;
    nid.uID = TRAY_UID;
    Shell_NotifyIconW(NIM_DELETE, &nid);
    g_ui.trayAdded = false;
}

void ShowTrayMenu(HWND hwnd) {
    HMENU menu = CreatePopupMenu();
    if (!menu) return;
    bool active = g_ui.engine ? g_ui.engine->isActivated() : true;
    AppendMenuW(menu, MF_STRING, IDM_TRAY_SHOW, L"显示主窗口");
    AppendMenuW(menu, MF_STRING, IDM_TRAY_TOGGLE, active ? L"暂停雷达转发 (Ctrl+Alt+R)" : L"启用雷达转发 (Ctrl+Alt+R)");
    AppendMenuW(menu, MF_SEPARATOR, 0, nullptr);
    AppendMenuW(menu, MF_STRING, IDM_TRAY_EXIT, L"退出");

    POINT pt{};
    GetCursorPos(&pt);
    SetForegroundWindow(hwnd);
    TrackPopupMenu(menu, TPM_RIGHTBUTTON, pt.x, pt.y, 0, hwnd, nullptr);
    PostMessageW(hwnd, WM_NULL, 0, 0);
    DestroyMenu(menu);
}

// ==================== 全屏透明标定网格窗（对应 CorrectionWindow） ====================

void PaintCorrectionOverlay(HWND hwnd, int divideX, int divideY) {
    RECT rc{};
    GetWindowRect(hwnd, &rc);
    int w = rc.right - rc.left;
    int h = rc.bottom - rc.top;
    if (w <= 0 || h <= 0) return;

    BITMAPINFO bmi{};
    bmi.bmiHeader.biSize = sizeof(BITMAPINFOHEADER);
    bmi.bmiHeader.biWidth = w;
    bmi.bmiHeader.biHeight = -h;  // top-down
    bmi.bmiHeader.biPlanes = 1;
    bmi.bmiHeader.biBitCount = 32;
    bmi.bmiHeader.biCompression = BI_RGB;

    void* bits = nullptr;
    HDC screenDc = GetDC(nullptr);
    HDC memDc = CreateCompatibleDC(screenDc);
    HBITMAP dib = CreateDIBSection(memDc, &bmi, DIB_RGB_COLORS, &bits, nullptr, 0);
    if (!dib || !bits) {
        if (dib) DeleteObject(dib);
        DeleteDC(memDc);
        ReleaseDC(nullptr, screenDc);
        return;
    }

    HGDIOBJ oldBmp = SelectObject(memDc, dib);
    uint32_t* pixels = static_cast<uint32_t*>(bits);

    // 极微弱透明背景（alpha=4，视觉完全透出投影画面，同时确保全屏接收右键关闭事件）
    const uint32_t bgPixel = 0x04000000u;
    std::fill_n(pixels, static_cast<size_t>(w) * static_cast<size_t>(h), bgPixel);

    // 绿色标定网格线（premultiplied BGRA: A=180, G=180）
    const uint32_t linePixel = 0xB400B400u;
    auto drawVLine = [&](int x) {
        x = std::max(0, std::min(w - 1, x));
        for (int y = 0; y < h; ++y) {
            pixels[static_cast<size_t>(y) * static_cast<size_t>(w) + static_cast<size_t>(x)] = linePixel;
        }
    };
    auto drawHLine = [&](int y) {
        y = std::max(0, std::min(h - 1, y));
        uint32_t* row = pixels + static_cast<size_t>(y) * static_cast<size_t>(w);
        std::fill_n(row, static_cast<size_t>(w), linePixel);
    };

    for (int i = 0; i <= divideX; ++i) {
        int x = (i == divideX) ? (w - 1) : (w * i / divideX);
        drawVLine(x);
    }
    for (int j = 0; j <= divideY; ++j) {
        int y = (j == divideY) ? (h - 1) : (h * j / divideY);
        drawHLine(y);
    }

    // 右上角提示条（不透明深色胶囊，避免用户不知道如何关闭）
    int pad = g_ui.S(16);
    int pillW = g_ui.S(250);
    int pillH = g_ui.S(34);
    int px0 = std::max(0, w - pillW - pad);
    int py0 = pad;
    for (int y = py0; y < std::min(h, py0 + pillH); ++y) {
        for (int x = px0; x < std::min(w, px0 + pillW); ++x) {
            bool border = (x == px0 || x == px0 + pillW - 1 || y == py0 || y == py0 + pillH - 1);
            // premultiplied dark capsule alpha=220
            pixels[static_cast<size_t>(y) * static_cast<size_t>(w) + static_cast<size_t>(x)] =
                border ? 0xDC2D4A36u : 0xDC0C1017u;
        }
    }

    // 在提示条内绘制文字（用 GDI 绘制后修正该区域 alpha 通道）
    SetBkMode(memDc, TRANSPARENT);
    SetTextColor(memDc, RGB(0x88, 0xFF, 0xAA));
    HGDIOBJ oldFont = SelectObject(memDc, g_ui.fontSmall);
    RECT txtRc{px0, py0, px0 + pillW, py0 + pillH};
    DrawTextW(memDc, L"标定网格 16×9 · 右键关闭 / Esc 退出", -1, &txtRc,
              DT_CENTER | DT_VCENTER | DT_SINGLELINE);
    SelectObject(memDc, oldFont);

    for (int y = py0 + 1; y < std::min(h, py0 + pillH - 1); ++y) {
        for (int x = px0 + 1; x < std::min(w, px0 + pillW - 1); ++x) {
            uint32_t& px = pixels[static_cast<size_t>(y) * static_cast<size_t>(w) + static_cast<size_t>(x)];
            if ((px >> 24) == 0) {
                px |= 0xFF000000u;
            }
        }
    }

    POINT ptSrc{0, 0};
    POINT ptDst{rc.left, rc.top};
    SIZE sz{w, h};
    BLENDFUNCTION bf{};
    bf.BlendOp = AC_SRC_OVER;
    bf.SourceConstantAlpha = 255;
    bf.AlphaFormat = AC_SRC_ALPHA;

    UpdateLayeredWindow(hwnd, screenDc, &ptDst, &sz, memDc, &ptSrc, 0, &bf, ULW_ALPHA);

    SelectObject(memDc, oldBmp);
    DeleteObject(dib);
    DeleteDC(memDc);
    ReleaseDC(nullptr, screenDc);
}

LRESULT CALLBACK CalibOverlayProc(HWND hwnd, UINT msg, WPARAM wp, LPARAM lp) {
    switch (msg) {
    case WM_KEYDOWN:
        if (wp == VK_ESCAPE) {
            DestroyWindow(hwnd);
            return 0;
        }
        break;
    case WM_RBUTTONUP: {
        HMENU menu = CreatePopupMenu();
        if (menu) {
            AppendMenuW(menu, MF_STRING, IDM_CALIB_CLOSE, L"关闭");
            POINT pt{};
            GetCursorPos(&pt);
            SetForegroundWindow(hwnd);
            TrackPopupMenu(menu, TPM_RIGHTBUTTON, pt.x, pt.y, 0, hwnd, nullptr);
            DestroyMenu(menu);
        }
        return 0;
    }
    case WM_COMMAND:
        if (LOWORD(wp) == IDM_CALIB_CLOSE) {
            DestroyWindow(hwnd);
            return 0;
        }
        break;
    case WM_DESTROY:
        g_ui.calib = nullptr;
        return 0;
    default:
        break;
    }
    return DefWindowProcW(hwnd, msg, wp, lp);
}

void OpenCalibrationOverlay() {
    if (g_ui.calib && IsWindow(g_ui.calib)) {
        DestroyWindow(g_ui.calib);
        g_ui.calib = nullptr;
    }
    int sw = GetSystemMetrics(SM_CXSCREEN);
    int sh = GetSystemMetrics(SM_CYSCREEN);
    g_ui.calib = CreateWindowExW(
        WS_EX_TOPMOST | WS_EX_LAYERED | WS_EX_TOOLWINDOW,
        L"RadarCalibOverlay", L"CorrectionWindow",
        WS_POPUP | WS_VISIBLE,
        0, 0, sw, sh,
        g_ui.main, nullptr, g_ui.hInst, nullptr);
    if (g_ui.calib) {
        if (g_ui.iconBig) SendMessageW(g_ui.calib, WM_SETICON, ICON_BIG, reinterpret_cast<LPARAM>(g_ui.iconBig));
        if (g_ui.iconSmall) SendMessageW(g_ui.calib, WM_SETICON, ICON_SMALL, reinterpret_cast<LPARAM>(g_ui.iconSmall));
        PaintCorrectionOverlay(g_ui.calib, 16, 9);
        SetForegroundWindow(g_ui.calib);
    }
}

// ==================== 数据同步与表单刷新 ====================

void SetActiveTab(int tab) {
    tab = std::max(0, std::min(3, tab));
    g_ui.activeTab = tab;
    for (int t = 0; t < 4; ++t) {
        int show = (t == tab) ? SW_SHOW : SW_HIDE;
        for (HWND h : g_ui.tabCtrls[t]) {
            ShowWindow(h, show);
        }
    }
    InvalidateTabHeader();
    RECT panelRc{0, g_ui.S(96), g_ui.S(326), 10000};
    InvalidateRect(g_ui.main, &panelRc, TRUE);
}

void RefreshRadarCombo() {
    HWND cb = Ctrl(ID_SELECT_RADAR);
    if (!cb || !g_ui.engine) return;
    SendMessageW(cb, CB_RESETCONTENT, 0, 0);
    for (const RadarSetting& r : g_ui.engine->radars) {
        std::wstring item = std::to_wstring(r.id);
        if (!r.name.empty()) item += L"  " + ToWide(r.name);
        SendMessageW(cb, CB_ADDSTRING, 0, reinterpret_cast<LPARAM>(item.c_str()));
    }
    if (g_ui.engine->radars.empty()) {
        g_ui.engine->selected = -1;
    } else {
        if (g_ui.engine->selected < 0 ||
            g_ui.engine->selected >= static_cast<int>(g_ui.engine->radars.size())) {
            g_ui.engine->selected = 0;
        }
        SendMessageW(cb, CB_SETCURSEL, static_cast<WPARAM>(g_ui.engine->selected), 0);
    }
}

void RefreshFormFields() {
    if (!g_ui.engine) return;
    int idx = g_ui.engine->selected;
    if (idx < 0 || idx >= static_cast<int>(g_ui.engine->radars.size())) {
        g_ui.deviceText = L"未配置";
        SetCtrlText(ID_NAME, L"");
        SetCtrlText(ID_IP, L"");
        SetCtrlText(ID_PORT, L"");
        SetCtrlText(ID_RECT_X, L"0");
        SetCtrlText(ID_RECT_Y, L"0");
        SetCtrlText(ID_RECT_W, L"0");
        SetCtrlText(ID_RECT_H, L"0");
        InvalidateTopBar();
        InvalidateStatsPanel();
        return;
    }

    const RadarSetting& r = g_ui.engine->radars[static_cast<size_t>(idx)];
    SetCtrlText(ID_NAME, ToWide(r.name));
    SetCtrlText(ID_IP, ToWide(r.ip));
    SetCtrlText(ID_PORT, ToWide(r.port));
    SendMessageW(Ctrl(ID_MODE), CB_SETCURSEL, std::max(0, std::min(1, r.mode - 1)), 0);

    SetCtrlText(ID_RECT_X, std::to_wstring(r.rect.x));
    SetCtrlText(ID_RECT_Y, std::to_wstring(r.rect.y));
    SetCtrlText(ID_RECT_W, std::to_wstring(r.rect.w));
    SetCtrlText(ID_RECT_H, std::to_wstring(r.rect.h));

    SendMessageW(Ctrl(ID_RUN_MODE), CB_SETCURSEL,
                 std::max(0, std::min(2, g_ui.engine->config.mode - 1)), 0);

    SendMessageW(Ctrl(ID_ROTATE), TBM_SETPOS, TRUE, std::max(0, std::min(359, r.angle)));
    SetCtrlText(ID_ROTATE_TEXT, std::to_wstring(r.angle) + L"°");

    g_ui.checkStates[ID_FLIP_X] = r.flipXBool();
    g_ui.checkStates[ID_FLIP_Y] = r.flipYBool();
    InvalidateRect(Ctrl(ID_FLIP_X), nullptr, FALSE);
    InvalidateRect(Ctrl(ID_FLIP_Y), nullptr, FALSE);

    g_ui.deviceText = r.ip.empty() ? L"未配置" : (ToWide(r.ip) + L" : " + ToWide(r.port));
    bool online = g_ui.engine->isRadarOnline(idx);
    g_ui.statusOnline = online;
    g_ui.statusText = online ? L"已连接" : L"未连接";

    InvalidateTopBar();
    InvalidateStatsPanel();
}

float CurrentCanvasScale() {
    HWND sb = Ctrl(ID_SCALE);
    int v = sb ? static_cast<int>(SendMessageW(sb, TBM_GETPOS, 0, 0)) : 50;
    return std::max(0.1f, static_cast<float>(v) / 50.0f);
}

// ==================== 控件创建与布局 ====================

HWND MakeCtrl(int tab, int id, const wchar_t* cls, const wchar_t* text, DWORD style,
              HFONT font = nullptr, DWORD exStyle = 0) {
    HWND h = CreateWindowExW(exStyle, cls, text, WS_CHILD | WS_VISIBLE | style,
                             0, 0, 10, 10, g_ui.main,
                             reinterpret_cast<HMENU>(static_cast<intptr_t>(id)),
                             g_ui.hInst, nullptr);
    if (h) {
        SendMessageW(h, WM_SETFONT, reinterpret_cast<WPARAM>(font ? font : g_ui.fontUi), FALSE);
        if (id != 0) g_ui.ctrls[id] = h;
        if (tab >= 0 && tab < 4) g_ui.tabCtrls[tab].push_back(h);
    }
    return h;
}

HWND MakeFieldLabel(int tab, int id, const wchar_t* text) {
    HWND h = MakeCtrl(tab, id, L"Static", text, SS_LEFT, g_ui.fontSmall);
    g_ui.mutedLabels.push_back(h);
    return h;
}

HWND MakeHintLabel(int tab, int id, const wchar_t* text) {
    HWND h = MakeCtrl(tab, id, L"Static", text, SS_LEFT, g_ui.fontHint);
    g_ui.dimLabels.push_back(h);
    return h;
}

HWND MakeEdit(int tab, int id, bool readOnly = false) {
    DWORD st = ES_AUTOHSCROLL | (readOnly ? ES_READONLY : 0);
    HWND h = MakeCtrl(tab, id, L"Edit", L"", st, g_ui.fontUi, WS_EX_CLIENTEDGE);
    ApplyDarkThemeToControl(h, L"DarkMode_CFD");
    return h;
}

HWND MakeOwnerBtn(int tab, int id, const wchar_t* text, BtnStyle style) {
    HWND h = MakeCtrl(tab, id, L"Button", text, BS_OWNERDRAW, g_ui.fontUi);
    g_ui.btnStyles[id] = style;
    SetWindowSubclass(h, HoverButtonSubclassProc, 1, 0);
    return h;
}

HWND MakeDarkCheck(int tab, int id, const wchar_t* text) {
    HWND h = MakeOwnerBtn(tab, id, text, BtnStyle::Check);
    g_ui.checkStates[id] = false;
    return h;
}

void LayoutAllControls(int clientW, int clientH) {
    const int topH = g_ui.S(54);
    const int botH = g_ui.S(182);
    const int sideW = g_ui.S(326);
    const int tabH = g_ui.S(42);
    const int footH = g_ui.S(56);
    const int statW = g_ui.S(252);
    const int logHeadH = g_ui.S(36);

    const int bodyH = std::max(g_ui.S(240), clientH - topH - botH);
    const int bodyY = topH;
    const int botY = topH + bodyH;

    // 右侧雷达画布
    if (g_ui.canvas) {
        MoveWindow(g_ui.canvas, sideW, bodyY, std::max(100, clientW - sideW), bodyH, TRUE);
    }

    // 底部日志区域
    const int logW = std::max(160, clientW - statW);
    if (HWND clr = Ctrl(ID_CLEAR_LOG)) {
        MoveWindow(clr, logW - g_ui.S(56), botY + g_ui.S(6), g_ui.S(46), g_ui.S(24), TRUE);
    }
    if (HWND log = Ctrl(ID_LOG)) {
        MoveWindow(log, g_ui.S(14), botY + logHeadH, logW - g_ui.S(24), botH - logHeadH - g_ui.S(10), TRUE);
    }

    // 左侧固定底栏（开始标定 / 保存配置）
    const int pad = g_ui.S(16);
    const int innerW = sideW - pad * 2;
    const int footY = bodyY + bodyH - footH;
    const int halfW = (innerW - g_ui.S(10)) / 2;
    MoveWindow(Ctrl(ID_CALIB), pad, footY + g_ui.S(12), halfW, g_ui.S(32), TRUE);
    MoveWindow(Ctrl(ID_SAVE), pad + halfW + g_ui.S(10), footY + g_ui.S(12), halfW, g_ui.S(32), TRUE);

    const int contentTop = bodyY + tabH + g_ui.S(14);
    const int lblH = g_ui.S(18);
    const int inpH = g_ui.S(28);
    const int btnH = g_ui.S(32);

    // ---- Tab 0: 设备 ----
    int y = contentTop;
    MoveWindow(Ctrl(ID_LBL_BASE + 0), pad, y, innerW, lblH, TRUE); y += g_ui.S(22);
    int iconBtnW = g_ui.S(30);
    int cbW = innerW - iconBtnW * 2 - g_ui.S(12);
    MoveWindow(Ctrl(ID_SELECT_RADAR), pad, y, cbW, g_ui.S(200), TRUE);
    MoveWindow(Ctrl(ID_ADD_RADAR), pad + cbW + g_ui.S(6), y, iconBtnW, g_ui.S(26), TRUE);
    MoveWindow(Ctrl(ID_DELETE_RADAR), pad + cbW + iconBtnW + g_ui.S(12), y, iconBtnW, g_ui.S(26), TRUE);
    y += g_ui.S(40);

    MoveWindow(Ctrl(ID_LBL_BASE + 1), pad, y, innerW, lblH, TRUE); y += g_ui.S(22);
    MoveWindow(Ctrl(ID_NAME), pad, y, innerW, inpH, TRUE); y += g_ui.S(42);

    int portW = g_ui.S(86);
    int ipW = innerW - portW - g_ui.S(10);
    MoveWindow(Ctrl(ID_LBL_BASE + 2), pad, y, ipW, lblH, TRUE);
    MoveWindow(Ctrl(ID_LBL_BASE + 3), pad + ipW + g_ui.S(10), y, portW, lblH, TRUE);
    y += g_ui.S(22);
    MoveWindow(Ctrl(ID_IP), pad, y, ipW, inpH, TRUE);
    MoveWindow(Ctrl(ID_PORT), pad + ipW + g_ui.S(10), y, portW, inpH, TRUE);
    y += g_ui.S(42);

    MoveWindow(Ctrl(ID_LBL_BASE + 4), pad, y, innerW, lblH, TRUE); y += g_ui.S(22);
    MoveWindow(Ctrl(ID_MODE), pad, y, innerW, g_ui.S(160), TRUE); y += g_ui.S(32);
    MoveWindow(Ctrl(ID_LBL_BASE + 5), pad, y, innerW, g_ui.S(20), TRUE); y += g_ui.S(32);
    MoveWindow(Ctrl(ID_APPLY_RADAR), pad, y, innerW, btnH, TRUE);

    // ---- Tab 1: 交互区域 ----
    y = contentTop;
    MoveWindow(Ctrl(ID_LBL_BASE + 10), pad, y, innerW, g_ui.S(34), TRUE); y += g_ui.S(40);
    MoveWindow(Ctrl(ID_LBL_BASE + 11), pad, y, halfW, lblH, TRUE);
    MoveWindow(Ctrl(ID_LBL_BASE + 12), pad + halfW + g_ui.S(10), y, halfW, lblH, TRUE);
    y += g_ui.S(22);
    MoveWindow(Ctrl(ID_RECT_X), pad, y, halfW, inpH, TRUE);
    MoveWindow(Ctrl(ID_RECT_Y), pad + halfW + g_ui.S(10), y, halfW, inpH, TRUE);
    y += g_ui.S(40);

    MoveWindow(Ctrl(ID_LBL_BASE + 13), pad, y, halfW, lblH, TRUE);
    MoveWindow(Ctrl(ID_LBL_BASE + 14), pad + halfW + g_ui.S(10), y, halfW, lblH, TRUE);
    y += g_ui.S(22);
    MoveWindow(Ctrl(ID_RECT_W), pad, y, halfW, inpH, TRUE);
    MoveWindow(Ctrl(ID_RECT_H), pad + halfW + g_ui.S(10), y, halfW, inpH, TRUE);
    y += g_ui.S(44);

    MoveWindow(Ctrl(ID_APPLY_RECT), pad, y, innerW, btnH, TRUE); y += g_ui.S(52);

    MoveWindow(Ctrl(ID_LBL_BASE + 15), pad, y, innerW, lblH, TRUE); y += g_ui.S(22);
    MoveWindow(Ctrl(ID_CORRECT_X), pad, y, halfW, inpH, TRUE);
    MoveWindow(Ctrl(ID_CORRECT_Y), pad + halfW + g_ui.S(10), y, halfW, inpH, TRUE);
    y += g_ui.S(36);
    MoveWindow(Ctrl(ID_LBL_BASE + 16), pad, y, innerW, g_ui.S(36), TRUE);

    // ---- Tab 2: 输出 ----
    y = contentTop;
    MoveWindow(Ctrl(ID_LBL_BASE + 20), pad, y, innerW, lblH, TRUE); y += g_ui.S(22);
    MoveWindow(Ctrl(ID_RUN_MODE), pad, y, innerW, g_ui.S(160), TRUE); y += g_ui.S(34);
    MoveWindow(Ctrl(ID_LBL_BASE + 21), pad, y, innerW, g_ui.S(22), TRUE); y += g_ui.S(42);
    MoveWindow(Ctrl(ID_AUTORUN), pad, y, innerW, g_ui.S(26), TRUE); y += g_ui.S(30);
    MoveWindow(Ctrl(ID_LBL_BASE + 22), pad + g_ui.S(22), y, innerW - g_ui.S(22), g_ui.S(36), TRUE);

    // ---- Tab 3: 视图 ----
    y = contentTop;
    MoveWindow(Ctrl(ID_LBL_BASE + 30), pad, y, innerW - g_ui.S(56), lblH, TRUE);
    MoveWindow(Ctrl(ID_ROTATE_TEXT), pad + innerW - g_ui.S(56), y, g_ui.S(56), lblH, TRUE);
    y += g_ui.S(24);
    MoveWindow(Ctrl(ID_ROTATE), pad, y, innerW, g_ui.S(28), TRUE); y += g_ui.S(42);

    MoveWindow(Ctrl(ID_LBL_BASE + 31), pad, y, innerW - g_ui.S(56), lblH, TRUE);
    MoveWindow(Ctrl(ID_SCALE_TEXT), pad + innerW - g_ui.S(56), y, g_ui.S(56), lblH, TRUE);
    y += g_ui.S(24);
    MoveWindow(Ctrl(ID_SCALE), pad, y, innerW, g_ui.S(28), TRUE); y += g_ui.S(48);

    MoveWindow(Ctrl(ID_FLIP_X), pad, y, innerW, g_ui.S(26), TRUE); y += g_ui.S(34);
    MoveWindow(Ctrl(ID_FLIP_Y), pad, y, innerW, g_ui.S(26), TRUE); y += g_ui.S(44);
    MoveWindow(Ctrl(ID_RESET_VIEW), pad, y, innerW, btnH, TRUE); y += g_ui.S(40);
    MoveWindow(Ctrl(ID_LBL_BASE + 32), pad, y, innerW, g_ui.S(36), TRUE);
}

// ==================== 自绘按钮与复选框 ====================

void DrawOwnerButton(const DRAWITEMSTRUCT* dis) {
    int id = static_cast<int>(dis->CtlID);
    auto it = g_ui.btnStyles.find(id);
    BtnStyle style = (it == g_ui.btnStyles.end()) ? BtnStyle::Ghost : it->second;

    HDC dc = dis->hDC;
    RECT rc = dis->rcItem;
    bool pressed = (dis->itemState & ODS_SELECTED) != 0;
    bool hovered = (g_ui.hoverBtn == dis->hwndItem);

    wchar_t text[128] = {};
    GetWindowTextW(dis->hwndItem, text, 128);

    if (style == BtnStyle::Check) {
        FillRect(dc, &rc, g_ui.brPanel);
        bool checked = g_ui.checkStates[id];
        int boxSz = g_ui.S(16);
        int bx = rc.left;
        int by = rc.top + (rc.bottom - rc.top - boxSz) / 2;

        HBRUSH boxBr = CreateSolidBrush(checked ? COL_ACCENT : (hovered ? COL_INPUT_HOVER : COL_INPUT));
        HPEN boxPen = CreatePen(PS_SOLID, 1, checked ? COL_ACCENT : COL_LINE);
        HGDIOBJ ob = SelectObject(dc, boxBr);
        HGDIOBJ op = SelectObject(dc, boxPen);
        RoundRect(dc, bx, by, bx + boxSz, by + boxSz, g_ui.S(4), g_ui.S(4));
        SelectObject(dc, ob);
        SelectObject(dc, op);
        DeleteObject(boxBr);
        DeleteObject(boxPen);

        if (checked) {
            HPEN chkPen = CreatePen(PS_SOLID, std::max(1, g_ui.S(2)), RGB(255, 255, 255));
            HGDIOBJ ocp = SelectObject(dc, chkPen);
            MoveToEx(dc, bx + g_ui.S(3), by + g_ui.S(8), nullptr);
            LineTo(dc, bx + g_ui.S(7), by + g_ui.S(12));
            LineTo(dc, bx + g_ui.S(13), by + g_ui.S(4));
            SelectObject(dc, ocp);
            DeleteObject(chkPen);
        }

        SetBkMode(dc, TRANSPARENT);
        SetTextColor(dc, COL_TEXT);
        HGDIOBJ of = SelectObject(dc, g_ui.fontUi);
        RECT tr{bx + boxSz + g_ui.S(8), rc.top, rc.right, rc.bottom};
        DrawTextW(dc, text, -1, &tr, DT_LEFT | DT_VCENTER | DT_SINGLELINE);
        SelectObject(dc, of);
        return;
    }

    if (style == BtnStyle::Link) {
        FillRect(dc, &rc, g_ui.brLog);
        SetBkMode(dc, TRANSPARENT);
        SetTextColor(dc, hovered ? COL_TEXT : COL_MUTED);
        HGDIOBJ of = SelectObject(dc, g_ui.fontSmall);
        DrawTextW(dc, text, -1, &rc, DT_CENTER | DT_VCENTER | DT_SINGLELINE);
        SelectObject(dc, of);
        return;
    }

    // Accent / Ghost / Icon 按钮
    HBRUSH parentBr = (id == ID_CALIB || id == ID_SAVE) ? CreateSolidBrush(COL_FOOTER) : g_ui.brPanel;
    FillRect(dc, &rc, parentBr);
    if (parentBr != g_ui.brPanel) DeleteObject(parentBr);

    COLORREF fillCol = COL_INPUT;
    COLORREF borderCol = COL_LINE;
    COLORREF textCol = COL_TEXT;

    if (style == BtnStyle::Accent) {
        fillCol = pressed ? COL_ACCENT_PRS : (hovered ? COL_ACCENT_HOV : COL_ACCENT);
        borderCol = fillCol;
        textCol = RGB(255, 255, 255);
    } else {
        fillCol = pressed ? COL_CARD : (hovered ? COL_INPUT_HOVER : COL_INPUT);
        borderCol = hovered ? COL_ACCENT : COL_LINE;
        textCol = COL_TEXT;
    }

    HBRUSH br = CreateSolidBrush(fillCol);
    HPEN pen = CreatePen(PS_SOLID, 1, borderCol);
    HGDIOBJ ob = SelectObject(dc, br);
    HGDIOBJ op = SelectObject(dc, pen);
    int radius = g_ui.S(6);
    RoundRect(dc, rc.left, rc.top, rc.right, rc.bottom, radius, radius);
    SelectObject(dc, ob);
    SelectObject(dc, op);
    DeleteObject(br);
    DeleteObject(pen);

    SetBkMode(dc, TRANSPARENT);
    SetTextColor(dc, textCol);
    HGDIOBJ of = SelectObject(dc, style == BtnStyle::Icon ? g_ui.fontBold : g_ui.fontUi);
    DrawTextW(dc, text, -1, &rc, DT_CENTER | DT_VCENTER | DT_SINGLELINE);
    SelectObject(dc, of);
}

// ==================== 2D 点云画布（双缓冲 GDI） ====================

void PaintCanvas(HWND hwnd) {
    PAINTSTRUCT ps;
    HDC dc = BeginPaint(hwnd, &ps);
    RECT rc{};
    GetClientRect(hwnd, &rc);
    int w = rc.right;
    int h = rc.bottom;
    if (w <= 0 || h <= 0) { EndPaint(hwnd, &ps); return; }

    HDC mem = CreateCompatibleDC(dc);
    HBITMAP bmp = CreateCompatibleBitmap(dc, w, h);
    HGDIOBJ oldBmp = SelectObject(mem, bmp);

    // 1) 背景
    HBRUSH bgBr = CreateSolidBrush(COL_CANVAS_BG);
    FillRect(mem, &rc, bgBr);
    DeleteObject(bgBr);

    int cx = w / 2;
    int cy = h / 2;
    int maxR = std::max(1, std::max(w, h) / 2);

    // 2) 距离同心圆（4 圈）
    HPEN ringPen = CreatePen(PS_SOLID, 1, COL_RING);
    HGDIOBJ oldPen = SelectObject(mem, ringPen);
    HGDIOBJ oldBr = SelectObject(mem, GetStockObject(NULL_BRUSH));
    for (int i = 1; i <= 4; ++i) {
        int r = maxR * i / 5;
        Ellipse(mem, cx - r, cy - r, cx + r, cy + r);
    }
    SelectObject(mem, oldPen);
    DeleteObject(ringPen);

    // 3) 十字坐标轴
    HPEN axisPen = CreatePen(PS_SOLID, 1, COL_AXIS);
    oldPen = SelectObject(mem, axisPen);
    MoveToEx(mem, 0, cy, nullptr); LineTo(mem, w, cy);
    MoveToEx(mem, cx, 0, nullptr); LineTo(mem, cx, h);
    SelectObject(mem, oldPen);
    DeleteObject(axisPen);

    // 4) 点云与标定点
    ViewSnapshot snap;
    if (g_ui.engine) {
        snap = g_ui.engine->viewSnapshot(g_ui.engine->selected, CurrentCanvasScale(), w, h);
    }
    g_ui.lastPointCount = snap.rawPointCount;

    if (!snap.screenPoints.empty()) {
        HBRUSH ptBr = CreateSolidBrush(COL_POINT_RED);
        HPEN ptPen = CreatePen(PS_SOLID, 1, COL_POINT_RED);
        HGDIOBJ ob = SelectObject(mem, ptBr);
        HGDIOBJ op = SelectObject(mem, ptPen);
        int pr = std::max(2, g_ui.S(2));
        for (const PointF& p : snap.screenPoints) {
            int px = static_cast<int>(std::lround(p.x));
            int py = static_cast<int>(std::lround(p.y));
            if (px < -pr || px > w + pr || py < -pr || py > h + pr) continue;
            Ellipse(mem, px - pr, py - pr, px + pr + 1, py + pr + 1);
        }
        SelectObject(mem, ob);
        SelectObject(mem, op);
        DeleteObject(ptBr);
        DeleteObject(ptPen);
    }

    // 正在采集的四点标定标记
    if (!snap.calibScreenPoints.empty()) {
        HPEN cpPen = CreatePen(PS_SOLID, 2, COL_SUCCESS);
        HGDIOBJ op = SelectObject(mem, cpPen);
        SelectObject(mem, GetStockObject(NULL_BRUSH));
        SetBkMode(mem, TRANSPARENT);
        SetTextColor(mem, COL_SUCCESS);
        HGDIOBJ of = SelectObject(mem, g_ui.fontMonoSmall);
        for (size_t i = 0; i < snap.calibScreenPoints.size(); ++i) {
            int px = static_cast<int>(std::lround(snap.calibScreenPoints[i].x));
            int py = static_cast<int>(std::lround(snap.calibScreenPoints[i].y));
            int cr = g_ui.S(7);
            Ellipse(mem, px - cr, py - cr, px + cr, py + cr);
            MoveToEx(mem, px - cr - 3, py, nullptr); LineTo(mem, px + cr + 3, py);
            MoveToEx(mem, px, py - cr - 3, nullptr); LineTo(mem, px, py + cr + 3);
            std::wstring num = std::to_wstring(i + 1);
            TextOutW(mem, px + cr + 4, py - cr - 2, num.c_str(), static_cast<int>(num.size()));
        }
        SelectObject(mem, of);
        SelectObject(mem, op);
        DeleteObject(cpPen);
    }

    // 5) 原点圆环
    HPEN orgPen = CreatePen(PS_SOLID, 1, COL_MUTED);
    oldPen = SelectObject(mem, orgPen);
    SelectObject(mem, GetStockObject(NULL_BRUSH));
    int orR = g_ui.S(5);
    Ellipse(mem, cx - orR, cy - orR, cx + orR, cy + orR);
    SelectObject(mem, oldPen);
    SelectObject(mem, oldBr);
    DeleteObject(orgPen);

    // 6) 叠加提示卡片
    SetBkMode(mem, TRANSPARENT);
    auto drawCard = [&](int x, int y, int cw, int ch, int rad) {
        HBRUSH cbr = CreateSolidBrush(RGB(0x0E, 0x13, 0x1B));
        HPEN cpen = CreatePen(PS_SOLID, 1, COL_LINE_SOFT);
        HGDIOBJ ob = SelectObject(mem, cbr);
        HGDIOBJ op = SelectObject(mem, cpen);
        RoundRect(mem, x, y, x + cw, y + ch, rad, rad);
        SelectObject(mem, ob);
        SelectObject(mem, op);
        DeleteObject(cbr);
        DeleteObject(cpen);
    };

    // 左上角标题卡
    int m = g_ui.S(18);
    drawCard(m, m, g_ui.S(156), g_ui.S(48), g_ui.S(8));
    HGDIOBJ of = SelectObject(mem, g_ui.fontBold);
    SetTextColor(mem, COL_TEXT);
    RECT r1{m + g_ui.S(12), m + g_ui.S(7), m + g_ui.S(150), m + g_ui.S(26)};
    DrawTextW(mem, L"2D 扫描视图", -1, &r1, DT_LEFT | DT_SINGLELINE);
    SelectObject(mem, g_ui.fontHint);
    SetTextColor(mem, COL_DIM);
    RECT r2{m + g_ui.S(12), m + g_ui.S(26), m + g_ui.S(150), m + g_ui.S(44)};
    DrawTextW(mem, L"俯视 · 传感器坐标系", -1, &r2, DT_LEFT | DT_SINGLELINE);

    // 右上角实时状态胶囊
    bool active = g_ui.engine ? g_ui.engine->isActivated() : true;
    int pillW = g_ui.S(68);
    int pillH = g_ui.S(26);
    int pillX = w - m - pillW;
    drawCard(pillX, m, pillW, pillH, g_ui.S(12));
    HBRUSH dotBr = CreateSolidBrush(active ? COL_SUCCESS : COL_DANGER);
    HGDIOBJ obDot = SelectObject(mem, dotBr);
    HPEN dotPen = CreatePen(PS_SOLID, 1, active ? COL_SUCCESS : COL_DANGER);
    HGDIOBJ opDot = SelectObject(mem, dotPen);
    int dr = g_ui.S(3);
    int dcx = pillX + g_ui.S(14);
    int dcy = m + pillH / 2;
    Ellipse(mem, dcx - dr, dcy - dr, dcx + dr + 1, dcy + dr + 1);
    SelectObject(mem, obDot);
    SelectObject(mem, opDot);
    DeleteObject(dotBr);
    DeleteObject(dotPen);

    SelectObject(mem, g_ui.fontHint);
    SetTextColor(mem, COL_MUTED);
    RECT prc{pillX + g_ui.S(24), m, pillX + pillW - g_ui.S(6), m + pillH};
    DrawTextW(mem, active ? L"实时" : L"暂停", -1, &prc, DT_LEFT | DT_VCENTER | DT_SINGLELINE);

    // 无数据时居中空状态提示
    if (snap.rawPointCount == 0) {
        SelectObject(mem, g_ui.fontUi);
        SetTextColor(mem, COL_DIM);
        RECT e1{0, cy - g_ui.S(24), w, cy - g_ui.S(2)};
        DrawTextW(mem, L"等待雷达数据", -1, &e1, DT_CENTER | DT_SINGLELINE);
        SelectObject(mem, g_ui.fontHint);
        SetTextColor(mem, RGB(0x3E, 0x47, 0x56));
        RECT e2{0, cy + g_ui.S(2), w, cy + g_ui.S(24)};
        DrawTextW(mem, L"连接设备后，点云将在此实时刷新", -1, &e2, DT_CENTER | DT_SINGLELINE);
    }

    // 左下角图例
    int legY = h - g_ui.S(46);
    HBRUSH rBr = CreateSolidBrush(COL_POINT_RED);
    HPEN rPen = CreatePen(PS_SOLID, 1, COL_POINT_RED);
    SelectObject(mem, rBr);
    SelectObject(mem, rPen);
    Ellipse(mem, m, legY + g_ui.S(5), m + g_ui.S(6), legY + g_ui.S(11));
    DeleteObject(rBr);
    DeleteObject(rPen);

    SelectObject(mem, g_ui.fontHint);
    SetTextColor(mem, COL_MUTED);
    RECT l1{m + g_ui.S(11), legY, m + g_ui.S(60), legY + g_ui.S(16)};
    DrawTextW(mem, L"雷达点", -1, &l1, DT_LEFT | DT_SINGLELINE);

    HPEN oPen = CreatePen(PS_SOLID, 1, COL_MUTED);
    SelectObject(mem, oPen);
    SelectObject(mem, GetStockObject(NULL_BRUSH));
    Ellipse(mem, m + g_ui.S(66), legY + g_ui.S(5), m + g_ui.S(72), legY + g_ui.S(11));
    DeleteObject(oPen);
    RECT l2{m + g_ui.S(77), legY, m + g_ui.S(120), legY + g_ui.S(16)};
    DrawTextW(mem, L"原点", -1, &l2, DT_LEFT | DT_SINGLELINE);

    SetTextColor(mem, COL_DIM);
    RECT l3{m, legY + g_ui.S(20), w - m, legY + g_ui.S(38)};
    DrawTextW(mem, L"滚轮缩放 · 拖动读取坐标 · 右键采集标定点", -1, &l3, DT_LEFT | DT_SINGLELINE);

    SelectObject(mem, of);

    BitBlt(dc, 0, 0, w, h, mem, 0, 0, SRCCOPY);
    SelectObject(mem, oldBmp);
    DeleteObject(bmp);
    DeleteDC(mem);
    EndPaint(hwnd, &ps);
}

LRESULT CALLBACK CanvasProc(HWND hwnd, UINT msg, WPARAM wp, LPARAM lp) {
    switch (msg) {
    case WM_PAINT:
        PaintCanvas(hwnd);
        return 0;
    case WM_ERASEBKGND:
        return 1;
    case WM_LBUTTONDOWN: {
        g_ui.draggingCanvas = true;
        SetCapture(hwnd);
        int x = GET_X_LPARAM(lp);
        int y = GET_Y_LPARAM(lp);
        SetCtrlText(ID_CORRECT_X, std::to_wstring(x));
        SetCtrlText(ID_CORRECT_Y, std::to_wstring(y));
        return 0;
    }
    case WM_MOUSEMOVE:
        if (g_ui.draggingCanvas) {
            int x = GET_X_LPARAM(lp);
            int y = GET_Y_LPARAM(lp);
            SetCtrlText(ID_CORRECT_X, std::to_wstring(x));
            SetCtrlText(ID_CORRECT_Y, std::to_wstring(y));
        }
        return 0;
    case WM_LBUTTONUP:
        if (g_ui.draggingCanvas) {
            g_ui.draggingCanvas = false;
            ReleaseCapture();
        }
        return 0;
    case WM_CAPTURECHANGED:
        g_ui.draggingCanvas = false;
        return 0;
    case WM_MOUSEWHEEL: {
        int delta = GET_WHEEL_DELTA_WPARAM(wp);
        HWND sb = Ctrl(ID_SCALE);
        if (sb) {
            int v = static_cast<int>(SendMessageW(sb, TBM_GETPOS, 0, 0)) + (delta > 0 ? 2 : -2);
            v = std::max(1, std::min(100, v));
            SendMessageW(sb, TBM_SETPOS, TRUE, v);
            SetCtrlText(ID_SCALE_TEXT, std::to_wstring(v));
            InvalidateRect(hwnd, nullptr, FALSE);
        }
        return 0;
    }
    case WM_RBUTTONDOWN:
        if (g_ui.engine) {
            RECT rc{};
            GetClientRect(hwnd, &rc);
            int x = GET_X_LPARAM(lp);
            int y = GET_Y_LPARAM(lp);
            SetCtrlText(ID_CORRECT_X, std::to_wstring(x));
            SetCtrlText(ID_CORRECT_Y, std::to_wstring(y));
            g_ui.engine->collectCalibrationFromCanvas(
                g_ui.engine->selected, x, y, rc.right, rc.bottom, CurrentCanvasScale());
            InvalidateRect(hwnd, nullptr, FALSE);
        }
        return 0;
    default:
        break;
    }
    return DefWindowProcW(hwnd, msg, wp, lp);
}

// ==================== 主窗口背景/顶栏/Tab栏/统计区绘制 ====================

void PaintMainChrome(HWND hwnd) {
    PAINTSTRUCT ps;
    HDC dc = BeginPaint(hwnd, &ps);
    RECT rc{};
    GetClientRect(hwnd, &rc);
    int W = rc.right;
    int H = rc.bottom;

    const int topH = g_ui.S(54);
    const int botH = g_ui.S(182);
    const int sideW = g_ui.S(326);
    const int tabH = g_ui.S(42);
    const int footH = g_ui.S(56);
    const int statW = g_ui.S(252);
    const int logHeadH = g_ui.S(36);
    const int bodyH = std::max(g_ui.S(240), H - topH - botH);
    const int botY = topH + bodyH;
    const int footY = topH + bodyH - footH;
    const int logW = std::max(160, W - statW);

    auto fillSolid = [&](int x, int y, int w, int h, COLORREF col) {
        RECT r{x, y, x + w, y + h};
        HBRUSH b = CreateSolidBrush(col);
        FillRect(dc, &r, b);
        DeleteObject(b);
    };
    auto drawLine = [&](int x1, int y1, int x2, int y2, COLORREF col) {
        HPEN p = CreatePen(PS_SOLID, 1, col);
        HGDIOBJ op = SelectObject(dc, p);
        MoveToEx(dc, x1, y1, nullptr);
        LineTo(dc, x2, y2);
        SelectObject(dc, op);
        DeleteObject(p);
    };

    // 区域背景
    fillSolid(0, 0, W, topH, COL_TOPBAR);
    fillSolid(0, topH, sideW, bodyH - footH, COL_PANEL);
    fillSolid(0, footY, sideW, footH, COL_FOOTER);
    fillSolid(0, botY, logW, botH, COL_LOG_BG);
    fillSolid(logW, botY, statW, botH, COL_PANEL);

    // 分隔线
    drawLine(0, topH - 1, W, topH - 1, COL_LINE_SOFT);
    drawLine(sideW - 1, topH, sideW - 1, botY, COL_LINE_SOFT);
    drawLine(0, topH + tabH - 1, sideW - 1, topH + tabH - 1, COL_LINE_SOFT);
    drawLine(0, footY, sideW - 1, footY, COL_LINE_SOFT);
    drawLine(0, botY, W, botY, COL_LINE_SOFT);
    drawLine(logW, botY, logW, H, COL_LINE);

    // Tab 内部分隔线（对应 WPF 里的 1px Border）
    const int pad = g_ui.S(16);
    if (g_ui.activeTab == 1) {
        int dy = topH + tabH + g_ui.S(254);
        drawLine(pad, dy, sideW - pad, dy, COL_LINE_SOFT);
    } else if (g_ui.activeTab == 2) {
        int dy = topH + tabH + g_ui.S(102);
        drawLine(pad, dy, sideW - pad, dy, COL_LINE_SOFT);
    } else if (g_ui.activeTab == 3) {
        int dy = topH + tabH + g_ui.S(144);
        drawLine(pad, dy, sideW - pad, dy, COL_LINE_SOFT);
    }

    SetBkMode(dc, TRANSPARENT);

    // ---- 顶栏内容 ----
    int logoSz = g_ui.S(26);
    int logoY = (topH - logoSz) / 2;
    {
        HBRUSH ab = CreateSolidBrush(COL_ACCENT);
        HPEN ap = CreatePen(PS_SOLID, 1, COL_ACCENT);
        HGDIOBJ ob = SelectObject(dc, ab);
        HGDIOBJ op = SelectObject(dc, ap);
        RoundRect(dc, pad, logoY, pad + logoSz, logoY + logoSz, g_ui.S(7), g_ui.S(7));
        SelectObject(dc, ob);
        SelectObject(dc, op);
        DeleteObject(ab);
        DeleteObject(ap);

        HGDIOBJ of = SelectObject(dc, g_ui.fontTitle);
        SetTextColor(dc, RGB(255, 255, 255));
        RECT lr{pad, logoY, pad + logoSz, logoY + logoSz};
        DrawTextW(dc, L"R", -1, &lr, DT_CENTER | DT_VCENTER | DT_SINGLELINE);

        SetTextColor(dc, COL_TEXT);
        RECT tr{pad + logoSz + g_ui.S(10), 0, pad + logoSz + g_ui.S(130), topH};
        DrawTextW(dc, L"Radar Studio", -1, &tr, DT_LEFT | DT_VCENTER | DT_SINGLELINE);

        // 版本胶囊
        int vx = pad + logoSz + g_ui.S(118);
        int vw = g_ui.S(52);
        int vh = g_ui.S(22);
        int vy = (topH - vh) / 2;
        HBRUSH cb = CreateSolidBrush(COL_CARD);
        HPEN cp = CreatePen(PS_SOLID, 1, COL_LINE);
        ob = SelectObject(dc, cb);
        op = SelectObject(dc, cp);
        RoundRect(dc, vx, vy, vx + vw, vy + vh, g_ui.S(4), g_ui.S(4));
        SelectObject(dc, ob);
        SelectObject(dc, op);
        DeleteObject(cb);
        DeleteObject(cp);

        SelectObject(dc, g_ui.fontMonoSmall);
        SetTextColor(dc, COL_MUTED);
        RECT vr{vx, vy, vx + vw, vy + vh};
        DrawTextW(dc, L"v0.0.1", -1, &vr, DT_CENTER | DT_VCENTER | DT_SINGLELINE);

        // 居中当前设备
        SelectObject(dc, g_ui.fontSmall);
        SetTextColor(dc, COL_DIM);
        std::wstring devFull = L"当前设备  ";
        RECT cr1{W / 2 - g_ui.S(160), 0, W / 2 - g_ui.S(10), topH};
        DrawTextW(dc, devFull.c_str(), -1, &cr1, DT_RIGHT | DT_VCENTER | DT_SINGLELINE);
        SelectObject(dc, g_ui.fontMono);
        SetTextColor(dc, COL_MUTED);
        RECT cr2{W / 2 - g_ui.S(8), 0, W / 2 + g_ui.S(210), topH};
        DrawTextW(dc, g_ui.deviceText.c_str(), -1, &cr2, DT_LEFT | DT_VCENTER | DT_SINGLELINE);

        // 右侧快捷键提示与连接状态胶囊
        SelectObject(dc, g_ui.fontHint);
        SetTextColor(dc, COL_DIM);
        RECT hr{W - g_ui.S(136), 0, W - pad, topH};
        DrawTextW(dc, L"Ctrl + Alt + R 启停", -1, &hr, DT_RIGHT | DT_VCENTER | DT_SINGLELINE);

        int spW = g_ui.S(86);
        int spH = g_ui.S(26);
        int spX = W - g_ui.S(142) - spW;
        int spY = (topH - spH) / 2;
        HBRUSH sb = CreateSolidBrush(COL_CARD);
        HPEN sp = CreatePen(PS_SOLID, 1, COL_LINE);
        ob = SelectObject(dc, sb);
        op = SelectObject(dc, sp);
        RoundRect(dc, spX, spY, spX + spW, spY + spH, g_ui.S(12), g_ui.S(12));
        SelectObject(dc, ob);
        SelectObject(dc, op);
        DeleteObject(sb);
        DeleteObject(sp);

        COLORREF dotCol = g_ui.statusOnline ? COL_SUCCESS : COL_DANGER;
        HBRUSH db = CreateSolidBrush(dotCol);
        HPEN dp = CreatePen(PS_SOLID, 1, dotCol);
        ob = SelectObject(dc, db);
        op = SelectObject(dc, dp);
        int dsz = g_ui.S(7);
        int dx = spX + g_ui.S(12);
        int dy = spY + (spH - dsz) / 2;
        Ellipse(dc, dx, dy, dx + dsz, dy + dsz);
        SelectObject(dc, ob);
        SelectObject(dc, op);
        DeleteObject(db);
        DeleteObject(dp);

        SelectObject(dc, g_ui.fontSmall);
        SetTextColor(dc, COL_MUTED);
        RECT sr{dx + dsz + g_ui.S(7), spY, spX + spW - g_ui.S(6), spY + spH};
        DrawTextW(dc, g_ui.statusText.c_str(), -1, &sr, DT_LEFT | DT_VCENTER | DT_SINGLELINE);

        SelectObject(dc, of);
    }

    // ---- 左侧 4 个自定义暗色分页标签 ----
    {
        static const wchar_t* kTabNames[4] = {L"设备", L"交互区域", L"输出", L"视图"};
        int tw = (sideW - 1) / 4;
        HGDIOBJ of = SelectObject(dc, g_ui.fontUi);
        for (int i = 0; i < 4; ++i) {
            int tx = i * tw;
            int wCell = (i == 3) ? (sideW - 1 - tx) : tw;
            bool sel = (i == g_ui.activeTab);
            bool hov = (i == g_ui.hoverTab && !sel);
            if (hov) fillSolid(tx, topH, wCell, tabH - 1, COL_CARD);

            SetTextColor(dc, sel ? COL_TEXT : (hov ? COL_TEXT : COL_MUTED));
            SelectObject(dc, sel ? g_ui.fontBold : g_ui.fontUi);
            RECT tr{tx, topH, tx + wCell, topH + tabH - g_ui.S(2)};
            DrawTextW(dc, kTabNames[i], -1, &tr, DT_CENTER | DT_VCENTER | DT_SINGLELINE);

            if (sel) {
                fillSolid(tx + g_ui.S(12), topH + tabH - g_ui.S(3), wCell - g_ui.S(24), g_ui.S(2), COL_ACCENT);
            }
        }
        SelectObject(dc, of);
    }

    // ---- 底部日志标题 ----
    {
        HGDIOBJ of = SelectObject(dc, g_ui.fontSmall);
        SetTextColor(dc, COL_MUTED);
        RECT lr{g_ui.S(14), botY, g_ui.S(120), botY + logHeadH};
        DrawTextW(dc, L"运行日志", -1, &lr, DT_LEFT | DT_VCENTER | DT_SINGLELINE);
        SelectObject(dc, of);
    }

    // ---- 右下角遥测状态卡 ----
    {
        static const wchar_t* kModeNames[3] = {L"广播输出", L"触摸转发", L"仅调试显示"};
        int modeIdx = 1;
        int bcastPort = 8088;
        if (g_ui.engine) {
            modeIdx = std::max(0, std::min(2, g_ui.engine->config.mode - 1));
            bcastPort = g_ui.engine->config.port;
        }

        const std::pair<std::wstring, std::wstring> rows[4] = {
            {L"数据点数", std::to_wstring(g_ui.lastPointCount)},
            {L"渲染帧率", std::to_wstring(g_ui.currentFps) + L" FPS"},
            {L"广播端口", std::to_wstring(bcastPort)},
            {L"运行模式", kModeNames[modeIdx]},
        };

        int sx = logW + pad;
        int sw = statW - pad * 2;
        int sy = botY + g_ui.S(14);
        HGDIOBJ of = SelectObject(dc, g_ui.fontSmall);

        for (int i = 0; i < 4; ++i) {
            SelectObject(dc, g_ui.fontSmall);
            SetTextColor(dc, COL_MUTED);
            RECT lr{sx, sy, sx + sw / 2, sy + g_ui.S(20)};
            DrawTextW(dc, rows[i].first.c_str(), -1, &lr, DT_LEFT | DT_VCENTER | DT_SINGLELINE);

            SelectObject(dc, i == 3 ? g_ui.fontSmall : g_ui.fontMono);
            SetTextColor(dc, COL_TEXT);
            RECT vr{sx + sw / 2 - g_ui.S(20), sy, sx + sw, sy + g_ui.S(20)};
            DrawTextW(dc, rows[i].second.c_str(), -1, &vr, DT_RIGHT | DT_VCENTER | DT_SINGLELINE);
            sy += g_ui.S(26);
        }

        int sepY = H - g_ui.S(52);
        drawLine(sx, sepY, sx + sw, sepY, COL_LINE_SOFT);

        SelectObject(dc, g_ui.fontMonoSmall);
        SetTextColor(dc, COL_DIM);
        RECT f1{sx, sepY + g_ui.S(8), sx + sw, sepY + g_ui.S(24)};
        DrawTextW(dc, L"Radar Studio v0.0.1", -1, &f1, DT_LEFT | DT_SINGLELINE);

        SelectObject(dc, g_ui.fontHint);
        RECT f2{sx, sepY + g_ui.S(25), sx + sw, sepY + g_ui.S(42)};
        DrawTextW(dc, L"激光雷达空间互动引擎", -1, &f2, DT_LEFT | DT_SINGLELINE);

        SelectObject(dc, of);
    }

    EndPaint(hwnd, &ps);
}

// ==================== 命令处理 ====================

void HandleCommand(WORD id, WORD code) {
    if (!g_ui.engine) return;

    if (id == ID_SELECT_RADAR && code == CBN_SELCHANGE) {
        int sel = static_cast<int>(SendMessageW(Ctrl(ID_SELECT_RADAR), CB_GETCURSEL, 0, 0));
        g_ui.engine->selected = sel;
        RefreshFormFields();
        InvalidateRect(g_ui.canvas, nullptr, FALSE);
        return;
    }

    if (id == ID_RUN_MODE && code == CBN_SELCHANGE) {
        int sel = static_cast<int>(SendMessageW(Ctrl(ID_RUN_MODE), CB_GETCURSEL, 0, 0));
        g_ui.engine->setRunMode(sel + 1);
        InvalidateStatsPanel();
        return;
    }

    if (code != BN_CLICKED) return;

    switch (id) {
    case ID_ADD_RADAR:
        g_ui.engine->addRadar();
        RefreshRadarCombo();
        RefreshFormFields();
        break;

    case ID_DELETE_RADAR:
        if (g_ui.engine->selected < 0) {
            MessageBoxW(g_ui.main, L"请选择需要删除的雷达!", L"提示", MB_OK | MB_ICONINFORMATION);
            break;
        }
        g_ui.engine->deleteRadar(g_ui.engine->selected);
        RefreshRadarCombo();
        RefreshFormFields();
        InvalidateRect(g_ui.canvas, nullptr, FALSE);
        break;

    case ID_APPLY_RADAR: {
        if (g_ui.engine->selected < 0) {
            MessageBoxW(g_ui.main, L"未选择雷达!", L"提示", MB_OK | MB_ICONINFORMATION);
            break;
        }
        std::string ip = Trim(ToUtf8(GetCtrlText(ID_IP)));
        std::string portStr = Trim(ToUtf8(GetCtrlText(ID_PORT)));
        if (!IsValidIp(ip)) {
            MessageBoxW(g_ui.main, L"IP地址错误!", L"错误", MB_OK | MB_ICONERROR);
            break;
        }
        int port = 0;
        if (!TryParseInt(portStr, port) || port <= 0 || port > 65535) {
            MessageBoxW(g_ui.main, L"端口错误!", L"错误", MB_OK | MB_ICONERROR);
            break;
        }
        if (g_ui.engine->hasDuplicateEndpoint(g_ui.engine->selected, ip, portStr)) {
            std::wstring msg = L"IP地址重复: \n" + ToWide(ip);
            MessageBoxW(g_ui.main, msg.c_str(), L"错误", MB_OK | MB_ICONERROR);
            break;
        }
        int mode = static_cast<int>(SendMessageW(Ctrl(ID_MODE), CB_GETCURSEL, 0, 0)) + 1;
        int angle = static_cast<int>(SendMessageW(Ctrl(ID_ROTATE), TBM_GETPOS, 0, 0));
        bool fx = g_ui.checkStates[ID_FLIP_X];
        bool fy = g_ui.checkStates[ID_FLIP_Y];
        g_ui.engine->applyRadar(g_ui.engine->selected, ToUtf8(GetCtrlText(ID_NAME)),
                                ip, portStr, mode, angle, fx, fy);
        RefreshRadarCombo();
        RefreshFormFields();
        break;
    }

    case ID_APPLY_RECT: {
        if (g_ui.engine->selected < 0) {
            MessageBoxW(g_ui.main, L"请先增加雷达!", L"提示", MB_OK | MB_ICONINFORMATION);
            break;
        }
        Rect r;
        if (!TryParseInt(ToUtf8(GetCtrlText(ID_RECT_X)), r.x) ||
            !TryParseInt(ToUtf8(GetCtrlText(ID_RECT_Y)), r.y) ||
            !TryParseInt(ToUtf8(GetCtrlText(ID_RECT_W)), r.w) ||
            !TryParseInt(ToUtf8(GetCtrlText(ID_RECT_H)), r.h)) {
            MessageBoxW(g_ui.main, L"交互区域参数错误!", L"错误", MB_OK | MB_ICONERROR);
            break;
        }
        if (r.w <= 0 || r.h <= 0) {
            MessageBoxW(g_ui.main, L"交互区域 宽 需大于0!", L"错误", MB_OK | MB_ICONERROR);
            break;
        }
        g_ui.engine->applyRect(g_ui.engine->selected, r);
        break;
    }

    case ID_AUTORUN: {
        bool next = !g_ui.checkStates[ID_AUTORUN];
        if (SetAutoStart(L"雷达引擎", next)) {
            g_ui.checkStates[ID_AUTORUN] = next;
            InvalidateRect(Ctrl(ID_AUTORUN), nullptr, FALSE);
            AppendLogLine(next ? L"已开启开机自动启动" : L"已关闭开机自动启动");
        } else {
            AppendLogLine(L"写入开机启动项失败");
        }
        break;
    }

    case ID_FLIP_X: {
        bool next = !g_ui.checkStates[ID_FLIP_X];
        g_ui.checkStates[ID_FLIP_X] = next;
        InvalidateRect(Ctrl(ID_FLIP_X), nullptr, FALSE);
        g_ui.engine->setRadarFlipX(g_ui.engine->selected, next);
        break;
    }

    case ID_FLIP_Y: {
        bool next = !g_ui.checkStates[ID_FLIP_Y];
        g_ui.checkStates[ID_FLIP_Y] = next;
        InvalidateRect(Ctrl(ID_FLIP_Y), nullptr, FALSE);
        g_ui.engine->setRadarFlipY(g_ui.engine->selected, next);
        break;
    }

    case ID_RESET_VIEW:
        SendMessageW(Ctrl(ID_SCALE), TBM_SETPOS, TRUE, 50);
        SetCtrlText(ID_SCALE_TEXT, L"50");
        g_ui.engine->resetViewOrigin(g_ui.engine->selected);
        InvalidateRect(g_ui.canvas, nullptr, FALSE);
        break;

    case ID_CALIB:
        OpenCalibrationOverlay();
        break;

    case ID_SAVE:
        g_ui.engine->save();
        break;

    case ID_CLEAR_LOG:
        SetCtrlText(ID_LOG, L"");
        break;

    default:
        break;
    }
}

// ==================== 主窗口过程 ====================

LRESULT CALLBACK MainProc(HWND hwnd, UINT msg, WPARAM wp, LPARAM lp) {
    switch (msg) {
    case WM_CREATE: {
        g_ui.main = hwnd;
        g_ui.dpi = GetDpiForWindow(hwnd);
        if (g_ui.dpi == 0) g_ui.dpi = 96;

        ApplyDarkTitleBar(hwnd);
        InitResources();

        g_ui.iconBig = reinterpret_cast<HICON>(LoadImageW(g_ui.hInst, MAKEINTRESOURCEW(1),
                                                          IMAGE_ICON, 32, 32, LR_DEFAULTCOLOR));
        g_ui.iconSmall = reinterpret_cast<HICON>(LoadImageW(g_ui.hInst, MAKEINTRESOURCEW(1),
                                                            IMAGE_ICON, 16, 16, LR_DEFAULTCOLOR));
        if (g_ui.iconBig) SendMessageW(hwnd, WM_SETICON, ICON_BIG, reinterpret_cast<LPARAM>(g_ui.iconBig));
        if (g_ui.iconSmall) SendMessageW(hwnd, WM_SETICON, ICON_SMALL, reinterpret_cast<LPARAM>(g_ui.iconSmall));

        // 2D 雷达画布
        g_ui.canvas = CreateWindowExW(0, L"RadarCanvas", nullptr, WS_CHILD | WS_VISIBLE,
                                      0, 0, 100, 100, hwnd, nullptr, g_ui.hInst, nullptr);

        // ---- Tab 0: 设备 ----
        MakeFieldLabel(0, ID_LBL_BASE + 0, L"当前雷达");
        HWND cbRadar = MakeCtrl(0, ID_SELECT_RADAR, L"ComboBox", nullptr, CBS_DROPDOWNLIST | WS_VSCROLL);
        ApplyDarkThemeToControl(cbRadar, L"DarkMode_CFD");
        MakeOwnerBtn(0, ID_ADD_RADAR, L"＋", BtnStyle::Icon);
        MakeOwnerBtn(0, ID_DELETE_RADAR, L"－", BtnStyle::Icon);

        MakeFieldLabel(0, ID_LBL_BASE + 1, L"名称");
        MakeEdit(0, ID_NAME);

        MakeFieldLabel(0, ID_LBL_BASE + 2, L"IP 地址");
        MakeFieldLabel(0, ID_LBL_BASE + 3, L"端口");
        HWND edIp = MakeEdit(0, ID_IP);
        HWND edPort = MakeEdit(0, ID_PORT);
        SetWindowSubclass(edIp, IpEditSubclassProc, 1, 0);
        SetWindowSubclass(edPort, PortEditSubclassProc, 1, 0);

        MakeFieldLabel(0, ID_LBL_BASE + 4, L"数据协议");
        HWND cbMode = MakeCtrl(0, ID_MODE, L"ComboBox", nullptr, CBS_DROPDOWNLIST | WS_VSCROLL);
        ApplyDarkThemeToControl(cbMode, L"DarkMode_CFD");
        SendMessageW(cbMode, CB_ADDSTRING, 0, reinterpret_cast<LPARAM>(L"1 - Litra 系"));
        SendMessageW(cbMode, CB_ADDSTRING, 0, reinterpret_cast<LPARAM>(L"2 - SDKELI 系"));
        SendMessageW(cbMode, CB_SETCURSEL, 1, 0);
        MakeHintLabel(0, ID_LBL_BASE + 5, L"1 - Litra 系  ·  2 - SDKELI 系");
        MakeOwnerBtn(0, ID_APPLY_RADAR, L"应用雷达参数", BtnStyle::Accent);

        // ---- Tab 1: 交互区域 ----
        MakeHintLabel(1, ID_LBL_BASE + 10, L"映射到屏幕 / 投影画面的矩形范围，单位为物理像素。");
        MakeFieldLabel(1, ID_LBL_BASE + 11, L"起点 X");
        MakeFieldLabel(1, ID_LBL_BASE + 12, L"起点 Y");
        MakeEdit(1, ID_RECT_X);
        MakeEdit(1, ID_RECT_Y);
        MakeFieldLabel(1, ID_LBL_BASE + 13, L"宽度");
        MakeFieldLabel(1, ID_LBL_BASE + 14, L"高度");
        MakeEdit(1, ID_RECT_W);
        MakeEdit(1, ID_RECT_H);
        MakeOwnerBtn(1, ID_APPLY_RECT, L"应用交互区域", BtnStyle::Ghost);
        MakeFieldLabel(1, ID_LBL_BASE + 15, L"标定点");
        MakeEdit(1, ID_CORRECT_X, true);
        MakeEdit(1, ID_CORRECT_Y, true);
        MakeHintLabel(1, ID_LBL_BASE + 16, L"在右侧画布内按住左键拖动即可读取坐标，右键采集标定点。");

        // ---- Tab 2: 输出 ----
        MakeFieldLabel(2, ID_LBL_BASE + 20, L"运行模式");
        HWND cbRun = MakeCtrl(2, ID_RUN_MODE, L"ComboBox", nullptr, CBS_DROPDOWNLIST | WS_VSCROLL);
        ApplyDarkThemeToControl(cbRun, L"DarkMode_CFD");
        SendMessageW(cbRun, CB_ADDSTRING, 0, reinterpret_cast<LPARAM>(L"1 - 广播模式"));
        SendMessageW(cbRun, CB_ADDSTRING, 0, reinterpret_cast<LPARAM>(L"2 - 触摸转发"));
        SendMessageW(cbRun, CB_ADDSTRING, 0, reinterpret_cast<LPARAM>(L"3 - 仅调试显示"));
        SendMessageW(cbRun, CB_SETCURSEL, 1, 0);
        MakeHintLabel(2, ID_LBL_BASE + 21, L"1 广播输出  ·  2 触摸转发  ·  3 仅调试显示");
        MakeDarkCheck(2, ID_AUTORUN, L"开机自动启动");
        MakeHintLabel(2, ID_LBL_BASE + 22, L"写入当前用户的开机启动项，不需要管理员权限。");

        // ---- Tab 3: 视图 ----
        MakeFieldLabel(3, ID_LBL_BASE + 30, L"安装旋转角度");
        HWND rotVal = MakeCtrl(3, ID_ROTATE_TEXT, L"Static", L"0°", SS_RIGHT, g_ui.fontMonoSmall);
        g_ui.monoLabels.push_back(rotVal);
        HWND slRot = MakeCtrl(3, ID_ROTATE, TRACKBAR_CLASSW, nullptr, TBS_HORZ | TBS_NOTICKS);
        SendMessageW(slRot, TBM_SETRANGE, TRUE, MAKELONG(0, 359));
        SendMessageW(slRot, TBM_SETPOS, TRUE, 0);

        MakeFieldLabel(3, ID_LBL_BASE + 31, L"视图缩放");
        HWND sclVal = MakeCtrl(3, ID_SCALE_TEXT, L"Static", L"50", SS_RIGHT, g_ui.fontMonoSmall);
        g_ui.monoLabels.push_back(sclVal);
        HWND slScl = MakeCtrl(3, ID_SCALE, TRACKBAR_CLASSW, nullptr, TBS_HORZ | TBS_NOTICKS);
        SendMessageW(slScl, TBM_SETRANGE, TRUE, MAKELONG(1, 100));
        SendMessageW(slScl, TBM_SETPOS, TRUE, 50);

        MakeDarkCheck(3, ID_FLIP_X, L"水平翻转");
        MakeDarkCheck(3, ID_FLIP_Y, L"上下翻转");
        MakeOwnerBtn(3, ID_RESET_VIEW, L"重置视图", BtnStyle::Ghost);
        MakeHintLabel(3, ID_LBL_BASE + 32, L"重置仅恢复画布的原点与缩放，不改变雷达参数。");

        // ---- 固定按钮与日志 ----
        MakeOwnerBtn(-1, ID_CALIB, L"开始标定", BtnStyle::Accent);
        MakeOwnerBtn(-1, ID_SAVE, L"保存配置", BtnStyle::Ghost);
        MakeOwnerBtn(-1, ID_CLEAR_LOG, L"清空", BtnStyle::Link);

        HWND logEdit = MakeCtrl(-1, ID_LOG, L"Edit", L"",
                                ES_MULTILINE | ES_READONLY | WS_VSCROLL | ES_AUTOVSCROLL,
                                g_ui.fontMonoSmall);
        ApplyDarkThemeToControl(logEdit, L"DarkMode_Explorer");

        g_ui.checkStates[ID_AUTORUN] = IsAutoStartEnabled(L"雷达引擎");

        RECT cr{};
        GetClientRect(hwnd, &cr);
        LayoutAllControls(cr.right, cr.bottom);
        SetActiveTab(0);

        // 初始化引擎
        g_ui.engine = std::make_unique<Engine>(
            [](const std::wstring& s) {
                if (g_ui.main) {
                    PostMessageW(g_ui.main, WM_APP_LOG, 0, reinterpret_cast<LPARAM>(new std::wstring(s)));
                }
            },
            [](bool online, const std::wstring& st) {
                if (g_ui.main) {
                    auto* p = new StatusPayload{online, st};
                    PostMessageW(g_ui.main, WM_APP_STATUS, 0, reinterpret_cast<LPARAM>(p));
                }
            });

        g_ui.engine->setScreenSize(static_cast<float>(GetSystemMetrics(SM_CXSCREEN)),
                                   static_cast<float>(GetSystemMetrics(SM_CYSCREEN)));
        g_ui.engine->initialize();

        RefreshRadarCombo();
        RefreshFormFields();

        // 注册全局热键 Ctrl+Alt+R & 托盘图标
        g_ui.hotkeys.regist(hwnd, HotkeyMod::Ctrl | HotkeyMod::Alt, 'R', []() {
            if (g_ui.engine) g_ui.engine->toggleActivate();
            if (g_ui.canvas) InvalidateRect(g_ui.canvas, nullptr, FALSE);
        });
        InitTray(hwnd);

        // 60Hz 渲染与数据分发定时器（与 C# 16ms 对齐）
        SetTimer(hwnd, TIMER_RENDER, 16, nullptr);
        return 0;
    }

    case WM_APP_LOG: {
        std::unique_ptr<std::wstring> s(reinterpret_cast<std::wstring*>(lp));
        if (s) AppendLogLine(*s);
        return 0;
    }

    case WM_APP_STATUS: {
        std::unique_ptr<StatusPayload> st(reinterpret_cast<StatusPayload*>(lp));
        if (st) {
            g_ui.statusOnline = st->online;
            g_ui.statusText = st->text;
            InvalidateTopBar();
        }
        return 0;
    }

    case WM_APP_TRAY:
        if (lp == WM_LBUTTONDBLCLK) {
            ShowWindow(hwnd, SW_RESTORE);
            SetForegroundWindow(hwnd);
        } else if (lp == WM_RBUTTONUP || lp == WM_CONTEXTMENU) {
            ShowTrayMenu(hwnd);
        }
        return 0;

    case WM_HOTKEY:
        g_ui.hotkeys.dispatch(wp);
        return 0;

    case WM_TIMER:
        if (wp == TIMER_RENDER) {
            if (g_ui.engine) g_ui.engine->renderTick();
            if (g_ui.canvas) InvalidateRect(g_ui.canvas, nullptr, FALSE);

            ++g_ui.frameCounter;
            auto now = std::chrono::steady_clock::now();
            double elapsedMs = std::chrono::duration<double, std::milli>(now - g_ui.fpsStart).count();
            if (elapsedMs >= 500.0) {
                g_ui.currentFps = static_cast<int>(std::lround(g_ui.frameCounter * 1000.0 / elapsedMs));
                g_ui.frameCounter = 0;
                g_ui.fpsStart = now;
                InvalidateStatsPanel();
            }
        }
        return 0;

    case WM_HSCROLL: {
        HWND slider = reinterpret_cast<HWND>(lp);
        if (slider == Ctrl(ID_ROTATE)) {
            int v = static_cast<int>(SendMessageW(slider, TBM_GETPOS, 0, 0));
            SetCtrlText(ID_ROTATE_TEXT, std::to_wstring(v) + L"°");
            if (g_ui.engine) g_ui.engine->setRadarAngle(g_ui.engine->selected, v);
        } else if (slider == Ctrl(ID_SCALE)) {
            int v = static_cast<int>(SendMessageW(slider, TBM_GETPOS, 0, 0));
            SetCtrlText(ID_SCALE_TEXT, std::to_wstring(v));
            if (g_ui.canvas) InvalidateRect(g_ui.canvas, nullptr, FALSE);
        }
        return 0;
    }

    case WM_COMMAND: {
        WORD id = LOWORD(wp);
        WORD code = HIWORD(wp);
        if (id == IDM_TRAY_SHOW) {
            ShowWindow(hwnd, SW_RESTORE);
            SetForegroundWindow(hwnd);
            return 0;
        }
        if (id == IDM_TRAY_TOGGLE) {
            if (g_ui.engine) g_ui.engine->toggleActivate();
            if (g_ui.canvas) InvalidateRect(g_ui.canvas, nullptr, FALSE);
            return 0;
        }
        if (id == IDM_TRAY_EXIT) {
            SendMessageW(hwnd, WM_CLOSE, 0, 0);
            return 0;
        }
        HandleCommand(id, code);
        return 0;
    }

    case WM_LBUTTONDOWN: {
        int x = GET_X_LPARAM(lp);
        int y = GET_Y_LPARAM(lp);
        int topH = g_ui.S(54);
        int tabH = g_ui.S(42);
        int sideW = g_ui.S(326);
        if (x >= 0 && x < sideW && y >= topH && y < topH + tabH) {
            int idx = std::min(3, x * 4 / sideW);
            SetActiveTab(idx);
            return 0;
        }
        break;
    }

    case WM_MOUSEMOVE: {
        int x = GET_X_LPARAM(lp);
        int y = GET_Y_LPARAM(lp);
        int topH = g_ui.S(54);
        int tabH = g_ui.S(42);
        int sideW = g_ui.S(326);
        int newHover = (x >= 0 && x < sideW && y >= topH && y < topH + tabH)
                           ? std::min(3, x * 4 / sideW)
                           : -1;
        if (newHover != g_ui.hoverTab) {
            g_ui.hoverTab = newHover;
            InvalidateTabHeader();
            if (newHover >= 0) {
                TRACKMOUSEEVENT tme{sizeof(tme), TME_LEAVE, hwnd, 0};
                TrackMouseEvent(&tme);
            }
        }
        break;
    }

    case WM_MOUSELEAVE:
        if (g_ui.hoverTab != -1) {
            g_ui.hoverTab = -1;
            InvalidateTabHeader();
        }
        break;

    case WM_DRAWITEM:
        DrawOwnerButton(reinterpret_cast<const DRAWITEMSTRUCT*>(lp));
        return TRUE;

    case WM_CTLCOLORSTATIC: {
        HDC hdc = reinterpret_cast<HDC>(wp);
        HWND ctl = reinterpret_cast<HWND>(lp);
        if (ctl == Ctrl(ID_LOG)) {
            SetTextColor(hdc, COL_MUTED);
            SetBkColor(hdc, COL_LOG_BG);
            return reinterpret_cast<LRESULT>(g_ui.brLog);
        }
        if (ctl == Ctrl(ID_CORRECT_X) || ctl == Ctrl(ID_CORRECT_Y)) {
            SetTextColor(hdc, COL_MUTED);
            SetBkColor(hdc, COL_INPUT);
            return reinterpret_cast<LRESULT>(g_ui.brInput);
        }
        if (ctl == Ctrl(ID_ROTATE) || ctl == Ctrl(ID_SCALE)) {
            SetBkColor(hdc, COL_PANEL);
            return reinterpret_cast<LRESULT>(g_ui.brPanel);
        }
        bool isDim = std::find(g_ui.dimLabels.begin(), g_ui.dimLabels.end(), ctl) != g_ui.dimLabels.end();
        bool isMuted = std::find(g_ui.mutedLabels.begin(), g_ui.mutedLabels.end(), ctl) != g_ui.mutedLabels.end() ||
                       std::find(g_ui.monoLabels.begin(), g_ui.monoLabels.end(), ctl) != g_ui.monoLabels.end();
        SetTextColor(hdc, isDim ? COL_DIM : (isMuted ? COL_MUTED : COL_TEXT));
        SetBkColor(hdc, COL_PANEL);
        return reinterpret_cast<LRESULT>(g_ui.brPanel);
    }

    case WM_CTLCOLOREDIT: {
        HDC hdc = reinterpret_cast<HDC>(wp);
        SetTextColor(hdc, COL_TEXT);
        SetBkColor(hdc, COL_INPUT);
        return reinterpret_cast<LRESULT>(g_ui.brInput);
    }

    case WM_CTLCOLORLISTBOX: {
        HDC hdc = reinterpret_cast<HDC>(wp);
        SetTextColor(hdc, COL_TEXT);
        SetBkColor(hdc, COL_INPUT);
        return reinterpret_cast<LRESULT>(g_ui.brInput);
    }

    case WM_GETMINMAXINFO: {
        auto* mmi = reinterpret_cast<MINMAXINFO*>(lp);
        mmi->ptMinTrackSize.x = g_ui.S(1120);
        mmi->ptMinTrackSize.y = g_ui.S(700);
        return 0;
    }

    case WM_SIZE:
        if (wp != SIZE_MINIMIZED) {
            LayoutAllControls(LOWORD(lp), HIWORD(lp));
            InvalidateRect(hwnd, nullptr, TRUE);
        }
        return 0;

    case WM_PAINT:
        PaintMainChrome(hwnd);
        return 0;

    case WM_CLOSE:
        KillTimer(hwnd, TIMER_RENDER);
        g_ui.hotkeys.unregisterAll(hwnd);
        RemoveTray(hwnd);
        if (g_ui.calib && IsWindow(g_ui.calib)) {
            DestroyWindow(g_ui.calib);
            g_ui.calib = nullptr;
        }
        if (g_ui.engine) {
            g_ui.engine->shutdown();
            g_ui.engine.reset();
        }
        DestroyWindow(hwnd);
        return 0;

    case WM_DESTROY:
        CleanupResources();
        if (g_ui.iconBig) { DestroyIcon(g_ui.iconBig); g_ui.iconBig = nullptr; }
        if (g_ui.iconSmall) { DestroyIcon(g_ui.iconSmall); g_ui.iconSmall = nullptr; }
        PostQuitMessage(0);
        return 0;

    default:
        break;
    }
    return DefWindowProcW(hwnd, msg, wp, lp);
}

}  // namespace

int RunUI(HINSTANCE hInstance) {
    g_ui.hInst = hInstance;

    INITCOMMONCONTROLSEX icc{sizeof(icc), ICC_STANDARD_CLASSES | ICC_BAR_CLASSES};
    InitCommonControlsEx(&icc);

    WNDCLASSEXW wcMain{};
    wcMain.cbSize = sizeof(wcMain);
    wcMain.lpfnWndProc = MainProc;
    wcMain.hInstance = hInstance;
    wcMain.lpszClassName = L"RadarStudioMain";
    wcMain.hCursor = LoadCursorW(nullptr, IDC_ARROW);
    wcMain.hbrBackground = CreateSolidBrush(COL_BG);
    RegisterClassExW(&wcMain);

    WNDCLASSEXW wcCanvas{};
    wcCanvas.cbSize = sizeof(wcCanvas);
    wcCanvas.lpfnWndProc = CanvasProc;
    wcCanvas.hInstance = hInstance;
    wcCanvas.lpszClassName = L"RadarCanvas";
    wcCanvas.hCursor = LoadCursorW(nullptr, IDC_CROSS);
    wcCanvas.hbrBackground = CreateSolidBrush(COL_CANVAS_BG);
    RegisterClassExW(&wcCanvas);

    WNDCLASSEXW wcCalib{};
    wcCalib.cbSize = sizeof(wcCalib);
    wcCalib.lpfnWndProc = CalibOverlayProc;
    wcCalib.hInstance = hInstance;
    wcCalib.lpszClassName = L"RadarCalibOverlay";
    wcCalib.hCursor = LoadCursorW(nullptr, IDC_ARROW);
    RegisterClassExW(&wcCalib);

    // 按当前屏幕 DPI 居中显示（1300×820 逻辑尺寸）
    HDC hdc = GetDC(nullptr);
    int sysDpi = hdc ? GetDeviceCaps(hdc, LOGPIXELSX) : 96;
    if (hdc) ReleaseDC(nullptr, hdc);
    int initW = MulDiv(1300, sysDpi, 96);
    int initH = MulDiv(820, sysDpi, 96);
    RECT work{};
    SystemParametersInfoW(SPI_GETWORKAREA, 0, &work, 0);
    int maxW = work.right - work.left;
    int maxH = work.bottom - work.top;
    initW = std::min(initW, maxW);
    initH = std::min(initH, maxH);
    int x = work.left + (maxW - initW) / 2;
    int y = work.top + (maxH - initH) / 2;

    HWND hwnd = CreateWindowExW(
        0, L"RadarStudioMain", L"Radar Studio v0.0.1",
        WS_OVERLAPPEDWINDOW | WS_CLIPCHILDREN,
        x, y, initW, initH,
        nullptr, nullptr, hInstance, nullptr);
    if (!hwnd) return 1;

    ShowWindow(hwnd, SW_SHOW);
    UpdateWindow(hwnd);

    MSG msg;
    while (GetMessageW(&msg, nullptr, 0, 0) > 0) {
        TranslateMessage(&msg);
        DispatchMessageW(&msg);
    }
    return static_cast<int>(msg.wParam);
}

}  // namespace plutoradar
