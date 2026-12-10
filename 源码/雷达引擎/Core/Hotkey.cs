using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;

namespace 雷达引擎.Core
{
    /// <summary>组合键修饰符。取值来自反编译得到的枚举（Alt=1, Ctrl=2, Shift=4, Win=8, No=0x4000）。</summary>
    [Flags]
    public enum HotkeyModifiers
    {
        Alt = 1,
        Ctrl = 2,
        Shift = 4,
        Win = 8,
        No = 0x4000
    }

    /// <summary>
    /// 全局热键注册（用于运行中隐藏/显示主窗口、开启采集等）。
    /// 恢复依据：反编译得到的 雷达引擎.Hotkey 成员签名。
    /// </summary>
    internal static class Hotkey
    {
        public delegate void HotKeyCallBackHanlder();

        private const int WM_HOTKEY = 0x0312;

        private static int keyID = 0x6000;
        private static Dictionary<int, HotKeyCallBackHanlder> keymap = new Dictionary<int, HotKeyCallBackHanlder>();

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, HotkeyModifiers fsModifiers, uint vk);

        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        public static bool Regist(Window window, HotkeyModifiers fsModifiers, Key key, HotKeyCallBackHanlder callBack)
        {
            if (window == null || callBack == null)
            {
                return false;
            }

            IntPtr hWnd = new WindowInteropHelper(window).Handle;
            if (hWnd == IntPtr.Zero)
            {
                return false;
            }

            HwndSource source = HwndSource.FromHwnd(hWnd);
            if (source == null)
            {
                return false;
            }

            source.RemoveHook(WndProc);
            source.AddHook(WndProc);

            int id = keyID++;
            if (!RegisterHotKey(hWnd, id, fsModifiers, (uint)KeyInterop.VirtualKeyFromKey(key)))
            {
                return false;
            }

            keymap[id] = callBack;
            return true;
        }

        private static IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == WM_HOTKEY)
            {
                int id = wParam.ToInt32();
                HotKeyCallBackHanlder callback;
                if (keymap.TryGetValue(id, out callback) && callback != null)
                {
                    callback();
                    handled = true;
                }
            }

            return IntPtr.Zero;
        }

        public static void UnRegist(IntPtr hWnd, HotKeyCallBackHanlder callBack)
        {
            List<int> remove = new List<int>();
            foreach (KeyValuePair<int, HotKeyCallBackHanlder> pair in keymap)
            {
                if (pair.Value == callBack)
                {
                    UnregisterHotKey(hWnd, pair.Key);
                    remove.Add(pair.Key);
                }
            }

            foreach (int id in remove)
            {
                keymap.Remove(id);
            }
        }
    }
}
