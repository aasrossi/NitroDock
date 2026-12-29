using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using NitroDock.Models;
using SkiaSharp;

namespace NitroDock.Services;

public sealed class IconService : IDisposable
{
    private const string EmptyBinIcon = "Recycle Bin.png";
    private const string FullBinIcon = "Recycle Bin (full).png";
    private const uint ShgfiPidl = 0x0008;
    private const uint ShgfiSysIconIndex = 0x4000;
    private const int ShilExtraLarge = 2;
    private const uint IldTransparent = 1;
    private static readonly Guid ImageListId = new("46EB5926-582E-4017-9FDF-E8998DAA0950");

    private readonly Dictionary<string, SKImage> _imageCache = new(StringComparer.OrdinalIgnoreCase);

    public SKImage GetItemIcon(DockItemConfig item, bool recycleBinHasItems = false)
    {
        string? iconPath = item.CustomIconPath;
        string binIcon = recycleBinHasItems ? FullBinIcon : EmptyBinIcon;

        // A stock bin icon follows the bin state; any other icon chosen by the user wins.
        if (item.Kind == DockItemKind.RecycleBin && IsStockBinIcon(iconPath))
        {
            iconPath = binIcon;
        }

        string? customFull = AppPaths.ResolveAssetPath(iconPath, AppPaths.IconsDir);
        if (customFull != null)
        {
            SKImage? custom = LoadImageCached(customFull);
            if (custom != null)
            {
                return custom;
            }
        }

        if (item.Kind == DockItemKind.ConfigButton)
        {
            string? fallbackConfig = AppPaths.ResolveAssetPath("Options.png", AppPaths.IconsDir);
            if (fallbackConfig != null)
            {
                SKImage? cfg = LoadImageCached(fallbackConfig);
                if (cfg != null) return cfg;
            }
            return GetOrCreateVectorFallback("fallback:config", DrawConfigFallback);
        }

        if (item.Kind == DockItemKind.RecycleBin)
        {
            string? fallbackBin = AppPaths.ResolveAssetPath(binIcon, AppPaths.IconsDir);
            if (fallbackBin != null)
            {
                SKImage? bin = LoadImageCached(fallbackBin);
                if (bin != null) return bin;
            }
            return GetOrCreateVectorFallback("fallback:bin", DrawRecycleBinFallback);
        }

        if (item.Kind is DockItemKind.ShellFolder or DockItemKind.Drive)
        {
            return GetPlaceIcon(item);
        }

        if (!string.IsNullOrWhiteSpace(item.TargetPath))
        {
            SKImage? extracted = GetOrExtractTargetIcon(item.TargetPath, item.Kind == DockItemKind.Folder);
            if (extracted != null)
            {
                return extracted;
            }
        }

        return item.Kind == DockItemKind.Folder
            ? GetOrCreateVectorFallback("fallback:folder", DrawFolderFallback)
            : GetOrCreateVectorFallback("fallback:app", DrawAppFallback);
    }

    // Shell folders and drives: a stock PNG if one is installed, otherwise the icon Windows shows.
    private SKImage GetPlaceIcon(DockItemConfig item)
    {
        string? stock = AppPaths.ResolveAssetPath(GetStockPlaceIcon(item), AppPaths.IconsDir);
        if (stock != null && LoadImageCached(stock) is SKImage stockImage)
        {
            return stockImage;
        }

        string cacheKey = "place:" + item.TargetPath.ToLowerInvariant();
        if (_imageCache.TryGetValue(cacheKey, out SKImage? cached))
        {
            return cached;
        }

        SKImage icon = LoadSystemIcon(item.TargetPath) ?? GetOrCreateVectorFallback("fallback:folder", DrawFolderFallback);
        _imageCache[cacheKey] = icon;
        return icon;
    }

    private static string? GetStockPlaceIcon(DockItemConfig item)
    {
        if (item.Kind == DockItemKind.Drive)
        {
            return "Hard Drive.png";
        }

        if (item.TargetPath.Equals(ShellHelper.ThisPcName, StringComparison.OrdinalIgnoreCase))
        {
            return "My Computer.png";
        }

        if (item.TargetPath.Equals(ShellHelper.NetworkName, StringComparison.OrdinalIgnoreCase))
        {
            return "My Network Places.png";
        }

        return ShellHelper.IsControlPanel(item.TargetPath) ? "Control Panel.png" : null;
    }

