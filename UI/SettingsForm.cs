using NitroDock.Models;
using NitroDock.Rendering;
using NitroDock.Services;
using SkiaSharp;
using System.Diagnostics;
using System.Security;

namespace NitroDock.UI;

// Changes show on the dock as they are made and are undone unless the user saves.
public partial class SettingsForm : Form
{
    private readonly DockForm _dock;
    private readonly DockInstanceConfig _config;
    private readonly AppConfig _appConfig;
    private readonly SkinManager _skinManager;
    private readonly DockInstanceConfig _original = new();
    private readonly Dictionary<DockInstanceConfig, bool> _originalDefaults;
    private readonly List<string?> _monitorNames = [];
    private bool _loading;
    private bool _startWithWindows;

    public SettingsForm(DockForm dock, AppConfig appConfig, SkinManager skinManager)
    {
        InitializeComponent();
        _dock = dock;
        _config = dock.Config;
        _appConfig = appConfig;
        _skinManager = skinManager;
        _original.CopySettingsFrom(_config);
        _originalDefaults = appConfig.Docks.ToDictionary(d => d, d => d.IsDefault);
    }

    public bool PortableModeRequested => portableModeCheckBox.Checked;
    public bool StartWithWindowsRequested => startWithWindowsCheckBox.Checked;
    public bool StartWithWindowsChanged => startWithWindowsCheckBox.Checked != _startWithWindows;

    private void SettingsForm_Load(object sender, EventArgs e)
    {
        _loading = true;

        dockNameTextBox.Text = _config.Name;
        isDefaultCheckBox.Checked = _config.IsDefault;
        edgeComboBox.SelectedIndex = Enum.IsDefined(_config.Edge) ? (int)_config.Edge : -1;

        _monitorNames.Add(null);
        monitorComboBox.Items.Add("Primary monitor (default)");
        foreach (Screen screen in Screen.AllScreens)
        {
            string primary = screen.Primary ? ", primary" : string.Empty;
            monitorComboBox.Items.Add($"Monitor {_monitorNames.Count} ({screen.Bounds.Width} x {screen.Bounds.Height}{primary})");
            _monitorNames.Add(screen.DeviceName);
        }

        monitorComboBox.SelectedIndex = string.IsNullOrWhiteSpace(_config.MonitorDeviceName)
            ? 0
            : _monitorNames.FindIndex(n => string.Equals(n, _config.MonitorDeviceName, StringComparison.OrdinalIgnoreCase));

        ShowValue(edgeOffsetTrackBar, edgeOffsetValueLabel,
            Math.Clamp(_config.EdgeOffset, DockLayout.MinEdgeOffset, DockLayout.MaxEdgeOffset));
        ShowValue(centerOffsetTrackBar, centerOffsetValueLabel, _config.CenterOffset);
        ShowValue(iconSizeTrackBar, iconSizeValueLabel, _config.IconSize);
        ShowValue(containerSizeTrackBar, containerSizeValueLabel, _config.ContainerSize);
        ShowValue(iconSpacingTrackBar, iconSpacingValueLabel, _config.IconSpacing);
        ShowValue(cornerRadiusTrackBar, cornerRadiusValueLabel, _config.CornerRadius);

        FillSkinList();
        skinFitModeComboBox.SelectedIndex = Enum.IsDefined(_config.SkinFitMode) ? (int)_config.SkinFitMode : -1;
        cornerStyleComboBox.SelectedIndex = Enum.IsDefined(_config.CornerStyle) ? (int)_config.CornerStyle : -1;
        ShowValue(backgroundOpacityTrackBar, backgroundOpacityValueLabel, (int)Math.Round(_config.BackgroundOpacity * 100f));
        ShowValue(iconOpacityTrackBar, iconOpacityValueLabel, (int)Math.Round(_config.IconOpacity * 100f));
        hoverGlowCheckBox.Checked = _config.HoverGlowEnabled;
        hoverGlowColorButton.BackColor = SKColor.TryParse(_config.HoverGlowColorHex, out SKColor glow)
            ? Color.FromArgb(glow.Red, glow.Green, glow.Blue)
            : Color.Cyan;
        hoverZoomCheckBox.Checked = _config.HoverZoomEnabled;
        slotDividersCheckBox.Checked = _config.ShowSlotDividers;
        slotContainersCheckBox.Checked = _config.ShowSlotContainers;

        autoHideCheckBox.Checked = _config.AutoHide;
        autoHideDelayNumericUpDown.Value = DockAutoHide.ClampDelay(_config.AutoHideDelayMs);
        layeringComboBox.SelectedIndex = Enum.IsDefined(_config.LayerMode) ? (int)_config.LayerMode : -1;
        popupOnMouseoverCheckBox.Checked = _config.PopupOnMouseover;
        minimizeWindowsCheckBox.Checked = _config.MinimizeWindowsToDock;
        runningIndicatorsCheckBox.Checked = _config.ShowRunningIndicators;
        lockItemsCheckBox.Checked = _config.LockItems;
        showConfigButtonCheckBox.Checked = _config.ShowConfigButton;
        portableModeCheckBox.Checked = _appConfig.PortableMode;

        try
        {
            _startWithWindows = StartupService.IsEnabled();
            startWithWindowsCheckBox.Checked = _startWithWindows;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or SecurityException)
        {
            startWithWindowsCheckBox.Enabled = false;
            Trace.TraceWarning($"NitroDock: could not read the startup setting ({ex.GetType().Name}).");
        }

        _loading = false;
        ShowSkinInfo();
    }

