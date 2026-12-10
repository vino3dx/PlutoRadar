#include "ui.h"

#include "common.h"
#include "engine.h"

#include <commctrl.h>
#include <cwchar>
#include <ctime>
#include <memory>
#include <string>

#pragma comment(lib, "comctl32.lib")

enum {
    ID_LIST = 100,
    ID_ADD, ID_DELETE, ID_APPLY_RADAR, ID_APPLY_RECT, ID_SAVE, ID_CALIB,
    ID_NAME, ID_IP, ID_PORT, ID_MODE, ID_RUNMODE,
    ID_X, ID_Y, ID_W, ID_H,
    ID_ROTATE, ID_SCALE, ID_FLIPX, ID_FLIPY, ID_AUTORUN,
    ID_LOG, ID_ROTATE_TEXT, ID_SCALE_TEXT, ID_STATUS
};

static HWND g_main = nullptr;
static HWND g_canvas = nullptr;
static HWND g_log = nullptr;
static HWND g_calib = nullptr;
static std::unique_ptr<Engine> g_engine;
static HWND g_ctrl[256] = {};

static void setCtrl(int id, HWND h) { g_ctrl[id] = h; }
static HWND ctrl(int id) { return g_ctrl[id]; }

static void applyAppIcon(HWND hwnd) {
    HINSTANCE inst = GetModuleHandle(nullptr);
    HICON big = reinterpret_cast<HICON>(LoadImageW(inst, MAKEINTRESOURCEW(1), IMAGE_ICON,
                                                    32, 32, LR_DEFAULTCOLOR));
    HICON iconSmall = reinterpret_cast<HICON>(LoadImageW(inst, MAKEINTRESOURCEW(1), IMAGE_ICON,
                                                          16, 16, LR_DEFAULTCOLOR));
    if (big) SendMessageW(hwnd, WM_SETICON, ICON_BIG, reinterpret_cast<LPARAM>(big));
    if (iconSmall) SendMessageW(hwnd, WM_SETICON, ICON_SMALL, reinterpret_cast<LPARAM>(iconSmall));
}

static std::wstring getText(int id) {
    HWND h = ctrl(id);
    if (!h) return std::wstring();
    int n = GetWindowTextLengthW(h);
    std::wstring s(static_cast<size_t>(n), L'\0');
    if (n > 0) GetWindowTextW(h, s.data(), n + 1);
    return s;
}

static int getInt(int id, int fallback = 0) {
    std::wstring s = getText(id);
    wchar_t* end = nullptr;
    long v = std::wcstol(s.c_str(), &end, 10);
    return end && *end == L'\0' ? static_cast<int>(v) : fallback;
}

static void logLine(const std::wstring& text) {
    if (!g_log) return;
    SendMessageW(g_log, EM_SETSEL, -1, -1);
    wchar_t buf[64];
    std::wcsftime(buf, 64, L"%m-%d %H:%M:%S ", [] {
        time_t t = time(nullptr);
        return localtime(&t);
    }());
    std::wstring line = std::wstring(buf) + text + L"\r\n";
    SendMessageW(g_log, EM_REPLACESEL, FALSE, reinterpret_cast<LPARAM>(line.c_str()));
    if (GetWindowTextLengthW(g_log) > 20000) {
        std::wstring all = getText(ID_LOG);
        if (all.size() > 10000) SetWindowTextW(g_log, all.substr(all.size() - 10000).c_str());
    }
}

static HWND makeControl(HWND parent, const wchar_t* cls, const wchar_t* text,
                        int id, int x, int y, int w, int h, DWORD style = 0) {
    HWND hwnd = CreateWindowExW(0, cls, text, WS_CHILD | WS_VISIBLE | style,
                                x, y, w, h, parent, reinterpret_cast<HMENU>(static_cast<intptr_t>(id)),
                                GetModuleHandle(nullptr), nullptr);
    return hwnd;
}

