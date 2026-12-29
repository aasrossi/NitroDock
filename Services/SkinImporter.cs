using NitroDock.Models;
using SkiaSharp;

namespace NitroDock.Services;

public enum SkinClarity
{
    Sharp,
    SlightlySoft,
    Blurry
}

public sealed record SkinImportResult(string? Error, Size ImageSize);

// Checks a user's image and copies it into Skins\<Name>\01.png.
public static class SkinImporter
{
    public const long MaxFileBytes = 20 * 1024 * 1024;
    public const int MaxSide = 8192;

    private static readonly string[] AllowedExtensions = [".png", ".jpg", ".jpeg", ".bmp"];

    // Returns why the name is refused, or null when it can be used.
    public static string? ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Length > 64)
        {
            return "The skin name must be 1 to 64 characters.";
        }

        // These keep the name to one ordinary folder directly inside Skins.
        if (name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || name.Contains("..") ||
            name != name.Trim() || name.EndsWith('.'))
        {
            return "The skin name has characters that are not allowed.";
        }

        if (IsReservedDeviceName(name))
        {
            return "That name is reserved by Windows.";
        }

        if (name.Equals(SkinManager.GlassShelfSkinName, StringComparison.OrdinalIgnoreCase) ||
            name.Equals(SkinManager.DarkSlateSkinName, StringComparison.OrdinalIgnoreCase))
        {
            return "That name belongs to a built-in skin.";
        }

        return null;
    }

    public static SkinImportResult Import(string sourcePath, string skinName, string skinsDirectory)
    {
        string? error = ValidateName(skinName);
        if (error != null)
        {
            return Failed(error);
        }

        string folder = Path.Combine(skinsDirectory, skinName);
        if (Directory.Exists(folder) || File.Exists(folder))
        {
            return Failed($"A skin named '{skinName}' already exists. Choose another name.");
        }

        if (!AllowedExtensions.Contains(Path.GetExtension(sourcePath), StringComparer.OrdinalIgnoreCase))
        {
            return Failed("Choose a PNG, JPG or BMP image.");
        }

        try
        {
            var file = new FileInfo(sourcePath);
            if (!file.Exists || file.Length > MaxFileBytes)
            {
                return Failed("The image is missing or larger than 20 MB.");
            }

            byte[] bytes = File.ReadAllBytes(sourcePath);

            // The size is read from the header first, so an oversized image is never decoded.
            using (var stream = new MemoryStream(bytes))
            using (SKCodec? codec = SKCodec.Create(stream))
            {
                if (codec == null)
                {
                    return Failed("The file is not a readable image.");
                }

                if (codec.Info.Width > MaxSide || codec.Info.Height > MaxSide)
                {
                    return Failed($"The image is larger than {MaxSide} px on one side.");
                }
            }

            using SKBitmap? bitmap = SKBitmap.Decode(bytes);
            if (bitmap == null)
            {
                return Failed("The file is not a readable image.");
            }

            using SKData png = bitmap.Encode(SKEncodedImageFormat.Png, 100);
            Directory.CreateDirectory(folder);
            using (var output = new FileStream(Path.Combine(folder, "01.png"), FileMode.CreateNew, FileAccess.Write))
            {
                png.SaveTo(output);
            }

            return new SkinImportResult(null, new Size(bitmap.Width, bitmap.Height));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return Failed($"The skin could not be imported:\n{ex.Message}");
        }
    }

    // Rates how far the image has to be enlarged to cover the dock. Tile and Center never enlarge.
    public static SkinClarity Classify(Size image, Size dock, SkinFitMode fitMode)
    {
        if (fitMode is SkinFitMode.Tile or SkinFitMode.Center)
        {
            return SkinClarity.Sharp;
        }

        if (image.Width <= 0 || image.Height <= 0)
        {
            return SkinClarity.Blurry;
        }

        float enlargement = Math.Max((float)dock.Width / image.Width, (float)dock.Height / image.Height);
        if (enlargement <= 1f)
        {
            return SkinClarity.Sharp;
        }

        return enlargement <= 2f ? SkinClarity.SlightlySoft : SkinClarity.Blurry;
    }

    private static SkinImportResult Failed(string error)
    {
        return new SkinImportResult(error, Size.Empty);
    }

    private static bool IsReservedDeviceName(string name)
    {
        string stem = name.Split('.')[0].TrimEnd().ToUpperInvariant();
        if (stem is "CON" or "PRN" or "AUX" or "NUL")
        {
            return true;
        }

        return stem.Length == 4 && (stem.StartsWith("COM") || stem.StartsWith("LPT")) && char.IsDigit(stem[3]);
    }
}
