using NitroDock.Models;
using NitroDock.Rendering;
using NitroDock.Services;
using SkiaSharp;

namespace NitroDockSkinEditor;

public sealed record SliceMargins(int Left, int Top, int Right, int Bottom);

public static class SkinProcessor
{
    public const float MinBlendRatio = 0.01f;
    public const float MaxBlendRatio = 0.5f;
    public const float MaxZoom = 3f;

    private static readonly SKColor[] SampleIconColors =
    [
        new(0x4F, 0x9D, 0xFF), new(0xFF, 0x8A, 0x3D), new(0x56, 0xC9, 0x6A),
        new(0xC0, 0x6B, 0xFF), new(0xFF, 0x5C, 0x72)
    ];

    // Reads an image chosen by the user. Returns null and says why when it is refused.
    public static SKBitmap? LoadImage(string path, out string? error)
    {
        try
        {
            var file = new FileInfo(path);
            if (!file.Exists || file.Length > SkinImporter.MaxFileBytes)
            {
                error = "The image is missing or larger than 20 MB.";
                return null;
            }

            byte[] bytes = File.ReadAllBytes(path);

            // The size is read from the header first, so an oversized image is never decoded.
            using (var stream = new MemoryStream(bytes))
            using (SKCodec? codec = SKCodec.Create(stream))
            {
                if (codec == null)
                {
                    error = "The file is not a readable image.";
                    return null;
                }

                if (codec.Info.Width > SkinImporter.MaxSide || codec.Info.Height > SkinImporter.MaxSide)
                {
                    error = $"The image is larger than {SkinImporter.MaxSide} px on one side.";
                    return null;
                }
            }

            SKBitmap? bitmap = SKBitmap.Decode(bytes);
            error = bitmap == null ? "The file is not a readable image." : null;
            return bitmap;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            error = $"The image could not be read:\n{ex.Message}";
            return null;
        }
    }

    // Center-crops to a square, so the texture is never stretched out of shape.
    public static SKBitmap ScaleToTile(SKBitmap source, int tileSize)
    {
        int side = Math.Min(source.Width, source.Height);
        SKRect from = SKRect.Create((source.Width - side) / 2, (source.Height - side) / 2, side, side);
        SKSamplingOptions sampling = side > tileSize
            ? new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear)
            : new SKSamplingOptions(SKCubicResampler.Mitchell);

