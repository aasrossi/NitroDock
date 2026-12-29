namespace NitroDock.Services;

public static class AppPaths
{
    public static string RootDir => AppContext.BaseDirectory;
    public static string SkinsDir => Path.Combine(RootDir, "Skins");
    public static string IconsDir => Path.Combine(RootDir, "Icons");
    public static string TexturesDir => Path.Combine(RootDir, "Textures");
    public static string DockletsDir => Path.Combine(RootDir, "Docklets");
    public static string CacheDir => Path.Combine(RootDir, "Cache");

    public static void EnsureDirectories()
    {
        Directory.CreateDirectory(SkinsDir);
        Directory.CreateDirectory(IconsDir);
        Directory.CreateDirectory(TexturesDir);
        Directory.CreateDirectory(DockletsDir);
        Directory.CreateDirectory(CacheDir);
    }

    public static string GetConfigPath(bool portableMode)
    {
        if (portableMode)
        {
            return Path.Combine(RootDir, "config.json");
        }

        string appData = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "NitroDock");
        Directory.CreateDirectory(appData);
        return Path.Combine(appData, "config.json");
    }

    public static string? ResolveAssetPath(string? path, string defaultFolder)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return null;
        }

        if (Path.IsPathRooted(path) && File.Exists(path))
        {
            return path;
        }

        string inDefault = Path.Combine(defaultFolder, path);
        if (File.Exists(inDefault))
        {
            return inDefault;
        }

        string inRoot = Path.Combine(RootDir, path);
        if (File.Exists(inRoot))
        {
            return inRoot;
        }

        return null;
    }

    public static string MakeRelativeIfInside(string fullPath, string baseFolder)
    {
        try
        {
            string normalizedBase = Path.GetFullPath(baseFolder).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
            string normalizedFile = Path.GetFullPath(fullPath);
            if (normalizedFile.StartsWith(normalizedBase, StringComparison.OrdinalIgnoreCase))
            {
                return normalizedFile.Substring(normalizedBase.Length);
            }
        }
        catch
        {
            // Keep original path if normalization fails.
        }

        return fullPath;
    }
}
