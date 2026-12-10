import ctypes, sys, time
from ctypes import wintypes

u = ctypes.windll.user32
hwnd = int(sys.argv[1])
x, y = int(sys.argv[2]), int(sys.argv[3])
lp = (y << 16) | (x & 0xFFFF)
u.PostMessageW(hwnd, 0x0200, 0, lp)
time.sleep(0.05)
u.PostMessageW(hwnd, 0x0201, 1, lp)
time.sleep(0.08)
u.PostMessageW(hwnd, 0x0202, 0, lp)
time.sleep(0.4)
print("clicked", x, y)
