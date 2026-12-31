#include "plutoradar/input.h"

#include <cmath>
#include <limits>

namespace plutoradar {

bool MzMouse::SetPos(int x, int y) {
    return ::SetCursorPos(x, y) != FALSE;
}

bool MzMouse::GetPos(Point& pt) {
    POINT p{};
    if (!::GetCursorPos(&p)) return false;
    pt.x = p.x;
    pt.y = p.y;
    return true;
}

void MzMouse::MouseEvent(uint32_t flags, uint32_t dx, uint32_t dy, uint32_t data) {
    ::mouse_event(flags, dx, dy, data, 0);
}

bool MzMouse::MinLinePoint(const std::vector<Point>& points, const Point& inputPoint,
                           Point& outPoint, int& outIndex, int maxDistance) {
    outPoint = inputPoint;
    outIndex = -1;
    if (points.size() < 2) return false;

    double best = (std::numeric_limits<double>::max)();
    for (size_t i = 0; i + 1 < points.size(); ++i) {
        const Point& a = points[i];
        const Point& b = points[i + 1];
        double vx = static_cast<double>(b.x - a.x);
        double vy = static_cast<double>(b.y - a.y);
        double len2 = vx * vx + vy * vy;
        double t = 0.0;
        if (len2 > 1e-9) {
            t = ((inputPoint.x - a.x) * vx + (inputPoint.y - a.y) * vy) / len2;
            t = std::max(0.0, std::min(1.0, t));
        }
        Point proj(static_cast<int>(std::lround(a.x + vx * t)),
                   static_cast<int>(std::lround(a.y + vy * t)));
        double dx = static_cast<double>(inputPoint.x - proj.x);
        double dy = static_cast<double>(inputPoint.y - proj.y);
        double dist = std::sqrt(dx * dx + dy * dy);
        if (dist < best) {
            best = dist;
            outPoint = proj;
            outIndex = static_cast<int>(i);
        }
    }

    if (outIndex < 0 || best > static_cast<double>(maxDistance)) {
        outIndex = -1;
        return false;
    }
    return true;
}

void MzMouse::mouseDown() {
    Point pt;
    GetPos(pt);
    m_downPoint = pt;
    m_diffPoint = Point(0, 0);
    m_mouseDown = true;
    MouseEvent(MouseEventFlag::LeftDown);
}

int MzMouse::mouseMove(const std::vector<Point>& polyline, const Point& mousePoint,
                       Point& movingPoint, double moveWidth, double moveHeight) {
    Point onLine;
    int index = -1;
    if (!MinLinePoint(polyline, mousePoint, onLine, index)) {
        if (!m_mouseDown) {
            m_checkPointNo = -1;
            return -1;
        }
    } else {
        m_checkPointNo = index;
        if (!m_mouseDown) {
            m_checkedPoint = onLine;
            mouseDown();
        }
    }

    if (!m_mouseDown) return -1;

    int dx = static_cast<int>(std::lround((mousePoint.x - movingPoint.x) * moveWidth));
    int dy = static_cast<int>(std::lround((mousePoint.y - movingPoint.y) * moveHeight));
    if (dx != 0 || dy != 0) {
        Point pt;
        if (GetPos(pt)) {
            SetPos(pt.x + dx, pt.y + dy);
        }
        m_diffPoint = Point(mousePoint.x - m_downPoint.x, mousePoint.y - m_downPoint.y);
    }

    movingPoint = mousePoint;
    return m_checkPointNo;
}

void MzMouse::mouseUpOrLeave() {
    if (m_mouseDown) {
        MouseEvent(MouseEventFlag::LeftUp);
    }
    m_mouseDown = false;
    m_checkPointNo = -1;
}

bool HotkeyManager::regist(HWND hwnd, UINT modifiers, UINT vk, Callback callback) {
    if (!hwnd || !callback) return false;
    int id = m_nextId++;
    if (!::RegisterHotKey(hwnd, id, modifiers, vk)) return false;
    m_callbacks[id] = std::move(callback);
    return true;
}

void HotkeyManager::unregisterAll(HWND hwnd) {
    if (hwnd) {
        for (const auto& kv : m_callbacks) {
            ::UnregisterHotKey(hwnd, kv.first);
        }
    }
    m_callbacks.clear();
}

bool HotkeyManager::dispatch(WPARAM hotkeyId) {
    auto it = m_callbacks.find(static_cast<int>(hotkeyId));
    if (it == m_callbacks.end() || !it->second) return false;
    it->second();
    return true;
}

static const wchar_t* kRunRegSubKey = L"Software\\Microsoft\\Windows\\CurrentVersion\\Run";

bool SetAutoStart(const std::wstring& appName, bool enable) {
    HKEY key = nullptr;
    LONG rc = ::RegOpenKeyExW(HKEY_CURRENT_USER, kRunRegSubKey, 0, KEY_SET_VALUE, &key);
    if (rc != ERROR_SUCCESS) return false;

    bool ok = false;
    if (enable) {
        wchar_t exePath[MAX_PATH] = {};
        DWORD len = ::GetModuleFileNameW(nullptr, exePath, MAX_PATH);
        if (len > 0 && len < MAX_PATH) {
            std::wstring quoted = std::wstring(L"\"") + exePath + L"\"";
            DWORD bytes = static_cast<DWORD>((quoted.size() + 1) * sizeof(wchar_t));
            ok = (::RegSetValueExW(key, appName.c_str(), 0, REG_SZ,
                                   reinterpret_cast<const BYTE*>(quoted.c_str()), bytes) == ERROR_SUCCESS);
        }
    } else {
        LONG del = ::RegDeleteValueW(key, appName.c_str());
        ok = (del == ERROR_SUCCESS || del == ERROR_FILE_NOT_FOUND);
    }

    ::RegCloseKey(key);
    return ok;
}

bool IsAutoStartEnabled(const std::wstring& appName) {
    HKEY key = nullptr;
    LONG rc = ::RegOpenKeyExW(HKEY_CURRENT_USER, kRunRegSubKey, 0, KEY_QUERY_VALUE, &key);
    if (rc != ERROR_SUCCESS) return false;

    DWORD type = 0;
    DWORD size = 0;
    LONG q = ::RegQueryValueExW(key, appName.c_str(), nullptr, &type, nullptr, &size);
    ::RegCloseKey(key);
    return q == ERROR_SUCCESS && (type == REG_SZ || type == REG_EXPAND_SZ) && size > sizeof(wchar_t);
}

}  // namespace plutoradar
