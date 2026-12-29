using System.Text.Json;
using NitroDock.Models;

namespace NitroDock.Services;

public static class ConfigStore
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public static AppConfig Load()
    {
        AppPaths.EnsureDirectories();

        string portablePath = AppPaths.GetConfigPath(portableMode: true);
        string appDataPath = AppPaths.GetConfigPath(portableMode: false);

        string activePath = File.Exists(portablePath) ? portablePath :
            File.Exists(appDataPath) ? appDataPath : portablePath;

        AppConfig? loaded = TryLoadFromFile(activePath) ?? TryLoadFromFile(activePath + ".bak");
        if (loaded != null && loaded.Docks.Count > 0)
        {
            EnsureAtLeastOneDefaultDock(loaded);
            return loaded;
        }

        AppConfig fresh = CreateDefaultConfig();
        Save(fresh);
        return fresh;
    }

    public static void Save(AppConfig config)
    {
        AppPaths.EnsureDirectories();
        EnsureAtLeastOneDefaultDock(config);
        WriteFile(config, AppPaths.GetConfigPath(config.PortableMode));
    }

    public static void SwitchPortableMode(AppConfig config, bool portable)
    {
        AppPaths.EnsureDirectories();
        SwitchPortableMode(config, portable, AppPaths.GetConfigPath(portableMode: true), AppPaths.GetConfigPath(portableMode: false));
    }

    // A portable config.json wins at startup, so leaving portable mode must also set that file aside.
    public static void SwitchPortableMode(AppConfig config, bool portable, string portablePath, string appDataPath)
    {
        bool previous = config.PortableMode;
        config.PortableMode = portable;
        try
        {
            WriteFile(config, portable ? portablePath : appDataPath);
            if (!portable && File.Exists(portablePath))
            {
                File.Move(portablePath, GetUnusedMovedPath(portablePath));
            }
        }
        catch
        {
            config.PortableMode = previous;
            throw;
        }
    }

    private static string GetUnusedMovedPath(string path)
    {
        string moved = path + ".moved";
        for (int number = 2; File.Exists(moved); number++)
        {
            moved = $"{path}.moved{number}";
        }

        return moved;
    }

    private static void WriteFile(AppConfig config, string targetPath)
    {
        string tempPath = targetPath + ".tmp";
        string backupPath = targetPath + ".bak";

        string json = JsonSerializer.Serialize(config, JsonOptions);

        using (var fs = new FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None))
        using (var writer = new StreamWriter(fs))
        {
            writer.Write(json);
            writer.Flush();
            fs.Flush(flushToDisk: true);
        }

        if (File.Exists(targetPath))
        {
            File.Copy(targetPath, backupPath, overwrite: true);
        }

        File.Move(tempPath, targetPath, overwrite: true);
    }

    public static DockInstanceConfig CreateDefaultDock(string name, bool isDefault, DockEdge edge = DockEdge.Right)
    {
        string docs = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        string winDir = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
        string sysDir = Environment.GetFolderPath(Environment.SpecialFolder.System);

        var dock = new DockInstanceConfig
        {
            Name = name,
            IsDefault = isDefault,
            Edge = edge,
            CornerStyle = CornerStyle.Rounded,
            CornerRadius = 24,
            IconSize = 48,
            ContainerSize = 64,
            IconSpacing = 12,
            DockPaddingCross = 6,
            SkinName = "VistaBlack",
            BackgroundOpacity = 0.88f,
            IconOpacity = 1.0f,
            ShowSlotDividers = true,
            ShowSlotContainers = false,
            HoverGlowEnabled = true,
            HoverGlowColorHex = "#00E5FF",
            HoverZoomEnabled = false,
            ShowRunningIndicators = false,
            ShowConfigButton = true,
            Items =
            [
                new DockItemConfig
                {
                    Kind = DockItemKind.ConfigButton,
                    Label = "NitroDock Settings",
                    CustomIconPath = "Options.png"
                },
                new DockItemConfig
                {
                    Kind = DockItemKind.Folder,
                    Label = "Documents",
                    TargetPath = docs,
                    CustomIconPath = "My Documents.png"
                },
                new DockItemConfig
                {
                    Kind = DockItemKind.FileOrApp,
                    Label = "File Explorer",
                    TargetPath = Path.Combine(winDir, "explorer.exe"),
                    CustomIconPath = "My Computer.png"
                },
                new DockItemConfig
                {
                    Kind = DockItemKind.FileOrApp,
                    Label = "Notepad",
                    TargetPath = Path.Combine(sysDir, "notepad.exe"),
                    CustomIconPath = "Notepad.png"
                },
                new DockItemConfig
                {
                    Kind = DockItemKind.FileOrApp,
                    Label = "Control Panel",
                    TargetPath = Path.Combine(sysDir, "control.exe"),
                    CustomIconPath = "Control Panel.png"
                },
                new DockItemConfig
                {
                    Kind = DockItemKind.RecycleBin,
                    Label = "Recycle Bin",
                    TargetPath = "shell:RecycleBinFolder",
                    CustomIconPath = "Recycle Bin.png"
                }
            ]
        };

        return dock;
    }

    public static AppConfig CreateDefaultConfig()
    {
        return new AppConfig
        {
            Version = 1,
            PortableMode = true,
            Docks = [CreateDefaultDock("Main Dock", isDefault: true, DockEdge.Right)]
        };
    }

    private static AppConfig? TryLoadFromFile(string path)
    {
        if (!File.Exists(path))
        {
            return null;
        }

        try
        {
            string json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<AppConfig>(json, JsonOptions);
        }
        catch
        {
            return null;
        }
    }

    private static void EnsureAtLeastOneDefaultDock(AppConfig config)
    {
        if (config.Docks.Count == 0)
        {
            config.Docks.Add(CreateDefaultDock("Main Dock", isDefault: true, DockEdge.Right));
            return;
        }

        if (!config.Docks.Any(d => d.IsDefault))
        {
            config.Docks[0].IsDefault = true;
        }
    }
}
