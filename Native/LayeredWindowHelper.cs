using System.Runtime.InteropServices;
using System.Text;
using NitroDock.Models;
using SkiaSharp;

namespace NitroDock.Native;

// What the minimized-window filter needs to know about a window.
public readonly record struct WindowFacts(
    uint ProcessId,
    bool IsVisible,
    int ExStyle,
    bool HasOwner,
    string Title,
    string ClassName);

public static class LayeredWindowHelper
{
    public const int WS_EX_LAYERED = 0x00080000;
    public const int WS_EX_TOOLWINDOW = 0x00000080;
    public const int WS_EX_NOACTIVATE = 0x08000000;

    private const byte AC_SRC_OVER = 0x00;
    private const byte AC_SRC_ALPHA = 0x01;
    private const int ULW_ALPHA = 0x02;
    private const uint DIB_RGB_COLORS = 0;

    [StructLayout(LayoutKind.Sequential)]
    private struct POINT
    {
        public int X;
        public int Y;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct SIZE
    {
        public int Width;
        public int Height;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    private struct BLENDFUNCTION
    {
        public byte BlendOp;
        public byte BlendFlags;
        public byte SourceConstantAlpha;
        public byte AlphaFormat;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct BITMAPINFOHEADER
    {
        public uint biSize;
        public int biWidth;
        public int biHeight;
        public ushort biPlanes;
        public ushort biBitCount;
        public uint biCompression;
        public uint biSizeImage;
        public int biXPelsPerMeter;
        public int biYPelsPerMeter;
        public uint biClrUsed;
        public uint biClrImportant;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct BITMAPINFO
    {
        public BITMAPINFOHEADER bmiHeader;
    }

    [DllImport("user32.dll", SetLastError = true)]
    private static extern IntPtr GetDC(IntPtr hWnd);

    [DllImport("user32.dll")]
    private static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);

    [DllImport("gdi32.dll", SetLastError = true)]
    private static extern IntPtr CreateCompatibleDC(IntPtr hDC);

    [DllImport("gdi32.dll", SetLastError = true)]
    private static extern bool DeleteDC(IntPtr hDC);

    [DllImport("gdi32.dll", SetLastError = true)]
    private static extern IntPtr SelectObject(IntPtr hDC, IntPtr hObject);

    [DllImport("gdi32.dll", SetLastError = true)]
    private static extern bool DeleteObject(IntPtr hObject);

    [DllImport("gdi32.dll", SetLastError = true)]
    private static extern IntPtr CreateDIBSection(
        IntPtr hdc,
        ref BITMAPINFO pbmi,
        uint iUsage,
        out IntPtr ppvBits,
        IntPtr hSection,
        uint dwOffset);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool UpdateLayeredWindow(
        IntPtr hwnd,
        IntPtr hdcDst,
        ref POINT pptDst,
        ref SIZE psize,
        IntPtr hdcSrc,
        ref POINT pptSrc,
        int crKey,
        ref BLENDFUNCTION pblend,
        int dwFlags);

    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    public static extern int SHEmptyRecycleBin(IntPtr hwnd, string? pszRootPath, uint dwFlags);

    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    private static extern int SHQueryRecycleBin(string? pszRootPath, IntPtr pSHQueryRBInfo);

    public const uint SHERB_NOCONFIRMATION = 0x00000001;
    public const uint SHERB_NOPROGRESSUI = 0x00000002;
    public const uint SHERB_NOSOUND = 0x00000004;

    // HRESULT_FROM_WIN32(ERROR_CANCELLED)
    public const int HRESULT_CANCELLED = unchecked((int)0x800704C7);

    // Returns ItemCount -1 when the query fails.
    public static (bool HasItems, long ItemCount) QueryRecycleBin()
    {
        // SHQUERYRBINFO is byte-packed in 32-bit processes only.
        int size = IntPtr.Size == 8 ? 24 : 20;
        IntPtr info = Marshal.AllocHGlobal(size);
        try
        {
            Marshal.WriteInt32(info, size);
            if (SHQueryRecycleBin(null, info) < 0)
            {
                return (false, -1);
            }

            long itemCount = Marshal.ReadInt64(info, size - sizeof(long));
            return (itemCount > 0, itemCount);
        }
        finally
        {
            Marshal.FreeHGlobal(info);
        }
    }

    public static void UpdateLayeredBitmap(IntPtr hwnd, SKBitmap bitmap, Point screenLocation, byte masterOpacity = 255, Rectangle? source = null)
    {
        // A source rectangle shows only part of the bitmap, which is how a dock slides into its edge.
        Rectangle part = source ?? new Rectangle(0, 0, bitmap.Width, bitmap.Height);
        if (hwnd == IntPtr.Zero || part.Width <= 0 || part.Height <= 0)
        {
            return;
        }

        IntPtr screenDc = GetDC(IntPtr.Zero);
        if (screenDc == IntPtr.Zero)
        {
            return;
        }

        IntPtr memDc = IntPtr.Zero;
        IntPtr hBitmap = IntPtr.Zero;
        IntPtr oldBitmap = IntPtr.Zero;

        try
        {
            memDc = CreateCompatibleDC(screenDc);
            if (memDc == IntPtr.Zero)
            {
                return;
            }

            var bmi = new BITMAPINFO
            {
                bmiHeader = new BITMAPINFOHEADER
                {
                    biSize = (uint)Marshal.SizeOf<BITMAPINFOHEADER>(),
                    biWidth = bitmap.Width,
                    biHeight = -bitmap.Height, // top-down DIB matching SkiaSharp layout
                    biPlanes = 1,
                    biBitCount = 32,
                    biCompression = 0, // BI_RGB
                    biSizeImage = (uint)(bitmap.Width * bitmap.Height * 4)
                }
            };

            hBitmap = CreateDIBSection(memDc, ref bmi, DIB_RGB_COLORS, out IntPtr bitsPtr, IntPtr.Zero, 0);
            if (hBitmap == IntPtr.Zero || bitsPtr == IntPtr.Zero)
            {
                return;
            }

            int byteCount = bitmap.Width * bitmap.Height * 4;
            byte[] buffer = new byte[byteCount];
            Marshal.Copy(bitmap.GetPixels(), buffer, 0, byteCount);
            Marshal.Copy(buffer, 0, bitsPtr, byteCount);

            oldBitmap = SelectObject(memDc, hBitmap);

            var dstPoint = new POINT { X = screenLocation.X, Y = screenLocation.Y };
            var srcPoint = new POINT { X = part.X, Y = part.Y };
            var size = new SIZE { Width = part.Width, Height = part.Height };
            var blend = new BLENDFUNCTION
            {
                BlendOp = AC_SRC_OVER,
                BlendFlags = 0,
                SourceConstantAlpha = masterOpacity,
                AlphaFormat = AC_SRC_ALPHA
            };

            UpdateLayeredWindow(hwnd, screenDc, ref dstPoint, ref size, memDc, ref srcPoint, 0, ref blend, ULW_ALPHA);
        }
        finally
        {
            if (oldBitmap != IntPtr.Zero && memDc != IntPtr.Zero)
            {
                SelectObject(memDc, oldBitmap);
            }

            if (hBitmap != IntPtr.Zero)
            {
                DeleteObject(hBitmap);
            }

            if (memDc != IntPtr.Zero)
            {
                DeleteDC(memDc);
            }

            ReleaseDC(IntPtr.Zero, screenDc);
        }
    }

    public const int WM_WINDOWPOSCHANGING = 0x0046;
    public const int WM_HOTKEY = 0x0312;
    public const uint MOD_NOREPEAT = 0x4000;

    private static readonly IntPtr HWND_TOPMOST = new(-1);
    private static readonly IntPtr HWND_NOTOPMOST = new(-2);
    private static readonly IntPtr HWND_BOTTOM = new(1);
    private const uint SWP_NOSIZE = 0x0001;
    private const uint SWP_NOMOVE = 0x0002;
    private const uint SWP_NOZORDER = 0x0004;
    private const uint SWP_NOACTIVATE = 0x0010;
    private const int GWL_EXSTYLE = -20;
    private const int WS_EX_TOPMOST = 0x00000008;
    private const uint PROCESS_QUERY_LIMITED_INFORMATION = 0x1000;
    private const int MaxImagePath = 2048;

    [StructLayout(LayoutKind.Sequential)]
    private struct WINDOWPOS
    {
        public IntPtr hwnd;
        public IntPtr hwndInsertAfter;
        public int x;
        public int y;
        public int cx;
        public int cy;
        public uint flags;
    }

    private delegate bool EnumWindowsProc(IntPtr hwnd, IntPtr lParam);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int x, int y, int cx, int cy, uint flags);

    [DllImport("user32.dll", SetLastError = true)]
    public static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

    [DllImport("user32.dll", SetLastError = true)]
    public static extern bool UnregisterHotKey(IntPtr hWnd, int id);

    [DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll")]
    private static extern IntPtr GetShellWindow();

    [DllImport("user32.dll")]
    private static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

    [DllImport("user32.dll")]
    private static extern bool IsWindowVisible(IntPtr hWnd);

    [DllImport("user32.dll")]
    private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);

    [DllImport("user32.dll", EntryPoint = "GetWindowLongW")]
    private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern IntPtr OpenProcess(uint desiredAccess, bool inheritHandle, uint processId);

    [DllImport("kernel32.dll")]
    private static extern bool CloseHandle(IntPtr handle);

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern bool QueryFullProcessImageName(IntPtr process, uint flags, StringBuilder exeName, ref int size);

    public static bool SetLayer(IntPtr hwnd, DockLayerMode mode)
    {
        IntPtr after = mode switch
        {
            DockLayerMode.AlwaysOnTop => HWND_TOPMOST,
            DockLayerMode.AlwaysOnBottom => HWND_BOTTOM,
            _ => HWND_NOTOPMOST
        };
        return SetWindowPos(hwnd, after, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE);
    }

    // HWND_NOTOPMOST alone leaves the window in front of the one it popped over.
    public static void MoveBehindForeground(IntPtr hwnd)
    {
        IntPtr front = GetForegroundWindow();
        if (front != IntPtr.Zero && front != hwnd && (GetWindowLong(front, GWL_EXSTYLE) & WS_EX_TOPMOST) == 0)
        {
            SetWindowPos(hwnd, front, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE);
        }
    }

    // Applied on WM_WINDOWPOSCHANGING so a click cannot raise a bottom dock.
    public static void KeepAtBottom(IntPtr windowPos)
    {
        WINDOWPOS position = Marshal.PtrToStructure<WINDOWPOS>(windowPos);
        position.hwndInsertAfter = HWND_BOTTOM;
        position.flags &= ~SWP_NOZORDER;
        Marshal.StructureToPtr(position, windowPos, false);
    }

    // Requires a modifier, so a bad config cannot take a plain key away from every program.
    public static bool IsValidHotkey(uint modifiers, int key)
    {
        return modifiers != 0 && (modifiers & ~0x000Fu) == 0 && key > 0 && key < 0xFF;
    }

    // Exe paths of processes that own a visible, non-tool window.
    public static HashSet<string> GetVisibleWindowProcessPaths()
    {
        var paths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var seen = new HashSet<uint>();
        IntPtr shell = GetShellWindow();

        bool Visit(IntPtr hwnd, IntPtr lParam)
        {
            if (hwnd != shell && IsWindowVisible(hwnd) && (GetWindowLong(hwnd, GWL_EXSTYLE) & WS_EX_TOOLWINDOW) == 0)
            {
                GetWindowThreadProcessId(hwnd, out uint processId);
                if (processId != 0 && seen.Add(processId) && GetProcessPath(processId) is string path)
                {
                    paths.Add(path);
                }
            }

            return true;
        }

        EnumWindows(Visit, IntPtr.Zero);
        return paths;
    }

    public static HashSet<string> MatchRunningItems(IEnumerable<(string Id, string ExePath)> items, IReadOnlySet<string> runningPaths)
    {
        var running = new HashSet<string>();
        foreach ((string id, string exePath) in items)
        {
            if (runningPaths.Contains(exePath))
            {
                running.Add(id);
            }
        }

        return running;
    }

    internal static string? GetProcessPath(uint processId)
    {
        IntPtr process = OpenProcess(PROCESS_QUERY_LIMITED_INFORMATION, false, processId);
        if (process == IntPtr.Zero)
        {
            return null;
        }

        try
        {
            var path = new StringBuilder(MaxImagePath);
            int length = path.Capacity;
            return QueryFullProcessImageName(process, 0, path, ref length) ? path.ToString() : null;
        }
        finally
        {
            CloseHandle(process);
        }
    }

    public const uint EVENT_SYSTEM_MINIMIZESTART = 0x0016;
    public const uint EVENT_SYSTEM_MINIMIZEEND = 0x0017;
    public const uint EVENT_OBJECT_DESTROY = 0x8001;
    public const int WS_EX_APPWINDOW = 0x00040000;
    private const uint WINEVENT_OUTOFCONTEXT = 0x0000;
    private const uint WINEVENT_SKIPOWNPROCESS = 0x0002;
    private const int SW_RESTORE = 9;
    private const uint GW_OWNER = 4;
    private const uint GA_ROOT = 2;
    private const uint WM_CLOSE = 0x0010;
    private const uint WM_GETICON = 0x007F;
    private const int ICON_BIG = 1;
    private const int ICON_SMALL2 = 2;
    private const uint SMTO_ABORTIFHUNG = 0x0002;
    private const uint IconTimeoutMs = 100;
    private const int GCLP_HICON = -14;
    private const int GCLP_HICONSM = -34;
    private const int MaxWindowText = 512;

    public delegate void WinEventProc(IntPtr hook, uint eventType, IntPtr hwnd, int idObject, int idChild, uint eventThread, uint eventTime);

    [DllImport("user32.dll")]
    private static extern IntPtr SetWinEventHook(uint eventMin, uint eventMax, IntPtr module, WinEventProc callback, uint processId, uint threadId, uint flags);

    [DllImport("user32.dll")]
    private static extern bool UnhookWinEvent(IntPtr hook);

    [DllImport("user32.dll")]
    private static extern bool IsWindow(IntPtr hWnd);

    [DllImport("user32.dll")]
    private static extern bool IsIconic(IntPtr hWnd);

    [DllImport("user32.dll")]
    private static extern bool IsHungAppWindow(IntPtr hWnd);

    [DllImport("user32.dll")]
    private static extern bool ShowWindow(IntPtr hWnd, int command);

    [DllImport("user32.dll")]
    private static extern bool ShowWindowAsync(IntPtr hWnd, int command);

    [DllImport("user32.dll")]
    private static extern bool SetForegroundWindow(IntPtr hWnd);

    [DllImport("user32.dll", EntryPoint = "PostMessageW", SetLastError = true)]
    private static extern bool PostMessage(IntPtr hWnd, uint message, IntPtr wParam, IntPtr lParam);

    [DllImport("user32.dll", EntryPoint = "SendMessageTimeoutW")]
    private static extern IntPtr SendMessageTimeout(IntPtr hWnd, uint message, IntPtr wParam, IntPtr lParam, uint flags, uint timeout, out IntPtr result);

    [DllImport("user32.dll", EntryPoint = "GetClassLongPtrW")]
    private static extern IntPtr GetClassLongPtr64(IntPtr hWnd, int index);

    [DllImport("user32.dll", EntryPoint = "GetClassLongW")]
    private static extern int GetClassLong32(IntPtr hWnd, int index);

    [DllImport("user32.dll")]
    private static extern IntPtr GetWindow(IntPtr hWnd, uint command);

    [DllImport("user32.dll")]
    private static extern IntPtr GetAncestor(IntPtr hWnd, uint flags);

    [DllImport("user32.dll", EntryPoint = "GetWindowTextW", CharSet = CharSet.Unicode)]
    private static extern int GetWindowText(IntPtr hWnd, StringBuilder text, int maxCount);

    [DllImport("user32.dll", EntryPoint = "GetClassNameW", CharSet = CharSet.Unicode)]
    private static extern int GetClassName(IntPtr hWnd, StringBuilder name, int maxCount);

    public static IntPtr HookWindowEvents(uint firstEvent, uint lastEvent, WinEventProc callback)
    {
        return SetWinEventHook(firstEvent, lastEvent, IntPtr.Zero, callback, 0, 0, WINEVENT_OUTOFCONTEXT | WINEVENT_SKIPOWNPROCESS);
    }

    public static void UnhookWindowEvents(IntPtr hook)
    {
        UnhookWinEvent(hook);
    }

    // A window its app has hidden, such as one sent to the tray, no longer counts.
    public static bool IsStillMinimized(IntPtr hwnd)
    {
        return IsWindow(hwnd) && IsIconic(hwnd) && IsWindowVisible(hwnd);
    }

    public static List<IntPtr> GetMinimizedWindows()
    {
        var windows = new List<IntPtr>();

        bool Visit(IntPtr hwnd, IntPtr lParam)
        {
            if (IsIconic(hwnd) && IsWindowVisible(hwnd))
            {
                windows.Add(hwnd);
            }

            return true;
        }

        EnumWindows(Visit, IntPtr.Zero);
        return windows;
    }

    // Null for a window that is gone or is not top-level.
    public static WindowFacts? GetWindowFacts(IntPtr hwnd)
    {
        if (!IsWindow(hwnd) || GetAncestor(hwnd, GA_ROOT) != hwnd)
        {
            return null;
        }

        GetWindowThreadProcessId(hwnd, out uint processId);
        var title = new StringBuilder(MaxWindowText);
        GetWindowText(hwnd, title, title.Capacity);
        var className = new StringBuilder(MaxWindowText);
        GetClassName(hwnd, className, className.Capacity);
        return new WindowFacts(
            processId,
            IsWindowVisible(hwnd),
            GetWindowLong(hwnd, GWL_EXSTYLE),
            GetWindow(hwnd, GW_OWNER) != IntPtr.Zero,
            title.ToString(),
            className.ToString());
    }

    // A hung window is asked without waiting, so the dock does not freeze with it.
    public static void RestoreAndActivate(IntPtr hwnd)
    {
        if (IsHungAppWindow(hwnd))
        {
            ShowWindowAsync(hwnd, SW_RESTORE);
        }
        else
        {
            ShowWindow(hwnd, SW_RESTORE);
        }

        SetForegroundWindow(hwnd);
    }

    // False only when Windows refuses the request, as it does for an elevated app.
    public static bool RequestClose(IntPtr hwnd)
    {
        return !IsWindow(hwnd) || PostMessage(hwnd, WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
    }

    // The handle belongs to the other app and must not be destroyed here.
    public static IntPtr GetWindowIconHandle(IntPtr hwnd)
    {
        IntPtr icon = AskForIcon(hwnd, ICON_BIG);
        if (icon == IntPtr.Zero)
        {
            icon = GetClassIcon(hwnd, GCLP_HICON);
        }

        if (icon == IntPtr.Zero)
        {
            icon = AskForIcon(hwnd, ICON_SMALL2);
        }

        return icon != IntPtr.Zero ? icon : GetClassIcon(hwnd, GCLP_HICONSM);
    }

    private static IntPtr AskForIcon(IntPtr hwnd, int size)
    {
        IntPtr sent = SendMessageTimeout(hwnd, WM_GETICON, size, IntPtr.Zero, SMTO_ABORTIFHUNG, IconTimeoutMs, out IntPtr icon);
        return sent != IntPtr.Zero ? icon : IntPtr.Zero;
    }

    private static IntPtr GetClassIcon(IntPtr hwnd, int index)
    {
        return IntPtr.Size == 8 ? GetClassLongPtr64(hwnd, index) : new IntPtr(GetClassLong32(hwnd, index));
    }
}
