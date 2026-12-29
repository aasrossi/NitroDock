using System.Text.Json;
using NitroDock.Models;
using SkiaSharp;

namespace NitroDock.Services;

public enum SkinKind
{
    BuiltInGlassShelf,
    BuiltInDarkSlate,
    RocketDockNineSlice,
    NitroSkinImage
}

public sealed class LoadedSkin : IDisposable
{
    public string Name { get; init; } = string.Empty;
    public SkinKind Kind { get; init; }
    public SKBitmap? BackgroundBitmap { get; init; }
    public SKImage? BackgroundImage { get; init; }
    public SKBitmap? SeparatorBitmap { get; init; }
    public int LeftMargin { get; init; } = 8;
    public int TopMargin { get; init; } = 8;
    public int RightMargin { get; init; } = 8;
    public int BottomMargin { get; init; } = 8;
    public SkinFitMode? PreferredFitMode { get; init; }

    public void Dispose()
    {
        BackgroundImage?.Dispose();
        BackgroundBitmap?.Dispose();
        SeparatorBitmap?.Dispose();
    }
}

public sealed class SkinManager : IDisposable
{
    public const string GlassShelfSkinName = "GlassShelf";
    public const string DarkSlateSkinName = "DarkSlate";
    private const int MaxSkinJsonBytes = 4 * 1024;

    private readonly Dictionary<string, LoadedSkin> _cache = new(StringComparer.OrdinalIgnoreCase);

    public IReadOnlyList<string> GetAvailableSkinNames()
    {
        var names = new List<string> { GlassShelfSkinName, DarkSlateSkinName };

        if (Directory.Exists(AppPaths.SkinsDir))
        {
            foreach (string dir in Directory.GetDirectories(AppPaths.SkinsDir).OrderBy(d => d, StringComparer.OrdinalIgnoreCase))
            {
                string folderName = Path.GetFileName(dir);
                if (!string.IsNullOrWhiteSpace(folderName) &&
                    !names.Contains(folderName, StringComparer.OrdinalIgnoreCase))
                {
                    names.Add(folderName);
                }
            }
        }

        return names;
    }

    public LoadedSkin GetSkin(string? skinName)
    {
        string key = string.IsNullOrWhiteSpace(skinName) ? DarkSlateSkinName : skinName.Trim();

        if (_cache.TryGetValue(key, out LoadedSkin? cached))
        {
            return cached;
        }

        LoadedSkin loaded = LoadSkinInternal(key);
        _cache[key] = loaded;
        return loaded;
    }

    public void ClearCache()
    {
        foreach (LoadedSkin skin in _cache.Values)
        {
            skin.Dispose();
        }
        _cache.Clear();
    }

    private static LoadedSkin LoadSkinInternal(string skinName)
    {
        if (skinName.Equals(GlassShelfSkinName, StringComparison.OrdinalIgnoreCase))
        {
            return new LoadedSkin { Name = GlassShelfSkinName, Kind = SkinKind.BuiltInGlassShelf };
        }

        if (skinName.Equals(DarkSlateSkinName, StringComparison.OrdinalIgnoreCase))
        {
            return new LoadedSkin { Name = DarkSlateSkinName, Kind = SkinKind.BuiltInDarkSlate };
        }

        string skinDir = Path.Combine(AppPaths.SkinsDir, skinName);
        if (!Directory.Exists(skinDir))
        {
            return new LoadedSkin { Name = DarkSlateSkinName, Kind = SkinKind.BuiltInDarkSlate };
        }

        string bgIniPath = Path.Combine(skinDir, "Background.ini");
        if (File.Exists(bgIniPath))
        {
            LoadedSkin? rdSkin = TryLoadRocketDockSkin(skinName, skinDir, bgIniPath);
            if (rdSkin != null)
            {
                return rdSkin;
            }
        }

        // NitroSkin style: 01.png, bg.png, background.png, or first png/jpg in folder
        string[] candidates = ["01.png", "bg.png", "background.png", "skin.png"];
        string? imagePath = candidates
            .Select(f => Path.Combine(skinDir, f))
            .FirstOrDefault(File.Exists);

        imagePath ??= Directory.GetFiles(skinDir)
            .FirstOrDefault(f =>
                f.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ||
                f.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
                f.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase));

