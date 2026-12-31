#include "plutoradar/ui.h"

#include "plutoradar/common.h"
#include "plutoradar/engine.h"
#include "plutoradar/input.h"
#include "plutoradar/protocol.h"

#include <commctrl.h>
#include <dwmapi.h>
#include <objidl.h>
#include <shellapi.h>
#include <windowsx.h>

#include <algorithm>
#include <chrono>
#include <cmath>
#include <ctime>
#include <cwchar>
#include <map>
#include <memory>
#include <string>
#include <vector>

namespace Gdiplus {
using std::max;
using std::min;
}  // namespace Gdiplus
#include <gdiplus.h>

#pragma comment(lib, "comctl32.lib")
#pragma comment(lib, "dwmapi.lib")
#pragma comment(lib, "gdiplus.lib")
#pragma comment(lib, "shell32.lib")

namespace plutoradar {
namespace {

using Gdiplus::Color;
using Gdiplus::Graphics;
using Gdiplus::GraphicsPath;
using Gdiplus::LinearGradientBrush;
using Gdiplus::Pen;
using Gdiplus::PointF;
using Gdiplus::REAL;
using Gdiplus::RectF;
using Gdiplus::SolidBrush;

// ==================== 消息与控件 ID ====================

constexpr UINT WM_APP_LOG          = WM_APP + 1;
constexpr UINT WM_APP_STATUS       = WM_APP + 2;
constexpr UINT WM_APP_TRAY         = WM_APP + 3;
constexpr UINT WM_APP_SLIDER_CHG   = WM_APP + 4;

constexpr UINT_PTR TIMER_RENDER = 1;

constexpr UINT TRAY_UID        = 1;
constexpr UINT IDM_TRAY_SHOW   = 4001;
constexpr UINT IDM_TRAY_TOGGLE = 4002;
constexpr UINT IDM_TRAY_THEME  = 4003;
constexpr UINT IDM_TRAY_EXIT   = 4004;
constexpr UINT IDM_CALIB_CLOSE = 4010;

enum CtrlId {
    ID_SELECT_RADAR = 101,
    ID_ADD_RADAR,
    ID_DELETE_RADAR,
    ID_NAME,
    ID_IP,
    ID_PORT,
    ID_MODE,
    ID_PROTO_HINT,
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

    ID_LBL_BASE = 200
};

enum class BtnStyle {
    Accent,
    Secondary,
    Icon,
    Link,
    Switch
};

// ==================== macOS 明暗双主题色板 ====================

struct MacPalette {
    COLORREF windowBg;
    COLORREF titleBarBg;
    COLORREF sidebarBg;
    COLORREF cardBg;
    COLORREF cardHover;
    COLORREF inputBg;
    COLORREF segTrackBg;
    COLORREF segThumbBg;
    COLORREF border;
    COLORREF borderSoft;
    COLORREF text;
    COLORREF textMuted;
    COLORREF textDim;
    COLORREF accent;
    COLORREF accentHover;
    COLORREF accentPress;
    COLORREF success;
    COLORREF warning;
    COLORREF danger;
    COLORREF canvasBg;
    COLORREF canvasRing;
    COLORREF canvasAxis;
    COLORREF pointCore;
    COLORREF pointHalo;
    COLORREF logBg;
    COLORREF switchOff;
    bool isDark;
};

constexpr MacPalette kMacDark = {
    RGB(0x16, 0x16, 0x1A),  // windowBg
    RGB(0x1E, 0x1E, 0x24),  // titleBarBg
    RGB(0x1B, 0x1B, 0x21),  // sidebarBg
    RGB(0x24, 0x24, 0x2B),  // cardBg
    RGB(0x2D, 0x2D, 0x36),  // cardHover
    RGB(0x1A, 0x1A, 0x20),  // inputBg
    RGB(0x14, 0x14, 0x19),  // segTrackBg
    RGB(0x2E, 0x2E, 0x38),  // segThumbBg
    RGB(0x36, 0x36, 0x42),  // border
    RGB(0x2A, 0x2A, 0x34),  // borderSoft
    RGB(0xF5, 0xF5, 0xF7),  // text
    RGB(0xA1, 0xA1, 0xAA),  // textMuted
    RGB(0x6E, 0x6E, 0x7A),  // textDim
    RGB(0x0A, 0x84, 0xFF),  // accent (Apple System Blue Dark)
    RGB(0x30, 0x99, 0xFF),  // accentHover
    RGB(0x00, 0x6F, 0xDF),  // accentPress
    RGB(0x30, 0xD1, 0x58),  // success (Apple Green Dark)
    RGB(0xFF, 0x9F, 0x0A),  // warning (Apple Orange Dark)
    RGB(0xFF, 0x45, 0x3A),  // danger (Apple Red Dark)
    RGB(0x10, 0x11, 0x16),  // canvasBg
    RGB(0x22, 0x25, 0x30),  // canvasRing
    RGB(0x2B, 0x30, 0x3E),  // canvasAxis
    RGB(0xFF, 0x5E, 0x5B),  // pointCore
    RGB(0xFF, 0x45, 0x3A),  // pointHalo
    RGB(0x13, 0x13, 0x18),  // logBg
    RGB(0x3A, 0x3A, 0x45),  // switchOff
    true
};

constexpr MacPalette kMacLight = {
    RGB(0xEC, 0xED, 0xF2),  // windowBg
    RGB(0xF5, 0xF5, 0xF7),  // titleBarBg
    RGB(0xF2, 0xF2, 0xF7),  // sidebarBg
    RGB(0xFF, 0xFF, 0xFF),  // cardBg
    RGB(0xF0, 0xF0, 0xF5),  // cardHover
    RGB(0xFF, 0xFF, 0xFF),  // inputBg
    RGB(0xE4, 0xE4, 0xEA),  // segTrackBg
    RGB(0xFF, 0xFF, 0xFF),  // segThumbBg
    RGB(0xD2, 0xD2, 0xDA),  // border
    RGB(0xE2, 0xE2, 0xE8),  // borderSoft
    RGB(0x1D, 0x1D, 0x1F),  // text
    RGB(0x63, 0x63, 0x66),  // textMuted
    RGB(0x8E, 0x8E, 0x93),  // textDim
    RGB(0x00, 0x7A, 0xFF),  // accent (Apple System Blue Light)
    RGB(0x1C, 0x8B, 0xFF),  // accentHover
    RGB(0x00, 0x62, 0xCC),  // accentPress
    RGB(0x34, 0xC7, 0x59),  // success (Apple Green Light)
    RGB(0xFF, 0x95, 0x00),  // warning
    RGB(0xFF, 0x3B, 0x30),  // danger
    RGB(0xF8, 0xF9, 0xFC),  // canvasBg
    RGB(0xE2, 0xE5, 0xEE),  // canvasRing
    RGB(0xD2, 0xD7, 0xE4),  // canvasAxis
    RGB(0xE6, 0x39, 0x46),  // pointCore
    RGB(0xFF, 0x5E, 0x5B),  // pointHalo
    RGB(0xFA, 0xFA, 0xFC),  // logBg
    RGB(0xD1, 0xD1, 0xD6),  // switchOff
    false
};

Color ToGdip(COLORREF c, BYTE alpha = 255) {
    return Color(alpha, GetRValue(c), GetGValue(c), GetBValue(c));
}

void AddRoundedRect(GraphicsPath& path, REAL x, REAL y, REAL w, REAL h, REAL r) {
    REAL d = std::min(r * 2.0f, std::min(w, h));
    if (d <= 0.5f) {
        path.AddRectangle(RectF(x, y, w, h));
        return;
    }
    path.AddArc(x, y, d, d, 180.0f, 90.0f);
    path.AddArc(x + w - d, y, d, d, 270.0f, 90.0f);
    path.AddArc(x + w - d, y + h - d, d, d, 0.0f, 90.0f);
    path.AddArc(x, y + h - d, d, d, 90.0f, 90.0f);
    path.CloseFigure();
}

void FillRoundRect(Graphics& g, REAL x, REAL y, REAL w, REAL h, REAL r, const Color& fill) {
    GraphicsPath path;
    AddRoundedRect(path, x, y, w, h, r);
    SolidBrush br(fill);
    g.FillPath(&br, &path);
}

void DrawRoundRect(Graphics& g, REAL x, REAL y, REAL w, REAL h, REAL r,
                   const Color& stroke, REAL width = 1.0f) {
    GraphicsPath path;
    AddRoundedRect(path, x, y, w, h, r);
    Pen pen(stroke, width);
    g.DrawPath(&pen, &path);
}

struct StatusPayload {
    bool online = false;
    std::wstring text;
};

struct MacSliderData {
    int id = 0;
    int minVal = 0;
    int maxVal = 100;
    int value = 50;
    bool dragging = false;
    bool hovering = false;
};

struct UiState {
    HWND main = nullptr;
    HWND canvas = nullptr;
    HWND calib = nullptr;
    HINSTANCE hInst = nullptr;
    HICON iconBig = nullptr;
    HICON iconSmall = nullptr;

    UINT dpi = 96;
    bool darkMode = true;
    bool windowActive = true;
    int activeTab = 0;
    int hoverTab = -1;
    bool hoverTraffic = false;
    int hoverTitleBtn = 0;  // 0=none, 1=activeToggle, 2=themeToggle
    HWND hoverBtn = nullptr;

    // 标题栏热区缓存
    RECT rcTrafficClose{};
    RECT rcTrafficMin{};
    RECT rcTrafficMax{};
    RECT rcTrafficGroup{};
    RECT rcBtnActiveToggle{};
    RECT rcBtnThemeToggle{};

    // GDI 资源
    HFONT fontUi = nullptr;
    HFONT fontBold = nullptr;
    HFONT fontTitle = nullptr;
    HFONT fontSmall = nullptr;
    HFONT fontHint = nullptr;
    HFONT fontMono = nullptr;
    HFONT fontMonoSmall = nullptr;
    HBRUSH brWindow = nullptr;
    HBRUSH brSidebar = nullptr;
    HBRUSH brCard = nullptr;
    HBRUSH brInput = nullptr;
    HBRUSH brLog = nullptr;

    // 控件表
    std::map<int, HWND> ctrls;
    std::map<int, BtnStyle> btnStyles;
    std::map<int, bool> checkStates;
    std::map<int, MacSliderData> sliders;
    std::vector<HWND> tabCtrls[4];
    std::vector<HWND> dimLabels;
    std::vector<HWND> mutedLabels;
    std::vector<HWND> monoLabels;
    std::vector<HWND> cardLabels;  // 位于卡片内部的标签

    std::unique_ptr<Engine> engine;
    HotkeyManager hotkeys;
    bool trayAdded = false;

    bool statusOnline = false;
    std::wstring statusText = L"未连接";
    std::wstring deviceText = L"未配置";
    int currentProtocolId = RadarProtocol::Sdkeli;
    size_t lastPointCount = 0;
    int currentFps = 0;
    int frameCounter = 0;
    std::chrono::steady_clock::time_point fpsStart = std::chrono::steady_clock::now();

    bool draggingCanvas = false;
    Point cursorCanvasPt{-1, -1};

