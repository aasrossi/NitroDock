using System.Diagnostics;
using NitroDock.Docklets;
using NitroDock.Models;
using NitroDock.Native;
using NitroDock.Rendering;
using NitroDock.Services;
using SkiaSharp;

namespace NitroDock.UI;

public sealed class DockForm : Form
{
    private readonly DockInstanceConfig _config;
    private readonly DockManager _manager;
    private readonly DockRenderer _renderer;
    private readonly SkinManager _skinManager;
    private readonly IconService _iconService;
    private readonly DarkContextMenuRenderer _menuRenderer = new();
    private readonly ToolTip _toolTip = new();

    private DockLayout _layout;
    private int _hoveredSlotIndex = -1;

    private const int RecycleBinPollMs = 1500;
    private const int RecycleBinFrameMs = 16;
    private const float RecycleBinBounceMs = 350f;

    private readonly System.Windows.Forms.Timer _recycleBinPollTimer = new() { Interval = RecycleBinPollMs };
    private readonly System.Windows.Forms.Timer _recycleBinAnimTimer = new() { Interval = RecycleBinFrameMs };
    private readonly Stopwatch _recycleBinAnimClock = new();
    private long _recycleBinItemCount;
    private float _recycleBinAnimProgress;

    private const int DragRemoveDistance = 48;
    private const int ShiftKeyState = 4;

    private DockItemConfig? _pressedItem;
    private Point _pressPoint;
    private bool _isDragging;
    private bool _isReordering;
    private int? _dragInsertIndex;
    private int? _dropTargetSlotIndex;
    private DockItemConfig? _classifiedTarget;
    private DropAction _classifiedAction;

    private const int HoverCheckMs = 100;

    private readonly System.Windows.Forms.Timer _hoverCheckTimer = new() { Interval = HoverCheckMs };
    private List<DockItemConfig> _draggedShellItems = [];

    private const int BehaviorPollMs = 50;
    private const int RunningPollMs = 2000;

    private readonly System.Windows.Forms.Timer _behaviorTimer = new() { Interval = BehaviorPollMs };
    private readonly System.Windows.Forms.Timer _runningPollTimer = new() { Interval = RunningPollMs };
    private readonly Stopwatch _behaviorClock = Stopwatch.StartNew();
    private readonly Font _menuFont = new("Segoe UI", 9.5f, FontStyle.Regular);
    private readonly Dictionary<string, string> _exePaths = new(StringComparer.OrdinalIgnoreCase);
    private HashSet<string> _runningItemIds = [];
    private ContextMenuStrip? _menu;
    private Point _shownLocation;
    private float _slideProgress;
    private bool _slideHiding;
    private long _lastTickMs;
    private long _leftAtMs = -1;
    private bool _holdUntilVisited;
    private bool _poppedUp;
    private bool _externalDrag;
    private bool _showWithoutActivation;

    private readonly System.Windows.Forms.Timer _windowPollTimer = new() { Interval = RunningPollMs };
    private MinimizedWindowService? _minimizedWindows;
    private bool _windowsChanged;
    private IntPtr _pressedWindow;
    private IntPtr _menuWindow;

    private const int DockletTickMs = 1000;

    private readonly System.Windows.Forms.Timer _dockletTimer = new() { Interval = DockletTickMs };
    private long _lastDockletDrawMs;

    private sealed record ClockChoice(DockItemConfig Item, string Mode);

    public DockInstanceConfig Config => _config;

    public bool IsOnScreen => Visible && !_slideHiding;

    public Size LayoutSize => _layout.DockSize;

    protected override bool ShowWithoutActivation => _showWithoutActivation;

    public DockForm(
        DockInstanceConfig config,
        DockManager manager,
        DockRenderer renderer,
        SkinManager skinManager,
        IconService iconService)
    {
        _config = config;
        _manager = manager;
        _renderer = renderer;
        _skinManager = skinManager;
        _iconService = iconService;

        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        ShowInTaskbar = false;
        AllowDrop = true;
        Text = $"NitroDock - {_config.Name}";

        _toolTip.InitialDelay = 350;
        _toolTip.ReshowDelay = 150;
        _toolTip.AutoPopDelay = 3000;

        _recycleBinPollTimer.Tick += recycleBinPollTimer_Tick;
        _recycleBinAnimTimer.Tick += recycleBinAnimTimer_Tick;
        _hoverCheckTimer.Tick += hoverCheckTimer_Tick;
        _behaviorTimer.Tick += behaviorTimer_Tick;
        _runningPollTimer.Tick += runningPollTimer_Tick;
        _windowPollTimer.Tick += windowPollTimer_Tick;
        _dockletTimer.Tick += dockletTimer_Tick;

        _layout = DockLayout.Calculate(_config);
    }

    protected override CreateParams CreateParams
    {
        get
        {
            CreateParams cp = base.CreateParams;
            cp.ExStyle |= LayeredWindowHelper.WS_EX_LAYERED | LayeredWindowHelper.WS_EX_TOOLWINDOW;
            return cp;
        }
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        _recycleBinItemCount = Math.Max(0, LayeredWindowHelper.QueryRecycleBin().ItemCount);
        RebuildLayoutAndRender();
        _recycleBinPollTimer.Start();
        ApplyBehaviorSettings();
    }

    public void RebuildLayoutAndRender()
    {
        _layout = DockLayout.Calculate(_config, _minimizedWindows?.Entries, DockLayout.GetMaxMainSpan(_config));
        _shownLocation = _layout.CalculateScreenLocation(_config);

        // While the dock is slid, rendering places the window.
        if (_slideProgress <= 0f)
        {
            Size = _layout.DockSize;
            Location = _shownLocation;
        }

        _dockletTimer.Enabled = _config.Items.Any(i => i.Kind == DockItemKind.Docklet);
        ApplyLayer();
        RenderCurrentState();
    }

    public void RevealDock()
    {
        _showWithoutActivation = true;
        Show();
        _showWithoutActivation = false;

        _slideProgress = 0f;
        _slideHiding = false;
        _leftAtMs = -1;
        // A dock the user asked for stays until the cursor has been to it and left.
        _holdUntilVisited = true;
        _poppedUp = _config.LayerMode != DockLayerMode.AlwaysOnTop;
        RebuildLayoutAndRender();
        UpdateBehaviorTimer();
    }

    public void HideDock()
    {
        if (_menu is { Visible: true })
        {
            _menu.Close();
        }

        ClearHover();
        _toolTip.SetToolTip(this, string.Empty);
        Hide();
    }

    // Redraws after the icon cache was cleared, so changed files are read again.
    public void RefreshIcons() => RenderCurrentState();

    private void RenderCurrentState()
    {
        if (!IsHandleCreated || IsDisposed)
        {
            return;
        }

        // MouseLeave is not always delivered, so a highlighted slot is also re-checked by timer.
        _hoverCheckTimer.Enabled = _hoveredSlotIndex != -1;

        var shown = new Rectangle(_shownLocation, _layout.DockSize);
        (Rectangle visible, Point source) = DockAutoHide.GetSlide(shown, _config.Edge, _slideProgress);
        if (visible.Width <= 0 || visible.Height <= 0)
        {
            // One clear pixel lets the mouse and drags pass straight through a hidden dock.
            using var blank = new SKBitmap(1, 1);
            blank.Erase(SKColors.Transparent);
            var corner = new Point(Math.Min(visible.X, shown.Right - 1), Math.Min(visible.Y, shown.Bottom - 1));
            LayeredWindowHelper.UpdateLayeredBitmap(Handle, blank, corner);
            return;
        }

        using SKBitmap bmp = _renderer.Render(_config, _layout, _hoveredSlotIndex, _recycleBinItemCount > 0, _recycleBinAnimProgress, _dragInsertIndex, _dropTargetSlotIndex, _runningItemIds);
        LayeredWindowHelper.UpdateLayeredBitmap(Handle, bmp, visible.Location, 255, new Rectangle(source, visible.Size));
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button != MouseButtons.Left && (MouseButtons & MouseButtons.Left) != 0)
        {
            // A second button cancels the drag.
            CancelReorder();
            return;
        }

