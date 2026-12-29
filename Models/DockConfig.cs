using System.Reflection;
using System.Text.Json.Serialization;

namespace NitroDock.Models;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum DockEdge
{
    Left,
    Right,
    Top,
    Bottom
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum CornerStyle
{
    Rounded,
    Square,
    Diagonal
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum DockLayerMode
{
    AlwaysOnTop,
    Normal,
    AlwaysOnBottom
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum DockItemKind
{
    ConfigButton,
    FileOrApp,
    Folder,
    Separator,
    RecycleBin,
    ShellFolder,
    Drive,
    Docklet
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum SkinFitMode
{
    Tile,
    Stretch,
    Center,
    Zoom
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum DockRunWindowStyle
{
    Normal,
    Minimized,
    Maximized
}

public sealed class DockItemConfig
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public DockItemKind Kind { get; set; } = DockItemKind.FileOrApp;
    public string Label { get; set; } = string.Empty;
    public string TargetPath { get; set; } = string.Empty;
    public string Arguments { get; set; } = string.Empty;
    public string WorkingDirectory { get; set; } = string.Empty;
    public DockRunWindowStyle RunWindowStyle { get; set; } = DockRunWindowStyle.Normal;
    public string? CustomIconPath { get; set; }
    public int? ContainerBackColorArgb { get; set; }
    public string? ContainerTexturePath { get; set; }
    public float ContainerOpacity { get; set; } = 0.25f;
}

public sealed class DockInstanceConfig
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Name { get; set; } = "Main Dock";
    public bool IsDefault { get; set; }
    public DockEdge Edge { get; set; } = DockEdge.Right;
    public string? MonitorDeviceName { get; set; }
    public int EdgeOffset { get; set; } = 1;
    public int CenterOffset { get; set; } = 0;
    public CornerStyle CornerStyle { get; set; } = CornerStyle.Rounded;
    public int CornerRadius { get; set; } = 24;
    public int IconSize { get; set; } = 48;
    public int ContainerSize { get; set; } = 64;
    public int IconSpacing { get; set; } = 12;
    public int DockPaddingCross { get; set; } = 6;
    public string SkinName { get; set; } = "VistaBlack";
    public SkinFitMode SkinFitMode { get; set; } = SkinFitMode.Tile;
    public float BackgroundOpacity { get; set; } = 0.88f;
    public float IconOpacity { get; set; } = 1.0f;
    public bool ShowSlotDividers { get; set; } = true;
    public bool ShowSlotContainers { get; set; } = false;
    public bool HoverGlowEnabled { get; set; } = true;
    public string HoverGlowColorHex { get; set; } = "#00E5FF";
    public bool HoverZoomEnabled { get; set; } = false;
    public bool ShowRunningIndicators { get; set; } = false;
    public bool LockItems { get; set; } = false;
    public bool AutoHide { get; set; } = false;
    public int AutoHideDelayMs { get; set; } = 400;
    public int AutoHideDurationMs { get; set; } = 200;
    public bool PopupOnMouseover { get; set; } = false;
    public bool MinimizeWindowsToDock { get; set; } = false;
    public DockLayerMode LayerMode { get; set; } = DockLayerMode.AlwaysOnTop;
    public bool ShowConfigButton { get; set; } = true;
    public List<DockItemConfig> Items { get; set; } = [];

    // Copies every setting but not Id or Items, so undoing settings never undoes item changes.
    public void CopySettingsFrom(DockInstanceConfig source)
    {
        foreach (PropertyInfo property in typeof(DockInstanceConfig).GetProperties())
        {
            if (property.CanWrite && property.Name is not (nameof(Id) or nameof(Items)))
            {
                property.SetValue(this, property.GetValue(source));
            }
        }
    }
}

public sealed class AppConfig
{
    public int Version { get; set; } = 1;
    public bool PortableMode { get; set; } = true;
    public List<DockInstanceConfig> Docks { get; set; } = [];
    public uint ToggleHotkeyModifiers { get; set; } = 0x0003; // Ctrl+Alt
    public int ToggleHotkeyKey { get; set; } = 0x52; // R
}