    private void SettingsForm_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (DialogResult == DialogResult.OK)
        {
            return;
        }

        _config.CopySettingsFrom(_original);
        foreach (DockInstanceConfig dock in _appConfig.Docks)
        {
            dock.IsDefault = _originalDefaults[dock];
        }

        _dock.Text = $"NitroDock - {_config.Name}";
        _dock.ApplyBehaviorSettings();
        _dock.RebuildLayoutAndRender();
    }

    private void dockNameTextBox_TextChanged(object sender, EventArgs e)
    {
        string name = dockNameTextBox.Text.Trim();
        if (_loading || name.Length == 0)
        {
            return;
        }

        _config.Name = name;
        _dock.Text = $"NitroDock - {name}";
    }

    private void isDefaultCheckBox_Click(object sender, EventArgs e)
    {
        bool isChecked = isDefaultCheckBox.Checked;
        foreach (DockInstanceConfig dock in _appConfig.Docks)
        {
            dock.IsDefault = !isChecked && _originalDefaults[dock];
        }

        // Unticking the only default dock leaves it ticked.
        _config.IsDefault = isChecked || !_appConfig.Docks.Any(d => d != _config && d.IsDefault);
        isDefaultCheckBox.Checked = _config.IsDefault;
    }

    private void edgeComboBox_SelectionChangeCommitted(object sender, EventArgs e)
    {
        _config.Edge = (DockEdge)edgeComboBox.SelectedIndex;
        RefreshDock();
    }

    private void monitorComboBox_SelectionChangeCommitted(object sender, EventArgs e)
    {
        _config.MonitorDeviceName = _monitorNames[monitorComboBox.SelectedIndex];
        RefreshDock();
    }

    private void edgeOffsetTrackBar_Scroll(object sender, EventArgs e)
    {
        _config.EdgeOffset = edgeOffsetTrackBar.Value;
        ShowValue(edgeOffsetTrackBar, edgeOffsetValueLabel, _config.EdgeOffset);
        RefreshDock();
    }

    private void centerOffsetTrackBar_Scroll(object sender, EventArgs e)
    {
        _config.CenterOffset = centerOffsetTrackBar.Value;
        ShowValue(centerOffsetTrackBar, centerOffsetValueLabel, _config.CenterOffset);
        RefreshDock();
    }

    private void resetCenterOffsetButton_Click(object sender, EventArgs e)
    {
        _config.CenterOffset = 0;
        ShowValue(centerOffsetTrackBar, centerOffsetValueLabel, 0);
        RefreshDock();
    }

    private void iconSizeTrackBar_Scroll(object sender, EventArgs e)
    {
        _config.IconSize = iconSizeTrackBar.Value;
        ShowValue(iconSizeTrackBar, iconSizeValueLabel, _config.IconSize);

        // The layout draws an icon at least 4 px smaller than its container.
        if (_config.ContainerSize < _config.IconSize + 4)
        {
            _config.ContainerSize = _config.IconSize + 4;
            ShowValue(containerSizeTrackBar, containerSizeValueLabel, _config.ContainerSize);
        }

        RefreshDock();
    }

    private void containerSizeTrackBar_Scroll(object sender, EventArgs e)
    {
        _config.ContainerSize = containerSizeTrackBar.Value;
        ShowValue(containerSizeTrackBar, containerSizeValueLabel, _config.ContainerSize);

        if (_config.IconSize > _config.ContainerSize - 4)
        {
            _config.IconSize = _config.ContainerSize - 4;
            ShowValue(iconSizeTrackBar, iconSizeValueLabel, _config.IconSize);
        }

        RefreshDock();
    }

    private void iconSpacingTrackBar_Scroll(object sender, EventArgs e)
    {
        _config.IconSpacing = iconSpacingTrackBar.Value;
        ShowValue(iconSpacingTrackBar, iconSpacingValueLabel, _config.IconSpacing);
        RefreshDock();
    }

    private void cornerRadiusTrackBar_Scroll(object sender, EventArgs e)
    {
        _config.CornerRadius = cornerRadiusTrackBar.Value;
        ShowValue(cornerRadiusTrackBar, cornerRadiusValueLabel, _config.CornerRadius);
        RefreshDock();
    }

    private void skinComboBox_SelectionChangeCommitted(object sender, EventArgs e)
    {
        _config.SkinName = (string)skinComboBox.SelectedItem!;
        RefreshDock();
    }

    private void skinFitModeComboBox_SelectionChangeCommitted(object sender, EventArgs e)
    {
        _config.SkinFitMode = (SkinFitMode)skinFitModeComboBox.SelectedIndex;
        RefreshDock();
    }

    private void importSkinButton_Click(object sender, EventArgs e)
    {
        if (importSkinFileDialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        string name = importAsTextBox.Text.Trim();
        if (name.Length == 0)
        {
            name = Path.GetFileNameWithoutExtension(importSkinFileDialog.FileName).Trim();
        }

        SkinImportResult result = SkinImporter.Import(importSkinFileDialog.FileName, name, AppPaths.SkinsDir);
        if (result.Error != null)
        {
            MessageBox.Show(this, result.Error, "NitroDock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _skinManager.ClearCache();
        _config.SkinName = name;
        FillSkinList();
        importAsTextBox.Clear();
        RefreshDock();
    }

    private void cornerStyleComboBox_SelectionChangeCommitted(object sender, EventArgs e)
    {
        _config.CornerStyle = (CornerStyle)cornerStyleComboBox.SelectedIndex;
        RefreshDock();
    }

    private void backgroundOpacityTrackBar_Scroll(object sender, EventArgs e)
    {
        _config.BackgroundOpacity = backgroundOpacityTrackBar.Value / 100f;
        ShowValue(backgroundOpacityTrackBar, backgroundOpacityValueLabel, backgroundOpacityTrackBar.Value);
        RefreshDock();
    }

    private void iconOpacityTrackBar_Scroll(object sender, EventArgs e)
    {
        _config.IconOpacity = iconOpacityTrackBar.Value / 100f;
        ShowValue(iconOpacityTrackBar, iconOpacityValueLabel, iconOpacityTrackBar.Value);
        RefreshDock();
    }

    private void hoverGlowCheckBox_Click(object sender, EventArgs e)
    {
        _config.HoverGlowEnabled = hoverGlowCheckBox.Checked;
        RefreshDock();
    }

    private void hoverGlowColorButton_Click(object sender, EventArgs e)
    {
        hoverGlowColorDialog.Color = hoverGlowColorButton.BackColor;
        if (hoverGlowColorDialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        Color picked = hoverGlowColorDialog.Color;
        hoverGlowColorButton.BackColor = picked;
        _config.HoverGlowColorHex = $"#{picked.R:X2}{picked.G:X2}{picked.B:X2}";
        RefreshDock();
    }

    private void hoverZoomCheckBox_Click(object sender, EventArgs e)
    {
        _config.HoverZoomEnabled = hoverZoomCheckBox.Checked;
        RefreshDock();
    }

    private void slotDividersCheckBox_Click(object sender, EventArgs e)
    {
        _config.ShowSlotDividers = slotDividersCheckBox.Checked;
        RefreshDock();
    }

    private void slotContainersCheckBox_Click(object sender, EventArgs e)
    {
        _config.ShowSlotContainers = slotContainersCheckBox.Checked;
        RefreshDock();
    }

    private void autoHideCheckBox_Click(object sender, EventArgs e)
    {
        _config.AutoHide = autoHideCheckBox.Checked;
        RefreshBehavior();
    }

    private void autoHideDelayNumericUpDown_ValueChanged(object sender, EventArgs e)
    {
        if (!_loading)
        {
            _config.AutoHideDelayMs = (int)autoHideDelayNumericUpDown.Value;
        }
    }

    private void layeringComboBox_SelectionChangeCommitted(object sender, EventArgs e)
    {
        _config.LayerMode = (DockLayerMode)layeringComboBox.SelectedIndex;
        RefreshBehavior();
    }

    private void popupOnMouseoverCheckBox_Click(object sender, EventArgs e)
    {
        _config.PopupOnMouseover = popupOnMouseoverCheckBox.Checked;
        RefreshBehavior();
    }

    private void minimizeWindowsCheckBox_Click(object sender, EventArgs e)
    {
        _config.MinimizeWindowsToDock = minimizeWindowsCheckBox.Checked;
        RefreshBehavior();
    }

    private void runningIndicatorsCheckBox_Click(object sender, EventArgs e)
    {
        _config.ShowRunningIndicators = runningIndicatorsCheckBox.Checked;
        RefreshBehavior();
    }

    private void lockItemsCheckBox_Click(object sender, EventArgs e)
    {
        _config.LockItems = lockItemsCheckBox.Checked;
    }

    private void showConfigButtonCheckBox_Click(object sender, EventArgs e)
    {
        _config.ShowConfigButton = showConfigButtonCheckBox.Checked;
        RefreshDock();
    }

    private void saveButton_Click(object sender, EventArgs e)
    {
        // Reading Value commits a number that is still being typed.
        _ = autoHideDelayNumericUpDown.Value;

        if (portableModeCheckBox.Checked != _appConfig.PortableMode)
        {
            string message = portableModeCheckBox.Checked
                ? "Turn Portable Mode on? Settings will be saved in the program folder."
                : "Turn Portable Mode off? Settings will be saved in %APPDATA%\\NitroDock, and the program folder's config.json will be renamed to config.json.moved.";
            if (MessageBox.Show(this, message, "NitroDock", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            {
                return;
            }
        }

        DialogResult = DialogResult.OK;
    }

    private void FillSkinList()
    {
        skinComboBox.Items.Clear();
        foreach (string name in _skinManager.GetAvailableSkinNames())
        {
            int index = skinComboBox.Items.Add(name);
            if (name.Equals(_config.SkinName, StringComparison.OrdinalIgnoreCase))
            {
                skinComboBox.SelectedIndex = index;
            }
        }
    }

    // The slider stays inside its own range; the readout shows the stored value.
    private static void ShowValue(TrackBar trackBar, Label readout, int value)
    {
        trackBar.Value = Math.Clamp(value, trackBar.Minimum, trackBar.Maximum);
        readout.Text = value.ToString();
    }

    private void ShowSkinInfo()
    {
        LoadedSkin skin = _skinManager.GetSkin(_config.SkinName);

        // A skin with its own fit overrides the setting, so the list shows that fit and is locked.
        SkinFitMode fitMode = skin.PreferredFitMode ?? _config.SkinFitMode;
        skinFitModeComboBox.Enabled = skin.PreferredFitMode == null;
        skinFitModeComboBox.SelectedIndex = Enum.IsDefined(fitMode) ? (int)fitMode : -1;

        if (skin.BackgroundBitmap == null)
        {
            skinInfoLabel.Text = "No image: this skin is drawn to fit any size.";
            return;
        }

        var image = new Size(skin.BackgroundBitmap.Width, skin.BackgroundBitmap.Height);
        if (skin.Kind == SkinKind.RocketDockNineSlice)
        {
            skinInfoLabel.Text = $"{image.Width} x {image.Height} px (RocketDock skin, not rated)";
            return;
        }

        string rating = SkinImporter.Classify(image, _dock.LayoutSize, fitMode) switch
        {
            SkinClarity.Sharp => "Sharp",
            SkinClarity.SlightlySoft => "Slightly soft",
            _ => "Blurry"
        };
        skinInfoLabel.Text = $"{image.Width} x {image.Height} px - {rating} for this dock";
    }

    private void RefreshDock()
    {
        _dock.RebuildLayoutAndRender();
        ShowSkinInfo();
        // Setting the dock's layer also moves the windows it owns, so the dialog is put back on top.
        TopMost = true;
    }

    private void RefreshBehavior()
    {
        _dock.ApplyBehaviorSettings();
        RefreshDock();
    }
}