        var tile = new SKBitmap(tileSize, tileSize, SKColorType.Bgra8888, SKAlphaType.Premul);
        using var canvas = new SKCanvas(tile);
        canvas.Clear(SKColors.Transparent);
        using SKImage image = SKImage.FromBitmap(source);
        canvas.DrawImage(image, from, SKRect.Create(tileSize, tileSize), sampling);
        return tile;
    }

    public static SKBitmap MakeSeamless(SKBitmap source, int tileSize, float blendRatio)
    {
        using SKBitmap tile = ScaleToTile(source, tileSize);
        int band = Math.Max(1, (int)(tileSize * Math.Clamp(blendRatio, MinBlendRatio, MaxBlendRatio)));
        SKColor[] across = CrossFade(tile.Pixels, tileSize, band, horizontal: true);
        SKColor[] both = CrossFade(across, tileSize, band, horizontal: false);

        var result = new SKBitmap(tileSize, tileSize, SKColorType.Bgra8888, SKAlphaType.Premul);
        result.Pixels = both;
        return result;
    }

    // Frames the picture to the target shape. It is cropped, never stretched out of shape.
    // zoom runs from 1 to 3; panX and panY from -1 (left or top) to 1 (right or bottom).
    public static SKBitmap CreateFullImageStrip(
        SKBitmap source,
        int targetWidth,
        int targetHeight,
        float zoom,
        float panX,
        float panY)
    {
        float scale = FullImageScale(source.Width, source.Height, targetWidth, targetHeight, zoom);
        float width = targetWidth / scale;
        float height = targetHeight / scale;
        float left = (source.Width - width) / 2f * (1f + Math.Clamp(panX, -1f, 1f));
        float top = (source.Height - height) / 2f * (1f + Math.Clamp(panY, -1f, 1f));

        SKBitmap current = source;
        try
        {
            // Cubic sampling skips pixels on large reductions, so the picture is halved first.
            while (scale * source.Width / current.Width < 0.5f && current.Width > 1 && current.Height > 1)
            {
                var half = new SKImageInfo(current.Width / 2, current.Height / 2, SKColorType.Bgra8888, SKAlphaType.Premul);
                SKBitmap smaller = current.Resize(half, new SKSamplingOptions(SKFilterMode.Linear))
                    ?? throw new InvalidOperationException("The picture could not be resized.");
                if (current != source)
                {
                    current.Dispose();
                }

                current = smaller;
            }

            float ratioX = current.Width / (float)source.Width;
            float ratioY = current.Height / (float)source.Height;
            SKRect from = SKRect.Create(left * ratioX, top * ratioY, width * ratioX, height * ratioY);

            var strip = new SKBitmap(targetWidth, targetHeight, SKColorType.Bgra8888, SKAlphaType.Premul);
            using var canvas = new SKCanvas(strip);
            canvas.Clear(SKColors.Transparent);
            using SKImage image = SKImage.FromBitmap(current);
            canvas.DrawImage(image, from, SKRect.Create(targetWidth, targetHeight), new SKSamplingOptions(SKCubicResampler.CatmullRom));
            return strip;
        }
        finally
        {
            if (current != source)
            {
                current.Dispose();
            }
        }
    }

    // How many strip pixels one source pixel covers: the smallest covering fit times the zoom.
    public static float FullImageScale(int sourceWidth, int sourceHeight, int targetWidth, int targetHeight, float zoom)
    {
        float cover = Math.Max((float)targetWidth / sourceWidth, (float)targetHeight / sourceHeight);
        return cover * Math.Clamp(zoom, 1f, MaxZoom);
    }

    public static SkinClarity RateClarity(float scale)
    {
        if (scale <= 1f)
        {
            return SkinClarity.Sharp;
        }

        return scale <= 1.5f ? SkinClarity.SlightlySoft : SkinClarity.Blurry;
    }

    public static SKBitmap AdjustTone(SKBitmap source, float brightness, float contrast)
    {
        float shift = Math.Clamp(brightness, -0.5f, 0.5f);
        float gain = Math.Clamp(contrast, 0.5f, 1.5f);

        SKColor[] pixels = source.Pixels;
        for (int i = 0; i < pixels.Length; i++)
        {
            SKColor pixel = pixels[i];
            pixels[i] = new SKColor(
                Tone(pixel.Red, shift, gain),
                Tone(pixel.Green, shift, gain),
                Tone(pixel.Blue, shift, gain),
                pixel.Alpha);
        }

        var result = new SKBitmap(source.Width, source.Height, SKColorType.Bgra8888, SKAlphaType.Premul);
        result.Pixels = pixels;
        return result;
    }

    // Returns why the skin was not written, or null when it was.
    public static string? ExportSeamlessSkin(SKBitmap bmp, string skinsRoot, string name)
    {
        string? error = CheckTarget(skinsRoot, name);
        if (error != null)
        {
            return error;
        }

        return WriteSkin(Path.Combine(skinsRoot, name), "01.png", bmp, "skin.json", FitModeJson(SkinFitMode.Tile));
    }

    // A full image skin keeps its shape on the dock and is cropped to fit.
    public static string? ExportFullImageSkin(SKBitmap bmp, string skinsRoot, string name)
    {
        string? error = CheckTarget(skinsRoot, name);
        if (error != null)
        {
            return error;
        }

        return WriteSkin(Path.Combine(skinsRoot, name), "01.png", bmp, "skin.json", FitModeJson(SkinFitMode.Zoom));
    }

    public static string? ExportNineSliceSkin(SKBitmap bmp, int l, int t, int r, int b, string skinsRoot, string name)
    {
        string? error = CheckTarget(skinsRoot, name) ?? CheckMargins(bmp, l, t, r, b);
        if (error != null)
        {
            return error;
        }

        string ini = string.Join("\r\n",
            "[Background]",
            "Image        = bg.png",
            $"LeftMargin   = {l}",
            $"TopMargin    = {t}",
            $"RightMargin  = {r}",
            $"BottomMargin = {b}",
            $"Outside-LeftMargin   = {l}",
            $"Outside-TopMargin    = {t}",
            $"Outside-RightMargin  = {r}",
            $"Outside-BottomMargin = {b}",
            string.Empty);

        return WriteSkin(Path.Combine(skinsRoot, name), "bg.png", bmp, "Background.ini", ini);
    }

    // The app cuts margins down to just under half the image, so larger ones are refused here.
    public static int MaxMargin(int imageSide)
    {
        return Math.Max(0, (imageSide / 2) - 1);
    }

    // The preview bar's size, which is also the size a full image strip is made at.
    public static Size PreviewSize(bool isVertical, int iconCount)
    {
        return DockLayout.Calculate(PreviewConfig(isVertical, CornerStyle.Rounded, iconCount)).DockSize;
    }

    // Margins draw a 9-slice bar. Without them the skin is a seamless tile, or a full image when asked.
    public static SKBitmap RenderDockPreview(
        SKBitmap skin,
        SliceMargins? margins,
        bool isVertical,
        CornerStyle corners,
        int iconCount,
        float opacity,
        bool fullImage = false)
    {
        DockInstanceConfig config = PreviewConfig(isVertical, corners, iconCount);
        DockLayout layout = DockLayout.Calculate(config);
        var bitmap = new SKBitmap(layout.DockSize.Width, layout.DockSize.Height, SKColorType.Bgra8888, SKAlphaType.Premul);
        using var canvas = new SKCanvas(bitmap);
        canvas.Clear(SKColors.Transparent);

        SKRect area = SKRect.Create(layout.DockSize.Width, layout.DockSize.Height);
        using SKPath shape = DockRenderer.CreateDockShapePath(area, corners, config.CornerRadius);
        byte alpha = (byte)Math.Round(Math.Clamp(opacity, 0f, 1f) * 255f);

        canvas.Save();
        canvas.ClipPath(shape, SKClipOperation.Intersect, antialias: true);
        using (var paint = new SKPaint { IsAntialias = true, Color = new SKColor(255, 255, 255, alpha) })
        {
            if (margins != null)
            {
                using SKImage image = SKImage.FromBitmap(skin);
                DockRenderer.DrawNineSlice(canvas, image, area, margins.Left, margins.Top, margins.Right, margins.Bottom, paint);
            }
            else if (fullImage)
            {
                float scale = Math.Max(area.Width / skin.Width, area.Height / skin.Height);
                float width = skin.Width * scale;
                float height = skin.Height * scale;
                SKRect dest = SKRect.Create(area.MidX - (width / 2f), area.MidY - (height / 2f), width, height);
                using SKImage image = SKImage.FromBitmap(skin);
                canvas.DrawImage(image, dest, new SKSamplingOptions(SKCubicResampler.CatmullRom), paint);
            }
            else
            {
                using var shader = SKShader.CreateBitmap(skin, SKShaderTileMode.Repeat, SKShaderTileMode.Repeat);
                paint.Shader = shader;
                canvas.DrawRect(area, paint);
            }
        }
        canvas.Restore();

        using (var rim = new SKPaint { IsAntialias = true, Style = SKPaintStyle.Stroke, Color = new SKColor(255, 255, 255, 60) })
        {
            canvas.DrawPath(shape, rim);
        }

        DrawSampleIcons(canvas, layout);
        return bitmap;
    }

    private static DockInstanceConfig PreviewConfig(bool isVertical, CornerStyle corners, int iconCount)
    {
        var config = new DockInstanceConfig
        {
            Edge = isVertical ? DockEdge.Left : DockEdge.Bottom,
            CornerStyle = corners
        };
        for (int i = 0; i < iconCount; i++)
        {
            config.Items.Add(new DockItemConfig());
        }

        return config;
    }

    private static void DrawSampleIcons(SKCanvas canvas, DockLayout layout)
    {
        using var paint = new SKPaint { IsAntialias = true };
        foreach (DockSlotLayout slot in layout.Slots)
        {
            Rectangle icon = slot.IconRect;
            paint.Color = SampleIconColors[slot.Index % SampleIconColors.Length];
            canvas.DrawRoundRect(SKRect.Create(icon.X, icon.Y, icon.Width, icon.Height), 10f, 10f, paint);
        }
    }

    // Near each edge a pixel fades into the pixel half a tile away, so the two sides of the wrap
    // end up being neighbors in the source image.
    private static SKColor[] CrossFade(SKColor[] pixels, int size, int band, bool horizontal)
    {
        var result = new SKColor[pixels.Length];
        int half = size / 2;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                int position = horizontal ? x : y;
                int distance = Math.Min(position, size - 1 - position);
                float t = Math.Clamp(1f - (distance / (float)band), 0f, 1f);
                int index = (y * size) + x;
                int other = horizontal
                    ? (y * size) + ((x + half) % size)
                    : (((y + half) % size) * size) + x;

                result[index] = Mix(pixels[index], pixels[other], t * t * (3f - (2f * t)));
            }
        }

        return result;
    }

    // Colors are weighted by alpha, so clear pixels do not darken their neighbors.
    private static SKColor Mix(SKColor first, SKColor second, float weight)
    {
        float a = first.Alpha * (1f - weight);
        float b = second.Alpha * weight;
        float alpha = a + b;
        if (alpha <= 0f)
        {
            return SKColors.Transparent;
        }

        return new SKColor(
            (byte)Math.Round(((first.Red * a) + (second.Red * b)) / alpha),
            (byte)Math.Round(((first.Green * a) + (second.Green * b)) / alpha),
            (byte)Math.Round(((first.Blue * a) + (second.Blue * b)) / alpha),
            (byte)Math.Round(alpha));
    }

    private static byte Tone(byte channel, float brightness, float contrast)
    {
        float value = (((channel / 255f) - 0.5f) * contrast) + 0.5f + brightness;
        return (byte)Math.Round(Math.Clamp(value, 0f, 1f) * 255f);
    }

    private static string? CheckTarget(string skinsRoot, string name)
    {
        string? error = SkinImporter.ValidateName(name);
        if (error != null)
        {
            return error;
        }

        if (string.IsNullOrWhiteSpace(skinsRoot) || !Directory.Exists(skinsRoot))
        {
            return "The Skins folder does not exist. Choose NitroDock's Skins folder.";
        }

        string folder = Path.Combine(skinsRoot, name);
        if (Directory.Exists(folder) || File.Exists(folder))
        {
            return $"A skin named '{name}' already exists. Choose another name.";
        }

        return null;
    }

    private static string? CheckMargins(SKBitmap bmp, int l, int t, int r, int b)
    {
        int maxAcross = MaxMargin(bmp.Width);
        int maxDown = MaxMargin(bmp.Height);
        if (l < 0 || r < 0 || l > maxAcross || r > maxAcross)
        {
            return $"Left and Right margins must be 0 to {maxAcross} for this image.";
        }

        if (t < 0 || b < 0 || t > maxDown || b > maxDown)
        {
            return $"Top and Bottom margins must be 0 to {maxDown} for this image.";
        }

        return null;
    }

    private static string FitModeJson(SkinFitMode fitMode)
    {
        return $"{{\"fitMode\":\"{fitMode}\"}}";
    }

    private static string? WriteSkin(string folder, string imageName, SKBitmap bmp, string textName, string text)
    {
        try
        {
            using SKData png = bmp.Encode(SKEncodedImageFormat.Png, 100);
            Directory.CreateDirectory(folder);
            using (var output = new FileStream(Path.Combine(folder, imageName), FileMode.CreateNew, FileAccess.Write))
            {
                png.SaveTo(output);
            }

            File.WriteAllText(Path.Combine(folder, textName), text);

            return null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return $"The skin could not be written to {folder}:\n{ex.Message}";
        }
    }
}
