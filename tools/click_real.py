import ctypes, sys, time
from ctypes import wintypes

u = ctypes.windll.user32
x, y = int(sys.argv[1]), int(sys.argv[2])

pt = wintypes.POINT()
u.GetCursorPos(ctypes.byref(pt))
u.SetCursorPos(x, y)
time.sleep(0.25)
u.mouse_event(0x0002, 0, 0, 0, 0)
time.sleep(0.08)
u.mouse_event(0x0004, 0, 0, 0, 0)
time.sleep(0.5)
print("clicked at", x, y, "restore", pt.x, pt.y)
if len(sys.argv) > 3:
    u.SetCursorPos(pt.x, pt.y)