static void label(HWND parent, const wchar_t* text, int x, int y, int w, int h = 20) {
    makeControl(parent, L"Static", text, 0, x, y, w, h, SS_LEFT);
}

static void groupBox(HWND parent, const wchar_t* text, int x, int y, int w, int h) {
    makeControl(parent, L"Button", text, 0, x, y, w, h, BS_GROUPBOX);
}

static void addComboItem(HWND h, const wchar_t* text) {
    SendMessageW(h, CB_ADDSTRING, 0, reinterpret_cast<LPARAM>(text));
}

static void refreshList() {
    HWND list = ctrl(ID_LIST);
    if (!list || !g_engine) return;
    SendMessageW(list, LB_RESETCONTENT, 0, 0);
    for (const RadarSetting& r : g_engine->radars) {
        std::wstring text = std::to_wstring(r.id) + L"  " + ToWide(r.name);
        SendMessageW(list, LB_ADDSTRING, 0, reinterpret_cast<LPARAM>(text.c_str()));
    }
    if (!g_engine->radars.empty()) {
        g_engine->selected = 0;
        SendMessageW(list, LB_SETCURSEL, 0, 0);
    }
}

static void refreshFields() {
    if (!g_engine) return;
    int i = g_engine->selected;
    if (i < 0 || i >= static_cast<int>(g_engine->radars.size())) return;
    const RadarSetting& r = g_engine->radars[i];
    SetWindowTextW(ctrl(ID_NAME), ToWide(r.name).c_str());
    SetWindowTextW(ctrl(ID_IP), ToWide(r.ip).c_str());
    SetWindowTextW(ctrl(ID_PORT), ToWide(r.port).c_str());
    SetWindowTextW(ctrl(ID_X), std::to_wstring(r.rect.x).c_str());
    SetWindowTextW(ctrl(ID_Y), std::to_wstring(r.rect.y).c_str());
    SetWindowTextW(ctrl(ID_W), std::to_wstring(r.rect.w).c_str());
    SetWindowTextW(ctrl(ID_H), std::to_wstring(r.rect.h).c_str());
    SendMessageW(ctrl(ID_MODE), CB_SETCURSEL, r.mode - 1, 0);
    SendMessageW(ctrl(ID_RUNMODE), CB_SETCURSEL, g_engine->config.mode - 1, 0);
    SendMessageW(ctrl(ID_ROTATE), TBM_SETPOS, TRUE, r.angle);
    SetWindowTextW(ctrl(ID_ROTATE_TEXT), (std::to_wstring(r.angle) + L"°").c_str());
    SendMessageW(ctrl(ID_FLIPX), BM_SETCHECK, r.flipX ? BST_CHECKED : BST_UNCHECKED, 0);
    SendMessageW(ctrl(ID_FLIPY), BM_SETCHECK, r.flipY ? BST_CHECKED : BST_UNCHECKED, 0);
}

static bool validConfigInput() {
    std::wstring ip = getText(ID_IP);
    if (!IsValidIp(ToUtf8(ip))) { MessageBoxW(g_main, L"IP地址错误!", L"错误", MB_ICONERROR); return false; }
    int port = getInt(ID_PORT);
    if (port <= 0 || port > 65535) { MessageBoxW(g_main, L"端口错误!", L"错误", MB_ICONERROR); return false; }
    if (getInt(ID_W) <= 0 || getInt(ID_H) <= 0) {
        MessageBoxW(g_main, L"交互区域 宽 和 高 需大于0!", L"错误", MB_ICONERROR);
        return false;
    }
    return true;
}

