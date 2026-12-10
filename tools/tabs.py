import ctypes, sys, time, struct
from ctypes import wintypes

u = ctypes.windll.user32
gdi = ctypes.windll.gdi32

TITLE = "Radar Studio v0.0.1"

def find():
    hits = []
    @ctypes.WINFUNCTYPE(wintypes.BOOL, wintypes.HWND, wintypes.LPARAM)
    def cb(h, l):
        n = u.GetWindowTextLengthW(h)
        if n:
            b = ctypes.create_unicode_buffer(n + 1)
            u.GetWindowTextW(h, b, n + 1)
            if b.value == TITLE:
                hits.append(h)
        return True
    u.EnumWindows(cb, 0)
    return hits

def rect(h):
    r = wintypes.RECT()
    u.GetWindowRect(h, ctypes.byref(r))
    return r.left, r.top, r.right - r.left, r.bottom - r.top

def activate(h):
    u.SwitchToThisWindow(h, True)
    time.sleep(0.45)
    if u.GetForegroundWindow() != h:
        u.ShowWindow(h, 6)
        time.sleep(0.3)
        u.ShowWindow(h, 9)
        u.SwitchToThisWindow(h, True)
        time.sleep(0.45)
    return u.GetForegroundWindow() == h

class BIH(ctypes.Structure):
    _fields_ = [("biSize", wintypes.DWORD), ("biWidth", wintypes.LONG), ("biHeight", wintypes.LONG),
                ("biPlanes", wintypes.WORD), ("biBitCount", wintypes.WORD), ("biCompression", wintypes.DWORD),
                ("biSizeImage", wintypes.DWORD), ("biXPelsPerMeter", wintypes.LONG),
                ("biYPelsPerMeter", wintypes.LONG), ("biClrUsed", wintypes.DWORD), ("biClrImportant", wintypes.DWORD)]

def shot(h, path):
    x, y, w, hh = rect(h)
    src = u.GetDC(0)
    mem = gdi.CreateCompatibleDC(src)
    bmp = gdi.CreateCompatibleBitmap(src, w, hh)
    gdi.SelectObject(mem, bmp)
    ok = u.PrintWindow(h, mem, 2)
    stride = w * 4
    buf = ctypes.create_string_buffer(stride * hh)
    bi = BIH(40, w, -hh, 1, 32, 0, len(buf), 0, 0, 0, 0)
    gdi.GetDIBits(mem, bmp, 0, hh, buf, ctypes.byref(bi), 0)
    with open(path, "wb") as f:
        f.write(struct.pack("<2sIHHI", b"BM", 54 + len(buf), 0, 0, 54))
        f.write(struct.pack("<IiiHHIIiiII", 40, w, -hh, 1, 32, 0, len(buf), 0, 0, 0, 0))
        f.write(buf.raw)
    gdi.DeleteObject(bmp); gdi.DeleteDC(mem); u.ReleaseDC(0, src)

def click(x, y):
    pt = wintypes.POINT()
    u.GetCursorPos(ctypes.byref(pt))
    u.SetCursorPos(x, y)
    time.sleep(0.25)
    u.mouse_event(0x0002, 0, 0, 0, 0)
    time.sleep(0.07)
    u.mouse_event(0x0004, 0, 0, 0, 0)
    time.sleep(0.45)
    u.SetCursorPos(pt.x, pt.y)

hits = find()
h = hits[0]
print("hwnd", h)
x0, y0, w, hh = rect(h)
names = ["设备", "交互区域", "输出", "视图"]
coords = [38, 102, 166, 218]
for i, (n, cx) in enumerate(zip(names, coords)):
    ok = activate(h)
    click(x0 + cx, y0 + 102)
    print(n, "fg_ok:", ok, "hung:", bool(u.IsHungAppWindow(h)))
    shot(h, "D:/Dev/Radar/e%d.bmp" % (i + 1))
print("done")