        _isDragging = false;
        _isReordering = false;
        _pressPoint = e.Location;
        // Input is ignored until the dock has fully slid in.
        DockHitResult? pressed = e.Button == MouseButtons.Left && _slideProgress <= 0f ? _layout.HitTest(e.Location) : null;
        _pressedItem = pressed?.Item;
        _pressedWindow = pressed?.Window?.Hwnd ?? IntPtr.Zero;
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (_slideProgress > 0f)
        {
            return;
        }

        if ((e.Button & MouseButtons.Left) != 0 && _pressedItem != null)
        {
            if (!_isDragging && IsPastDragThreshold(e.Location))
            {
                _isDragging = true;
                _isReordering = DockLayout.CanReorder(_pressedItem, _config.LockItems);
                if (_isReordering)
                {
                    _toolTip.SetToolTip(this, string.Empty);
                }
            }

            if (_isDragging)
            {
                if (_isReordering)
                {
                    bool removing = _layout.IsOutsideBy(e.Location, DragRemoveDistance);
                    SetDragCues(removing ? null : _layout.CalculateInsertIndex(e.Location), null);
                }

                return;
            }
        }

        DockHitResult hit = _layout.HitTest(e.Location);
        int nextHover = hit.SlotIndex;

        if (nextHover != _hoveredSlotIndex)
        {
            _hoveredSlotIndex = nextHover;
            RenderCurrentState();

            string? tip = hit.Item != null ? GetItemTooltip(hit.Item) : hit.Window?.Title;
            _toolTip.SetToolTip(this, string.IsNullOrWhiteSpace(tip) ? string.Empty : tip);
        }
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        ClearHover();
    }

    private void ClearHover()
    {
        if (_hoveredSlotIndex == -1)
        {
            return;
        }

        _hoveredSlotIndex = -1;
        _toolTip.SetToolTip(this, string.Empty);
        RenderCurrentState();
    }

    private void hoverCheckTimer_Tick(object? sender, EventArgs e)
    {
        if (!_layout.IsStillHovering(_hoveredSlotIndex, PointToClient(Cursor.Position)))
        {
            ClearHover();
        }
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        bool wasDragging = _isDragging;

        if (e.Button == MouseButtons.Left)
        {
            DockItemConfig? dragged = _isReordering ? _pressedItem : null;
            _pressedItem = null;
            _isDragging = false;
            CancelReorder();

            if (dragged != null)
            {
                FinishReorder(dragged, e.Location);
                return;
            }
        }

        // A press that turned into a drag is never a click, and a sliding dock takes none.
        if (wasDragging || _slideProgress > 0f)
        {
            ApplyWindowChanges();
            return;
        }

        DockHitResult hit = _layout.HitTest(e.Location);

        if (e.Button == MouseButtons.Left && hit.Window != null)
        {
            // Press and release must be on the same window, even if the slots shifted between.
            if (hit.Window.Hwnd == _pressedWindow)
            {
                _minimizedWindows?.RestoreWindow(hit.Window.Hwnd);
            }

            return;
        }

        if (e.Button == MouseButtons.Left && hit.Item != null)
        {
            HandleLeftClick(hit.Item);
            return;
        }

        if (e.Button == MouseButtons.Right)
        {
            ShowContextualMenu(hit, e.Location);
        }
    }

    protected override void OnMouseCaptureChanged(EventArgs e)
    {
        base.OnMouseCaptureChanged(e);
        if (!Capture && _isReordering)
        {
            CancelReorder();
        }
    }

    private bool IsPastDragThreshold(Point location)
    {
        Size drag = SystemInformation.DragSize;
        var box = new Rectangle(_pressPoint.X - drag.Width / 2, _pressPoint.Y - drag.Height / 2, drag.Width, drag.Height);
        return !box.Contains(location);
    }

    private void CancelReorder()
    {
        _isReordering = false;
        SetDragCues(null, null);
    }

    private void FinishReorder(DockItemConfig item, Point location)
    {
        if (_layout.IsOutsideBy(location, DragRemoveDistance))
        {
            RemoveItem(item);
            return;
        }

        int target = _layout.ToItemIndex(_config.Items, _layout.CalculateInsertIndex(location));
        if (DockLayout.MoveToInsertIndex(_config.Items, item, target))
        {
            _manager.SaveConfig();
            RebuildLayoutAndRender();
        }
    }

    private void SetDragCues(int? insertIndex, int? targetSlotIndex)
    {
        if (insertIndex == _dragInsertIndex && targetSlotIndex == _dropTargetSlotIndex)
        {
            return;
        }

        _dragInsertIndex = insertIndex;
        _dropTargetSlotIndex = targetSlotIndex;
        _hoveredSlotIndex = -1;
        RenderCurrentState();
    }

    protected override void OnDragEnter(DragEventArgs drgevent)
    {
        base.OnDragEnter(drgevent);
        _externalDrag = true;
        _classifiedTarget = null;
        ClearHover();
        _draggedShellItems = ReadShellItems(drgevent.Data);
        UpdateExternalDrag(drgevent);
    }

    protected override void OnDragOver(DragEventArgs drgevent)
    {
        base.OnDragOver(drgevent);
        UpdateExternalDrag(drgevent);
    }

    protected override void OnDragLeave(EventArgs e)
    {
        base.OnDragLeave(e);
        _externalDrag = false;
        _draggedShellItems = [];
        SetDragCues(null, null);
        ClearHover();
        ApplyWindowChanges();
    }

    protected override void OnDragDrop(DragEventArgs drgevent)
    {
        base.OnDragDrop(drgevent);
        _externalDrag = false;
        SetDragCues(null, null);
        ClearHover();
        List<DockItemConfig> shellItems = _draggedShellItems;
        _draggedShellItems = [];

        Point client = PointToClient(new Point(drgevent.X, drgevent.Y));
        if (shellItems.Count > 0)
        {
            drgevent.Effect = GetDropEffect(DropAction.PinAtIndex, drgevent);
            if (drgevent.Effect != DragDropEffects.None)
            {
                PinItems(shellItems, _layout.CalculateInsertIndex(client));
            }

            return;
        }

        if (drgevent.Data?.GetData(DataFormats.FileDrop) is not string[] paths || paths.Length == 0)
        {
            return;
        }

        DockHitResult hit = _layout.HitTest(client);
        DropAction action = ClassifyAt(hit);
        DragDropEffects effect = GetDropEffect(action, drgevent);

        if (effect == DragDropEffects.None || action == DropAction.PinAtIndex)
        {
            drgevent.Effect = effect;
            if (effect != DragDropEffects.None)
            {
                PinItems(paths.Select(ShellHelper.CreatePinnedItem).ToList(), _layout.CalculateInsertIndex(client));
            }

            return;
        }

        // The source must never delete originals itself, and a shell dialog must not stall its drag loop.
        drgevent.Effect = DragDropEffects.None;
        BeginInvoke(new Action<DropAction, DockItemConfig, string[], bool>(RunDropAction), action, hit.Item!, paths, effect == DragDropEffects.Move);
    }

    private void UpdateExternalDrag(DragEventArgs drgevent)
    {
        bool hasShellItems = _draggedShellItems.Count > 0;
        if (_slideProgress > 0f || (!hasShellItems && drgevent.Data?.GetDataPresent(DataFormats.FileDrop) != true))
        {
            drgevent.Effect = DragDropEffects.None;
            SetDragCues(null, null);
            return;
        }

        Point client = PointToClient(new Point(drgevent.X, drgevent.Y));
        DockHitResult hit = _layout.HitTest(client);
        DropAction action = hasShellItems ? DropAction.PinAtIndex : ClassifyAt(hit);
        drgevent.Effect = GetDropEffect(action, drgevent);

        if (drgevent.Effect == DragDropEffects.None)
        {
            SetDragCues(null, null);
        }
        else if (action == DropAction.PinAtIndex)
        {
            SetDragCues(_layout.CalculateInsertIndex(client), null);
        }
        else
        {
            SetDragCues(null, hit.SlotIndex);
        }
    }

    private DragDropEffects GetDropEffect(DropAction action, DragEventArgs drgevent)
    {
        if (!ShellHelper.CanDrop(action, _config.LockItems))
        {
            return DragDropEffects.None;
        }

        return ShellHelper.ChooseEffect(action, drgevent.AllowedEffect, (drgevent.KeyState & ShiftKeyState) != 0);
    }

    // Only the icon itself is a drop target; the rest of a slot pins.
    private DropAction ClassifyAt(DockHitResult hit)
    {
        DockItemConfig? iconTarget = hit.Zone == DockHitZone.Icon ? hit.Item : null;
        if (iconTarget == null)
        {
            return DropAction.PinAtIndex;
        }

        // Cached so a shortcut is not resolved through COM on every DragOver message.
        if (!ReferenceEquals(iconTarget, _classifiedTarget))
        {
            _classifiedTarget = iconTarget;
            _classifiedAction = ShellHelper.ClassifyDrop(iconTarget);
        }

        return _classifiedAction;
    }

    // Virtual items have no file path, so their ID lists are only read when there is no file list.
    private static List<DockItemConfig> ReadShellItems(IDataObject? data)
    {
        if (data == null || data.GetDataPresent(DataFormats.FileDrop) || !data.GetDataPresent(ShellHelper.ShellIdListFormat))
        {
            return [];
        }

        return ShellHelper.ReadShellIdList(data.GetData(ShellHelper.ShellIdListFormat));
    }

    private void PinItems(List<DockItemConfig> items, int insertIndex)
    {
        _config.Items.InsertRange(_layout.ToItemIndex(_config.Items, insertIndex), items);
        _manager.SaveConfig();
        RebuildLayoutAndRender();
    }

    private void RunDropAction(DropAction action, DockItemConfig target, string[] paths, bool move)
    {
        string? error = null;
        switch (action)
        {
            case DropAction.DeleteToRecycleBin:
                error = ShellHelper.SendToRecycleBin(Handle, paths);
                PollRecycleBin();
                break;

            case DropAction.CopyOrMoveToFolder:
                error = ShellHelper.CopyOrMoveToFolder(Handle, paths, target.TargetPath, move);
                break;

            case DropAction.LaunchAppWithFiles:
                error = LaunchWithFiles(target, paths);
                break;
        }

        if (error != null)
        {
            MessageBox.Show(error, "NitroDock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private static string? LaunchWithFiles(DockItemConfig target, string[] paths)
    {
        ShortcutInfo? app = ShellHelper.ResolveAppTarget(target);
        if (app == null)
        {
            return $"'{target.Label}' is no longer available.";
        }

        LaunchItem(new DockItemConfig
        {
            Label = app.Label,
            TargetPath = app.TargetPath,
            Arguments = ShellHelper.BuildArguments(app.Arguments, paths),
            WorkingDirectory = app.WorkingDirectory,
            RunWindowStyle = target.RunWindowStyle
        });
        return null;
    }

    private void HandleLeftClick(DockItemConfig item)
    {
        if (item.Kind == DockItemKind.ConfigButton)
        {
            // Posted so the mouse event finishes before the modal dialog opens.
            BeginInvoke(new Action(() => _manager.OpenSettings(this)));
            return;
        }

        if (item.Kind == DockItemKind.Docklet)
        {
            BeginInvoke(new Action<DockItemConfig>(ClickDocklet), item);
            return;
        }

        LaunchItem(item);
    }

    private void ClickDocklet(DockItemConfig item)
    {
        if (!_renderer.Docklets.Click(item, this))
        {
            MessageBox.Show($"The docklet '{item.Label}' reported an error.", "NitroDock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        RenderCurrentState();
    }

    private string GetItemTooltip(DockItemConfig item) =>
        item.Kind == DockItemKind.Docklet ? _renderer.Docklets.GetTooltip(item) : item.Label;

    // Keeps the tooltip of a hovered docklet current.
    private void UpdateDockletTooltip()
    {
        if ((_isDragging && Capture) || _externalDrag || _hoveredSlotIndex < 0 || _hoveredSlotIndex >= _layout.Slots.Count)
        {
            return;
        }

        DockItemConfig item = _layout.Slots[_hoveredSlotIndex].Item;
        if (item.Kind != DockItemKind.Docklet)
        {
            return;
        }

        string tip = _renderer.Docklets.GetTooltip(item);
        if (tip != _toolTip.GetToolTip(this))
        {
            _toolTip.SetToolTip(this, tip);
        }
    }

    private void dockletTimer_Tick(object? sender, EventArgs e)
    {
        // Nothing is redrawn while the dock is hidden or fully slid away.
        if (!Visible || _slideProgress >= 1f)
        {
            return;
        }

        int? interval = _renderer.Docklets.GetRefreshIntervalMs(_config.Items);
        long now = Environment.TickCount64;
        if (interval == null || !DockletManager.IsRefreshDue(now, _lastDockletDrawMs, interval.Value))
        {
            return;
        }

        _lastDockletDrawMs = now;
        RenderCurrentState();
        UpdateDockletTooltip();
    }

    private static void LaunchItem(DockItemConfig item)
    {
        try
        {
            if (item.Kind == DockItemKind.RecycleBin)
            {
                Process.Start(new ProcessStartInfo("explorer.exe", "shell:RecycleBinFolder") { UseShellExecute = true });
                return;
            }

            if (item.Kind is DockItemKind.ShellFolder or DockItemKind.Drive)
            {
                OpenPlace(item);
                return;
            }

            if (string.IsNullOrWhiteSpace(item.TargetPath))
            {
                return;
            }

            var psi = new ProcessStartInfo
            {
                FileName = item.TargetPath,
                Arguments = item.Arguments ?? string.Empty,
                UseShellExecute = true,
                WindowStyle = ItemPropertiesForm.ToProcessWindowStyle(item.RunWindowStyle)
            };

            if (!string.IsNullOrWhiteSpace(item.WorkingDirectory) && Directory.Exists(item.WorkingDirectory))
            {
                psi.WorkingDirectory = item.WorkingDirectory;
            }

            Process.Start(psi);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Could not launch '{item.Label}':\n{ex.Message}", "NitroDock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private static void OpenPlace(DockItemConfig item)
    {
        if (!ShellHelper.IsExplorerTarget(item.TargetPath))
        {
            MessageBox.Show($"'{item.Label}' cannot be opened.", "NitroDock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var psi = new ProcessStartInfo(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "explorer.exe"));
        psi.ArgumentList.Add(item.TargetPath);
        Process.Start(psi);
    }

    private void ShowContextualMenu(DockHitResult hit, Point clientPoint)
    {
        if (hit.Window != null)
        {
            ShowWindowMenu(hit.Window, clientPoint);
            return;
        }

        if (hit.Item != null && hit.Item.Kind == DockItemKind.ConfigButton)
        {
            ShowConfigMenu(hit.Item, clientPoint);
            return;
        }

        if (hit.Zone == DockHitZone.ContainerBorder && hit.Item != null)
        {
            ShowContainerMenu(hit.Item, clientPoint);
            return;
        }

        if (hit.Zone == DockHitZone.Icon && hit.Item?.Kind == DockItemKind.Docklet)
        {
            ShowDockletMenu(hit.Item, clientPoint);
            return;
        }

        if (hit.Zone == DockHitZone.Icon && hit.Item != null)
        {
            ShowIconMenu(hit.Item, clientPoint);
            return;
        }

        ShowDockSurfaceMenu(clientPoint);
    }

    private ContextMenuStrip CreateStyledMenu()
    {
        _menu?.Dispose();
        var menu = new ContextMenuStrip
        {
            Renderer = _menuRenderer,
            ShowImageMargin = true,
            Font = _menuFont
        };
        menu.Opened += contextMenu_Opened;
        menu.Closed += contextMenu_Closed;
        _menu = menu;
        return menu;
    }

    private void contextMenu_Opened(object? sender, EventArgs e)
    {
        ClearHover();
    }

    private void contextMenu_Closed(object? sender, ToolStripDropDownClosedEventArgs e)
    {
        ClearHover();

        // Disposed after this event, so the clicked entry can still run.
        if (sender is ContextMenuStrip menu && IsHandleCreated && !IsDisposed)
        {
            BeginInvoke(new Action(menu.Dispose));
        }
    }

    private ToolStripMenuItem BuildBehaviorSubmenu()
    {
        var sub = new ToolStripMenuItem("Behavior");

        var autoHideItem = new ToolStripMenuItem("Auto-Hide") { Checked = _config.AutoHide };
        autoHideItem.Click += autoHideItem_Click;
        sub.DropDownItems.Add(autoHideItem);

        var popupItem = new ToolStripMenuItem("Popup on Mouseover") { Checked = _config.PopupOnMouseover };
        popupItem.Click += popupItem_Click;
        sub.DropDownItems.Add(popupItem);

        var layering = new ToolStripMenuItem("Layering");
        foreach (DockLayerMode mode in Enum.GetValues<DockLayerMode>())
        {
            string label = mode switch
            {
                DockLayerMode.AlwaysOnTop => "Always on Top",
                DockLayerMode.AlwaysOnBottom => "Always on Bottom",
                _ => "Normal"
            };
            var entry = new ToolStripMenuItem(label) { Checked = _config.LayerMode == mode, Tag = mode };
            entry.Click += layerItem_Click;
            layering.DropDownItems.Add(entry);
        }

        sub.DropDownItems.Add(layering);

        var indicatorsItem = new ToolStripMenuItem("Running-App Indicators") { Checked = _config.ShowRunningIndicators };
        indicatorsItem.Click += indicatorsItem_Click;
        sub.DropDownItems.Add(indicatorsItem);

        var minimizeItem = new ToolStripMenuItem("Minimize Windows to Dock") { Checked = _config.MinimizeWindowsToDock };
        minimizeItem.Click += minimizeToDockItem_Click;
        sub.DropDownItems.Add(minimizeItem);
        return sub;
    }

    private void autoHideItem_Click(object? sender, EventArgs e)
    {
        _config.AutoHide = !_config.AutoHide;
        SaveBehavior();
    }

    private void minimizeToDockItem_Click(object? sender, EventArgs e)
    {
        _config.MinimizeWindowsToDock = !_config.MinimizeWindowsToDock;
        SaveBehavior();
    }

    private void ShowWindowMenu(MinimizedWindowEntry window, Point clientPoint)
    {
        _menuWindow = window.Hwnd;
        var menu = CreateStyledMenu();
        menu.Items.Add("Restore Window", null, restoreWindowItem_Click);
        menu.Items.Add("Close Window", null, closeWindowItem_Click);
        menu.Show(this, clientPoint);
    }

    private void restoreWindowItem_Click(object? sender, EventArgs e)
    {
        _minimizedWindows?.RestoreWindow(_menuWindow);
    }

    private void closeWindowItem_Click(object? sender, EventArgs e)
    {
        if (_minimizedWindows?.CloseWindow(_menuWindow) == false)
        {
            MessageBox.Show("Windows did not let NitroDock close that window.", "NitroDock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void ApplyMinimizeToDock()
    {
        if (_config.MinimizeWindowsToDock == (_minimizedWindows != null))
        {
            return;
        }

        if (_minimizedWindows == null)
        {
            _minimizedWindows = new MinimizedWindowService();
            _minimizedWindows.Changed += minimizedWindows_Changed;
            if (!_minimizedWindows.Start())
            {
                MessageBox.Show("Windows would not report minimized windows to NitroDock.", "NitroDock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            _windowPollTimer.Start();
        }
        else
        {
            _windowPollTimer.Stop();
            _minimizedWindows.Dispose();
            _minimizedWindows = null;
        }

        _windowsChanged = false;
        RebuildLayoutAndRender();
    }

    private void minimizedWindows_Changed(object? sender, EventArgs e)
    {
        _windowsChanged = true;
        ApplyWindowChanges();
    }

    // The dock is not resized under a drag or an open menu; the change is applied afterwards.
    private void ApplyWindowChanges()
    {
        if (_windowsChanged && !(_isDragging && Capture) && !_externalDrag && _menu is not { Visible: true })
        {
            _windowsChanged = false;
            RebuildLayoutAndRender();
        }
    }

    private void windowPollTimer_Tick(object? sender, EventArgs e)
    {
        _minimizedWindows?.PruneStale();
        ApplyWindowChanges();
    }

    private void popupItem_Click(object? sender, EventArgs e)
    {
        _config.PopupOnMouseover = !_config.PopupOnMouseover;
        SaveBehavior();
    }

    private void layerItem_Click(object? sender, EventArgs e)
    {
        if (sender is ToolStripMenuItem { Tag: DockLayerMode mode })
        {
            _config.LayerMode = mode;
            SaveBehavior();
        }
    }

    private void indicatorsItem_Click(object? sender, EventArgs e)
    {
        _config.ShowRunningIndicators = !_config.ShowRunningIndicators;
        SaveBehavior();
    }

    private void SaveBehavior()
    {
        _manager.SaveConfig();
        ApplyBehaviorSettings();
    }

    private ToolStripMenuItem BuildAddItemSubmenu()
    {
        var sub = new ToolStripMenuItem("Add Item") { Enabled = !_config.LockItems };

        var system = new ToolStripMenuItem("System && Shell Items");
        foreach (DockItemConfig item in ShellHelper.GetSystemItems())
        {
            system.DropDownItems.Add(CreateAddEntry(item.Label, item));
        }

        sub.DropDownItems.Add(system);

        // Drives are read only when this list opens, so a slow drive cannot delay the menu itself.
        var drives = new ToolStripMenuItem("Disk Drives");
        drives.DropDownItems.Add(new ToolStripMenuItem("(none)") { Enabled = false });
        drives.DropDownOpening += driveMenu_DropDownOpening;
        sub.DropDownItems.Add(drives);

        sub.DropDownItems.Add(BuildDockletSubmenu());
        sub.DropDownItems.Add(CreateAddEntry("Separator", new DockItemConfig { Kind = DockItemKind.Separator }));
        return sub;
    }

    private ToolStripMenuItem CreateAddEntry(string text, DockItemConfig item)
    {
        // A single ampersand in a volume label would be taken as a menu mnemonic.
        var entry = new ToolStripMenuItem(text.Replace("&", "&&")) { Tag = item };
        entry.Click += addItemEntry_Click;
        return entry;
    }

    private void driveMenu_DropDownOpening(object? sender, EventArgs e)
    {
        if (sender is not ToolStripMenuItem menu)
        {
            return;
        }

        menu.DropDownOpening -= driveMenu_DropDownOpening;
        List<DockItemConfig> drives = ShellHelper.GetReadyDrives();
        if (drives.Count == 0)
        {
            return;
        }

        menu.DropDownItems.Clear();
        foreach (DockItemConfig drive in drives)
        {
            menu.DropDownItems.Add(CreateAddEntry(drive.Label, drive));
        }
    }

    private void addItemEntry_Click(object? sender, EventArgs e)
    {
        if (!_config.LockItems && sender is ToolStripMenuItem { Tag: DockItemConfig item })
        {
            _config.Items.Add(item);
            _manager.SaveConfig();
            RebuildLayoutAndRender();
        }
    }

    private ToolStripMenuItem BuildDockletSubmenu()
    {
        var sub = new ToolStripMenuItem("Docklets");
        foreach (DockletInfo info in _renderer.Docklets.Available)
        {
            var item = new DockItemConfig { Kind = DockItemKind.Docklet, Label = info.DisplayName, TargetPath = info.TypeId };
            sub.DropDownItems.Add(CreateAddEntry(info.DisplayName, item));
        }

        foreach (string file in _renderer.Docklets.FailedFiles)
        {
            sub.DropDownItems.Add(new ToolStripMenuItem($"{file.Replace("&", "&&")} (could not load)") { Enabled = false });
        }

        return sub;
    }

    private void ShowDockletMenu(DockItemConfig item, Point clientPoint)
    {
        var menu = CreateStyledMenu();
        if (item.TargetPath.Equals(ClockDocklet.ClockTypeId, StringComparison.OrdinalIgnoreCase))
        {
            string mode = ClockDocklet.NormalizeMode(item.Arguments);
            menu.Items.Add(CreateClockEntry("Analog Mode", item, ClockDocklet.AnalogMode, mode));
            menu.Items.Add(CreateClockEntry("Digital 12-Hour", item, ClockDocklet.Digital12Mode, mode));
            menu.Items.Add(CreateClockEntry("Digital 24-Hour", item, ClockDocklet.Digital24Mode, mode));
            var dateTime = new ToolStripMenuItem("Date && Time Settings");
            dateTime.Click += dateTimeSettingsItem_Click;
            menu.Items.Add(dateTime);
        }
        else if (item.TargetPath.Equals(RamDocklet.RamTypeId, StringComparison.OrdinalIgnoreCase))
        {
            menu.Items.Add(CreateItemEntry("Trim Idle RAM", item, trimIdleRamItem_Click));
            var taskManager = new ToolStripMenuItem("Open Task Manager");
            taskManager.Click += taskManagerItem_Click;
            menu.Items.Add(taskManager);
        }

        if (!_config.LockItems)
        {
            if (menu.Items.Count > 0)
            {
                menu.Items.Add(new ToolStripSeparator());
            }

            menu.Items.Add(CreateItemEntry("Move Up", item, moveUpItem_Click));
            menu.Items.Add(CreateItemEntry("Move Down", item, moveDownItem_Click));
            menu.Items.Add(CreateItemEntry("Remove Item", item, removeItem_Click));
        }

        if (menu.Items.Count == 0)
        {
            menu.Items.Add(new ToolStripMenuItem(item.Label.Replace("&", "&&")) { Enabled = false });
        }

        menu.Show(this, clientPoint);
    }

    private ToolStripMenuItem CreateClockEntry(string text, DockItemConfig item, string mode, string current)
    {
        var entry = new ToolStripMenuItem(text) { Checked = mode == current, Tag = new ClockChoice(item, mode) };
        entry.Click += clockModeItem_Click;
        return entry;
    }

    private static ToolStripMenuItem CreateItemEntry(string text, DockItemConfig item, EventHandler handler)
    {
        var entry = new ToolStripMenuItem(text) { Tag = item };
        entry.Click += handler;
        return entry;
    }

    private void clockModeItem_Click(object? sender, EventArgs e)
    {
        if (sender is ToolStripMenuItem { Tag: ClockChoice choice })
        {
            choice.Item.Arguments = choice.Mode;
            _manager.SaveConfig();
            RenderCurrentState();
        }
    }

    private void dateTimeSettingsItem_Click(object? sender, EventArgs e)
    {
        try
        {
            Process.Start(new ProcessStartInfo("ms-settings:dateandtime") { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Could not open Date & Time Settings:\n{ex.Message}", "NitroDock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void trimIdleRamItem_Click(object? sender, EventArgs e)
    {
        if (sender is ToolStripMenuItem { Tag: DockItemConfig item })
        {
            ClickDocklet(item);
        }
    }

    private void taskManagerItem_Click(object? sender, EventArgs e)
    {
        try
        {
            Process.Start(new ProcessStartInfo("taskmgr.exe") { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Could not open Task Manager:\n{ex.Message}", "NitroDock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void moveUpItem_Click(object? sender, EventArgs e)
    {
        if (!_config.LockItems && sender is ToolStripMenuItem { Tag: DockItemConfig item })
        {
            MoveItem(item, -1);
        }
    }

    private void moveDownItem_Click(object? sender, EventArgs e)
    {
        if (!_config.LockItems && sender is ToolStripMenuItem { Tag: DockItemConfig item })
        {
            MoveItem(item, +1);
        }
    }

    private void removeItem_Click(object? sender, EventArgs e)
    {
        if (!_config.LockItems && sender is ToolStripMenuItem { Tag: DockItemConfig item })
        {
            RemoveItem(item);
        }
    }

    private void ShowConfigMenu(DockItemConfig configItem, Point clientPoint)
    {
        var menu = CreateStyledMenu();

        menu.Items.Add("Dock Settings...", null, (_, _) => _manager.OpenSettings(this));
        menu.Items.Add(new ToolStripSeparator());

        menu.Items.Add(BuildSkinSubmenu());
        var iconSub = new ToolStripMenuItem("Icon");
        iconSub.DropDownItems.Add("Change Config Icon...", null, (_, _) => PickCustomIcon(configItem));
        iconSub.DropDownItems.Add(new ToolStripSeparator());
        iconSub.DropDownItems.Add("Icon Editor", null, (_, _) => OpenIconEditor());
        menu.Items.Add(iconSub);
        menu.Items.Add(BuildCornersSubmenu());
        menu.Items.Add(BuildPositionSubmenu());
        menu.Items.Add(BuildMonitorSubmenu());
        menu.Items.Add(BuildAppearanceSubmenu());
        menu.Items.Add(BuildBehaviorSubmenu());

        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(BuildAddItemSubmenu());
        menu.Items.Add("Add New Dock", null, (_, _) => _manager.AddNewDock());
        if (_manager.DockCount > 1)
        {
            menu.Items.Add($"Close '{_config.Name}'", null, (_, _) => _manager.RemoveDock(this));
        }

        var lockItem = new ToolStripMenuItem("Lock Items") { Checked = _config.LockItems };
        lockItem.Click += (_, _) =>
        {
            _config.LockItems = !_config.LockItems;
            _manager.SaveConfig();
        };
        menu.Items.Add(lockItem);

        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Open NitroDock Folder", null, (_, _) =>
            Process.Start(new ProcessStartInfo("explorer.exe", AppPaths.RootDir) { UseShellExecute = true }));
        menu.Items.Add("Exit NitroDock", null, (_, _) => _manager.ExitApplication());

        menu.Show(this, clientPoint);
    }

    private void ShowIconMenu(DockItemConfig item, Point clientPoint)
    {
        var menu = CreateStyledMenu();

        if (item.Kind == DockItemKind.RecycleBin)
        {
            menu.Items.Add("Open Recycle Bin", null, (_, _) => LaunchItem(item));
            menu.Items.Add("Empty Recycle Bin", null, (_, _) => EmptyRecycleBin());
            menu.Items.Add(new ToolStripSeparator());
        }
        else if (item.Kind != DockItemKind.Separator)
        {
            menu.Items.Add("Open", null, (_, _) => LaunchItem(item));
            if (!string.IsNullOrWhiteSpace(item.TargetPath) && File.Exists(item.TargetPath))
            {
                menu.Items.Add("Open File Location", null, (_, _) =>
                    Process.Start(new ProcessStartInfo("explorer.exe", $"/select,\"{item.TargetPath}\"") { UseShellExecute = true }));
            }
            menu.Items.Add(new ToolStripSeparator());
        }

        if (item.Kind != DockItemKind.Separator)
        {
            menu.Items.Add(new ToolStripMenuItem("Icon Settings...", null, iconSettingsItem_Click) { Tag = item });
        }
        menu.Items.Add("Change Icon...", null, (_, _) => PickCustomIcon(item));

        var containerSub = new ToolStripMenuItem("Icon Container");
        containerSub.DropDownItems.Add("Add Background Texture...", null, (_, _) => PickContainerTexture(item));
        containerSub.DropDownItems.Add("Change Background Color...", null, (_, _) => PickContainerColor(item));
        containerSub.DropDownItems.Add("Make Transparent", null, (_, _) => ClearContainerBackground(item));
        menu.Items.Add(containerSub);

        if (!_config.LockItems)
        {
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add("Move Up", null, (_, _) => MoveItem(item, -1));
            menu.Items.Add("Move Down", null, (_, _) => MoveItem(item, +1));
            menu.Items.Add("Remove Item", null, (_, _) => RemoveItem(item));
        }

        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(BuildPositionSubmenu());
        menu.Items.Add(BuildSkinSubmenu());
        menu.Items.Add(BuildCornersSubmenu());

        menu.Show(this, clientPoint);
    }

    private void ShowContainerMenu(DockItemConfig item, Point clientPoint)
    {
        var menu = CreateStyledMenu();
        menu.Items.Add("Add Background Texture...", null, (_, _) => PickContainerTexture(item));
        menu.Items.Add("Change Background Color...", null, (_, _) => PickContainerColor(item));
        menu.Items.Add("Make Transparent", null, (_, _) => ClearContainerBackground(item));
        menu.Items.Add(new ToolStripSeparator());

        var dividersToggle = new ToolStripMenuItem("Show Slot Dividers") { Checked = _config.ShowSlotDividers };
        dividersToggle.Click += (_, _) =>
        {
            _config.ShowSlotDividers = !_config.ShowSlotDividers;
            _manager.SaveConfig();
            RenderCurrentState();
        };
        menu.Items.Add(dividersToggle);

        menu.Show(this, clientPoint);
    }

    private void ShowDockSurfaceMenu(Point clientPoint)
    {
        var menu = CreateStyledMenu();
        menu.Items.Add("Dock Settings...", null, (_, _) => _manager.OpenSettings(this));
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(BuildSkinSubmenu());
        menu.Items.Add(BuildCornersSubmenu());
        menu.Items.Add(BuildPositionSubmenu());
        menu.Items.Add(BuildMonitorSubmenu());
        menu.Items.Add(BuildAppearanceSubmenu());
        menu.Items.Add(BuildBehaviorSubmenu());
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(BuildAddItemSubmenu());
        menu.Items.Add("Add New Dock", null, (_, _) => _manager.AddNewDock());

        var lockItem = new ToolStripMenuItem("Lock Items") { Checked = _config.LockItems };
        lockItem.Click += (_, _) =>
        {
            _config.LockItems = !_config.LockItems;
            _manager.SaveConfig();
        };
        menu.Items.Add(lockItem);

        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Exit NitroDock", null, (_, _) => _manager.ExitApplication());
        menu.Show(this, clientPoint);
    }

    private ToolStripMenuItem BuildSkinSubmenu()
    {
        var sub = new ToolStripMenuItem("Skin");
        foreach (string skinName in _skinManager.GetAvailableSkinNames())
        {
            var entry = new ToolStripMenuItem(skinName)
            {
                Checked = string.Equals(_config.SkinName, skinName, StringComparison.OrdinalIgnoreCase)
            };
            entry.Click += (_, _) =>
            {
                _config.SkinName = skinName;
                _manager.SaveConfig();
                RenderCurrentState();
            };
            sub.DropDownItems.Add(entry);
        }
        sub.DropDownItems.Add(new ToolStripSeparator());
        sub.DropDownItems.Add("Skin Editor", null, (_, _) => OpenSkinEditor());
        return sub;
    }

    public static string? FindSkinEditorExe(string appBaseDir) =>
        FindEditorExe(appBaseDir, "Skin", "NitroDockSkinEditor.exe");

    public static string? FindIconEditorExe(string appBaseDir) =>
        FindEditorExe(appBaseDir, "Icon", "NitroDockIconEditor.exe");

    private static string? FindEditorExe(string appBaseDir, string editorFolder, string exeName)
    {
        string baseDir = Path.TrimEndingDirectorySeparator(Path.GetFullPath(appBaseDir));
        var candidates = new List<string>
        {
            Path.Combine(baseDir, exeName),
            Path.Combine(baseDir, "Editors", editorFolder, exeName)
        };

        // The sibling build output is searched only from a <project>\bin\<configuration>
        // layout, so a published or installed copy never looks for programs higher up the drive.
        var configuration = new DirectoryInfo(baseDir);
        DirectoryInfo? bin = configuration.Parent;
        bool isDebug = string.Equals(configuration.Name, "Debug", StringComparison.OrdinalIgnoreCase);
        bool isRelease = string.Equals(configuration.Name, "Release", StringComparison.OrdinalIgnoreCase);
        if ((isDebug || isRelease) &&
            string.Equals(bin?.Name, "bin", StringComparison.OrdinalIgnoreCase) &&
            bin?.Parent is { } project)
        {
            foreach (string build in new[] { isDebug ? "Debug" : "Release", isDebug ? "Release" : "Debug" })
            {
                candidates.Add(Path.Combine(project.FullName, "Editors", editorFolder, "bin", build, exeName));
            }
        }

        return candidates.FirstOrDefault(File.Exists);
    }

    private static void OpenSkinEditor() =>
        LaunchEditor(FindSkinEditorExe(AppPaths.RootDir), "Skin Editor", "NitroDockSkinEditor", "--skins", AppPaths.SkinsDir);

    private static void OpenIconEditor() =>
        LaunchEditor(FindIconEditorExe(AppPaths.RootDir), "Icon Editor", "NitroDockIconEditor", "--icons", AppPaths.IconsDir);

    private static void LaunchEditor(string? editorPath, string editorName, string projectName, string option, string folder)
    {
        if (editorPath == null)
        {
            MessageBox.Show($"The {editorName} was not found.\nBuild the {projectName} project, then try again.",
                "NitroDock", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var startInfo = new ProcessStartInfo(editorPath);
        startInfo.ArgumentList.Add(option);
        startInfo.ArgumentList.Add(folder);
        try
        {
            Process.Start(startInfo)?.Dispose();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Could not start the {editorName}:\n{ex.Message}", "NitroDock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private ToolStripMenuItem BuildCornersSubmenu()
    {
        var sub = new ToolStripMenuItem("Corners");
        foreach (CornerStyle style in Enum.GetValues<CornerStyle>())
        {
            var entry = new ToolStripMenuItem(style.ToString())
            {
                Checked = _config.CornerStyle == style
            };
            entry.Click += (_, _) =>
            {
                _config.CornerStyle = style;
                _manager.SaveConfig();
                RenderCurrentState();
            };
            sub.DropDownItems.Add(entry);
        }
        return sub;
    }

    private ToolStripMenuItem BuildPositionSubmenu()
    {
        var sub = new ToolStripMenuItem("Position");
        foreach (DockEdge edge in Enum.GetValues<DockEdge>())
        {
            var entry = new ToolStripMenuItem(edge.ToString())
            {
                Checked = _config.Edge == edge
            };
            entry.Click += (_, _) =>
            {
                _config.Edge = edge;
                _manager.SaveConfig();
                RebuildLayoutAndRender();
            };
            sub.DropDownItems.Add(entry);
        }
        return sub;
    }

    private ToolStripMenuItem BuildMonitorSubmenu()
    {
        var sub = new ToolStripMenuItem("Monitor");
        Screen[] screens = Screen.AllScreens;
        for (int i = 0; i < screens.Length; i++)
        {
            Screen s = screens[i];
            string label = s.Primary ? $"Monitor {i + 1} (Primary)" : $"Monitor {i + 1}";
            bool isCurrent = string.Equals(_config.MonitorDeviceName, s.DeviceName, StringComparison.OrdinalIgnoreCase)
                || (string.IsNullOrEmpty(_config.MonitorDeviceName) && s.Primary);

            var entry = new ToolStripMenuItem(label) { Checked = isCurrent };
            entry.Click += (_, _) =>
            {
                _config.MonitorDeviceName = s.DeviceName;
                _manager.SaveConfig();
                RebuildLayoutAndRender();
            };
            sub.DropDownItems.Add(entry);
        }
        return sub;
    }

    private ToolStripMenuItem BuildAppearanceSubmenu()
    {
        var sub = new ToolStripMenuItem("Appearance");

        var glowToggle = new ToolStripMenuItem("Hover Glow") { Checked = _config.HoverGlowEnabled };
        glowToggle.Click += (_, _) =>
        {
            _config.HoverGlowEnabled = !_config.HoverGlowEnabled;
            _manager.SaveConfig();
            RenderCurrentState();
        };
        sub.DropDownItems.Add(glowToggle);

        var zoomToggle = new ToolStripMenuItem("Hover Zoom (Optional)") { Checked = _config.HoverZoomEnabled };
        zoomToggle.Click += (_, _) =>
        {
            _config.HoverZoomEnabled = !_config.HoverZoomEnabled;
            _manager.SaveConfig();
            RenderCurrentState();
        };
        sub.DropDownItems.Add(zoomToggle);

        var dividersToggle = new ToolStripMenuItem("Slot Dividers") { Checked = _config.ShowSlotDividers };
        dividersToggle.Click += (_, _) =>
        {
            _config.ShowSlotDividers = !_config.ShowSlotDividers;
            _manager.SaveConfig();
            RenderCurrentState();
        };
        sub.DropDownItems.Add(dividersToggle);

        var containersToggle = new ToolStripMenuItem("Slot Container Tint") { Checked = _config.ShowSlotContainers };
        containersToggle.Click += (_, _) =>
        {
            _config.ShowSlotContainers = !_config.ShowSlotContainers;
            _manager.SaveConfig();
            RenderCurrentState();
        };
        sub.DropDownItems.Add(containersToggle);

        var opacitySub = new ToolStripMenuItem("Background Opacity");
        foreach (int pct in new[] { 100, 88, 70, 50, 30, 0 })
        {
            var entry = new ToolStripMenuItem($"{pct}%")
            {
                Checked = Math.Abs((int)Math.Round(_config.BackgroundOpacity * 100) - pct) <= 4
            };
            entry.Click += (_, _) =>
            {
                _config.BackgroundOpacity = pct / 100f;
                _manager.SaveConfig();
                RenderCurrentState();
            };
            opacitySub.DropDownItems.Add(entry);
        }
        sub.DropDownItems.Add(opacitySub);

        return sub;
    }

    private void iconSettingsItem_Click(object? sender, EventArgs e)
    {
        if (sender is not ToolStripMenuItem { Tag: DockItemConfig item })
        {
            return;
        }

        using var dlg = new ItemPropertiesForm(item);
        if (dlg.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        if (dlg.IconOrTargetChanged)
        {
            _iconService.InvalidateCache();
        }
        _manager.SaveConfig();
        RenderCurrentState();
    }

    private void PickCustomIcon(DockItemConfig item)
    {
        using var dlg = new OpenFileDialog
        {
            Title = "Select Icon Image",
            InitialDirectory = AppPaths.IconsDir,
            Filter = "Images (*.png;*.ico;*.jpg;*.jpeg)|*.png;*.ico;*.jpg;*.jpeg|All Files (*.*)|*.*"
        };

        if (dlg.ShowDialog(this) == DialogResult.OK)
        {
            item.CustomIconPath = AppPaths.MakeRelativeIfInside(dlg.FileName, AppPaths.IconsDir);
            _iconService.InvalidateCache();
            _manager.SaveConfig();
            RenderCurrentState();
        }
    }

    private void PickContainerTexture(DockItemConfig item)
    {
        using var dlg = new OpenFileDialog
        {
            Title = "Select Container Background Texture",
            InitialDirectory = AppPaths.TexturesDir,
            Filter = "Images (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg|All Files (*.*)|*.*"
        };

        if (dlg.ShowDialog(this) == DialogResult.OK)
        {
            item.ContainerTexturePath = AppPaths.MakeRelativeIfInside(dlg.FileName, AppPaths.TexturesDir);
            _iconService.InvalidateCache();
            _manager.SaveConfig();
            RenderCurrentState();
        }
    }

    private void PickContainerColor(DockItemConfig item)
    {
        using var dlg = new ColorDialog
        {
            FullOpen = true,
            Color = item.ContainerBackColorArgb.HasValue
                ? Color.FromArgb(item.ContainerBackColorArgb.Value)
                : Color.FromArgb(40, 50, 68)
        };

        if (dlg.ShowDialog(this) == DialogResult.OK)
        {
            Color chosen = Color.FromArgb(165, dlg.Color.R, dlg.Color.G, dlg.Color.B);
            item.ContainerBackColorArgb = chosen.ToArgb();
            _manager.SaveConfig();
            RenderCurrentState();
        }
    }

    private void ClearContainerBackground(DockItemConfig item)
    {
        item.ContainerBackColorArgb = null;
        item.ContainerTexturePath = null;
        _manager.SaveConfig();
        RenderCurrentState();
    }

    private void MoveItem(DockItemConfig item, int delta)
    {
        int idx = _config.Items.IndexOf(item);
        int target = idx + delta;
        if (idx < 0 || target < 0 || target >= _config.Items.Count)
        {
            return;
        }

        _config.Items.RemoveAt(idx);
        _config.Items.Insert(target, item);
        _manager.SaveConfig();
        RebuildLayoutAndRender();
    }

    private void RemoveItem(DockItemConfig item)
    {
        if (item.Kind == DockItemKind.ConfigButton)
        {
            return;
        }

        _config.Items.Remove(item);
        _hoveredSlotIndex = -1;
        _manager.SaveConfig();
        RebuildLayoutAndRender();
    }

    private void EmptyRecycleBin()
    {
        try
        {
            int result = LayeredWindowHelper.SHEmptyRecycleBin(Handle, null, 0);

            // An already empty bin also returns a failure code, so confirm items remain before reporting.
            if (result < 0 &&
                result != LayeredWindowHelper.HRESULT_CANCELLED &&
                LayeredWindowHelper.QueryRecycleBin().ItemCount != 0)
            {
                MessageBox.Show($"Could not empty Recycle Bin (error 0x{result:X8}).", "NitroDock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Could not empty Recycle Bin:\n{ex.Message}", "NitroDock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        PollRecycleBin();
    }

    private void PollRecycleBin()
    {
        if (!_config.Items.Any(i => i.Kind == DockItemKind.RecycleBin))
        {
            return;
        }

        long count = LayeredWindowHelper.QueryRecycleBin().ItemCount;
        if (count < 0 || count == _recycleBinItemCount)
        {
            return;
        }

        _recycleBinItemCount = count;
        _recycleBinAnimClock.Restart();
        _recycleBinAnimTimer.Start();
    }

    private void recycleBinPollTimer_Tick(object? sender, EventArgs e)
    {
        PollRecycleBin();
    }

    private void recycleBinAnimTimer_Tick(object? sender, EventArgs e)
    {
        float progress = (float)_recycleBinAnimClock.Elapsed.TotalMilliseconds / RecycleBinBounceMs;
        if (progress >= 1f)
        {
            _recycleBinAnimTimer.Stop();
            _recycleBinAnimClock.Stop();
            progress = 0f;
        }

        _recycleBinAnimProgress = progress;
        RenderCurrentState();
    }

    public void ApplyBehaviorSettings()
    {
        _poppedUp = false;
        _holdUntilVisited = false;
        _leftAtMs = -1;
        _exePaths.Clear();
        if (!_config.AutoHide)
        {
            _slideProgress = 0f;
            _slideHiding = false;
        }

        ApplyLayer();
        _runningPollTimer.Enabled = _config.ShowRunningIndicators;
        ApplyMinimizeToDock();
        RefreshRunningItems();
        UpdateBehaviorTimer();
        RenderCurrentState();
    }

    private void ApplyLayer()
    {
        if (IsHandleCreated)
        {
            LayeredWindowHelper.SetLayer(Handle, _poppedUp ? DockLayerMode.AlwaysOnTop : _config.LayerMode);
        }
    }

    private void RestoreLayer()
    {
        _poppedUp = false;
        ApplyLayer();
        if (_config.LayerMode == DockLayerMode.Normal)
        {
            LayeredWindowHelper.MoveBehindForeground(Handle);
        }
    }

    private void UpdateBehaviorTimer()
    {
        bool popup = _config.PopupOnMouseover && _config.LayerMode != DockLayerMode.AlwaysOnTop;
        bool needed = _config.AutoHide || popup || _poppedUp || _slideProgress > 0f;
        if (needed && !_behaviorTimer.Enabled)
        {
            _lastTickMs = _behaviorClock.ElapsedMilliseconds;
        }

        _behaviorTimer.Enabled = needed;
    }

    private void behaviorTimer_Tick(object? sender, EventArgs e)
    {
        long now = _behaviorClock.ElapsedMilliseconds;
        int elapsed = (int)Math.Min(now - _lastTickMs, BehaviorPollMs);
        _lastTickMs = now;
        if (!Visible)
        {
            return;
        }

        var shown = new Rectangle(_shownLocation, _layout.DockSize);
        Rectangle screen = Screen.FromRectangle(shown).Bounds;
        Point cursor = Cursor.Position;
        bool onStrip = DockAutoHide.GetTriggerStrip(screen, shown, _config.Edge).Contains(cursor);
        bool hovering = onStrip || (_slideProgress < 1f && DockAutoHide.GetKeepOpenArea(screen, shown, _config.Edge).Contains(cursor));

        // A menu, a drag or a modal dialog keeps the dock where it is.
        bool busy = _menu is { Visible: true } || (_isDragging && Capture) || _externalDrag || !CanFocus;

        if (hovering)
        {
            _holdUntilVisited = false;
        }

        if (hovering || busy)
        {
            _leftAtMs = -1;
        }
        else if (_leftAtMs < 0)
        {
            _leftAtMs = now;
        }

        bool away = _leftAtMs >= 0 && !_holdUntilVisited && now - _leftAtMs >= DockAutoHide.ClampDelay(_config.AutoHideDelayMs);

        if (_config.PopupOnMouseover && _config.LayerMode != DockLayerMode.AlwaysOnTop && onStrip && !_poppedUp)
        {
            _poppedUp = true;
            ApplyLayer();
        }

        if (!_config.AutoHide || hovering || busy)
        {
            _slideHiding = false;
        }
        else if (away)
        {
            _slideHiding = true;
        }

        float next = DockAutoHide.Advance(_slideProgress, _slideHiding, elapsed, DockAutoHide.ClampDuration(_config.AutoHideDurationMs));
        if (next != _slideProgress)
        {
            if (_slideProgress <= 0f)
            {
                _hoveredSlotIndex = -1;
                _toolTip.SetToolTip(this, string.Empty);
            }

            _slideProgress = next;
            RenderCurrentState();
        }

        // The layer drops back only after the dock has finished leaving.
        if (_poppedUp && away && (!_config.AutoHide || _slideProgress >= 1f))
        {
            RestoreLayer();
        }

        _behaviorTimer.Interval = next > 0f && next < 1f ? RecycleBinFrameMs : BehaviorPollMs;
        UpdateBehaviorTimer();
    }

    private void RefreshRunningItems()
    {
        HashSet<string> running = [];
        if (_config.ShowRunningIndicators)
        {
            var items = new List<(string Id, string ExePath)>();
            foreach (DockItemConfig item in _config.Items)
            {
                string exePath = GetExePath(item);
                if (exePath.Length > 0)
                {
                    items.Add((item.Id, exePath));
                }
            }

            if (items.Count > 0)
            {
                running = LayeredWindowHelper.MatchRunningItems(items, LayeredWindowHelper.GetVisibleWindowProcessPaths());
            }
        }

        if (!running.SetEquals(_runningItemIds))
        {
            _runningItemIds = running;
            RenderCurrentState();
        }
    }

    // Cached so a shortcut is not resolved through COM on every poll.
    private string GetExePath(DockItemConfig item)
    {
        if (_exePaths.TryGetValue(item.Id, out string? cached))
        {
            return cached;
        }

        ShortcutInfo? app = ShellHelper.ResolveAppTarget(item);
        string exePath = app == null ? string.Empty : Path.GetFullPath(Environment.ExpandEnvironmentVariables(app.TargetPath));
        _exePaths[item.Id] = exePath;
        return exePath;
    }

    private void runningPollTimer_Tick(object? sender, EventArgs e)
    {
        if (Visible)
        {
            RefreshRunningItems();
        }
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == LayeredWindowHelper.WM_WINDOWPOSCHANGING && _config.LayerMode == DockLayerMode.AlwaysOnBottom && !_poppedUp)
        {
            LayeredWindowHelper.KeepAtBottom(m.LParam);
        }

        base.WndProc(ref m);
    }

    private void InitializeComponent()
    {

    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _recycleBinPollTimer.Dispose();
            _recycleBinAnimTimer.Dispose();
            _hoverCheckTimer.Dispose();
            _behaviorTimer.Dispose();
            _runningPollTimer.Dispose();
            _windowPollTimer.Dispose();
            _dockletTimer.Dispose();
            _minimizedWindows?.Dispose();
            _menu?.Dispose();
            _menuFont.Dispose();
            _toolTip.Dispose();
        }
        base.Dispose(disposing);
    }
}
