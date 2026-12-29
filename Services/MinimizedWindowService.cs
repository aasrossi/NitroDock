using System.Runtime.InteropServices;
using NitroDock.Native;
using SkiaSharp;

namespace NitroDock.Services;

// Runtime only: window handles and titles are never saved or logged.
public sealed record MinimizedWindowEntry(IntPtr Hwnd, string Title, SKImage Icon);

public sealed class MinimizedWindowService : IDisposable
{
    public const int MaxEntries = 64;

    private static readonly HashSet<string> ShellClasses = new(StringComparer.Ordinal)
    {
        "Progman", "WorkerW", "Shell_TrayWnd", "Shell_SecondaryTrayWnd", "NotifyIconOverflowWindow", "Windows.UI.Core.CoreWindow"
    };

    private readonly List<MinimizedWindowEntry> _entries = [];
    private readonly List<IntPtr> _hooks = [];
    // Held in a field so the collector cannot free it while Windows still calls it.
    private readonly LayeredWindowHelper.WinEventProc _callback;
    private bool _disposed;

    public MinimizedWindowService()
    {
        _callback = OnWinEvent;
    }

    public event EventHandler? Changed;

    public IReadOnlyList<MinimizedWindowEntry> Entries => _entries;

    // Follows the taskbar's rule for listing a window, and leaves out NitroDock and the shell.
    public static bool IsDockableWindow(WindowFacts facts, uint ownProcessId)
    {
        if (!facts.IsVisible || facts.ProcessId == ownProcessId || string.IsNullOrWhiteSpace(facts.Title) ||
            ShellClasses.Contains(facts.ClassName) || (facts.ExStyle & LayeredWindowHelper.WS_EX_TOOLWINDOW) != 0)
        {
            return false;
        }

        return (facts.ExStyle & LayeredWindowHelper.WS_EX_APPWINDOW) != 0 ||
            (!facts.HasOwner && (facts.ExStyle & LayeredWindowHelper.WS_EX_NOACTIVATE) == 0);
    }

    // Call on the UI thread: events are delivered through its message loop.
    public bool Start()
    {
        if (_disposed || _hooks.Count > 0)
        {
            return _hooks.Count > 0;
        }

        Hook(LayeredWindowHelper.EVENT_SYSTEM_MINIMIZESTART, LayeredWindowHelper.EVENT_SYSTEM_MINIMIZEEND);
        Hook(LayeredWindowHelper.EVENT_OBJECT_DESTROY, LayeredWindowHelper.EVENT_OBJECT_DESTROY);
        foreach (IntPtr hwnd in LayeredWindowHelper.GetMinimizedWindows())
        {
            Add(hwnd);
        }

        return _hooks.Count == 2;
    }

    public void RestoreWindow(IntPtr hwnd)
    {
        if (LayeredWindowHelper.GetWindowFacts(hwnd) == null)
        {
            Remove(hwnd);
            return;
        }

        LayeredWindowHelper.RestoreAndActivate(hwnd);
    }

    public bool CloseWindow(IntPtr hwnd)
    {
        return LayeredWindowHelper.RequestClose(hwnd);
    }

    public void PruneStale()
    {
        foreach (MinimizedWindowEntry entry in _entries.ToArray())
        {
            if (!LayeredWindowHelper.IsStillMinimized(entry.Hwnd))
            {
                Remove(entry.Hwnd);
            }
        }
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        foreach (IntPtr hook in _hooks)
        {
            LayeredWindowHelper.UnhookWindowEvents(hook);
        }

        _hooks.Clear();
        foreach (MinimizedWindowEntry entry in _entries)
        {
            entry.Icon.Dispose();
        }

        _entries.Clear();
    }

    private void Hook(uint firstEvent, uint lastEvent)
    {
        IntPtr hook = LayeredWindowHelper.HookWindowEvents(firstEvent, lastEvent, _callback);
        if (hook != IntPtr.Zero)
        {
            _hooks.Add(hook);
        }
    }

    private void OnWinEvent(IntPtr hook, uint eventType, IntPtr hwnd, int idObject, int idChild, uint eventThread, uint eventTime)
    {
        // Zero for both ids means the window itself rather than a part of it.
        if (_disposed || idObject != 0 || idChild != 0)
        {
            return;
        }

        if (eventType == LayeredWindowHelper.EVENT_SYSTEM_MINIMIZESTART)
        {
            Add(hwnd);
        }
        else
        {
            Remove(hwnd);
        }
    }

    private void Add(IntPtr hwnd)
    {
        if (!CanAdd(hwnd) || LayeredWindowHelper.GetWindowFacts(hwnd) is not WindowFacts facts ||
            !IsDockableWindow(facts, (uint)Environment.ProcessId))
        {
            return;
        }

        SKImage icon = LoadIcon(hwnd, facts.ProcessId);
        // Asking another window for its icon can let further events in, so check again.
        if (_disposed || !CanAdd(hwnd))
        {
            icon.Dispose();
            return;
        }

        _entries.Add(new MinimizedWindowEntry(hwnd, facts.Title, icon));
        Changed?.Invoke(this, EventArgs.Empty);
    }

    private bool CanAdd(IntPtr hwnd)
    {
        return _entries.Count < MaxEntries && !_entries.Exists(e => e.Hwnd == hwnd);
    }

    private void Remove(IntPtr hwnd)
    {
        int index = _entries.FindIndex(e => e.Hwnd == hwnd);
        if (index < 0)
        {
            return;
        }

        SKImage icon = _entries[index].Icon;
        _entries.RemoveAt(index);
        Changed?.Invoke(this, EventArgs.Empty);
        icon.Dispose();
    }

    private static SKImage LoadIcon(IntPtr hwnd, uint processId)
    {
        IntPtr handle = LayeredWindowHelper.GetWindowIconHandle(hwnd);
        try
        {
            string? path = handle == IntPtr.Zero ? LayeredWindowHelper.GetProcessPath(processId) : null;
            using Icon? icon = handle != IntPtr.Zero ? Icon.FromHandle(handle)
                : path != null ? Icon.ExtractAssociatedIcon(path) : null;
            if (icon != null)
            {
                using Bitmap bitmap = icon.ToBitmap();
                if (IconService.ConvertGdiBitmapToSkImage(bitmap) is SKImage image)
                {
                    return image;
                }
            }
        }
        catch (Exception ex) when (ex is ArgumentException or ExternalException or IOException or UnauthorizedAccessException)
        {
            // An unusable window icon is replaced by the stock application icon.
        }

        using Bitmap fallback = SystemIcons.Application.ToBitmap();
        return IconService.ConvertGdiBitmapToSkImage(fallback)!;
    }
}
