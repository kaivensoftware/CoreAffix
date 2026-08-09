using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace CoreAffix
{
    public class TrayIconService : IDisposable
    {
        private const int WM_USER = 0x0400;
        public const int WM_TRAYICON = WM_USER + 1;

        private const int WM_LBUTTONDBLCLK = 0x0203;
        private const int WM_LBUTTONUP = 0x0202;
        private const int WM_RBUTTONUP = 0x0205;

        private const uint NIM_ADD = 0x00000000;
        private const uint NIM_MODIFY = 0x00000001;
        private const uint NIM_DELETE = 0x00000002;

        private const uint NIF_MESSAGE = 0x00000001;
        private const uint NIF_ICON = 0x00000002;
        private const uint NIF_TIP = 0x00000004;

        private const uint MF_STRING = 0x00000000;
        private const uint MF_SEPARATOR = 0x00000800;
        private const uint TPM_BOTTOMALIGN = 0x0020;
        private const uint TPM_RIGHTBUTTON = 0x0002;

        private const int ID_MENU_RESTORE = 1001;
        private const int ID_MENU_QUIT = 1002;

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct NOTIFYICONDATA
        {
            public uint cbSize;
            public IntPtr hWnd;
            public uint uID;
            public uint uFlags;
            public uint uCallbackMessage;
            public IntPtr hIcon;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
            public string szTip;
            public uint dwState;
            public uint dwStateMask;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
            public string szInfo;
            public uint uTimeoutOrVersion;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
            public string szInfoTitle;
            public uint dwInfoFlags;
            public Guid guidItem;
            public IntPtr hBalloonIcon;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct POINT
        {
            public int x;
            public int y;
        }

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        private static extern bool Shell_NotifyIcon(uint dwMessage, ref NOTIFYICONDATA lpData);

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        private static extern int ExtractIconEx(string lpszFile, int nIconIndex, out IntPtr phiconLarge, out IntPtr phiconSmall, int nIcons);

        [DllImport("user32.dll")]
        private static extern bool DestroyIcon(IntPtr hIcon);

        [DllImport("user32.dll")]
        private static extern IntPtr CreatePopupMenu();

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern bool AppendMenu(IntPtr hMenu, uint uFlags, uint uIDNewItem, string lpNewItem);

        [DllImport("user32.dll")]
        private static extern bool TrackPopupMenuEx(IntPtr hMenu, uint uFlags, int x, int y, IntPtr hWnd, IntPtr tpmParams);

        [DllImport("user32.dll")]
        private static extern bool GetCursorPos(out POINT lpPoint);

        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern bool DestroyMenu(IntPtr hMenu);

        private NOTIFYICONDATA _nid;
        private readonly Window _window;
        private bool _isAdded;

        public event Action? TrayIconClicked;
        public event Action? QuitRequested;

        public TrayIconService(Window window, string tooltip)
        {
            _window = window;

            IntPtr hwnd = new WindowInteropHelper(window).EnsureHandle();

            _nid = new NOTIFYICONDATA
            {
                cbSize = (uint)Marshal.SizeOf<NOTIFYICONDATA>(),
                hWnd = hwnd,
                uID = 1001,
                uFlags = NIF_MESSAGE | NIF_ICON | NIF_TIP,
                uCallbackMessage = WM_TRAYICON,
                hIcon = GetAppIconHandle(),
                szTip = tooltip
            };

            HwndSource source = HwndSource.FromHwnd(hwnd);
            source?.AddHook(WndProc);

            _isAdded = Shell_NotifyIcon(NIM_ADD, ref _nid);
        }

        private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == WM_TRAYICON)
            {
                int lp = lParam.ToInt32();
                if (lp == WM_LBUTTONDBLCLK || lp == WM_LBUTTONUP)
                {
                    TrayIconClicked?.Invoke();
                    handled = true;
                }
                else if (lp == WM_RBUTTONUP)
                {
                    ShowContextMenu(hwnd);
                    handled = true;
                }
            }
            else if (msg == 0x0111) // WM_COMMAND
            {
                int id = wParam.ToInt32() & 0xFFFF;
                if (id == ID_MENU_RESTORE)
                {
                    TrayIconClicked?.Invoke();
                    handled = true;
                }
                else if (id == ID_MENU_QUIT)
                {
                    QuitRequested?.Invoke();
                    handled = true;
                }
            }
            return IntPtr.Zero;
        }

        private static void ShowContextMenu(IntPtr hwnd)
        {
            IntPtr hMenu = CreatePopupMenu();
            if (hMenu != IntPtr.Zero)
            {
                AppendMenu(hMenu, MF_STRING, ID_MENU_RESTORE, "Restore CoreAffix");
                AppendMenu(hMenu, MF_SEPARATOR, 0, string.Empty);
                AppendMenu(hMenu, MF_STRING, ID_MENU_QUIT, "Quit CoreAffix Engine");

                GetCursorPos(out POINT pt);
                SetForegroundWindow(hwnd);
                TrackPopupMenuEx(hMenu, TPM_BOTTOMALIGN | TPM_RIGHTBUTTON, pt.x, pt.y, hwnd, IntPtr.Zero);
                DestroyMenu(hMenu);
            }
        }

        private static IntPtr GetAppIconHandle()
        {
            try
            {
                string? exePath = System.Diagnostics.Process.GetCurrentProcess().MainModule?.FileName;
                if (!string.IsNullOrEmpty(exePath) && System.IO.File.Exists(exePath))
                {
                    ExtractIconEx(exePath, 0, out IntPtr hLarge, out _, 1);
                    return hLarge;
                }
            }
            catch { }
            return IntPtr.Zero;
        }

        public void Dispose()
        {
            if (_isAdded)
            {
                Shell_NotifyIcon(NIM_DELETE, ref _nid);
                _isAdded = false;
            }
            if (_nid.hIcon != IntPtr.Zero)
            {
                DestroyIcon(_nid.hIcon);
            }
        }
    }
}