    const MacPalette& pal() const { return darkMode ? kMacDark : kMacLight; }
    int S(int px) const { return MulDiv(px, static_cast<int>(dpi), 96); }
};

UiState g_ui;

// ==================== 主题与 GDI 资源管理 ====================

void ApplyWindowChromeAttributes(HWND hwnd) {
    // Windows 11 原生大圆角（DWMWA_WINDOW_CORNER_PREFERENCE = 33, DWMWCP_ROUND = 2）
    DWORD cornerPref = 2;
    DwmSetWindowAttribute(hwnd, 33, &cornerPref, sizeof(cornerPref));

    BOOL dark = g_ui.darkMode ? TRUE : FALSE;
    if (FAILED(DwmSetWindowAttribute(hwnd, 20, &dark, sizeof(dark)))) {
        DwmSetWindowAttribute(hwnd, 19, &dark, sizeof(dark));
    }

    // 保留窗口阴影，同时允许 WM_NCCALCSIZE 自定义顶部 macOS 标题栏
    MARGINS m{0, 0, 1, 0};
    DwmExtendFrameIntoClientArea(hwnd, &m);
}

void ApplyControlTheme(HWND hwnd, bool isEditOrCombo) {
    HMODULE uxt = LoadLibraryW(L"uxtheme.dll");
    if (!uxt) return;
    using Fn = HRESULT(WINAPI*)(HWND, LPCWSTR, LPCWSTR);
    auto fn = reinterpret_cast<Fn>(GetProcAddress(uxt, "SetWindowTheme"));
    if (fn) {
        if (g_ui.darkMode) {
            fn(hwnd, isEditOrCombo ? L"DarkMode_CFD" : L"DarkMode_Explorer", nullptr);
        } else {
            fn(hwnd, L"Explorer", nullptr);
        }
    }
    FreeLibrary(uxt);
}

HFONT CreateUiFont(const wchar_t* face, int pxHeight, int weight = FW_NORMAL) {
    return CreateFontW(-g_ui.S(pxHeight), 0, 0, 0, weight, FALSE, FALSE, FALSE,
                       DEFAULT_CHARSET, OUT_DEFAULT_PRECIS, CLIP_DEFAULT_PRECIS,
                       CLEARTYPE_QUALITY, DEFAULT_PITCH | FF_DONTCARE, face);
}

void RebuildThemeBrushes() {
    auto del = [](HBRUSH& b) { if (b) { DeleteObject(b); b = nullptr; } };
    del(g_ui.brWindow);
    del(g_ui.brSidebar);
    del(g_ui.brCard);
    del(g_ui.brInput);
    del(g_ui.brLog);

    const MacPalette& p = g_ui.pal();
    g_ui.brWindow  = CreateSolidBrush(p.windowBg);
    g_ui.brSidebar = CreateSolidBrush(p.sidebarBg);
    g_ui.brCard    = CreateSolidBrush(p.cardBg);
    g_ui.brInput   = CreateSolidBrush(p.inputBg);
    g_ui.brLog     = CreateSolidBrush(p.logBg);
}

void InitResources() {
    g_ui.fontUi        = CreateUiFont(L"Microsoft YaHei UI", 13, FW_NORMAL);
    g_ui.fontBold      = CreateUiFont(L"Microsoft YaHei UI", 13, FW_SEMIBOLD);
    g_ui.fontTitle     = CreateUiFont(L"Microsoft YaHei UI", 14, FW_SEMIBOLD);
    g_ui.fontSmall     = CreateUiFont(L"Microsoft YaHei UI", 12, FW_NORMAL);
    g_ui.fontHint      = CreateUiFont(L"Microsoft YaHei UI", 11, FW_NORMAL);
    g_ui.fontMono      = CreateUiFont(L"Consolas", 13, FW_NORMAL);
    g_ui.fontMonoSmall = CreateUiFont(L"Consolas", 11, FW_NORMAL);
    RebuildThemeBrushes();
}

void CleanupResources() {
    auto delObj = [](auto& obj) { if (obj) { DeleteObject(obj); obj = nullptr; } };
    delObj(g_ui.fontUi);
    delObj(g_ui.fontBold);
    delObj(g_ui.fontTitle);
    delObj(g_ui.fontSmall);
    delObj(g_ui.fontHint);
    delObj(g_ui.fontMono);
    delObj(g_ui.fontMonoSmall);
    delObj(g_ui.brWindow);
    delObj(g_ui.brSidebar);
    delObj(g_ui.brCard);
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

int GetSliderVal(int id) {
    auto it = g_ui.sliders.find(id);
    return it == g_ui.sliders.end() ? 0 : it->second.value;
}

void SetSliderVal(int id, int val) {
    auto it = g_ui.sliders.find(id);
    if (it == g_ui.sliders.end()) return;
    it->second.value = std::max(it->second.minVal, std::min(it->second.maxVal, val));
    if (HWND h = Ctrl(id)) InvalidateRect(h, nullptr, FALSE);
}

void InvalidateTitleBar() {
    if (!g_ui.main) return;
    RECT rc{};
    GetClientRect(g_ui.main, &rc);
    rc.bottom = g_ui.S(52);
    InvalidateRect(g_ui.main, &rc, FALSE);
}

void InvalidateStatsPanel() {
    if (!g_ui.main) return;
    RECT rc{};
    GetClientRect(g_ui.main, &rc);
    rc.left = std::max(0L, rc.right - g_ui.S(274));
    rc.top = std::max(0L, rc.bottom - g_ui.S(176));
    InvalidateRect(g_ui.main, &rc, FALSE);
}

void InvalidateSegmentedBar() {
    if (!g_ui.main) return;
    RECT rc{0, g_ui.S(52), g_ui.S(342), g_ui.S(106)};
    InvalidateRect(g_ui.main, &rc, FALSE);
}

void ToggleMacTheme() {
    g_ui.darkMode = !g_ui.darkMode;
    RebuildThemeBrushes();
    if (g_ui.main) {
        ApplyWindowChromeAttributes(g_ui.main);
        for (int id : {ID_SELECT_RADAR, ID_NAME, ID_IP, ID_PORT, ID_MODE,
                       ID_RECT_X, ID_RECT_Y, ID_RECT_W, ID_RECT_H,
                       ID_CORRECT_X, ID_CORRECT_Y, ID_RUN_MODE}) {
            if (HWND h = Ctrl(id)) ApplyControlTheme(h, true);
        }
        if (HWND h = Ctrl(ID_LOG)) ApplyControlTheme(h, false);
        RedrawWindow(g_ui.main, nullptr, nullptr,
                     RDW_INVALIDATE | RDW_ERASE | RDW_ALLCHILDREN | RDW_UPDATENOW);
    }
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

// ==================== 输入框子类化与悬停按钮 ====================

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

// ==================== macOS 抗锯齿自定义滑块控件 ====================

int SliderValueFromX(const MacSliderData& d, int x, int width) {
    int pad = g_ui.S(10);
    int trackW = std::max(1, width - pad * 2);
    double t = static_cast<double>(x - pad) / static_cast<double>(trackW);
    t = std::max(0.0, std::min(1.0, t));
    return d.minVal + static_cast<int>(std::lround(t * (d.maxVal - d.minVal)));
}

LRESULT CALLBACK MacSliderProc(HWND hwnd, UINT msg, WPARAM wp, LPARAM lp) {
    int id = GetDlgCtrlID(hwnd);
    auto it = g_ui.sliders.find(id);
    if (it == g_ui.sliders.end()) return DefWindowProcW(hwnd, msg, wp, lp);
    MacSliderData& d = it->second;

    switch (msg) {
    case WM_ERASEBKGND:
        return 1;
    case WM_PAINT: {
        PAINTSTRUCT ps;
        HDC dc = BeginPaint(hwnd, &ps);
        RECT rc{};
        GetClientRect(hwnd, &rc);
        int w = rc.right, h = rc.bottom;
        if (w > 0 && h > 0) {
            HDC mem = CreateCompatibleDC(dc);
            HBITMAP bmp = CreateCompatibleBitmap(dc, w, h);
            HGDIOBJ old = SelectObject(mem, bmp);

            Graphics g(mem);
            g.SetSmoothingMode(Gdiplus::SmoothingModeHighQuality);
            const MacPalette& p = g_ui.pal();
            g.Clear(ToGdip(p.cardBg));

            REAL pad = static_cast<REAL>(g_ui.S(10));
            REAL trackH = static_cast<REAL>(g_ui.S(4));
            REAL trackY = (static_cast<REAL>(h) - trackH) * 0.5f;
            REAL trackW = std::max(1.0f, static_cast<REAL>(w) - pad * 2.0f);
            REAL t = (d.maxVal > d.minVal)
                         ? static_cast<REAL>(d.value - d.minVal) / static_cast<REAL>(d.maxVal - d.minVal)
                         : 0.0f;
            t = std::max(0.0f, std::min(1.0f, t));
            REAL thumbX = pad + trackW * t;

            // 轨道底色
            FillRoundRect(g, pad, trackY, trackW, trackH, trackH * 0.5f,
                          ToGdip(p.switchOff));
            // 苹果蓝激活段
            if (thumbX > pad + 1.0f) {
                FillRoundRect(g, pad, trackY, thumbX - pad, trackH, trackH * 0.5f,
                              ToGdip(p.accent));
            }

            // 白色圆滑块（带轻微阴影与边框）
            REAL thumbR = static_cast<REAL>(g_ui.S(d.dragging ? 8 : 7));
            REAL cy = static_cast<REAL>(h) * 0.5f;
            SolidBrush shBr(Color(p.isDark ? 95 : 42, 0, 0, 0));
            g.FillEllipse(&shBr, thumbX - thumbR, cy - thumbR + 1.5f, thumbR * 2.0f, thumbR * 2.0f);

            SolidBrush thBr(Color(255, 255, 255, 255));
            g.FillEllipse(&thBr, thumbX - thumbR, cy - thumbR, thumbR * 2.0f, thumbR * 2.0f);
            Pen thPen(d.hovering || d.dragging ? ToGdip(p.accent, 210) : Color(p.isDark ? 70 : 45, 0, 0, 0), 1.0f);
            g.DrawEllipse(&thPen, thumbX - thumbR, cy - thumbR, thumbR * 2.0f, thumbR * 2.0f);

            BitBlt(dc, 0, 0, w, h, mem, 0, 0, SRCCOPY);
            SelectObject(mem, old);
            DeleteObject(bmp);
            DeleteDC(mem);
        }
        EndPaint(hwnd, &ps);
        return 0;
    }
    case WM_LBUTTONDOWN: {
        RECT rc{};
        GetClientRect(hwnd, &rc);
        d.dragging = true;
        SetCapture(hwnd);
        int nv = SliderValueFromX(d, GET_X_LPARAM(lp), rc.right);
        if (nv != d.value) {
            d.value = nv;
            SendMessageW(g_ui.main, WM_APP_SLIDER_CHG, static_cast<WPARAM>(id), nv);
        }
        InvalidateRect(hwnd, nullptr, FALSE);
        return 0;
    }
    case WM_MOUSEMOVE: {
        if (!d.hovering) {
            d.hovering = true;
            TRACKMOUSEEVENT tme{sizeof(tme), TME_LEAVE, hwnd, 0};
            TrackMouseEvent(&tme);
            InvalidateRect(hwnd, nullptr, FALSE);
        }
        if (d.dragging) {
            RECT rc{};
            GetClientRect(hwnd, &rc);
            int nv = SliderValueFromX(d, GET_X_LPARAM(lp), rc.right);
            if (nv != d.value) {
                d.value = nv;
                SendMessageW(g_ui.main, WM_APP_SLIDER_CHG, static_cast<WPARAM>(id), nv);
                InvalidateRect(hwnd, nullptr, FALSE);
            }
        }
        return 0;
    }
    case WM_LBUTTONUP:
        if (d.dragging) {
            d.dragging = false;
            ReleaseCapture();
            InvalidateRect(hwnd, nullptr, FALSE);
        }
        return 0;
    case WM_CAPTURECHANGED:
        d.dragging = false;
        InvalidateRect(hwnd, nullptr, FALSE);
        return 0;
    case WM_MOUSELEAVE:
        d.hovering = false;
        InvalidateRect(hwnd, nullptr, FALSE);
        return 0;
    case WM_MOUSEWHEEL: {
        int delta = GET_WHEEL_DELTA_WPARAM(wp);
        int step = (id == ID_ROTATE) ? 5 : 2;
        int nv = std::max(d.minVal, std::min(d.maxVal, d.value + (delta > 0 ? step : -step)));
        if (nv != d.value) {
            d.value = nv;
            SendMessageW(g_ui.main, WM_APP_SLIDER_CHG, static_cast<WPARAM>(id), nv);
            InvalidateRect(hwnd, nullptr, FALSE);
        }
        return 0;
    }
    default:
        break;
    }
    return DefWindowProcW(hwnd, msg, wp, lp);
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
    wcscpy_s(nid.szTip, L"PlutoRadar · 雷达空间互动引擎");
    if (Shell_NotifyIconW(NIM_ADD, &nid)) g_ui.trayAdded = true;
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
    AppendMenuW(menu, MF_STRING, IDM_TRAY_TOGGLE,
                active ? L"暂停雷达转发 (Ctrl+Alt+R)" : L"启用雷达转发 (Ctrl+Alt+R)");
    AppendMenuW(menu, MF_STRING, IDM_TRAY_THEME,
                g_ui.darkMode ? L"切换为 macOS 浅色外观" : L"切换为 macOS 深色外观");
    AppendMenuW(menu, MF_SEPARATOR, 0, nullptr);
    AppendMenuW(menu, MF_STRING, IDM_TRAY_EXIT, L"退出 PlutoRadar");

    POINT pt{};
    GetCursorPos(&pt);
    SetForegroundWindow(hwnd);
    TrackPopupMenu(menu, TPM_RIGHTBUTTON, pt.x, pt.y, 0, hwnd, nullptr);
    PostMessageW(hwnd, WM_NULL, 0, 0);
    DestroyMenu(menu);
}

// ==================== 全屏透明标定网格窗 ====================

void PaintCorrectionOverlay(HWND hwnd, int divideX, int divideY) {
    RECT rc{};
    GetWindowRect(hwnd, &rc);
    int w = rc.right - rc.left;
    int h = rc.bottom - rc.top;
    if (w <= 0 || h <= 0) return;

    BITMAPINFO bmi{};
    bmi.bmiHeader.biSize = sizeof(BITMAPINFOHEADER);
    bmi.bmiHeader.biWidth = w;
    bmi.bmiHeader.biHeight = -h;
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
    std::fill_n(pixels, static_cast<size_t>(w) * static_cast<size_t>(h), 0x04000000u);

    const uint32_t linePixel = 0xB828D158u;  // Apple Green 柔和透明网格线
    for (int i = 0; i <= divideX; ++i) {
        int x = std::max(0, std::min(w - 1, (i == divideX) ? (w - 1) : (w * i / divideX)));
        for (int y = 0; y < h; ++y) {
            pixels[static_cast<size_t>(y) * static_cast<size_t>(w) + static_cast<size_t>(x)] = linePixel;
        }
    }
    for (int j = 0; j <= divideY; ++j) {
        int y = std::max(0, std::min(h - 1, (j == divideY) ? (h - 1) : (h * j / divideY)));
        uint32_t* row = pixels + static_cast<size_t>(y) * static_cast<size_t>(w);
        std::fill_n(row, static_cast<size_t>(w), linePixel);
    }

    int pad = g_ui.S(18);
    int pillW = g_ui.S(276);
    int pillH = g_ui.S(36);
    int px0 = std::max(0, w - pillW - pad);
    int py0 = pad;
    for (int y = py0; y < std::min(h, py0 + pillH); ++y) {
        for (int x = px0; x < std::min(w, px0 + pillW); ++x) {
            bool border = (x == px0 || x == px0 + pillW - 1 || y == py0 || y == py0 + pillH - 1);
            pixels[static_cast<size_t>(y) * static_cast<size_t>(w) + static_cast<size_t>(x)] =
                border ? 0xDC30D158u : 0xDC1C1C22u;
        }
    }

    SetBkMode(memDc, TRANSPARENT);
    SetTextColor(memDc, RGB(0xA6, 0xFF, 0xBE));
    HGDIOBJ oldFont = SelectObject(memDc, g_ui.fontSmall);
    RECT txtRc{px0, py0, px0 + pillW, py0 + pillH};
    DrawTextW(memDc, L"标定网格 16×9 · 右键关闭 / Esc 退出", -1, &txtRc,
              DT_CENTER | DT_VCENTER | DT_SINGLELINE);
    SelectObject(memDc, oldFont);

    for (int y = py0 + 1; y < std::min(h, py0 + pillH - 1); ++y) {
        for (int x = px0 + 1; x < std::min(w, px0 + pillW - 1); ++x) {
            uint32_t& px = pixels[static_cast<size_t>(y) * static_cast<size_t>(w) + static_cast<size_t>(x)];
            if ((px >> 24) == 0) px |= 0xFF000000u;
        }
    }

    POINT ptSrc{0, 0};
    POINT ptDst{rc.left, rc.top};
    SIZE sz{w, h};
    BLENDFUNCTION bf{AC_SRC_OVER, 0, 255, AC_SRC_ALPHA};
    UpdateLayeredWindow(hwnd, screenDc, &ptDst, &sz, memDc, &ptSrc, 0, &bf, ULW_ALPHA);

    SelectObject(memDc, oldBmp);
    DeleteObject(dib);
    DeleteDC(memDc);
    ReleaseDC(nullptr, screenDc);
}

LRESULT CALLBACK CalibOverlayProc(HWND hwnd, UINT msg, WPARAM wp, LPARAM lp) {
    switch (msg) {
    case WM_KEYDOWN:
        if (wp == VK_ESCAPE) { DestroyWindow(hwnd); return 0; }
        break;
    case WM_RBUTTONUP: {
        HMENU menu = CreatePopupMenu();
        if (menu) {
            AppendMenuW(menu, MF_STRING, IDM_CALIB_CLOSE, L"关闭标定网格");
            POINT pt{};
            GetCursorPos(&pt);
            SetForegroundWindow(hwnd);
            TrackPopupMenu(menu, TPM_RIGHTBUTTON, pt.x, pt.y, 0, hwnd, nullptr);
            DestroyMenu(menu);
        }
        return 0;
    }
    case WM_COMMAND:
        if (LOWORD(wp) == IDM_CALIB_CLOSE) { DestroyWindow(hwnd); return 0; }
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

// ==================== 状态与数据同步 ====================

void SetActiveTab(int tab) {
    tab = std::max(0, std::min(3, tab));
    g_ui.activeTab = tab;
    for (int t = 0; t < 4; ++t) {
        int show = (t == tab) ? SW_SHOW : SW_HIDE;
        for (HWND h : g_ui.tabCtrls[t]) ShowWindow(h, show);
    }
    RECT sideRc{0, g_ui.S(52), g_ui.S(342), 10000};
    InvalidateRect(g_ui.main, &sideRc, FALSE);
}

void UpdateProtocolHint(int protoId) {
    const ProtocolSpec& spec = GetProtocolSpec(protoId);
    SetCtrlText(ID_PROTO_HINT, spec.hint);
}

void RefreshRadarCombo() {
    HWND cb = Ctrl(ID_SELECT_RADAR);
    if (!cb || !g_ui.engine) return;
    SendMessageW(cb, CB_RESETCONTENT, 0, 0);
    for (const RadarSetting& r : g_ui.engine->radars) {
        std::wstring item = std::to_wstring(r.id);
        if (!r.name.empty()) item += L"  " + ToWide(r.name);
        item += L"  [" + std::wstring(GetProtocolSpec(r.mode).shortName) + L"]";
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
        g_ui.currentProtocolId = RadarProtocol::Sdkeli;
        SetCtrlText(ID_NAME, L"");
        SetCtrlText(ID_IP, L"");
        SetCtrlText(ID_PORT, L"");
        SetCtrlText(ID_RECT_X, L"0");
        SetCtrlText(ID_RECT_Y, L"0");
        SetCtrlText(ID_RECT_W, L"0");
        SetCtrlText(ID_RECT_H, L"0");
        UpdateProtocolHint(RadarProtocol::Sdkeli);
        InvalidateTitleBar();
        InvalidateStatsPanel();
        return;
    }

    const RadarSetting& r = g_ui.engine->radars[static_cast<size_t>(idx)];
    g_ui.currentProtocolId = r.mode;
    SetCtrlText(ID_NAME, ToWide(r.name));
    SetCtrlText(ID_IP, ToWide(r.ip));
    SetCtrlText(ID_PORT, ToWide(r.port));

    int protoIdx = std::max(0, std::min(static_cast<int>(AllProtocols().size()) - 1, r.mode - 1));
    SendMessageW(Ctrl(ID_MODE), CB_SETCURSEL, static_cast<WPARAM>(protoIdx), 0);
    UpdateProtocolHint(r.mode);

    SetCtrlText(ID_RECT_X, std::to_wstring(r.rect.x));
    SetCtrlText(ID_RECT_Y, std::to_wstring(r.rect.y));
    SetCtrlText(ID_RECT_W, std::to_wstring(r.rect.w));
    SetCtrlText(ID_RECT_H, std::to_wstring(r.rect.h));

    SendMessageW(Ctrl(ID_RUN_MODE), CB_SETCURSEL,
                 std::max(0, std::min(2, g_ui.engine->config.mode - 1)), 0);

    SetSliderVal(ID_ROTATE, r.angle);
    SetCtrlText(ID_ROTATE_TEXT, std::to_wstring(r.angle) + L"°");

    g_ui.checkStates[ID_FLIP_X] = r.flipXBool();
    g_ui.checkStates[ID_FLIP_Y] = r.flipYBool();
    InvalidateRect(Ctrl(ID_FLIP_X), nullptr, FALSE);
    InvalidateRect(Ctrl(ID_FLIP_Y), nullptr, FALSE);

    const ProtocolSpec& spec = GetProtocolSpec(r.mode);
    if (spec.transport == TransportKind::Simulator) {
        g_ui.deviceText = L"本地内置模拟源 · 30 FPS";
    } else {
        g_ui.deviceText = r.ip.empty() ? L"未配置" : (ToWide(r.ip) + L":" + ToWide(r.port));
    }
    bool online = g_ui.engine->isRadarOnline(idx);
    g_ui.statusOnline = online;
    g_ui.statusText = online ? L"已连接" : L"未连接";

    InvalidateTitleBar();
    InvalidateStatsPanel();
}

float CurrentCanvasScale() {
    int v = GetSliderVal(ID_SCALE);
    if (v <= 0) v = 50;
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

HWND MakeFieldLabel(int tab, int id, const wchar_t* text, bool insideCard = true) {
    HWND h = MakeCtrl(tab, id, L"Static", text, SS_LEFT, g_ui.fontSmall);
    g_ui.mutedLabels.push_back(h);
    if (insideCard) g_ui.cardLabels.push_back(h);
    return h;
}

HWND MakeHintLabel(int tab, int id, const wchar_t* text, bool insideCard = true) {
    HWND h = MakeCtrl(tab, id, L"Static", text, SS_LEFT, g_ui.fontHint);
    g_ui.dimLabels.push_back(h);
    if (insideCard) g_ui.cardLabels.push_back(h);
    return h;
}

HWND MakeEdit(int tab, int id, bool readOnly = false) {
    DWORD st = WS_BORDER | ES_AUTOHSCROLL | (readOnly ? ES_READONLY : 0);
    HWND h = MakeCtrl(tab, id, L"Edit", L"", st, g_ui.fontUi);
    ApplyControlTheme(h, true);
    return h;
}

HWND MakeOwnerBtn(int tab, int id, const wchar_t* text, BtnStyle style) {
    HWND h = MakeCtrl(tab, id, L"Button", text, BS_OWNERDRAW, g_ui.fontUi);
    g_ui.btnStyles[id] = style;
    SetWindowSubclass(h, HoverButtonSubclassProc, 1, 0);
    return h;
}

HWND MakeMacSwitch(int tab, int id, const wchar_t* text) {
    HWND h = MakeOwnerBtn(tab, id, text, BtnStyle::Switch);
    g_ui.checkStates[id] = false;
    return h;
}

HWND MakeMacSlider(int tab, int id, int minVal, int maxVal, int initial) {
    HWND h = MakeCtrl(tab, id, L"RadarMacSlider", L"", 0);
    g_ui.sliders[id] = MacSliderData{id, minVal, maxVal, initial, false, false};
    return h;
}

void LayoutAllControls(int clientW, int clientH) {
    const int topH = g_ui.S(52);
    const int botH = g_ui.S(176);
    const int sideW = g_ui.S(342);
    const int segAreaH = g_ui.S(54);
    const int footH = g_ui.S(60);
    const int statW = g_ui.S(274);
    const int logHeadH = g_ui.S(36);

    const int bodyH = std::max(g_ui.S(260), clientH - topH - botH);
    const int bodyY = topH;
    const int botY = topH + bodyH;

    if (g_ui.canvas) {
        MoveWindow(g_ui.canvas, sideW, bodyY, std::max(120, clientW - sideW), bodyH, TRUE);
    }

    const int logW = std::max(180, clientW - statW);
    MoveWindow(Ctrl(ID_CLEAR_LOG), logW - g_ui.S(60), botY + g_ui.S(6), g_ui.S(48), g_ui.S(24), TRUE);
    MoveWindow(Ctrl(ID_LOG), g_ui.S(16), botY + logHeadH, logW - g_ui.S(28), botH - logHeadH - g_ui.S(12), TRUE);

    // 侧边栏底部固定按钮
    const int pad = g_ui.S(16);
    const int cardPad = g_ui.S(14);
    const int cardX = pad;
    const int cardW = sideW - pad * 2;
    const int inX = cardX + cardPad;
    const int inW = cardW - cardPad * 2;

    const int footY = bodyY + bodyH - footH;
    const int halfFootW = (cardW - g_ui.S(10)) / 2;
    MoveWindow(Ctrl(ID_CALIB), pad, footY + g_ui.S(14), halfFootW, g_ui.S(34), TRUE);
    MoveWindow(Ctrl(ID_SAVE), pad + halfFootW + g_ui.S(10), footY + g_ui.S(14), halfFootW, g_ui.S(34), TRUE);

    const int topY = bodyY + segAreaH + g_ui.S(6);
    const int lblH = g_ui.S(17);
    const int inpH = g_ui.S(27);
    const int halfInW = (inW - g_ui.S(10)) / 2;

    // ---- Tab 0: 设备（两张 macOS 分组卡片）----
    // 卡片 1: 设备选择与名称（topY .. topY+144）
    int y = topY + g_ui.S(14);
    MoveWindow(Ctrl(ID_LBL_BASE + 0), inX, y, inW, lblH, TRUE); y += g_ui.S(21);
    int iconBtnW = g_ui.S(28);
    int cbW = inW - iconBtnW * 2 - g_ui.S(10);
    MoveWindow(Ctrl(ID_SELECT_RADAR), inX, y, cbW, g_ui.S(220), TRUE);
    MoveWindow(Ctrl(ID_ADD_RADAR), inX + cbW + g_ui.S(5), y, iconBtnW, g_ui.S(25), TRUE);
    MoveWindow(Ctrl(ID_DELETE_RADAR), inX + cbW + iconBtnW + g_ui.S(10), y, iconBtnW, g_ui.S(25), TRUE);
    y += g_ui.S(36);
    MoveWindow(Ctrl(ID_LBL_BASE + 1), inX, y, inW, lblH, TRUE); y += g_ui.S(21);
    MoveWindow(Ctrl(ID_NAME), inX, y, inW, inpH, TRUE);

    // 卡片 2: 协议与网络地址（topY+156 .. topY+368）
    int c2Y = topY + g_ui.S(156);
    y = c2Y + g_ui.S(14);
    MoveWindow(Ctrl(ID_LBL_BASE + 4), inX, y, inW, lblH, TRUE); y += g_ui.S(21);
    MoveWindow(Ctrl(ID_MODE), inX, y, inW, g_ui.S(260), TRUE); y += g_ui.S(30);
    MoveWindow(Ctrl(ID_PROTO_HINT), inX, y, inW, g_ui.S(32), TRUE); y += g_ui.S(38);

    int portW = g_ui.S(82);
    int ipW = inW - portW - g_ui.S(10);
    MoveWindow(Ctrl(ID_LBL_BASE + 2), inX, y, ipW, lblH, TRUE);
    MoveWindow(Ctrl(ID_LBL_BASE + 3), inX + ipW + g_ui.S(10), y, portW, lblH, TRUE);
    y += g_ui.S(21);
    MoveWindow(Ctrl(ID_IP), inX, y, ipW, inpH, TRUE);
    MoveWindow(Ctrl(ID_PORT), inX + ipW + g_ui.S(10), y, portW, inpH, TRUE);

    // 应用按钮
    MoveWindow(Ctrl(ID_APPLY_RADAR), cardX, c2Y + g_ui.S(204), cardW, g_ui.S(34), TRUE);

    // ---- Tab 1: 区域（两张卡片）----
    y = topY + g_ui.S(14);
    MoveWindow(Ctrl(ID_LBL_BASE + 10), inX, y, inW, g_ui.S(32), TRUE); y += g_ui.S(36);
    MoveWindow(Ctrl(ID_LBL_BASE + 11), inX, y, halfInW, lblH, TRUE);
    MoveWindow(Ctrl(ID_LBL_BASE + 12), inX + halfInW + g_ui.S(10), y, halfInW, lblH, TRUE);
    y += g_ui.S(21);
    MoveWindow(Ctrl(ID_RECT_X), inX, y, halfInW, inpH, TRUE);
    MoveWindow(Ctrl(ID_RECT_Y), inX + halfInW + g_ui.S(10), y, halfInW, inpH, TRUE);
    y += g_ui.S(38);
    MoveWindow(Ctrl(ID_LBL_BASE + 13), inX, y, halfInW, lblH, TRUE);
    MoveWindow(Ctrl(ID_LBL_BASE + 14), inX + halfInW + g_ui.S(10), y, halfInW, lblH, TRUE);
    y += g_ui.S(21);
    MoveWindow(Ctrl(ID_RECT_W), inX, y, halfInW, inpH, TRUE);
    MoveWindow(Ctrl(ID_RECT_H), inX + halfInW + g_ui.S(10), y, halfInW, inpH, TRUE);
    y += g_ui.S(40);
    MoveWindow(Ctrl(ID_APPLY_RECT), inX, y, inW, g_ui.S(32), TRUE);

    int t1c2Y = topY + g_ui.S(254);
    y = t1c2Y + g_ui.S(14);
    MoveWindow(Ctrl(ID_LBL_BASE + 15), inX, y, inW, lblH, TRUE); y += g_ui.S(22);
    MoveWindow(Ctrl(ID_CORRECT_X), inX, y, halfInW, inpH, TRUE);
    MoveWindow(Ctrl(ID_CORRECT_Y), inX + halfInW + g_ui.S(10), y, halfInW, inpH, TRUE);
    y += g_ui.S(34);
    MoveWindow(Ctrl(ID_LBL_BASE + 16), inX, y, inW, g_ui.S(36), TRUE);

    // ---- Tab 2: 输出（两张卡片）----
    y = topY + g_ui.S(14);
    MoveWindow(Ctrl(ID_LBL_BASE + 20), inX, y, inW, lblH, TRUE); y += g_ui.S(22);
    MoveWindow(Ctrl(ID_RUN_MODE), inX, y, inW, g_ui.S(160), TRUE); y += g_ui.S(32);
    MoveWindow(Ctrl(ID_LBL_BASE + 21), inX, y, inW, g_ui.S(32), TRUE);

    int t2c2Y = topY + g_ui.S(126);
    y = t2c2Y + g_ui.S(14);
    MoveWindow(Ctrl(ID_AUTORUN), inX, y, inW, g_ui.S(28), TRUE); y += g_ui.S(34);
    MoveWindow(Ctrl(ID_LBL_BASE + 22), inX, y, inW, g_ui.S(36), TRUE);

    // ---- Tab 3: 视图（两张卡片）----
    y = topY + g_ui.S(14);
    MoveWindow(Ctrl(ID_LBL_BASE + 30), inX, y, inW - g_ui.S(54), lblH, TRUE);
    MoveWindow(Ctrl(ID_ROTATE_TEXT), inX + inW - g_ui.S(54), y, g_ui.S(54), lblH, TRUE);
    y += g_ui.S(22);
    MoveWindow(Ctrl(ID_ROTATE), inX, y, inW, g_ui.S(26), TRUE); y += g_ui.S(38);

    MoveWindow(Ctrl(ID_LBL_BASE + 31), inX, y, inW - g_ui.S(54), lblH, TRUE);
    MoveWindow(Ctrl(ID_SCALE_TEXT), inX + inW - g_ui.S(54), y, g_ui.S(54), lblH, TRUE);
    y += g_ui.S(22);
    MoveWindow(Ctrl(ID_SCALE), inX, y, inW, g_ui.S(26), TRUE);

    int t3c2Y = topY + g_ui.S(154);
    y = t3c2Y + g_ui.S(14);
    MoveWindow(Ctrl(ID_FLIP_X), inX, y, inW, g_ui.S(28), TRUE); y += g_ui.S(36);
    MoveWindow(Ctrl(ID_FLIP_Y), inX, y, inW, g_ui.S(28), TRUE); y += g_ui.S(42);
    MoveWindow(Ctrl(ID_RESET_VIEW), inX, y, inW, g_ui.S(32), TRUE); y += g_ui.S(38);
    MoveWindow(Ctrl(ID_LBL_BASE + 32), inX, y, inW, g_ui.S(32), TRUE);
}

// ==================== macOS 风格自绘按钮与胶囊开关（GDI+） ====================

void DrawOwnerButton(const DRAWITEMSTRUCT* dis) {
    int id = static_cast<int>(dis->CtlID);
    auto it = g_ui.btnStyles.find(id);
    BtnStyle style = (it == g_ui.btnStyles.end()) ? BtnStyle::Secondary : it->second;

    RECT rc = dis->rcItem;
    int w = rc.right - rc.left;
    int h = rc.bottom - rc.top;
    if (w <= 0 || h <= 0) return;

    HDC mem = CreateCompatibleDC(dis->hDC);
    HBITMAP bmp = CreateCompatibleBitmap(dis->hDC, w, h);
    HGDIOBJ old = SelectObject(mem, bmp);

    Graphics g(mem);
    g.SetSmoothingMode(Gdiplus::SmoothingModeHighQuality);

    const MacPalette& p = g_ui.pal();
    bool pressed = (dis->itemState & ODS_SELECTED) != 0;
    bool hovered = (g_ui.hoverBtn == dis->hwndItem);

    wchar_t text[128] = {};
    GetWindowTextW(dis->hwndItem, text, 128);

    if (style == BtnStyle::Switch) {
        g.Clear(ToGdip(p.cardBg));
        bool on = g_ui.checkStates[id];

        // 左侧标题
        SetBkMode(mem, TRANSPARENT);
        SetTextColor(mem, p.text);
        HGDIOBJ of = SelectObject(mem, g_ui.fontUi);
        RECT tr{0, 0, w - g_ui.S(46), h};
        DrawTextW(mem, text, -1, &tr, DT_LEFT | DT_VCENTER | DT_SINGLELINE);
        SelectObject(mem, of);

        // 右侧 macOS 胶囊 Toggle Switch (38 x 22)
        REAL sw = static_cast<REAL>(g_ui.S(38));
        REAL sh = static_cast<REAL>(g_ui.S(22));
        REAL sx = static_cast<REAL>(w) - sw;
        REAL sy = (static_cast<REAL>(h) - sh) * 0.5f;
        COLORREF trackCol = on ? p.success : p.switchOff;
        FillRoundRect(g, sx, sy, sw, sh, sh * 0.5f, ToGdip(trackCol));
        if (!on) {
            DrawRoundRect(g, sx + 0.5f, sy + 0.5f, sw - 1.0f, sh - 1.0f,
                          sh * 0.5f, ToGdip(p.border, 160));
        }

        REAL knobD = sh - static_cast<REAL>(g_ui.S(4));
        REAL kx = on ? (sx + sw - knobD - static_cast<REAL>(g_ui.S(2)))
                     : (sx + static_cast<REAL>(g_ui.S(2)));
        REAL ky = sy + static_cast<REAL>(g_ui.S(2));
        SolidBrush shBr(Color(55, 0, 0, 0));
        g.FillEllipse(&shBr, kx, ky + 1.0f, knobD, knobD);
        SolidBrush knBr(Color(255, 255, 255, 255));
        g.FillEllipse(&knBr, kx, ky, knobD, knobD);
    } else if (style == BtnStyle::Link) {
        g.Clear(ToGdip(p.logBg));
        if (hovered) {
            FillRoundRect(g, 0.5f, 0.5f, static_cast<REAL>(w) - 1.0f, static_cast<REAL>(h) - 1.0f,
                          static_cast<REAL>(g_ui.S(6)), ToGdip(p.cardHover));
        }
        SetBkMode(mem, TRANSPARENT);
        SetTextColor(mem, hovered ? p.text : p.textMuted);
        HGDIOBJ of = SelectObject(mem, g_ui.fontSmall);
        RECT tr{0, 0, w, h};
        DrawTextW(mem, text, -1, &tr, DT_CENTER | DT_VCENTER | DT_SINGLELINE);
        SelectObject(mem, of);
    } else {
        bool inCard = (id == ID_ADD_RADAR || id == ID_DELETE_RADAR ||
                       id == ID_APPLY_RECT || id == ID_RESET_VIEW);
        g.Clear(ToGdip(inCard ? p.cardBg : p.sidebarBg));

        REAL radius = static_cast<REAL>(g_ui.S(style == BtnStyle::Icon ? 6 : 8));
        COLORREF fillCol = p.cardBg;
        COLORREF borderCol = p.border;
        COLORREF textCol = p.text;

        if (style == BtnStyle::Accent) {
            fillCol = pressed ? p.accentPress : (hovered ? p.accentHover : p.accent);
            borderCol = fillCol;
            textCol = RGB(255, 255, 255);
        } else {
            fillCol = pressed ? p.segTrackBg : (hovered ? p.cardHover : (inCard ? p.inputBg : p.cardBg));
            borderCol = hovered ? p.accent : p.border;
            textCol = p.text;
        }

        FillRoundRect(g, 0.5f, 0.5f, static_cast<REAL>(w) - 1.0f, static_cast<REAL>(h) - 1.0f,
                      radius, ToGdip(fillCol));
        DrawRoundRect(g, 0.5f, 0.5f, static_cast<REAL>(w) - 1.0f, static_cast<REAL>(h) - 1.0f,
                      radius, ToGdip(borderCol, style == BtnStyle::Accent ? 255 : 200));

        // macOS 按钮微妙顶部高光边
        if (style == BtnStyle::Accent) {
            Pen hi(Color(55, 255, 255, 255), 1.0f);
            g.DrawLine(&hi, radius, 1.2f, static_cast<REAL>(w) - radius, 1.2f);
        }

        SetBkMode(mem, TRANSPARENT);
        SetTextColor(mem, textCol);
        HGDIOBJ of = SelectObject(mem, style == BtnStyle::Icon ? g_ui.fontBold : g_ui.fontUi);
        RECT tr{0, 0, w, h};
        DrawTextW(mem, text, -1, &tr, DT_CENTER | DT_VCENTER | DT_SINGLELINE);
        SelectObject(mem, of);
    }

    BitBlt(dis->hDC, rc.left, rc.top, w, h, mem, 0, 0, SRCCOPY);
    SelectObject(mem, old);
    DeleteObject(bmp);
    DeleteDC(mem);
}

// ==================== macOS 2D 雷达视图（双缓冲 GDI+ 抗锯齿） ====================

void PaintCanvas(HWND hwnd) {
    PAINTSTRUCT ps;
    HDC dc = BeginPaint(hwnd, &ps);
    RECT rc{};
    GetClientRect(hwnd, &rc);
    int w = rc.right, h = rc.bottom;
    if (w <= 0 || h <= 0) { EndPaint(hwnd, &ps); return; }

    HDC mem = CreateCompatibleDC(dc);
    HBITMAP bmp = CreateCompatibleBitmap(dc, w, h);
    HGDIOBJ oldBmp = SelectObject(mem, bmp);

    Graphics g(mem);
    g.SetSmoothingMode(Gdiplus::SmoothingModeHighQuality);

    const MacPalette& p = g_ui.pal();
    g.Clear(ToGdip(p.canvasBg));

    const REAL cx = static_cast<REAL>(w) * 0.5f;
    const REAL cy = static_cast<REAL>(h) * 0.5f;
    const REAL maxR = std::max(10.0f, static_cast<REAL>(std::min(w, h)) * 0.44f);
    const float scale = CurrentCanvasScale();

    // 1) 同心距离环 + 毫米刻度标尺
    Pen ringPen(ToGdip(p.canvasRing), 1.0f);
    SetBkMode(mem, TRANSPARENT);
    SetTextColor(mem, p.textDim);
    HGDIOBJ of = SelectObject(mem, g_ui.fontMonoSmall);
    for (int i = 1; i <= 4; ++i) {
        REAL r = maxR * static_cast<REAL>(i) / 4.0f;
        g.DrawEllipse(&ringPen, cx - r, cy - r, r * 2.0f, r * 2.0f);
        int distMm = static_cast<int>(std::lround(r / std::max(0.05f, scale)));
        std::wstring lbl = std::to_wstring(distMm) + L"mm";
        RECT tr{static_cast<int>(cx + 5), static_cast<int>(cy - r + 2),
                static_cast<int>(cx + g_ui.S(70)), static_cast<int>(cy - r + g_ui.S(18))};
        DrawTextW(mem, lbl.c_str(), -1, &tr, DT_LEFT | DT_SINGLELINE);
    }

    // 2) 十字坐标轴与方位角刻度
    Pen axisPen(ToGdip(p.canvasAxis), 1.0f);
    g.DrawLine(&axisPen, 0.0f, cy, static_cast<REAL>(w), cy);
    g.DrawLine(&axisPen, cx, 0.0f, cx, static_cast<REAL>(h));

    // 外圈 12 个方位角短刻度线
    Pen tickPen(ToGdip(p.canvasAxis), 1.2f);
    for (int deg = 0; deg < 360; deg += 30) {
        double rad = static_cast<double>(deg) * 3.14159265358979323846 / 180.0;
        REAL r0 = maxR - static_cast<REAL>(g_ui.S(5));
        REAL r1 = maxR + static_cast<REAL>(g_ui.S(3));
        g.DrawLine(&tickPen,
                   cx + r0 * static_cast<REAL>(std::cos(rad)),
                   cy - r0 * static_cast<REAL>(std::sin(rad)),
                   cx + r1 * static_cast<REAL>(std::cos(rad)),
                   cy - r1 * static_cast<REAL>(std::sin(rad)));
    }

    // 3) 取当前雷达帧快照
    ViewSnapshot snap;
    if (g_ui.engine) {
        snap = g_ui.engine->viewSnapshot(g_ui.engine->selected, scale, w, h);
    }
    g_ui.lastPointCount = snap.rawPointCount;

    // 4) 已标定交互区四边形投影（淡苹果蓝半透明区域）
    if (snap.activeQuadScreenPoints.size() == 4) {
        PointF quadPts[4];
        for (int i = 0; i < 4; ++i) {
            quadPts[i] = PointF(snap.activeQuadScreenPoints[static_cast<size_t>(i)].x,
                                snap.activeQuadScreenPoints[static_cast<size_t>(i)].y);
        }
        SolidBrush quadFill(ToGdip(p.accent, p.isDark ? 20 : 18));
        g.FillPolygon(&quadFill, quadPts, 4);
        Pen quadPen(ToGdip(p.accent, 110), 1.2f);
        quadPen.SetDashStyle(Gdiplus::DashStyleDash);
        g.DrawPolygon(&quadPen, quadPts, 4);
    }

    // 5) 柔和发光雷达点云（切到 HighSpeed 批量绘点以保持 60 FPS 流畅度，其余图层仍全抗锯齿）
    if (!snap.screenPoints.empty()) {
        g.SetSmoothingMode(Gdiplus::SmoothingModeHighSpeed);
        SolidBrush haloBr(ToGdip(p.pointHalo, p.isDark ? 55 : 40));
        SolidBrush coreBr(ToGdip(p.pointCore, 235));
        REAL hr = static_cast<REAL>(g_ui.S(4));
        REAL cr = static_cast<REAL>(g_ui.S(2));
        for (const plutoradar::PointF& pt : snap.screenPoints) {
            if (pt.x < -hr || pt.x > w + hr || pt.y < -hr || pt.y > h + hr) continue;
            g.FillEllipse(&haloBr, pt.x - hr, pt.y - hr, hr * 2.0f, hr * 2.0f);
            g.FillEllipse(&coreBr, pt.x - cr, pt.y - cr, cr * 2.0f, cr * 2.0f);
        }
        g.SetSmoothingMode(Gdiplus::SmoothingModeHighQuality);
    }

    // 6) 采集中的四点标定角标
    if (!snap.calibScreenPoints.empty()) {
        Pen cpPen(ToGdip(p.success), 1.8f);
        SolidBrush badgeBr(ToGdip(p.success));
        for (size_t i = 0; i < snap.calibScreenPoints.size(); ++i) {
            REAL px = snap.calibScreenPoints[i].x;
            REAL py = snap.calibScreenPoints[i].y;
            REAL cr = static_cast<REAL>(g_ui.S(7));
            g.DrawEllipse(&cpPen, px - cr, py - cr, cr * 2.0f, cr * 2.0f);
            g.DrawLine(&cpPen, px - cr - 4.0f, py, px + cr + 4.0f, py);
            g.DrawLine(&cpPen, px, py - cr - 4.0f, px, py + cr + 4.0f);
            g.FillEllipse(&badgeBr, px + cr, py - cr - 6.0f, 14.0f, 14.0f);
            std::wstring num = std::to_wstring(i + 1);
            SetTextColor(mem, RGB(255, 255, 255));
            RECT nr{static_cast<int>(px + cr), static_cast<int>(py - cr - 6),
                    static_cast<int>(px + cr + 14), static_cast<int>(py - cr + 8)};
            DrawTextW(mem, num.c_str(), -1, &nr, DT_CENTER | DT_VCENTER | DT_SINGLELINE);
        }
    }

    // 7) 传感器原点环
    SolidBrush orgDot(ToGdip(p.accent));
    Pen orgRing(ToGdip(p.accent, 140), 1.5f);
    REAL orR = static_cast<REAL>(g_ui.S(6));
    g.DrawEllipse(&orgRing, cx - orR, cy - orR, orR * 2.0f, orR * 2.0f);
    g.FillEllipse(&orgDot, cx - 2.5f, cy - 2.5f, 5.0f, 5.0f);

    // 8) macOS 悬浮毛玻璃 HUD 卡片
    auto drawHudCard = [&](REAL x, REAL y, REAL cw, REAL ch, REAL rad) {
        FillRoundRect(g, x, y, cw, ch, rad, ToGdip(p.cardBg, p.isDark ? 215 : 230));
        DrawRoundRect(g, x, y, cw, ch, rad, ToGdip(p.border, 160));
    };

    const REAL m = static_cast<REAL>(g_ui.S(16));
    const ProtocolSpec& protoSpec = GetProtocolSpec(snap.protocolId);
    drawHudCard(m, m, static_cast<REAL>(g_ui.S(198)), static_cast<REAL>(g_ui.S(50)),
                static_cast<REAL>(g_ui.S(10)));
    SelectObject(mem, g_ui.fontBold);
    SetTextColor(mem, p.text);
    RECT h1{static_cast<int>(m) + g_ui.S(12), static_cast<int>(m) + g_ui.S(8),
            static_cast<int>(m) + g_ui.S(190), static_cast<int>(m) + g_ui.S(26)};
    DrawTextW(mem, L"2D 扫描视图", -1, &h1, DT_LEFT | DT_SINGLELINE);
    SelectObject(mem, g_ui.fontHint);
    SetTextColor(mem, p.textMuted);
    std::wstring sub = std::wstring(protoSpec.shortName) + L" · 传感器俯视";
    RECT h2{static_cast<int>(m) + g_ui.S(12), static_cast<int>(m) + g_ui.S(27),
            static_cast<int>(m) + g_ui.S(190), static_cast<int>(m) + g_ui.S(44)};
    DrawTextW(mem, sub.c_str(), -1, &h2, DT_LEFT | DT_SINGLELINE);

    // 右上角实时 + 缩放胶囊
    bool active = g_ui.engine ? g_ui.engine->isActivated() : true;
    int zoomPct = static_cast<int>(std::lround(scale * 100.0f));
    std::wstring pillTxt = (active ? L"实时  " : L"暂停  ") + std::to_wstring(zoomPct) + L"%";
    REAL pillW = static_cast<REAL>(g_ui.S(112));
    REAL pillH = static_cast<REAL>(g_ui.S(28));
    REAL pillX = static_cast<REAL>(w) - m - pillW;
    drawHudCard(pillX, m, pillW, pillH, pillH * 0.5f);
    SolidBrush dotBr(ToGdip(active ? p.success : p.warning));
    REAL dr = static_cast<REAL>(g_ui.S(3));
    g.FillEllipse(&dotBr, pillX + g_ui.S(12) - dr, m + pillH * 0.5f - dr, dr * 2.0f, dr * 2.0f);
    SelectObject(mem, g_ui.fontSmall);
    SetTextColor(mem, p.textMuted);
    RECT prc{static_cast<int>(pillX) + g_ui.S(22), static_cast<int>(m),
             static_cast<int>(pillX + pillW) - g_ui.S(8), static_cast<int>(m + pillH)};
    DrawTextW(mem, pillTxt.c_str(), -1, &prc, DT_LEFT | DT_VCENTER | DT_SINGLELINE);

    // 无数据空状态毛玻璃卡片
    if (snap.rawPointCount == 0) {
        REAL ew = static_cast<REAL>(g_ui.S(348));
        REAL eh = static_cast<REAL>(g_ui.S(78));
        REAL ex = cx - ew * 0.5f;
        REAL ey = cy - eh * 0.5f;
        drawHudCard(ex, ey, ew, eh, static_cast<REAL>(g_ui.S(12)));
        SelectObject(mem, g_ui.fontBold);
        SetTextColor(mem, p.text);
        RECT e1{static_cast<int>(ex), static_cast<int>(ey) + g_ui.S(14),
                static_cast<int>(ex + ew), static_cast<int>(ey) + g_ui.S(36)};
        DrawTextW(mem, L"等待雷达点云数据", -1, &e1, DT_CENTER | DT_SINGLELINE);
        SelectObject(mem, g_ui.fontHint);
        SetTextColor(mem, p.textMuted);
        RECT e2{static_cast<int>(ex) + g_ui.S(12), static_cast<int>(ey) + g_ui.S(40),
                static_cast<int>(ex + ew) - g_ui.S(12), static_cast<int>(ey) + g_ui.S(64)};
        DrawTextW(mem, L"在左侧将协议切至「9 - 内置模拟雷达」并应用可立即预览", -1, &e2,
                  DT_CENTER | DT_SINGLELINE);
    }

    // 左下角图例与交互提示
    REAL legH = static_cast<REAL>(g_ui.S(46));
    REAL legW = static_cast<REAL>(g_ui.S(278));
    REAL legY = static_cast<REAL>(h) - m - legH;
    drawHudCard(m, legY, legW, legH, static_cast<REAL>(g_ui.S(10)));

    SolidBrush ptLg(ToGdip(p.pointCore));
    g.FillEllipse(&ptLg, m + g_ui.S(12), legY + g_ui.S(10), 6.0f, 6.0f);
    SolidBrush arLg(ToGdip(p.accent));
    g.FillEllipse(&arLg, m + g_ui.S(76), legY + g_ui.S(10), 6.0f, 6.0f);

    SelectObject(mem, g_ui.fontHint);
    SetTextColor(mem, p.textMuted);
    RECT lg1{static_cast<int>(m) + g_ui.S(23), static_cast<int>(legY) + g_ui.S(6),
             static_cast<int>(m) + g_ui.S(72), static_cast<int>(legY) + g_ui.S(22)};
    DrawTextW(mem, L"雷达点", -1, &lg1, DT_LEFT | DT_SINGLELINE);
    RECT lg2{static_cast<int>(m) + g_ui.S(87), static_cast<int>(legY) + g_ui.S(6),
             static_cast<int>(m) + g_ui.S(170), static_cast<int>(legY) + g_ui.S(22)};
    DrawTextW(mem, L"原点 / 标定区", -1, &lg2, DT_LEFT | DT_SINGLELINE);

    SetTextColor(mem, p.textDim);
    RECT lg3{static_cast<int>(m) + g_ui.S(12), static_cast<int>(legY) + g_ui.S(24),
             static_cast<int>(m + legW) - g_ui.S(10), static_cast<int>(legY) + g_ui.S(42)};
    DrawTextW(mem, L"滚轮缩放 · 左键拖动读坐标 · 右键四点标定", -1, &lg3, DT_LEFT | DT_SINGLELINE);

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
        int x = GET_X_LPARAM(lp), y = GET_Y_LPARAM(lp);
        SetCtrlText(ID_CORRECT_X, std::to_wstring(x));
        SetCtrlText(ID_CORRECT_Y, std::to_wstring(y));
        return 0;
    }
    case WM_MOUSEMOVE:
        if (g_ui.draggingCanvas) {
            int x = GET_X_LPARAM(lp), y = GET_Y_LPARAM(lp);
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
        int nv = std::max(1, std::min(100, GetSliderVal(ID_SCALE) + (delta > 0 ? 3 : -3)));
        SetSliderVal(ID_SCALE, nv);
        SetCtrlText(ID_SCALE_TEXT, std::to_wstring(nv));
        InvalidateRect(hwnd, nullptr, FALSE);
        return 0;
    }
    case WM_RBUTTONDOWN:
        if (g_ui.engine) {
            RECT rc{};
            GetClientRect(hwnd, &rc);
            int x = GET_X_LPARAM(lp), y = GET_Y_LPARAM(lp);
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

// ==================== macOS 主窗口无闪烁双缓冲绘制 ====================

void PaintMainChrome(HWND hwnd) {
    PAINTSTRUCT ps;
    HDC dc = BeginPaint(hwnd, &ps);
    RECT rc{};
    GetClientRect(hwnd, &rc);
    int W = rc.right, H = rc.bottom;
    if (W <= 0 || H <= 0) { EndPaint(hwnd, &ps); return; }

    HDC mem = CreateCompatibleDC(dc);
    HBITMAP bmp = CreateCompatibleBitmap(dc, W, H);
    HGDIOBJ oldBmp = SelectObject(mem, bmp);

    Graphics g(mem);
    g.SetSmoothingMode(Gdiplus::SmoothingModeHighQuality);

    const MacPalette& p = g_ui.pal();
    const int topH = g_ui.S(52);
    const int botH = g_ui.S(176);
    const int sideW = g_ui.S(342);
    const int segAreaH = g_ui.S(54);
    const int footH = g_ui.S(60);
    const int statW = g_ui.S(274);
    const int logHeadH = g_ui.S(36);
    const int bodyH = std::max(g_ui.S(260), H - topH - botH);
    const int botY = topH + bodyH;
    const int footY = topH + bodyH - footH;
    const int logW = std::max(180, W - statW);

    // 1) 主区域底色
    {
        SolidBrush bTitle(ToGdip(p.titleBarBg));
        SolidBrush bSide(ToGdip(p.sidebarBg));
        SolidBrush bLog(ToGdip(p.logBg));
        SolidBrush bWin(ToGdip(p.windowBg));
        g.FillRectangle(&bWin, 0, 0, W, H);
        g.FillRectangle(&bTitle, 0, 0, W, topH);
        g.FillRectangle(&bSide, 0, topH, sideW, bodyH);
        g.FillRectangle(&bLog, 0, botY, logW, botH);
        g.FillRectangle(&bSide, logW, botY, statW, botH);
    }

    // 发丝级分隔线
    Pen lineSoft(ToGdip(p.borderSoft), 1.0f);
    Pen lineHard(ToGdip(p.border), 1.0f);
    g.DrawLine(&lineSoft, 0.0f, static_cast<REAL>(topH - 1), static_cast<REAL>(W), static_cast<REAL>(topH - 1));
    g.DrawLine(&lineSoft, static_cast<REAL>(sideW - 1), static_cast<REAL>(topH),
               static_cast<REAL>(sideW - 1), static_cast<REAL>(botY));
    g.DrawLine(&lineSoft, 0.0f, static_cast<REAL>(footY), static_cast<REAL>(sideW - 1), static_cast<REAL>(footY));
    g.DrawLine(&lineSoft, 0.0f, static_cast<REAL>(botY), static_cast<REAL>(W), static_cast<REAL>(botY));
    g.DrawLine(&lineSoft, static_cast<REAL>(logW), static_cast<REAL>(botY),
               static_cast<REAL>(logW), static_cast<REAL>(H));

    SetBkMode(mem, TRANSPARENT);

    // ---- 2) macOS 统一标题栏（红黄绿交通灯 + 标题 + 居中状态胶囊 + 右侧功能胶囊）----
    {
        int d = g_ui.S(12);
        int gap = g_ui.S(8);
        int ty = (topH - d) / 2;
        int tx = g_ui.S(18);
        g_ui.rcTrafficClose = {tx, ty, tx + d, ty + d};
        g_ui.rcTrafficMin   = {tx + d + gap, ty, tx + d * 2 + gap, ty + d};
        g_ui.rcTrafficMax   = {tx + (d + gap) * 2, ty, tx + d * 3 + gap * 2, ty + d};
        g_ui.rcTrafficGroup = {tx - 4, ty - 4, g_ui.rcTrafficMax.right + 4, ty + d + 4};

        COLORREF inactiveCol = p.isDark ? RGB(0x46, 0x46, 0x50) : RGB(0xCE, 0xCE, 0xD4);
        COLORREF cClose = (g_ui.windowActive || g_ui.hoverTraffic) ? RGB(0xFF, 0x5F, 0x57) : inactiveCol;
        COLORREF cMin   = (g_ui.windowActive || g_ui.hoverTraffic) ? RGB(0xFE, 0xBC, 0x2E) : inactiveCol;
        COLORREF cMax   = (g_ui.windowActive || g_ui.hoverTraffic) ? RGB(0x28, 0xC8, 0x40) : inactiveCol;

        auto drawDot = [&](const RECT& r, COLORREF fill, int kind) {
            SolidBrush br(ToGdip(fill));
            g.FillEllipse(&br, static_cast<REAL>(r.left), static_cast<REAL>(r.top),
                          static_cast<REAL>(d), static_cast<REAL>(d));
            Pen bd(Color(45, 0, 0, 0), 0.8f);
            g.DrawEllipse(&bd, static_cast<REAL>(r.left), static_cast<REAL>(r.top),
                          static_cast<REAL>(d), static_cast<REAL>(d));
            if (g_ui.hoverTraffic) {
                Pen sym(Color(210, 55, 25, 20), 1.3f);
                REAL cx = (r.left + r.right) * 0.5f;
                REAL cy = (r.top + r.bottom) * 0.5f;
                REAL s = static_cast<REAL>(g_ui.S(3));
                if (kind == 0) {
                    g.DrawLine(&sym, cx - s, cy - s, cx + s, cy + s);
                    g.DrawLine(&sym, cx + s, cy - s, cx - s, cy + s);
                } else if (kind == 1) {
                    g.DrawLine(&sym, cx - s, cy, cx + s, cy);
                } else {
                    g.DrawLine(&sym, cx - s, cy, cx + s, cy);
                    g.DrawLine(&sym, cx, cy - s, cx, cy + s);
                }
            }
        };
        drawDot(g_ui.rcTrafficClose, cClose, 0);
        drawDot(g_ui.rcTrafficMin, cMin, 1);
        drawDot(g_ui.rcTrafficMax, cMax, 2);

        // 应用标题
        int titleX = g_ui.rcTrafficMax.right + g_ui.S(18);
        HGDIOBJ of = SelectObject(mem, g_ui.fontTitle);
        SetTextColor(mem, p.text);
        RECT tr{titleX, 0, titleX + g_ui.S(110), topH};
        DrawTextW(mem, L"PlutoRadar", -1, &tr, DT_LEFT | DT_VCENTER | DT_SINGLELINE);

        int vx = titleX + g_ui.S(92);
        int vw = g_ui.S(46);
        int vh = g_ui.S(20);
        int vy = (topH - vh) / 2;
        FillRoundRect(g, static_cast<REAL>(vx), static_cast<REAL>(vy),
                      static_cast<REAL>(vw), static_cast<REAL>(vh),
                      static_cast<REAL>(g_ui.S(6)), ToGdip(p.cardBg));
        DrawRoundRect(g, static_cast<REAL>(vx), static_cast<REAL>(vy),
                      static_cast<REAL>(vw), static_cast<REAL>(vh),
                      static_cast<REAL>(g_ui.S(6)), ToGdip(p.borderSoft));
        SelectObject(mem, g_ui.fontMonoSmall);
        SetTextColor(mem, p.textMuted);
        RECT vr{vx, vy, vx + vw, vy + vh};
        DrawTextW(mem, L"v0.2", -1, &vr, DT_CENTER | DT_VCENTER | DT_SINGLELINE);

        // 居中设备与连接状态毛玻璃胶囊
        const ProtocolSpec& spec = GetProtocolSpec(g_ui.currentProtocolId);
        std::wstring centerTxt = std::wstring(spec.shortName) + L"  ·  " +
                                 g_ui.deviceText + L"  ·  " + g_ui.statusText;
        int cpW = g_ui.S(340);
        int cpH = g_ui.S(28);
        int cpX = (W - cpW) / 2;
        int cpY = (topH - cpH) / 2;
        FillRoundRect(g, static_cast<REAL>(cpX), static_cast<REAL>(cpY),
                      static_cast<REAL>(cpW), static_cast<REAL>(cpH),
                      static_cast<REAL>(cpH) * 0.5f, ToGdip(p.cardBg));
        DrawRoundRect(g, static_cast<REAL>(cpX), static_cast<REAL>(cpY),
                      static_cast<REAL>(cpW), static_cast<REAL>(cpH),
                      static_cast<REAL>(cpH) * 0.5f, ToGdip(p.borderSoft));

        SolidBrush stDot(ToGdip(g_ui.statusOnline ? p.success : p.danger));
        REAL sd = static_cast<REAL>(g_ui.S(7));
        g.FillEllipse(&stDot, static_cast<REAL>(cpX + g_ui.S(12)),
                      static_cast<REAL>(cpY) + (static_cast<REAL>(cpH) - sd) * 0.5f, sd, sd);
        SelectObject(mem, g_ui.fontSmall);
        SetTextColor(mem, p.textMuted);
        RECT cr{cpX + g_ui.S(26), cpY, cpX + cpW - g_ui.S(10), cpY + cpH};
        DrawTextW(mem, centerTxt.c_str(), -1, &cr, DT_LEFT | DT_VCENTER | DT_SINGLELINE | DT_END_ELLIPSIS);

        // 右侧两个 macOS 标题栏按钮：[运行中/已暂停] + [深色/浅色]
        int btnH = g_ui.S(28);
        int btnY = (topH - btnH) / 2;
        int themeW = g_ui.S(72);
        int actW = g_ui.S(86);
        int themeX = W - g_ui.S(16) - themeW;
        int actX = themeX - g_ui.S(8) - actW;
        g_ui.rcBtnThemeToggle = {themeX, btnY, themeX + themeW, btnY + btnH};
        g_ui.rcBtnActiveToggle = {actX, btnY, actX + actW, btnY + btnH};

        bool active = g_ui.engine ? g_ui.engine->isActivated() : true;
        auto drawTitlePill = [&](const RECT& r, const wchar_t* label, bool hov, COLORREF dotCol, bool hasDot) {
            FillRoundRect(g, static_cast<REAL>(r.left), static_cast<REAL>(r.top),
                          static_cast<REAL>(r.right - r.left), static_cast<REAL>(r.bottom - r.top),
                          static_cast<REAL>(g_ui.S(8)), ToGdip(hov ? p.cardHover : p.cardBg));
            DrawRoundRect(g, static_cast<REAL>(r.left), static_cast<REAL>(r.top),
                          static_cast<REAL>(r.right - r.left), static_cast<REAL>(r.bottom - r.top),
                          static_cast<REAL>(g_ui.S(8)), ToGdip(hov ? p.accent : p.borderSoft));
            if (hasDot) {
                SolidBrush db(ToGdip(dotCol));
                REAL dsz = static_cast<REAL>(g_ui.S(7));
                g.FillEllipse(&db, static_cast<REAL>(r.left + g_ui.S(11)),
                              static_cast<REAL>(r.top) + (static_cast<REAL>(r.bottom - r.top) - dsz) * 0.5f,
                              dsz, dsz);
            }
            SelectObject(mem, g_ui.fontSmall);
            SetTextColor(mem, p.text);
            RECT tr2{r.left + (hasDot ? g_ui.S(22) : 0), r.top, r.right, r.bottom};
            DrawTextW(mem, label, -1, &tr2, (hasDot ? DT_LEFT : DT_CENTER) | DT_VCENTER | DT_SINGLELINE);
        };

        drawTitlePill(g_ui.rcBtnActiveToggle, active ? L"转发中" : L"已暂停",
                      g_ui.hoverTitleBtn == 1, active ? p.success : p.warning, true);
        drawTitlePill(g_ui.rcBtnThemeToggle, g_ui.darkMode ? L"浅色" : L"深色",
                      g_ui.hoverTitleBtn == 2, p.accent, false);

        SelectObject(mem, of);
    }

    // ---- 3) macOS 分段控制器（Segmented Control: 设备 | 区域 | 输出 | 视图）----
    const int pad = g_ui.S(16);
    {
        REAL sx = static_cast<REAL>(pad);
        REAL sy = static_cast<REAL>(topH + g_ui.S(12));
        REAL sw = static_cast<REAL>(sideW - pad * 2);
        REAL sh = static_cast<REAL>(g_ui.S(32));
        FillRoundRect(g, sx, sy, sw, sh, static_cast<REAL>(g_ui.S(9)), ToGdip(p.segTrackBg));
        DrawRoundRect(g, sx, sy, sw, sh, static_cast<REAL>(g_ui.S(9)), ToGdip(p.borderSoft));

        static const wchar_t* kTabs[4] = {L"设备", L"区域", L"输出", L"视图"};
        REAL cellW = (sw - 4.0f) / 4.0f;
        HGDIOBJ of = SelectObject(mem, g_ui.fontUi);
        for (int i = 0; i < 4; ++i) {
            REAL cx = sx + 2.0f + cellW * static_cast<REAL>(i);
            bool sel = (i == g_ui.activeTab);
            bool hov = (i == g_ui.hoverTab && !sel);
            if (sel) {
                FillRoundRect(g, cx, sy + 2.0f, cellW, sh - 4.0f,
                              static_cast<REAL>(g_ui.S(7)), ToGdip(p.segThumbBg));
                DrawRoundRect(g, cx, sy + 2.0f, cellW, sh - 4.0f,
                              static_cast<REAL>(g_ui.S(7)), ToGdip(p.border, 150));
            } else if (hov) {
                FillRoundRect(g, cx, sy + 2.0f, cellW, sh - 4.0f,
                              static_cast<REAL>(g_ui.S(7)), ToGdip(p.cardHover, 120));
            }
            SelectObject(mem, sel ? g_ui.fontBold : g_ui.fontSmall);
            SetTextColor(mem, sel ? p.text : p.textMuted);
            RECT tr{static_cast<int>(cx), static_cast<int>(sy),
                    static_cast<int>(cx + cellW), static_cast<int>(sy + sh)};
            DrawTextW(mem, kTabs[i], -1, &tr, DT_CENTER | DT_VCENTER | DT_SINGLELINE);
        }
        SelectObject(mem, of);
    }

    // ---- 4) macOS System Settings 分组圆角卡片 ----
    {
        auto drawGroupCard = [&](int yOff, int ch) {
            REAL cx = static_cast<REAL>(pad);
            REAL cy = static_cast<REAL>(topH + segAreaH + g_ui.S(6) + yOff);
            REAL cw = static_cast<REAL>(sideW - pad * 2);
            REAL chF = static_cast<REAL>(ch);
            REAL rad = static_cast<REAL>(g_ui.S(11));
            FillRoundRect(g, cx, cy, cw, chF, rad, ToGdip(p.cardBg));
            DrawRoundRect(g, cx, cy, cw, chF, rad, ToGdip(p.borderSoft));
        };

        if (g_ui.activeTab == 0) {
            drawGroupCard(0, g_ui.S(144));
            drawGroupCard(g_ui.S(156), g_ui.S(192));
        } else if (g_ui.activeTab == 1) {
            drawGroupCard(0, g_ui.S(242));
            drawGroupCard(g_ui.S(254), g_ui.S(120));
        } else if (g_ui.activeTab == 2) {
            drawGroupCard(0, g_ui.S(114));
            drawGroupCard(g_ui.S(126), g_ui.S(96));
        } else if (g_ui.activeTab == 3) {
            drawGroupCard(0, g_ui.S(142));
            drawGroupCard(g_ui.S(154), g_ui.S(192));
        }
    }

    // ---- 5) 底部日志栏标题 ----
    {
        HGDIOBJ of = SelectObject(mem, g_ui.fontSmall);
        SetTextColor(mem, p.textMuted);
        RECT lr{g_ui.S(16), botY, g_ui.S(160), botY + logHeadH};
        DrawTextW(mem, L"运行日志", -1, &lr, DT_LEFT | DT_VCENTER | DT_SINGLELINE);
        SelectObject(mem, of);
    }

    // ---- 6) 右下角 macOS 遥测指标卡片 ----
    {
        static const wchar_t* kModeNames[3] = {L"广播输出", L"触摸转发", L"仅调试"};
        int modeIdx = 1;
        int bcastPort = 8088;
        if (g_ui.engine) {
            modeIdx = std::max(0, std::min(2, g_ui.engine->config.mode - 1));
            bcastPort = g_ui.engine->config.port;
        }
        const ProtocolSpec& spec = GetProtocolSpec(g_ui.currentProtocolId);

        int sx = logW + g_ui.S(14);
        int sw = statW - g_ui.S(28);
        int sy = botY + g_ui.S(14);
        int cardW = (sw - g_ui.S(10)) / 2;
        int cardH = g_ui.S(54);

        auto drawMetric = [&](int x, int y, int cw, int ch, const wchar_t* title, const std::wstring& val, bool mono) {
            FillRoundRect(g, static_cast<REAL>(x), static_cast<REAL>(y),
                          static_cast<REAL>(cw), static_cast<REAL>(ch),
                          static_cast<REAL>(g_ui.S(9)), ToGdip(p.cardBg));
            DrawRoundRect(g, static_cast<REAL>(x), static_cast<REAL>(y),
                          static_cast<REAL>(cw), static_cast<REAL>(ch),
                          static_cast<REAL>(g_ui.S(9)), ToGdip(p.borderSoft));
            HGDIOBJ of = SelectObject(mem, g_ui.fontHint);
            SetTextColor(mem, p.textMuted);
            RECT r1{x + g_ui.S(10), y + g_ui.S(8), x + cw - g_ui.S(8), y + g_ui.S(24)};
            DrawTextW(mem, title, -1, &r1, DT_LEFT | DT_SINGLELINE);
            SelectObject(mem, mono ? g_ui.fontMono : g_ui.fontBold);
            SetTextColor(mem, p.text);
            RECT r2{x + g_ui.S(10), y + g_ui.S(26), x + cw - g_ui.S(8), y + ch - g_ui.S(6)};
            DrawTextW(mem, val.c_str(), -1, &r2, DT_LEFT | DT_SINGLELINE | DT_END_ELLIPSIS);
            SelectObject(mem, of);
        };

        drawMetric(sx, sy, cardW, cardH, L"点云数", std::to_wstring(g_ui.lastPointCount), true);
        drawMetric(sx + cardW + g_ui.S(10), sy, cardW, cardH, L"渲染帧率",
                   std::to_wstring(g_ui.currentFps) + L" FPS", true);
        drawMetric(sx, sy + cardH + g_ui.S(10), cardW, cardH, L"当前协议", spec.shortName, false);
        drawMetric(sx + cardW + g_ui.S(10), sy + cardH + g_ui.S(10), cardW, cardH,
                   (std::wstring(L"端口 ") + std::to_wstring(bcastPort)).c_str(),
                   kModeNames[modeIdx], false);

        HGDIOBJ of = SelectObject(mem, g_ui.fontHint);
        SetTextColor(mem, p.textDim);
        RECT fr{sx, H - g_ui.S(30), sx + sw, H - g_ui.S(10)};
        DrawTextW(mem, L"PlutoRadar · Ctrl+Alt+R 快捷启停", -1, &fr, DT_LEFT | DT_VCENTER | DT_SINGLELINE);
        SelectObject(mem, of);
    }

    BitBlt(dc, 0, 0, W, H, mem, 0, 0, SRCCOPY);
    SelectObject(mem, oldBmp);
    DeleteObject(bmp);
    DeleteDC(mem);
    EndPaint(hwnd, &ps);
}

// ==================== 命令与交互处理 ====================

void HandleCommand(WORD id, WORD code) {
    if (!g_ui.engine) return;

    if (id == ID_SELECT_RADAR && code == CBN_SELCHANGE) {
        int sel = static_cast<int>(SendMessageW(Ctrl(ID_SELECT_RADAR), CB_GETCURSEL, 0, 0));
        g_ui.engine->selected = sel;
        RefreshFormFields();
        InvalidateRect(g_ui.canvas, nullptr, FALSE);
        return;
    }

    if (id == ID_MODE && code == CBN_SELCHANGE) {
        int sel = static_cast<int>(SendMessageW(Ctrl(ID_MODE), CB_GETCURSEL, 0, 0));
        int protoId = sel + 1;
        const ProtocolSpec& spec = GetProtocolSpec(protoId);
        UpdateProtocolHint(protoId);
        // 切换协议时若端口为旧默认端口则自动推荐新默认端口；切到内置模拟雷达时自动补 127.0.0.1
        std::string curPort = Trim(ToUtf8(GetCtrlText(ID_PORT)));
        bool isKnownDefault = curPort.empty();
        for (const ProtocolSpec& s : AllProtocols()) {
            if (std::to_string(s.defaultPort) == curPort) isKnownDefault = true;
        }
        if (isKnownDefault) {
            SetCtrlText(ID_PORT, std::to_wstring(spec.defaultPort));
        }
        if (spec.transport == TransportKind::Simulator && Trim(ToUtf8(GetCtrlText(ID_IP))).empty()) {
            SetCtrlText(ID_IP, L"127.0.0.1");
        }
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
        int mode = static_cast<int>(SendMessageW(Ctrl(ID_MODE), CB_GETCURSEL, 0, 0)) + 1;
        const ProtocolSpec& spec = GetProtocolSpec(mode);
        std::string ip = Trim(ToUtf8(GetCtrlText(ID_IP)));
        std::string portStr = Trim(ToUtf8(GetCtrlText(ID_PORT)));

        if (spec.transport == TransportKind::Simulator) {
            if (ip.empty()) ip = "127.0.0.1";
            if (portStr.empty()) portStr = "2112";
        } else {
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
        }

        int angle = GetSliderVal(ID_ROTATE);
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
            MessageBoxW(g_ui.main, L"交互区域 宽 与 高 需大于0!", L"错误", MB_OK | MB_ICONERROR);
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
        SetSliderVal(ID_SCALE, 50);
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

// ==================== 主窗口过程（含无边框 macOS 标题栏命中测试） ====================

LRESULT CALLBACK MainProc(HWND hwnd, UINT msg, WPARAM wp, LPARAM lp) {
    switch (msg) {
    case WM_NCCALCSIZE:
        if (wp == TRUE) {
            auto* ncp = reinterpret_cast<NCCALCSIZE_PARAMS*>(lp);
            int frameX = GetSystemMetrics(SM_CXSIZEFRAME) + GetSystemMetrics(SM_CXPADDEDBORDER);
            int frameY = GetSystemMetrics(SM_CYSIZEFRAME) + GetSystemMetrics(SM_CXPADDEDBORDER);
            if (IsZoomed(hwnd)) {
                ncp->rgrc[0].left += frameX;
                ncp->rgrc[0].top += frameY;
                ncp->rgrc[0].right -= frameX;
                ncp->rgrc[0].bottom -= frameY;
            } else {
                ncp->rgrc[0].left += frameX;
                ncp->rgrc[0].right -= frameX;
                ncp->rgrc[0].bottom -= frameY;
            }
            return 0;
        }
        break;

    case WM_NCHITTEST: {
        POINT pt{GET_X_LPARAM(lp), GET_Y_LPARAM(lp)};
        ScreenToClient(hwnd, &pt);
        RECT rc{};
        GetClientRect(hwnd, &rc);

        if (!IsZoomed(hwnd)) {
            const int b = g_ui.S(6);
            bool left   = pt.x < b;
            bool right  = pt.x >= rc.right - b;
            bool top    = pt.y < b;
            bool bottom = pt.y >= rc.bottom - b;
            if (top && left)     return HTTOPLEFT;
            if (top && right)    return HTTOPRIGHT;
            if (bottom && left)  return HTBOTTOMLEFT;
            if (bottom && right) return HTBOTTOMRIGHT;
            if (top)             return HTTOP;
            if (bottom)          return HTBOTTOM;
            if (left)            return HTLEFT;
            if (right)           return HTRIGHT;
        }

        if (pt.y < g_ui.S(52)) {
            if (PtInRect(&g_ui.rcTrafficGroup, pt) ||
                PtInRect(&g_ui.rcBtnActiveToggle, pt) ||
                PtInRect(&g_ui.rcBtnThemeToggle, pt)) {
                return HTCLIENT;
            }
            return HTCAPTION;
        }
        return HTCLIENT;
    }

    case WM_ACTIVATE:
        g_ui.windowActive = (LOWORD(wp) != WA_INACTIVE);
        InvalidateTitleBar();
        return 0;

    case WM_CREATE: {
        g_ui.main = hwnd;
        g_ui.dpi = GetDpiForWindow(hwnd);
        if (g_ui.dpi == 0) g_ui.dpi = 96;

        ApplyWindowChromeAttributes(hwnd);
        InitResources();

        g_ui.iconBig = reinterpret_cast<HICON>(LoadImageW(g_ui.hInst, MAKEINTRESOURCEW(1),
                                                          IMAGE_ICON, 32, 32, LR_DEFAULTCOLOR));
        g_ui.iconSmall = reinterpret_cast<HICON>(LoadImageW(g_ui.hInst, MAKEINTRESOURCEW(1),
                                                            IMAGE_ICON, 16, 16, LR_DEFAULTCOLOR));
        if (g_ui.iconBig) SendMessageW(hwnd, WM_SETICON, ICON_BIG, reinterpret_cast<LPARAM>(g_ui.iconBig));
        if (g_ui.iconSmall) SendMessageW(hwnd, WM_SETICON, ICON_SMALL, reinterpret_cast<LPARAM>(g_ui.iconSmall));

        g_ui.canvas = CreateWindowExW(0, L"RadarCanvas", nullptr, WS_CHILD | WS_VISIBLE,
                                      0, 0, 100, 100, hwnd, nullptr, g_ui.hInst, nullptr);

        // ---- Tab 0: 设备 ----
        MakeFieldLabel(0, ID_LBL_BASE + 0, L"当前雷达");
        HWND cbRadar = MakeCtrl(0, ID_SELECT_RADAR, L"ComboBox", nullptr, CBS_DROPDOWNLIST | WS_VSCROLL);
        ApplyControlTheme(cbRadar, true);
        MakeOwnerBtn(0, ID_ADD_RADAR, L"＋", BtnStyle::Icon);
        MakeOwnerBtn(0, ID_DELETE_RADAR, L"－", BtnStyle::Icon);

        MakeFieldLabel(0, ID_LBL_BASE + 1, L"设备名称");
        MakeEdit(0, ID_NAME);

        MakeFieldLabel(0, ID_LBL_BASE + 4, L"雷达协议 / 型号");
        HWND cbMode = MakeCtrl(0, ID_MODE, L"ComboBox", nullptr, CBS_DROPDOWNLIST | WS_VSCROLL);
        ApplyControlTheme(cbMode, true);
        for (const ProtocolSpec& spec : AllProtocols()) {
            SendMessageW(cbMode, CB_ADDSTRING, 0, reinterpret_cast<LPARAM>(spec.displayName));
        }
        SendMessageW(cbMode, CB_SETCURSEL, 1, 0);
        MakeHintLabel(0, ID_PROTO_HINT, GetProtocolSpec(RadarProtocol::Sdkeli).hint);

        MakeFieldLabel(0, ID_LBL_BASE + 2, L"IP 地址");
        MakeFieldLabel(0, ID_LBL_BASE + 3, L"端口");
        HWND edIp = MakeEdit(0, ID_IP);
        HWND edPort = MakeEdit(0, ID_PORT);
        SetWindowSubclass(edIp, IpEditSubclassProc, 1, 0);
        SetWindowSubclass(edPort, PortEditSubclassProc, 1, 0);

        MakeOwnerBtn(0, ID_APPLY_RADAR, L"应用并连接雷达", BtnStyle::Accent);

        // ---- Tab 1: 区域 ----
        MakeHintLabel(1, ID_LBL_BASE + 10, L"映射到投影 / 屏幕画面的物理像素矩形范围。");
        MakeFieldLabel(1, ID_LBL_BASE + 11, L"起点 X");
        MakeFieldLabel(1, ID_LBL_BASE + 12, L"起点 Y");
        MakeEdit(1, ID_RECT_X);
        MakeEdit(1, ID_RECT_Y);
        MakeFieldLabel(1, ID_LBL_BASE + 13, L"宽度");
        MakeFieldLabel(1, ID_LBL_BASE + 14, L"高度");
        MakeEdit(1, ID_RECT_W);
        MakeEdit(1, ID_RECT_H);
        MakeOwnerBtn(1, ID_APPLY_RECT, L"应用交互区域", BtnStyle::Secondary);

        MakeFieldLabel(1, ID_LBL_BASE + 15, L"标定点坐标读数");
        MakeEdit(1, ID_CORRECT_X, true);
        MakeEdit(1, ID_CORRECT_Y, true);
        MakeHintLabel(1, ID_LBL_BASE + 16, L"在右侧画布左键拖动读取坐标，右键依次采集 4 个角点。");

        // ---- Tab 2: 输出 ----
        MakeFieldLabel(2, ID_LBL_BASE + 20, L"输出运行模式");
        HWND cbRun = MakeCtrl(2, ID_RUN_MODE, L"ComboBox", nullptr, CBS_DROPDOWNLIST | WS_VSCROLL);
        ApplyControlTheme(cbRun, true);
        SendMessageW(cbRun, CB_ADDSTRING, 0, reinterpret_cast<LPARAM>(L"1 - UDP 广播模式 (8088)"));
        SendMessageW(cbRun, CB_ADDSTRING, 0, reinterpret_cast<LPARAM>(L"2 - 触摸转发 (鼠标 + TUIO 3333)"));
        SendMessageW(cbRun, CB_ADDSTRING, 0, reinterpret_cast<LPARAM>(L"3 - 仅调试显示 (不外发)"));
        SendMessageW(cbRun, CB_SETCURSEL, 1, 0);
        MakeHintLabel(2, ID_LBL_BASE + 21, L"模式 2 同时驱动系统鼠标与标准 OSC/TUIO 1.1 光标。");

        MakeMacSwitch(2, ID_AUTORUN, L"开机自动启动");
        MakeHintLabel(2, ID_LBL_BASE + 22, L"写入当前用户启动项，无需管理员权限。");

        // ---- Tab 3: 视图 ----
        MakeFieldLabel(3, ID_LBL_BASE + 30, L"安装旋转角度");
        HWND rotVal = MakeCtrl(3, ID_ROTATE_TEXT, L"Static", L"0°", SS_RIGHT, g_ui.fontMonoSmall);
        g_ui.monoLabels.push_back(rotVal);
        g_ui.cardLabels.push_back(rotVal);
        MakeMacSlider(3, ID_ROTATE, 0, 359, 0);

        MakeFieldLabel(3, ID_LBL_BASE + 31, L"视图缩放");
        HWND sclVal = MakeCtrl(3, ID_SCALE_TEXT, L"Static", L"50", SS_RIGHT, g_ui.fontMonoSmall);
        g_ui.monoLabels.push_back(sclVal);
        g_ui.cardLabels.push_back(sclVal);
        MakeMacSlider(3, ID_SCALE, 1, 100, 50);

        MakeMacSwitch(3, ID_FLIP_X, L"水平翻转");
        MakeMacSwitch(3, ID_FLIP_Y, L"上下翻转");
        MakeOwnerBtn(3, ID_RESET_VIEW, L"重置画布视图", BtnStyle::Secondary);
        MakeHintLabel(3, ID_LBL_BASE + 32, L"仅重置原点与缩放，不修改雷达参数。");

        // ---- 固定按钮与日志 ----
        MakeOwnerBtn(-1, ID_CALIB, L"标定网格", BtnStyle::Accent);
        MakeOwnerBtn(-1, ID_SAVE, L"保存配置", BtnStyle::Secondary);
        MakeOwnerBtn(-1, ID_CLEAR_LOG, L"清空", BtnStyle::Link);

        HWND logEdit = MakeCtrl(-1, ID_LOG, L"Edit", L"",
                                ES_MULTILINE | ES_READONLY | WS_VSCROLL | ES_AUTOVSCROLL,
                                g_ui.fontMonoSmall);
        ApplyControlTheme(logEdit, false);

        g_ui.checkStates[ID_AUTORUN] = IsAutoStartEnabled(L"雷达引擎");

        RECT cr{};
        GetClientRect(hwnd, &cr);
        LayoutAllControls(cr.right, cr.bottom);
        SetActiveTab(0);

        g_ui.engine = std::make_unique<Engine>(
            [](const std::wstring& s) {
                if (g_ui.main) {
                    PostMessageW(g_ui.main, WM_APP_LOG, 0, reinterpret_cast<LPARAM>(new std::wstring(s)));
                }
            },
            [](bool online, const std::wstring& st) {
                if (g_ui.main) {
                    auto* payload = new StatusPayload{online, st};
                    PostMessageW(g_ui.main, WM_APP_STATUS, 0, reinterpret_cast<LPARAM>(payload));
                }
            });

        g_ui.engine->setScreenSize(static_cast<float>(GetSystemMetrics(SM_CXSCREEN)),
                                   static_cast<float>(GetSystemMetrics(SM_CYSCREEN)));
        g_ui.engine->initialize();

        RefreshRadarCombo();
        RefreshFormFields();

        g_ui.hotkeys.regist(hwnd, HotkeyMod::Ctrl | HotkeyMod::Alt, 'R', []() {
            if (g_ui.engine) g_ui.engine->toggleActivate();
            InvalidateTitleBar();
            if (g_ui.canvas) InvalidateRect(g_ui.canvas, nullptr, FALSE);
        });
        InitTray(hwnd);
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
            InvalidateTitleBar();
        }
        return 0;
    }

    case WM_APP_SLIDER_CHG: {
        int id = static_cast<int>(wp);
        int val = static_cast<int>(lp);
        if (id == ID_ROTATE) {
            SetCtrlText(ID_ROTATE_TEXT, std::to_wstring(val) + L"°");
            if (g_ui.engine) g_ui.engine->setRadarAngle(g_ui.engine->selected, val);
        } else if (id == ID_SCALE) {
            SetCtrlText(ID_SCALE_TEXT, std::to_wstring(val));
            if (g_ui.canvas) InvalidateRect(g_ui.canvas, nullptr, FALSE);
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
            InvalidateTitleBar();
            if (g_ui.canvas) InvalidateRect(g_ui.canvas, nullptr, FALSE);
            return 0;
        }
        if (id == IDM_TRAY_THEME) {
            ToggleMacTheme();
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
        POINT pt{GET_X_LPARAM(lp), GET_Y_LPARAM(lp)};
        if (PtInRect(&g_ui.rcTrafficClose, pt)) {
            SendMessageW(hwnd, WM_CLOSE, 0, 0);
            return 0;
        }
        if (PtInRect(&g_ui.rcTrafficMin, pt)) {
            ShowWindow(hwnd, SW_MINIMIZE);
            return 0;
        }
        if (PtInRect(&g_ui.rcTrafficMax, pt)) {
            ShowWindow(hwnd, IsZoomed(hwnd) ? SW_RESTORE : SW_MAXIMIZE);
            return 0;
        }
        if (PtInRect(&g_ui.rcBtnActiveToggle, pt)) {
            if (g_ui.engine) g_ui.engine->toggleActivate();
            InvalidateTitleBar();
            if (g_ui.canvas) InvalidateRect(g_ui.canvas, nullptr, FALSE);
            return 0;
        }
        if (PtInRect(&g_ui.rcBtnThemeToggle, pt)) {
            ToggleMacTheme();
            return 0;
        }

        // macOS 分段控制器点击
        int pad = g_ui.S(16);
        int sideW = g_ui.S(342);
        int topH = g_ui.S(52);
        int sy = topH + g_ui.S(12);
        int sh = g_ui.S(32);
        if (pt.x >= pad && pt.x < sideW - pad && pt.y >= sy && pt.y < sy + sh) {
            int segW = std::max(1, sideW - pad * 2);
            int idx = std::min(3, static_cast<int>((pt.x - pad) * 4 / segW));
            SetActiveTab(idx);
            return 0;
        }
        break;
    }

    case WM_MOUSEMOVE: {
        POINT pt{GET_X_LPARAM(lp), GET_Y_LPARAM(lp)};
        bool needTrack = false;

        bool newTraffic = PtInRect(&g_ui.rcTrafficGroup, pt) != FALSE;
        int newTitleBtn = PtInRect(&g_ui.rcBtnActiveToggle, pt) ? 1
                        : (PtInRect(&g_ui.rcBtnThemeToggle, pt) ? 2 : 0);
        if (newTraffic != g_ui.hoverTraffic || newTitleBtn != g_ui.hoverTitleBtn) {
            g_ui.hoverTraffic = newTraffic;
            g_ui.hoverTitleBtn = newTitleBtn;
            InvalidateTitleBar();
            needTrack = true;
        }

        int pad = g_ui.S(16);
        int sideW = g_ui.S(342);
        int topH = g_ui.S(52);
        int sy = topH + g_ui.S(12);
        int sh = g_ui.S(32);
        int newTab = (pt.x >= pad && pt.x < sideW - pad && pt.y >= sy && pt.y < sy + sh)
                         ? std::min(3, static_cast<int>((pt.x - pad) * 4 / std::max(1, sideW - pad * 2)))
                         : -1;
        if (newTab != g_ui.hoverTab) {
            g_ui.hoverTab = newTab;
            InvalidateSegmentedBar();
            needTrack = true;
        }

        if (needTrack) {
            TRACKMOUSEEVENT tme{sizeof(tme), TME_LEAVE, hwnd, 0};
            TrackMouseEvent(&tme);
        }
        break;
    }

    case WM_MOUSELEAVE:
        if (g_ui.hoverTraffic || g_ui.hoverTitleBtn != 0) {
            g_ui.hoverTraffic = false;
            g_ui.hoverTitleBtn = 0;
            InvalidateTitleBar();
        }
        if (g_ui.hoverTab != -1) {
            g_ui.hoverTab = -1;
            InvalidateSegmentedBar();
        }
        break;

    case WM_DRAWITEM:
        DrawOwnerButton(reinterpret_cast<const DRAWITEMSTRUCT*>(lp));
        return TRUE;

    case WM_CTLCOLORSTATIC: {
        HDC hdc = reinterpret_cast<HDC>(wp);
        HWND ctl = reinterpret_cast<HWND>(lp);
        const MacPalette& p = g_ui.pal();
        if (ctl == Ctrl(ID_LOG)) {
            SetTextColor(hdc, p.textMuted);
            SetBkColor(hdc, p.logBg);
            return reinterpret_cast<LRESULT>(g_ui.brLog);
        }
        if (ctl == Ctrl(ID_CORRECT_X) || ctl == Ctrl(ID_CORRECT_Y)) {
            SetTextColor(hdc, p.textMuted);
            SetBkColor(hdc, p.inputBg);
            return reinterpret_cast<LRESULT>(g_ui.brInput);
        }
        bool inCard = std::find(g_ui.cardLabels.begin(), g_ui.cardLabels.end(), ctl) != g_ui.cardLabels.end();
        bool isDim = std::find(g_ui.dimLabels.begin(), g_ui.dimLabels.end(), ctl) != g_ui.dimLabels.end();
        bool isMuted = std::find(g_ui.mutedLabels.begin(), g_ui.mutedLabels.end(), ctl) != g_ui.mutedLabels.end() ||
                       std::find(g_ui.monoLabels.begin(), g_ui.monoLabels.end(), ctl) != g_ui.monoLabels.end();
        SetTextColor(hdc, isDim ? p.textDim : (isMuted ? p.textMuted : p.text));
        SetBkColor(hdc, inCard ? p.cardBg : p.sidebarBg);
        return reinterpret_cast<LRESULT>(inCard ? g_ui.brCard : g_ui.brSidebar);
    }

    case WM_CTLCOLOREDIT:
    case WM_CTLCOLORLISTBOX: {
        HDC hdc = reinterpret_cast<HDC>(wp);
        const MacPalette& p = g_ui.pal();
        SetTextColor(hdc, p.text);
        SetBkColor(hdc, p.inputBg);
        return reinterpret_cast<LRESULT>(g_ui.brInput);
    }

    case WM_ERASEBKGND:
        return 1;

    case WM_GETMINMAXINFO: {
        auto* mmi = reinterpret_cast<MINMAXINFO*>(lp);
        mmi->ptMinTrackSize.x = g_ui.S(1120);
        mmi->ptMinTrackSize.y = g_ui.S(700);
        return 0;
    }

    case WM_SIZE:
        if (wp != SIZE_MINIMIZED) {
            LayoutAllControls(LOWORD(lp), HIWORD(lp));
            InvalidateRect(hwnd, nullptr, FALSE);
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
    ULONG_PTR gdipToken = 0;
    Gdiplus::GdiplusStartupInput gdipInput;
    Gdiplus::GdiplusStartup(&gdipToken, &gdipInput, nullptr);

    g_ui.hInst = hInstance;

    INITCOMMONCONTROLSEX icc{sizeof(icc), ICC_STANDARD_CLASSES | ICC_BAR_CLASSES};
    InitCommonControlsEx(&icc);

    WNDCLASSEXW wcMain{};
    wcMain.cbSize = sizeof(wcMain);
    wcMain.lpfnWndProc = MainProc;
    wcMain.hInstance = hInstance;
    wcMain.lpszClassName = L"RadarStudioMain";
    wcMain.hCursor = LoadCursorW(nullptr, IDC_ARROW);
    wcMain.style = CS_DBLCLKS;
    RegisterClassExW(&wcMain);

    WNDCLASSEXW wcCanvas{};
    wcCanvas.cbSize = sizeof(wcCanvas);
    wcCanvas.lpfnWndProc = CanvasProc;
    wcCanvas.hInstance = hInstance;
    wcCanvas.lpszClassName = L"RadarCanvas";
    wcCanvas.hCursor = LoadCursorW(nullptr, IDC_CROSS);
    RegisterClassExW(&wcCanvas);

    WNDCLASSEXW wcSlider{};
    wcSlider.cbSize = sizeof(wcSlider);
    wcSlider.lpfnWndProc = MacSliderProc;
    wcSlider.hInstance = hInstance;
    wcSlider.lpszClassName = L"RadarMacSlider";
    wcSlider.hCursor = LoadCursorW(nullptr, IDC_HAND);
    RegisterClassExW(&wcSlider);

    WNDCLASSEXW wcCalib{};
    wcCalib.cbSize = sizeof(wcCalib);
    wcCalib.lpfnWndProc = CalibOverlayProc;
    wcCalib.hInstance = hInstance;
    wcCalib.lpszClassName = L"RadarCalibOverlay";
    wcCalib.hCursor = LoadCursorW(nullptr, IDC_ARROW);
    RegisterClassExW(&wcCalib);

    HDC hdc = GetDC(nullptr);
    int sysDpi = hdc ? GetDeviceCaps(hdc, LOGPIXELSX) : 96;
    if (hdc) ReleaseDC(nullptr, hdc);
    int initW = MulDiv(1320, sysDpi, 96);
    int initH = MulDiv(840, sysDpi, 96);
    RECT work{};
    SystemParametersInfoW(SPI_GETWORKAREA, 0, &work, 0);
    int maxW = work.right - work.left;
    int maxH = work.bottom - work.top;
    initW = std::min(initW, maxW);
    initH = std::min(initH, maxH);
    int x = work.left + (maxW - initW) / 2;
    int y = work.top + (maxH - initH) / 2;

    HWND hwnd = CreateWindowExW(
        0, L"RadarStudioMain", L"PlutoRadar v0.2",
        WS_OVERLAPPEDWINDOW | WS_CLIPCHILDREN,
        x, y, initW, initH,
        nullptr, nullptr, hInstance, nullptr);
    if (!hwnd) {
        Gdiplus::GdiplusShutdown(gdipToken);
        return 1;
    }

    // 触发一次 WM_NCCALCSIZE 以应用自定义 macOS 标题栏框架
    SetWindowPos(hwnd, nullptr, 0, 0, 0, 0,
                 SWP_FRAMECHANGED | SWP_NOMOVE | SWP_NOSIZE | SWP_NOZORDER | SWP_NOACTIVATE);

    ShowWindow(hwnd, SW_SHOW);
    UpdateWindow(hwnd);

    MSG msg;
    while (GetMessageW(&msg, nullptr, 0, 0) > 0) {
        TranslateMessage(&msg);
        DispatchMessageW(&msg);
    }

    Gdiplus::GdiplusShutdown(gdipToken);
    return static_cast<int>(msg.wParam);
}

}  // namespace plutoradar