    private static SKImage? LoadSystemIcon(string parsingName)
    {
        if (SHParseDisplayName(parsingName, IntPtr.Zero, out IntPtr idList, 0, out _) != 0)
        {
            return null;
        }

        IntPtr imageList = IntPtr.Zero;
        IntPtr handle = IntPtr.Zero;
        try
        {
            var info = new SHFILEINFOW();
            IntPtr found = SHGetFileInfoW(idList, 0, ref info, (uint)Marshal.SizeOf<SHFILEINFOW>(), ShgfiPidl | ShgfiSysIconIndex);
            if (found == IntPtr.Zero || SHGetImageList(ShilExtraLarge, in ImageListId, out imageList) != 0)
            {
                return null;
            }

            handle = ImageList_GetIcon(imageList, info.iIcon, IldTransparent);
            if (handle == IntPtr.Zero)
            {
                return null;
            }

            using Icon icon = Icon.FromHandle(handle);
            using Bitmap bmp = icon.ToBitmap();
            return ConvertGdiBitmapToSkImage(bmp);
        }
        catch (Exception ex) when (ex is ArgumentException or ExternalException)
        {
            // An icon GDI+ cannot convert falls back to the drawn folder.
            return null;
        }
        finally
        {
            if (handle != IntPtr.Zero)
            {
                DestroyIcon(handle);
            }

            if (imageList != IntPtr.Zero)
            {
                Marshal.Release(imageList);
            }

            Marshal.FreeCoTaskMem(idList);
        }
    }

    private static bool IsStockBinIcon(string? iconPath) =>
        string.IsNullOrWhiteSpace(iconPath) ||
        iconPath.Equals(EmptyBinIcon, StringComparison.OrdinalIgnoreCase) ||
        iconPath.Equals(FullBinIcon, StringComparison.OrdinalIgnoreCase);

    public SKImage? GetTexture(string? texturePath)
    {
        string? resolved = AppPaths.ResolveAssetPath(texturePath, AppPaths.TexturesDir);
        if (resolved == null)
        {
            return null;
        }
        return LoadImageCached(resolved);
    }

    public void InvalidateCache()
    {
        foreach (SKImage img in _imageCache.Values)
        {
            img.Dispose();
        }
        _imageCache.Clear();
    }

    private SKImage? LoadImageCached(string fullPath)
    {
        if (_imageCache.TryGetValue(fullPath, out SKImage? cached))
        {
            return cached;
        }

        try
        {
            byte[] bytes = File.ReadAllBytes(fullPath);

            if (fullPath.EndsWith(".ico", StringComparison.OrdinalIgnoreCase))
            {
                using var ms = new MemoryStream(bytes);
                using var ico = new Icon(ms, new Size(64, 64));
                using Bitmap bmp = ico.ToBitmap();
                SKImage? img = ConvertGdiBitmapToSkImage(bmp);
                if (img != null)
                {
                    _imageCache[fullPath] = img;
                    return img;
                }
            }
            else
            {
                using var ms = new MemoryStream(bytes);
                using SKBitmap? skBmp = SKBitmap.Decode(ms);
                if (skBmp != null)
                {
                    SKImage img = SKImage.FromBitmap(skBmp);
                    _imageCache[fullPath] = img;
                    return img;
                }
            }
        }
        catch
        {
            // Fall through to fallback icon.
        }

        return null;
    }