static void onCommand(WORD id) {
    switch (id) {
    case ID_ADD:
        g_engine->addRadar();
        refreshList();
        refreshFields();
        break;
    case ID_DELETE:
        if (g_engine->selected < 0) { MessageBoxW(g_main, L"请选择需要删除的雷达!", L"提示", MB_OK); break; }
        g_engine->deleteRadar(g_engine->selected);
        refreshList();
        refreshFields();
        break;
    case ID_APPLY_RADAR: {
        if (g_engine->selected < 0) { MessageBoxW(g_main, L"未选择雷达!", L"提示", MB_OK); break; }
        if (!validConfigInput()) break;
        int mode = static_cast<int>(SendMessageW(ctrl(ID_MODE), CB_GETCURSEL, 0, 0)) + 1;
        bool fx = SendMessageW(ctrl(ID_FLIPX), BM_GETCHECK, 0, 0) == BST_CHECKED;
        bool fy = SendMessageW(ctrl(ID_FLIPY), BM_GETCHECK, 0, 0) == BST_CHECKED;
        int angle = static_cast<int>(SendMessageW(ctrl(ID_ROTATE), TBM_GETPOS, 0, 0));
        g_engine->applyRadar(g_engine->selected, ToUtf8(getText(ID_NAME)), ToUtf8(getText(ID_IP)),
                             ToUtf8(getText(ID_PORT)), mode, angle, fx, fy);
        break;
    }
    case ID_APPLY_RECT: {
        if (g_engine->selected < 0) { MessageBoxW(g_main, L"请先增加雷达!", L"提示", MB_OK); break; }
        if (!validConfigInput()) break;
        Rect r;
        r.x = getInt(ID_X); r.y = getInt(ID_Y);
        r.w = getInt(ID_W); r.h = getInt(ID_H);
        g_engine->applyRect(g_engine->selected, r);
        break;
    }
    case ID_SAVE:
        g_engine->save();
        break;
    case ID_CALIB:
        if (!g_calib) {
            g_calib = CreateWindowExW(0, L"CalibWindow", L"标定 - 点击雷达画布上的标定点",
                                      WS_OVERLAPPEDWINDOW, 200, 150, 700, 520,
                                      nullptr, nullptr, GetModuleHandle(nullptr), nullptr);
            applyAppIcon(g_calib);
            ShowWindow(g_calib, SW_SHOW);
        }
        break;
    case ID_RUNMODE: {
        int m = static_cast<int>(SendMessageW(ctrl(ID_RUNMODE), CB_GETCURSEL, 0, 0)) + 1;
        g_engine->setRunMode(m);
        break;
    }
    case ID_AUTORUN:
        break;
    default:
        break;
    }
}

static LRESULT CALLBACK CanvasProc(HWND hwnd, UINT msg, WPARAM wp, LPARAM lp) {
    if (msg == WM_PAINT) {
        PAINTSTRUCT ps;
        HDC dc = BeginPaint(hwnd, &ps);
        RECT rc;
        GetClientRect(hwnd, &rc);
        int w = rc.right, h = rc.bottom;
        FillRect(dc, &rc, reinterpret_cast<HBRUSH>(GetSysColorBrush(COLOR_WINDOW)));

        HPEN gridPen = CreatePen(PS_SOLID, 1, GetSysColor(COLOR_3DFACE));
        HPEN oldPen = static_cast<HPEN>(SelectObject(dc, gridPen));
        for (int x = 0; x < w; x += 50) { MoveToEx(dc, x, 0, nullptr); LineTo(dc, x, h); }
        for (int y = 0; y < h; y += 50) { MoveToEx(dc, 0, y, nullptr); LineTo(dc, w, y); }
        SelectObject(dc, oldPen);
        DeleteObject(gridPen);

        HPEN axisPen = CreatePen(PS_SOLID, 1, RGB(120, 120, 120));
        oldPen = static_cast<HPEN>(SelectObject(dc, axisPen));
        MoveToEx(dc, w / 2, 0, nullptr); LineTo(dc, w / 2, h);
        MoveToEx(dc, 0, h / 2, nullptr); LineTo(dc, w, h / 2);
        SelectObject(dc, oldPen);
        DeleteObject(axisPen);

        if (g_engine) {
            float scale = static_cast<float>(SendMessageW(ctrl(ID_SCALE), TBM_GETPOS, 0, 0)) / 50.0f;
            std::vector<PointF> pts = g_engine->viewPoints(g_engine->selected, scale, w, h);
            HBRUSH brush = CreateSolidBrush(RGB(20, 90, 220));
            HBRUSH oldBrush = static_cast<HBRUSH>(SelectObject(dc, brush));
            for (const PointF& p : pts) {
                Ellipse(dc, static_cast<int>(p.x) - 2, static_cast<int>(p.y) - 2,
                        static_cast<int>(p.x) + 2, static_cast<int>(p.y) + 2);
            }
            SelectObject(dc, oldBrush);
            DeleteObject(brush);

            wchar_t buf[128];
            std::swprintf(buf, 128, L"点数: %zu    缩放: %.2f", pts.size(), scale);
            SetTextColor(dc, RGB(40, 40, 40));
            TextOutW(dc, 10, 10, buf, static_cast<int>(std::wcslen(buf)));
        }
        EndPaint(hwnd, &ps);
        return 0;
    }
    if (msg == WM_ERASEBKGND) return 1;
    if (msg == WM_MOUSEWHEEL && g_engine) {
        int delta = GET_WHEEL_DELTA_WPARAM(wp);
        HWND s = ctrl(ID_SCALE);
        int v = static_cast<int>(SendMessageW(s, TBM_GETPOS, 0, 0)) + (delta > 0 ? 2 : -2);
        SendMessageW(s, TBM_SETPOS, TRUE, std::max(10, std::min(500, v)));
        return 0;
    }
    return DefWindowProcW(hwnd, msg, wp, lp);
}

