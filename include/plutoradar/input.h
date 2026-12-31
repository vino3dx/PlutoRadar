#pragma once

#include "plutoradar/common.h"

#include <functional>
#include <map>
#include <string>
#include <vector>

namespace plutoradar {

namespace MouseEventFlag {
constexpr uint32_t Move        = 0x0001;
constexpr uint32_t LeftDown    = 0x0002;
constexpr uint32_t LeftUp      = 0x0004;
constexpr uint32_t RightDown   = 0x0008;
constexpr uint32_t RightUp     = 0x0010;
constexpr uint32_t MiddleDown  = 0x0020;
constexpr uint32_t MiddleUp    = 0x0040;
constexpr uint32_t XDown       = 0x0080;
constexpr uint32_t XUp         = 0x0100;
constexpr uint32_t Wheel       = 0x0800;
constexpr uint32_t VirtualDesk = 0x4000;
constexpr uint32_t Absolute    = 0x8000;
}  // namespace MouseEventFlag

// 触摸点 -> 系统鼠标映射（含折线拖拽算法）
class MzMouse {
public:
    static bool SetPos(int x, int y);
    static bool GetPos(Point& pt);
    static void MouseEvent(uint32_t flags, uint32_t dx = 0, uint32_t dy = 0, uint32_t data = 0);

    static bool MinLinePoint(const std::vector<Point>& points, const Point& inputPoint,
                             Point& outPoint, int& outIndex, int maxDistance = 10);

    void mouseDown();
    int mouseMove(const std::vector<Point>& polyline, const Point& mousePoint,
                  Point& movingPoint, double moveWidth = 1.0, double moveHeight = 1.0);
    void mouseUpOrLeave();

    Point downPoint() const { return m_downPoint; }
    Point diffPoint() const { return m_diffPoint; }
    bool isMouseDown() const { return m_mouseDown; }
    int checkPointNo() const { return m_checkPointNo; }

private:
    Point m_downPoint;
    Point m_diffPoint;
    Point m_checkedPoint;
    bool m_mouseDown = false;
    int m_checkPointNo = -1;
};

namespace HotkeyMod {
constexpr UINT Alt      = MOD_ALT;
constexpr UINT Ctrl     = MOD_CONTROL;
constexpr UINT Shift    = MOD_SHIFT;
constexpr UINT Win      = MOD_WIN;
constexpr UINT NoRepeat = MOD_NOREPEAT;
}  // namespace HotkeyMod

class HotkeyManager {
public:
    using Callback = std::function<void()>;

    bool regist(HWND hwnd, UINT modifiers, UINT vk, Callback callback);
    void unregisterAll(HWND hwnd);
    bool dispatch(WPARAM hotkeyId);

private:
    int m_nextId = 0x6000;
    std::map<int, Callback> m_callbacks;
};

// 当前用户开机自启注册表管理（HKCU\Software\Microsoft\Windows\CurrentVersion\Run）
bool SetAutoStart(const std::wstring& appName, bool enable);
bool IsAutoStartEnabled(const std::wstring& appName);

}  // namespace plutoradar
