import ctypes, sys, time
from ctypes import wintypes

u = ctypes.windll.user32
gdi = ctypes.windll.gdi32

def find():
    hits = []
    @ctypes.WINFUNCTYPE(wintypes.BOOL, wintypes.HWND, wintypes.LPARAM)
    def cb(h, l):
        n = u.GetWindowTextLengthW(h)
        if n:
            b = ctypes.create_unicode_buffer(n + 1)
            u.GetWindowTextW(h, b, n + 1)
            if b.value == "Radar Studio v0.0.1":
                hits.append(h)
        return True
    u.EnumWindows(cb, 0)
    return hits

def hung(h):
    return bool(u.IsHungAppWindow(h))

def rect(h):
    r = wintypes.RECT()
    u.GetWindowRect(h, ctypes.byref(r))
    return r.left, r.top, r.right - r.left, r.bottom - r.top

def topmost(h, on):
    u.SetWindowPos(h, -1 if on else -2, 0, 0, 0, 0, 0x0001 | 0x0002)

def shot(h, path):
    x, y, w, hh = rect(h)
    src = u.GetDC(0)
    mem = gdi.CreateCompatibleDC(src)
    bmp = gdi.CreateCompatibleBitmap(src, w, hh)
    gdi.SelectObject(mem, bmp)
    gdi.BitBlt(mem, 0, 0, w, hh, src, x, y, 0x00CC0020)
    stride = w * 4
    buf = ctypes.create_string_buffer(stride * hh)
    class BIH(ctypes.Structure):
        _fields_ = [("biSize", wintypes.DWORD), ("biWidth", wintypes.LONG), ("biHeight", wintypes.LONG),
                    ("biPlanes", wintypes.WORD), ("biBitCount", wintypes.WORD), ("biCompression", wintypes.DWORD),
                    ("biSizeImage", wintypes.DWORD), ("biXPelsPerMeter", wintypes.LONG),
                    ("biYPelsPerMeter", wintypes.LONG), ("biClrUsed", wintypes.DWORD), ("biClrImportant", wintypes.DWORD)]
    bi = BIH(40, w, -hh, 1, 32, 0, len(buf), 0, 0, 0, 0)
    gdi.GetDIBits(mem, bmp, 0, hh, buf, ctypes.byref(bi), 0)
    import struct
    with open(path, "wb") as f:
        f.write(struct.pack("<2sIHHI", b"BM", 54 + len(buf), 0, 0, 54))
        f.write(struct.pack("<IiiHHIIiiII", 40, w, -hh, 1, 32, 0, len(buf), 0, 0, 0, 0))
        f.write(buf.raw)
    gdi.DeleteObject(bmp); gdi.DeleteDC(mem); u.ReleaseDC(0, src)

def click(x, y):
    pt = wintypes.POINT()
    u.GetCursorPos(ctypes.byref(pt))
    u.SetCursorPos(x, y)
    time.sleep(0.2)
    u.mouse_event(0x0002, 0, 0, 0, 0)
    time.sleep(0.06)
    u.mouse_event(0x0004, 0, 0, 0, 0)
    time.sleep(0.35)
    u.SetCursorPos(pt.x, pt.y)

hits = find()
print("hwnd:", hits, "hung:", [hung(h) for h in hits])
if not hits:
    sys.exit(1)
h = hits[0]
topmost(h, True)
u.SetForegroundWindow(h)
time.sleep(0.6)
print("after focus hung:", hung(h))
shot(h, "D:/Dev/Radar/d0.bmp")

tabs = [("设备", 0), ("交互区域", 1), ("输出", 2), ("视图", 3)]
x0, y0, w, hh = rect(h)
coords = [x0 + 33, x0 + 85, x0 + 140, x0 + 172]
for (name, _), cx in zip(tabs, coords):
    click(cx, y0 + 71)
    time.sleep(0.6)
    print(name, "hung:", hung(h))
    shot(h, "D:/Dev/Radar/d%d.bmp" % (_ + 1))
topmost(h, False)
print("done")