static LRESULT CALLBACK CalibProc(HWND hwnd, UINT msg, WPARAM wp, LPARAM lp) {
    if (msg == WM_PAINT) {
        PAINTSTRUCT ps;
        HDC dc = BeginPaint(hwnd, &ps);
        RECT rc;
        GetClientRect(hwnd, &rc);
        FillRect(dc, &rc, reinterpret_cast<HBRUSH>(GetSysColorBrush(COLOR_WINDOW)));
        HPEN pen = CreatePen(PS_SOLID, 1, RGB(190, 190, 190));
        HPEN old = static_cast<HPEN>(SelectObject(dc, pen));
        for (int x = 0; x < rc.right; x += 40) { MoveToEx(dc, x, 0, nullptr); LineTo(dc, x, rc.bottom); }
        for (int y = 0; y < rc.bottom; y += 40) { MoveToEx(dc, 0, y, nullptr); LineTo(dc, rc.right, y); }
        SelectObject(dc, old);
        DeleteObject(pen);

        if (g_engine) {
            float scale = static_cast<float>(SendMessageW(ctrl(ID_SCALE), TBM_GETPOS, 0, 0)) / 50.0f;
            std::vector<PointF> pts = g_engine->viewPoints(g_engine->selected, scale, rc.right, rc.bottom);
            HBRUSH brush = CreateSolidBrush(RGB(220, 60, 60));
            HBRUSH ob = static_cast<HBRUSH>(SelectObject(dc, brush));
            for (const PointF& p : pts) {
                Ellipse(dc, static_cast<int>(p.x) - 3, static_cast<int>(p.y) - 3,
                        static_cast<int>(p.x) + 3, static_cast<int>(p.y) + 3);
            }
            SelectObject(dc, ob);
            DeleteObject(brush);
        }
        EndPaint(hwnd, &ps);
        return 0;
    }
    if (msg == WM_ERASEBKGND) return 1;
    if (msg == WM_LBUTTONDOWN && g_engine) {
        int x = LOWORD(lp);
        int y = HIWORD(lp);
        g_engine->collectCalibration(g_engine->selected, Point(x, y), Point(x, y));
        InvalidateRect(hwnd, nullptr, TRUE);
        InvalidateRect(g_canvas, nullptr, TRUE);
        return 0;
    }
    if (msg == WM_CLOSE) {
        g_calib = nullptr;
        DestroyWindow(hwnd);
        return 0;
    }
    return DefWindowProcW(hwnd, msg, wp, lp);
}

