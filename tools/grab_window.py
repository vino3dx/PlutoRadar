import ctypes
from ctypes import wintypes, POINTER, byref, sizeof
import struct, sys, time

try:
    ctypes.windll.shcore.SetProcessDpiAwareness(2)
except Exception:
    pass

user32 = ctypes.windll.user32
gdi32 = ctypes.windll.gdi32

TITLE = "Radar Studio"

def find_window():
    result = []

    @ctypes.WINFUNCTYPE(wintypes.BOOL, wintypes.HWND, wintypes.LPARAM)
    def cb(hwnd, lparam):
        if not user32.IsWindowVisible(hwnd):
            return True
        n = user32.GetWindowTextLengthW(hwnd)
        if n == 0:
            return True
        buf = ctypes.create_unicode_buffer(n + 1)
        user32.GetWindowTextW(hwnd, buf, n + 1)
        if TITLE in buf.value:
            result.append((hwnd, buf.value))
        return True

    user32.EnumWindows(cb, 0)
    return result

wins = find_window()
print("windows:", wins)
if not wins:
    sys.exit(1)
hwnd = wins[0][0]

user32.ShowWindow(hwnd, 9)
user32.SetForegroundWindow(hwnd)
user32.BringWindowToTop(hwnd)
time.sleep(0.8)

rect = wintypes.RECT()
user32.GetWindowRect(hwnd, byref(rect))
x, y = rect.left, rect.top
w, h = rect.right - rect.left, rect.bottom - rect.top
print("rect", x, y, w, h)
if w <= 0 or h <= 0:
    sys.exit(1)

hdc_screen = user32.GetDC(0)
hdc_mem = gdi32.CreateCompatibleDC(hdc_screen)
hbm = gdi32.CreateCompatibleBitmap(hdc_screen, w, h)
gdi32.SelectObject(hdc_mem, hbm)
gdi32.BitBlt(hdc_mem, 0, 0, w, h, hdc_screen, x, y, 0x00CC0020)

class BITMAPINFOHEADER(ctypes.Structure):
    _fields_ = [
        ("biSize", wintypes.DWORD), ("biWidth", wintypes.LONG), ("biHeight", wintypes.LONG),
        ("biPlanes", wintypes.WORD), ("biBitCount", wintypes.WORD), ("biCompression", wintypes.DWORD),
        ("biSizeImage", wintypes.DWORD), ("biXPelsPerMeter", wintypes.LONG),
        ("biYPelsPerMeter", wintypes.LONG), ("biClrUsed", wintypes.DWORD), ("biClrImportant", wintypes.DWORD),
    ]

bi = BITMAPINFOHEADER()
bi.biSize = sizeof(BITMAPINFOHEADER)
bi.biWidth = w
bi.biHeight = -h
bi.biPlanes = 1
bi.biBitCount = 32
bi.biCompression = 0

stride = w * 4
buf = ctypes.create_string_buffer(stride * h)
gdi32.GetDIBits(hdc_mem, hbm, 0, h, buf, byref(bi), 0)

file_header = struct.pack("<2sIHHI", b"BM", 14 + 40 + len(buf), 0, 0, 54)
info_header = struct.pack("<IiiHHIIiiII", 40, w, -h, 1, 32, 0, len(buf), 0, 0, 0, 0)
with open(sys.argv[1], "wb") as f:
    f.write(file_header)
    f.write(info_header)
    f.write(buf.raw)

gdi32.DeleteObject(hbm)
gdi32.DeleteDC(hdc_mem)
user32.ReleaseDC(0, hdc_screen)
print("saved", sys.argv[1], w, h)
