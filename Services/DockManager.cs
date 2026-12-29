using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security;
using NitroDock.Models;
using NitroDock.Native;
using NitroDock.Rendering;
using NitroDock.UI;

namespace NitroDock.Services;

public sealed class DockManager : ApplicationContext
{
    private readonly AppConfig _appConfig;
    private readonly SkinManager _skinManager = new();
    private readonly IconService _iconService = new();
    private readonly DockRenderer _renderer;
    private readonly List<DockForm> _dockForms = [];
    private readonly NotifyIcon _trayIcon;
    private readonly Icon _trayImage;
    private readonly DarkContextMenuRenderer _menuRenderer = new();
    private const int ToggleHotkeyId = 1;
    private HotkeyWindow? _hotkeyWindow;
    private SettingsForm? _settingsForm;
    private ToolStripItem? _addDockMenuItem;
    private readonly IconFolderWatcher _iconWatcher;

    public int DockCount => _dockForms.Count;

    public DockManager()
    {
        _appConfig = ConfigStore.Load();
        var docklets = new DockletManager();
        docklets.LoadFromDirectory(AppPaths.DockletsDir);
        _renderer = new DockRenderer(_skinManager, _iconService, docklets);

        _trayImage = CreateTrayIcon();
        _trayIcon = new NotifyIcon
        {
            Text = "NitroDock",
            Icon = _trayImage,
            Visible = true,
            ContextMenuStrip = BuildTrayMenu()
        };
        _trayIcon.DoubleClick += (_, _) => BringAllToFront();

        foreach (DockInstanceConfig dockCfg in _appConfig.Docks)
        {
            SpawnDockForm(dockCfg);
        }

        RegisterToggleHotkey();
        _iconWatcher = new IconFolderWatcher(AppPaths.IconsDir, ReloadIcons);
    }

    public void SaveConfig()
    {
        ConfigStore.Save(_appConfig);
    }

    public void AddNewDock()
    {
        if (_settingsForm != null)
        {
            return;
        }

        int nextNum = _appConfig.Docks.Count + 1;
        DockEdge edge = (nextNum % 4) switch
        {
            2 => DockEdge.Bottom,
            3 => DockEdge.Left,
            0 => DockEdge.Top,
            _ => DockEdge.Right
        };

        DockInstanceConfig newCfg = ConfigStore.CreateDefaultDock($"Dock {nextNum}", isDefault: false, edge);
        _appConfig.Docks.Add(newCfg);
        SaveConfig();
        SpawnDockForm(newCfg);
    }

    public void RemoveDock(DockForm form)
    {
        if (_dockForms.Count <= 1)
        {
            return;
        }

        _dockForms.Remove(form);
        _appConfig.Docks.Remove(form.Config);
        SaveConfig();
        form.Close();
        form.Dispose();
    }

    public void BringAllToFront()
    {
        foreach (DockForm form in _dockForms)
        {
            form.RevealDock();
        }
    }

    // The tray has no dock of its own, so it edits the default one.
    public void OpenSettings()
    {
        DockForm? dock = _dockForms.FirstOrDefault(f => f.Config.IsDefault) ?? _dockForms.FirstOrDefault();
        if (dock != null)
        {
            OpenSettings(dock);
        }
    }

    public void OpenSettings(DockForm dock)
    {
        if (_settingsForm != null)
        {
            _settingsForm.Activate();
            return;
        }

        dock.RevealDock();
        using var form = new SettingsForm(dock, _appConfig, _skinManager);
        _settingsForm = form;
        _addDockMenuItem!.Enabled = false;
        try
        {
            if (form.ShowDialog(dock) == DialogResult.OK)
            {
                ApplyPortableMode(form.PortableModeRequested);
                if (form.StartWithWindowsChanged)
                {
                    ApplyStartWithWindows(form.StartWithWindowsRequested);
                }
                SaveConfig();
            }
        }
        finally
        {
            _settingsForm = null;
            _addDockMenuItem.Enabled = true;
        }
    }