static LRESULT CALLBACK MainProc(HWND hwnd, UINT msg, WPARAM wp, LPARAM lp) {
    switch (msg) {
    case WM_CREATE: {
        g_main = hwnd;
        applyAppIcon(hwnd);
        InitCommonControls();

        RECT cr;
        GetClientRect(hwnd, &cr);
        int W = cr.right, H = cr.bottom;
        int rightX = 540;

        makeControl(hwnd, L"Static", L"雷达点云预览", 0, 12, 8, 200, 20, SS_LEFT);
        g_canvas = CreateWindowExW(WS_EX_CLIENTEDGE, L"RadarCanvas", nullptr,
                                   WS_CHILD | WS_VISIBLE, 12, 32, rightX - 24, H - 100,
                                   hwnd, nullptr, GetModuleHandle(nullptr), nullptr);

        groupBox(hwnd, L"雷达列表", rightX, 8, W - rightX - 12, 116);
        setCtrl(ID_LIST, makeControl(hwnd, L"ListBox", nullptr, ID_LIST,
                                     rightX + 12, 26, W - rightX - 36, 88,
                                     WS_BORDER | LBS_NOTIFY | LBS_HASSTRINGS | WS_VSCROLL));
        setCtrl(ID_ADD, makeControl(hwnd, L"Button", L"增加", ID_ADD, rightX + 12, 96, 72, 24));
        setCtrl(ID_DELETE, makeControl(hwnd, L"Button", L"删除", ID_DELETE, rightX + 92, 96, 72, 24));

        groupBox(hwnd, L"雷达参数", rightX, 132, W - rightX - 12, 290);
        int y = 152;
        label(hwnd, L"名称", rightX + 12, y + 4, 40);
        setCtrl(ID_NAME, makeControl(hwnd, L"Edit", nullptr, ID_NAME, rightX + 60, y, 180, 22, WS_BORDER | ES_AUTOHSCROLL));
        y += 28;
        label(hwnd, L"IP", rightX + 12, y + 4, 40);
        setCtrl(ID_IP, makeControl(hwnd, L"Edit", nullptr, ID_IP, rightX + 60, y, 120, 22, WS_BORDER | ES_AUTOHSCROLL));
        label(hwnd, L"端口", rightX + 190, y + 4, 40);
        setCtrl(ID_PORT, makeControl(hwnd, L"Edit", nullptr, ID_PORT, rightX + 236, y, 60, 22, WS_BORDER | ES_AUTOHSCROLL));
        y += 28;
        label(hwnd, L"协议", rightX + 12, y + 4, 40);
        setCtrl(ID_MODE, makeControl(hwnd, L"ComboBox", nullptr, ID_MODE, rightX + 60, y, 180, 22, CBS_DROPDOWNLIST | WS_VSCROLL));
        addComboItem(ctrl(ID_MODE), L"1 - Litra 系");
        addComboItem(ctrl(ID_MODE), L"2 - SDKELI 系");
        SendMessageW(ctrl(ID_MODE), CB_SETCURSEL, 1, 0);
        y += 28;
        label(hwnd, L"旋转", rightX + 12, y + 4, 40);
        setCtrl(ID_ROTATE, makeControl(hwnd, L"msctls_trackbar32", nullptr, ID_ROTATE, rightX + 60, y, 130, 22, TBS_HORZ | TBS_AUTOTICKS));
        SendMessageW(ctrl(ID_ROTATE), TBM_SETRANGE, TRUE, MAKELONG(0, 359));
        setCtrl(ID_ROTATE_TEXT, makeControl(hwnd, L"Static", L"0°", ID_ROTATE_TEXT, rightX + 200, y + 4, 50, 20));
        y += 26;
        setCtrl(ID_FLIPX, makeControl(hwnd, L"Button", L"水平翻转", ID_FLIPX, rightX + 60, y, 90, 22, BS_AUTOCHECKBOX));
        setCtrl(ID_FLIPY, makeControl(hwnd, L"Button", L"上下翻转", ID_FLIPY, rightX + 160, y, 90, 22, BS_AUTOCHECKBOX));
        y += 30;
        label(hwnd, L"交互区域", rightX + 12, y + 4, 60);
        setCtrl(ID_X, makeControl(hwnd, L"Edit", nullptr, ID_X, rightX + 80, y, 55, 22, WS_BORDER));
        setCtrl(ID_Y, makeControl(hwnd, L"Edit", nullptr, ID_Y, rightX + 145, y, 55, 22, WS_BORDER));
        setCtrl(ID_W, makeControl(hwnd, L"Edit", nullptr, ID_W, rightX + 210, y, 55, 22, WS_BORDER));
        setCtrl(ID_H, makeControl(hwnd, L"Edit", nullptr, ID_H, rightX + 275, y, 55, 22, WS_BORDER));
        y += 28;
        setCtrl(ID_APPLY_RADAR, makeControl(hwnd, L"Button", L"应用雷达", ID_APPLY_RADAR, rightX + 12, y, 100, 26));
        setCtrl(ID_APPLY_RECT, makeControl(hwnd, L"Button", L"应用区域", ID_APPLY_RECT, rightX + 122, y, 100, 26));
        setCtrl(ID_CALIB, makeControl(hwnd, L"Button", L"标定", ID_CALIB, rightX + 232, y, 80, 26));

        groupBox(hwnd, L"运行", rightX, 430, W - rightX - 12, 78);
        label(hwnd, L"模式", rightX + 12, 450, 40);
        setCtrl(ID_RUNMODE, makeControl(hwnd, L"ComboBox", nullptr, ID_RUNMODE, rightX + 60, 446, 180, 22, CBS_DROPDOWNLIST | WS_VSCROLL));
        addComboItem(ctrl(ID_RUNMODE), L"1 - 广播模式");
        addComboItem(ctrl(ID_RUNMODE), L"2 - 触摸转发");
        addComboItem(ctrl(ID_RUNMODE), L"3 - 仅调试显示");
        SendMessageW(ctrl(ID_RUNMODE), CB_SETCURSEL, 1, 0);
        setCtrl(ID_AUTORUN, makeControl(hwnd, L"Button", L"开机自启", ID_AUTORUN, rightX + 250, 446, 100, 22, BS_AUTOCHECKBOX));
        setCtrl(ID_SAVE, makeControl(hwnd, L"Button", L"保存配置", ID_SAVE, rightX + 12, 476, 100, 24));

        groupBox(hwnd, L"日志", rightX, 516, W - rightX - 12, H - 528);
        setCtrl(ID_LOG, makeControl(hwnd, L"Edit", nullptr, ID_LOG, rightX + 12, 534, W - rightX - 36, H - 550,
                                    WS_BORDER | ES_MULTILINE | ES_READONLY | WS_VSCROLL | ES_AUTOVSCROLL));

        label(hwnd, L"缩放", 12, H - 56, 40);
        setCtrl(ID_SCALE, makeControl(hwnd, L"msctls_trackbar32", nullptr, ID_SCALE, 56, H - 60, 180, 22, TBS_HORZ | TBS_AUTOTICKS));
        SendMessageW(ctrl(ID_SCALE), TBM_SETRANGE, TRUE, MAKELONG(10, 500));
        SendMessageW(ctrl(ID_SCALE), TBM_SETPOS, TRUE, 50);
        setCtrl(ID_SCALE_TEXT, makeControl(hwnd, L"Static", L"50", ID_SCALE_TEXT, 246, H - 56, 40, 20));

        g_engine = std::make_unique<Engine>([](const std::wstring& s) {
            if (g_main) PostMessageW(g_main, WM_APP + 1, 0, reinterpret_cast<LPARAM>(new std::wstring(s)));
        });
        g_engine->initialize();
        refreshList();
        refreshFields();
        SetTimer(hwnd, 1, 40, nullptr);
        return 0;
    }
    case WM_APP + 1: {
        std::unique_ptr<std::wstring> s(reinterpret_cast<std::wstring*>(lp));
        logLine(*s);
        return 0;
    }
    case WM_TIMER:
        if (wp == 1) {
            if (g_engine) g_engine->renderTick();
            InvalidateRect(g_canvas, nullptr, FALSE);
            if (g_calib) InvalidateRect(g_calib, nullptr, FALSE);
        }
        return 0;
    case WM_COMMAND: {
        WORD id = LOWORD(wp);
        WORD code = HIWORD(wp);
        if (id == ID_LIST && code == LBN_SELCHANGE) {
            int sel = static_cast<int>(SendMessageW(ctrl(ID_LIST), LB_GETCURSEL, 0, 0));
            if (g_engine) { g_engine->selected = sel; refreshFields(); }
            InvalidateRect(g_canvas, nullptr, TRUE);
            return 0;
        }
        if (id == ID_ROTATE && code == TB_ENDTRACK) {
            int v = static_cast<int>(SendMessageW(ctrl(ID_ROTATE), TBM_GETPOS, 0, 0));
            SetWindowTextW(ctrl(ID_ROTATE_TEXT), (std::to_wstring(v) + L"°").c_str());
            return 0;
        }
        if (id == ID_SCALE && code == TB_ENDTRACK) {
            int v = static_cast<int>(SendMessageW(ctrl(ID_SCALE), TBM_GETPOS, 0, 0));
            SetWindowTextW(ctrl(ID_SCALE_TEXT), std::to_wstring(v).c_str());
            return 0;
        }
        if (code == BN_CLICKED || code == CBN_SELCHANGE) onCommand(id);
        return 0;
    }
    case WM_SIZE: {
        int w = LOWORD(lp), h = HIWORD(lp);
        if (w > 300 && h > 300) {
            MoveWindow(g_canvas, 12, 32, 514, h - 100, TRUE);
            MoveWindow(ctrl(ID_LOG), LOWORD(lp) - 540 + 12, 534, LOWORD(lp) - 540 - 36, HIWORD(lp) - 550, TRUE);
        }
        return 0;
    }
    case WM_CLOSE:
        KillTimer(hwnd, 1);
        if (g_engine) { g_engine->shutdown(); g_engine.reset(); }
        DestroyWindow(hwnd);
        return 0;
    case WM_DESTROY:
        PostQuitMessage(0);
        return 0;
    default:
        return DefWindowProcW(hwnd, msg, wp, lp);
    }
}

int RunUI(HINSTANCE hInstance) {
    WNDCLASSW wcMain = {};
    wcMain.lpfnWndProc = MainProc;
    wcMain.hInstance = hInstance;
    wcMain.lpszClassName = L"RadarEngineMain";
    wcMain.hCursor = LoadCursor(nullptr, IDC_ARROW);
    wcMain.hbrBackground = reinterpret_cast<HBRUSH>(COLOR_BTNFACE + 1);
    RegisterClassW(&wcMain);

    WNDCLASSW wcCanvas = wcMain;
    wcCanvas.lpfnWndProc = CanvasProc;
    wcCanvas.lpszClassName = L"RadarCanvas";
    wcCanvas.hbrBackground = reinterpret_cast<HBRUSH>(COLOR_WINDOW + 1);
    RegisterClassW(&wcCanvas);

    WNDCLASSW wcCalib = wcMain;
    wcCalib.lpfnWndProc = CalibProc;
    wcCalib.lpszClassName = L"CalibWindow";
    RegisterClassW(&wcCalib);

    HWND hwnd = CreateWindowExW(0, L"RadarEngineMain", L"雷达引擎 C++ 重构版",
                                WS_OVERLAPPEDWINDOW, 80, 60, 1180, 820,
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