    private SKImage? GetOrExtractTargetIcon(string targetPath, bool isFolder)
    {
        string cacheKey = "target:" + targetPath.ToLowerInvariant();
        if (_imageCache.TryGetValue(cacheKey, out SKImage? cached))
        {
            return cached;
        }

        string hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(cacheKey)))[..16];
        string cacheFile = Path.Combine(AppPaths.CacheDir, $"icon_{hash}.png");

        if (File.Exists(cacheFile))
        {
            SKImage? fromDisk = LoadImageCached(cacheFile);
            if (fromDisk != null)
            {
                _imageCache[cacheKey] = fromDisk;
                return fromDisk;
            }
        }

        if (isFolder || Directory.Exists(targetPath))
        {
            string? folderIcon = AppPaths.ResolveAssetPath("Folder.png", AppPaths.IconsDir);
            if (folderIcon != null)
            {
                return LoadImageCached(folderIcon);
            }
            return null;
        }

        if (File.Exists(targetPath))
        {
            try
            {
                using Icon? associated = Icon.ExtractAssociatedIcon(targetPath);
                if (associated != null)
                {
                    using Bitmap bmp = associated.ToBitmap();
                    bmp.Save(cacheFile, ImageFormat.Png);
                    SKImage? img = ConvertGdiBitmapToSkImage(bmp);
                    if (img != null)
                    {
                        _imageCache[cacheKey] = img;
                        return img;
                    }
                }
            }
            catch
            {
                // Ignore extraction failure and use fallback.
            }
        }

        return null;
    }

    internal static SKImage? ConvertGdiBitmapToSkImage(Bitmap bmp)
    {
        using var ms = new MemoryStream();
        bmp.Save(ms, ImageFormat.Png);
        ms.Position = 0;
        using SKBitmap? decoded = SKBitmap.Decode(ms);
        return decoded != null ? SKImage.FromBitmap(decoded) : null;
    }

    private SKImage GetOrCreateVectorFallback(string key, Action<SKCanvas, int> draw)
    {
        if (_imageCache.TryGetValue(key, out SKImage? existing))
        {
            return existing;
        }

        const int size = 64;
        using var bmp = new SKBitmap(size, size, SKColorType.Bgra8888, SKAlphaType.Premul);
        using (var canvas = new SKCanvas(bmp))
        {
            canvas.Clear(SKColors.Transparent);
            draw(canvas, size);
        }

        SKImage img = SKImage.FromBitmap(bmp);
        _imageCache[key] = img;
        return img;
    }

    private static void DrawConfigFallback(SKCanvas canvas, int size)
    {
        using var fill = new SKPaint { IsAntialias = true, Color = new SKColor(0x38, 0x98, 0xEC) };
        using var hole = new SKPaint { IsAntialias = true, Color = new SKColor(0x1B, 0x24, 0x30) };
        canvas.DrawCircle(size / 2f, size / 2f, size * 0.38f, fill);
        canvas.DrawCircle(size / 2f, size / 2f, size * 0.16f, hole);
    }

    private static void DrawRecycleBinFallback(SKCanvas canvas, int size)
    {
        using var body = new SKPaint { IsAntialias = true, Color = new SKColor(0x9A, 0xB8, 0xCC) };
        using var lid = new SKPaint { IsAntialias = true, Color = new SKColor(0xC5, 0xDA, 0xE8) };
        canvas.DrawRoundRect(new SKRect(14, 18, 50, 56), 5, 5, body);
        canvas.DrawRoundRect(new SKRect(10, 11, 54, 17), 3, 3, lid);
    }

    private static void DrawFolderFallback(SKCanvas canvas, int size)
    {
        using var back = new SKPaint { IsAntialias = true, Color = new SKColor(0xE0, 0xA8, 0x36) };
        using var front = new SKPaint { IsAntialias = true, Color = new SKColor(0xF6, 0xC6, 0x52) };
        canvas.DrawRoundRect(new SKRect(8, 14, 30, 26), 4, 4, back);
        canvas.DrawRoundRect(new SKRect(8, 20, 56, 52), 6, 6, front);
    }

    private static void DrawAppFallback(SKCanvas canvas, int size)
    {
        using var box = new SKPaint { IsAntialias = true, Color = new SKColor(0x4E, 0x7A, 0xA8) };
        canvas.DrawRoundRect(new SKRect(10, 10, 54, 54), 10, 10, box);
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct SHFILEINFOW
    {
        public IntPtr hIcon;
        public int iIcon;
        public uint dwAttributes;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
        public string szDisplayName;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 80)]
        public string szTypeName;
    }

    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    private static extern int SHParseDisplayName(string name, IntPtr bindContext, out IntPtr idList, uint attributesIn, out uint attributesOut);

    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr SHGetFileInfoW(IntPtr idList, uint attributes, ref SHFILEINFOW info, uint infoSize, uint flags);

    [DllImport("shell32.dll")]
    private static extern int SHGetImageList(int imageList, in Guid interfaceId, out IntPtr handle);

    [DllImport("comctl32.dll")]
    private static extern IntPtr ImageList_GetIcon(IntPtr imageList, int index, uint flags);

    [DllImport("user32.dll")]
    private static extern bool DestroyIcon(IntPtr icon);

    public void Dispose()
    {
        InvalidateCache();
    }
}