        if (imagePath != null)
        {
            SKBitmap? bmp = DecodeBitmapUnlocked(imagePath);
            if (bmp != null)
            {
                return new LoadedSkin
                {
                    Name = skinName,
                    Kind = SkinKind.NitroSkinImage,
                    BackgroundBitmap = bmp,
                    BackgroundImage = SKImage.FromBitmap(bmp),
                    PreferredFitMode = ReadPreferredFitMode(skinDir)
                };
            }
        }

        return new LoadedSkin { Name = DarkSlateSkinName, Kind = SkinKind.BuiltInDarkSlate };
    }

    // skin.json comes with the skin folder, so anything unexpected in it is ignored.
    private static SkinFitMode? ReadPreferredFitMode(string skinDir)
    {
        try
        {
            var file = new FileInfo(Path.Combine(skinDir, "skin.json"));
            if (!file.Exists || file.Length > MaxSkinJsonBytes)
            {
                return null;
            }

            using JsonDocument document = JsonDocument.Parse(File.ReadAllText(file.FullName));
            if (document.RootElement.ValueKind != JsonValueKind.Object ||
                !document.RootElement.TryGetProperty("fitMode", out JsonElement value) ||
                value.ValueKind != JsonValueKind.String)
            {
                return null;
            }

            // Names only: Enum.TryParse would also take numbers and comma lists.
            string? text = value.GetString();
            foreach (SkinFitMode mode in Enum.GetValues<SkinFitMode>())
            {
                if (string.Equals(text, mode.ToString(), StringComparison.OrdinalIgnoreCase))
                {
                    return mode;
                }
            }

            return null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            return null;
        }
    }

    private static LoadedSkin? TryLoadRocketDockSkin(string skinName, string skinDir, string iniPath)
    {
        try
        {
            var kv = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (string rawLine in File.ReadAllLines(iniPath))
            {
                string line = rawLine.Trim();
                if (string.IsNullOrEmpty(line) || line.StartsWith(';') || line.StartsWith('['))
                {
                    continue;
                }

                int eq = line.IndexOf('=');
                if (eq > 0)
                {
                    string k = line[..eq].Trim();
                    string v = line[(eq + 1)..].Trim();
                    kv[k] = v;
                }
            }

            if (!kv.TryGetValue("Image", out string? imgFile) || string.IsNullOrWhiteSpace(imgFile))
            {
                return null;
            }

            string fullImgPath = Path.Combine(skinDir, imgFile);
            if (!File.Exists(fullImgPath))
            {
                return null;
            }

            SKBitmap? bgBmp = DecodeBitmapUnlocked(fullImgPath);
            if (bgBmp == null)
            {
                return null;
            }

            int left = ParseInt(kv, "LeftMargin", 8);
            int top = ParseInt(kv, "TopMargin", 8);
            int right = ParseInt(kv, "RightMargin", 8);
            int bottom = ParseInt(kv, "BottomMargin", 8);

            SKBitmap? sepBmp = null;
            string sepPath = Path.Combine(skinDir, "Separator.png");
            if (File.Exists(sepPath))
            {
                sepBmp = DecodeBitmapUnlocked(sepPath);
            }

            return new LoadedSkin
            {
                Name = skinName,
                Kind = SkinKind.RocketDockNineSlice,
                BackgroundBitmap = bgBmp,
                BackgroundImage = SKImage.FromBitmap(bgBmp),
                SeparatorBitmap = sepBmp,
                LeftMargin = Math.Clamp(left, 0, Math.Max(0, bgBmp.Width / 2 - 1)),
                TopMargin = Math.Clamp(top, 0, Math.Max(0, bgBmp.Height / 2 - 1)),
                RightMargin = Math.Clamp(right, 0, Math.Max(0, bgBmp.Width / 2 - 1)),
                BottomMargin = Math.Clamp(bottom, 0, Math.Max(0, bgBmp.Height / 2 - 1))
            };
        }
        catch
        {
            return null;
        }
    }

    private static int ParseInt(Dictionary<string, string> kv, string key, int fallback)
    {
        return kv.TryGetValue(key, out string? raw) && int.TryParse(raw, out int value) ? value : fallback;
    }

    public static SKBitmap? DecodeBitmapUnlocked(string filePath)
    {
        try
        {
            byte[] bytes = File.ReadAllBytes(filePath);
            using var ms = new MemoryStream(bytes);
            return SKBitmap.Decode(ms);
        }
        catch
        {
            return null;
        }
    }

    public void Dispose()
    {
        ClearCache();
    }
}