    private void ApplyPortableMode(bool portable)
    {
        if (portable == _appConfig.PortableMode)
        {
            return;
        }

        try
        {
            ConfigStore.SwitchPortableMode(_appConfig, portable);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show($"Portable Mode was not changed:\n{ex.Message}", "NitroDock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private static void ApplyStartWithWindows(bool enabled)
    {
        try
        {
            StartupService.SetEnabled(enabled, Application.ExecutablePath);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or SecurityException)
        {
            MessageBox.Show($"Start with Windows was not changed:\n{ex.Message}", "NitroDock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    public void ToggleDocks()
    {
        bool hide = _dockForms.Any(f => f.IsOnScreen);
        foreach (DockForm form in _dockForms)
        {
            if (hide)
            {
                form.HideDock();
            }
            else
            {
                form.RevealDock();
            }
        }
    }

    private void ReloadIcons()
    {
        _iconService.InvalidateCache();
        foreach (DockForm form in _dockForms)
        {
            form.RefreshIcons();
        }
    }

    public void ExitApplication()
    {
        // Closing first puts back any settings that were only previewed.
        _settingsForm?.Close();
        _iconWatcher.Dispose();
        SaveConfig();
        ReleaseToggleHotkey();
        _trayIcon.Visible = false;

        foreach (DockForm form in _dockForms.ToList())
        {
            form.Close();
            form.Dispose();
        }
        _dockForms.Clear();

        _trayImage.Dispose();
        _trayIcon.Dispose();
        _iconService.Dispose();
        _skinManager.Dispose();

        ExitThread();
    }

    private void SpawnDockForm(DockInstanceConfig dockCfg)
    {
        var form = new DockForm(dockCfg, this, _renderer, _skinManager, _iconService);
        _dockForms.Add(form);
        form.Show();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            ReleaseToggleHotkey();
            _iconWatcher.Dispose();
        }

        base.Dispose(disposing);
    }

    private void RegisterToggleHotkey()
    {
        _hotkeyWindow = new HotkeyWindow();
        _hotkeyWindow.Pressed += hotkeyWindow_Pressed;

        uint modifiers = _appConfig.ToggleHotkeyModifiers;
        int key = _appConfig.ToggleHotkeyKey;
        if (LayeredWindowHelper.IsValidHotkey(modifiers, key) &&
            LayeredWindowHelper.RegisterHotKey(_hotkeyWindow.Handle, ToggleHotkeyId, modifiers | LayeredWindowHelper.MOD_NOREPEAT, (uint)key))
        {
            return;
        }

        ReleaseToggleHotkey();
        _trayIcon.ShowBalloonTip(5000, "NitroDock", "The show/hide hotkey is not available. It may be in use by another program.", ToolTipIcon.Warning);
    }

    private void ReleaseToggleHotkey()
    {
        if (_hotkeyWindow == null)
        {
            return;
        }

        LayeredWindowHelper.UnregisterHotKey(_hotkeyWindow.Handle, ToggleHotkeyId);
        _hotkeyWindow.Pressed -= hotkeyWindow_Pressed;
        _hotkeyWindow.DestroyHandle();
        _hotkeyWindow = null;
    }

    private void hotkeyWindow_Pressed(object? sender, EventArgs e)
    {
        ToggleDocks();
    }

    private ContextMenuStrip BuildTrayMenu()
    {
        var menu = new ContextMenuStrip
        {
            Renderer = _menuRenderer,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Regular)
        };

        menu.Items.Add("Dock Settings...", null, (_, _) => OpenSettings());
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Bring Docks to Front", null, (_, _) => BringAllToFront());
        _addDockMenuItem = menu.Items.Add("Add New Dock", null, (_, _) => AddNewDock());
        menu.Items.Add("Open NitroDock Folder", null, (_, _) =>
            Process.Start(new ProcessStartInfo("explorer.exe", AppPaths.RootDir) { UseShellExecute = true }));
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Exit NitroDock", null, (_, _) => ExitApplication());

        return menu;
    }

    private static Icon CreateTrayIcon()
    {
        return LoadTrayIcon(AppContext.BaseDirectory, Application.ExecutablePath);
    }

    // The caller owns the returned icon and disposes it.
    public static Icon LoadTrayIcon(string appBaseDir, string exePath)
    {
        string icoPath = Path.Combine(appBaseDir, "res", "ndlogo", "nitrodock_icon.ico");
        if (File.Exists(icoPath))
        {
            try
            {
                return new Icon(icoPath, SystemInformation.SmallIconSize);
            }
            catch (Exception ex) when (ex is ArgumentException or Win32Exception or IOException or UnauthorizedAccessException)
            {
                Trace.TraceWarning($"NitroDock: could not load the tray icon file ({ex.GetType().Name}).");
            }
        }

        try
        {
            Icon? associated = Icon.ExtractAssociatedIcon(exePath);
            if (associated != null)
            {
                return associated;
            }
        }
        catch (Exception ex) when (ex is ArgumentException or Win32Exception or IOException or UnauthorizedAccessException)
        {
            Trace.TraceWarning($"NitroDock: could not read the program icon ({ex.GetType().Name}).");
        }

        return DrawTrayIcon();
    }

    private static Icon DrawTrayIcon()
    {
        using var bmp = new Bitmap(32, 32);
        using (Graphics g = Graphics.FromImage(bmp))
        {
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);
            using var bg = new SolidBrush(Color.FromArgb(24, 32, 44));
            using var accent = new SolidBrush(Color.FromArgb(0, 210, 240));
            using var border = new Pen(Color.FromArgb(100, 220, 255), 2f);
            g.FillEllipse(bg, 2, 2, 28, 28);
            g.DrawEllipse(border, 2, 2, 28, 28);
            g.FillRectangle(accent, 9, 10, 14, 4);
            g.FillRectangle(accent, 9, 17, 14, 4);
        }

        // Icon.FromHandle does not own the handle, so return an owning copy and free the original.
        IntPtr hIcon = bmp.GetHicon();
        try
        {
            using Icon borrowed = Icon.FromHandle(hIcon);
            return (Icon)borrowed.Clone();
        }
        finally
        {
            DestroyIcon(hIcon);
        }
    }

    [DllImport("user32.dll")]
    private static extern bool DestroyIcon(IntPtr icon);

    // A message-only window, so the hotkey does not depend on any dock window.
    private sealed class HotkeyWindow : NativeWindow
    {
        public event EventHandler? Pressed;

        public HotkeyWindow()
        {
            CreateHandle(new CreateParams { Parent = new IntPtr(-3) });
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == LayeredWindowHelper.WM_HOTKEY)
            {
                Pressed?.Invoke(this, EventArgs.Empty);
                return;
            }

            base.WndProc(ref m);
        }
    }
}

// Reports changes under the icon folder on the UI thread, once per burst of events.
public sealed class IconFolderWatcher : IDisposable
{
    public const int DebounceMs = 250;

    // File system events arrive on a pool thread; this control brings them to the creating thread.
    private readonly Control _marshal = new();
    private readonly System.Windows.Forms.Timer _debounceTimer = new() { Interval = DebounceMs };
    private readonly Action _changed;
    private FileSystemWatcher? _watcher;

    public IconFolderWatcher(string folder, Action changed)
    {
        _changed = changed;
        _ = _marshal.Handle;
        _debounceTimer.Tick += debounceTimer_Tick;

        try
        {
            Directory.CreateDirectory(folder);
            _watcher = new FileSystemWatcher(folder)
            {
                IncludeSubdirectories = true,
                NotifyFilter = NotifyFilters.FileName | NotifyFilters.DirectoryName | NotifyFilters.LastWrite | NotifyFilters.Size,
                SynchronizingObject = _marshal
            };
            _watcher.Changed += watcher_Changed;
            _watcher.Created += watcher_Changed;
            _watcher.Deleted += watcher_Changed;
            _watcher.Renamed += watcher_Renamed;
            _watcher.Error += watcher_Error;
            _watcher.EnableRaisingEvents = true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or SecurityException or Win32Exception)
        {
            // The dock still runs; icons just need a restart to reload.
            Trace.TraceWarning($"NitroDock: the icon folder is not watched ({ex.GetType().Name}).");
            _watcher?.Dispose();
            _watcher = null;
        }
    }

    public bool IsWatching => _watcher != null;

    private void watcher_Changed(object sender, FileSystemEventArgs e) => Restart();

    private void watcher_Renamed(object sender, RenamedEventArgs e) => Restart();

    // Events were lost (for example a full buffer), so reload to be safe.
    private void watcher_Error(object sender, ErrorEventArgs e) => Restart();

    private void Restart()
    {
        // An event still in flight during Dispose must not restart the timer.
        if (_watcher == null)
        {
            return;
        }

        _debounceTimer.Stop();
        _debounceTimer.Start();
    }

    private void debounceTimer_Tick(object? sender, EventArgs e)
    {
        _debounceTimer.Stop();
        _changed();
    }

    public void Dispose()
    {
        _watcher?.Dispose();
        _watcher = null;
        _debounceTimer.Dispose();
        _marshal.Dispose();
    }
}
