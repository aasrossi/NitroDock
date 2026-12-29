using System.Buffers.Binary;
using System.Runtime.InteropServices;
using NitroDock.Services;
using SkiaSharp;

namespace NitroDockIconEditor;

public enum ShapeMask
{
    Original,
    RoundedSquare,
    Circle,
    DiagonalChamfer
}

public enum IconClarity
{
    Crisp,
    Good,
    Soft
}

public enum RimPreset
{
    None,
    Cyan,
    Silver,
    Gold,
    Black,
    Custom
}

public sealed record IconSettings(
    bool AutoTrim = false,
    int Zoom = 100,
    int PanX = 0,
    int PanY = 0,
    int Padding = 0,
    ShapeMask Shape = ShapeMask.Original,
    int CornerRadius = 32,
    bool RemoveBackground = false,
    int BackgroundTolerance = 28,
    int EdgeFeather = 1,
    bool GlassReflection = false,
    RimPreset RimStyle = RimPreset.None,
    uint CustomRimColorArgb = 0xFF00E5FF,
    int RimThickness = 4,
    bool DropShadow = false,
    bool OuterGlow = false,
    int HueShift = 0,
    int Saturation = 0,
    int Brightness = 0,
    int Contrast = 0,
    bool FlipHorizontal = false,
    int RotationDegrees = 0);

public static class IconProcessor
{
    public const int CanvasSize = 256;

    // Room kept around the picture so a shadow or glow is not cut off.
    private const float EffectMargin = 16f;

    private const uint LoadAsDataFile = 0x00000002;
    private const uint LoadAsImageResource = 0x00000020;
    private static readonly IntPtr RtIcon = 3;
    private static readonly IntPtr RtGroupIcon = 14;

    public static IReadOnlyList<int> IcoSizes { get; } = [16, 24, 32, 48, 64, 128, 256];

    public static SKBitmap? LoadSource(string path, out string? error)
    {
        try
        {
            string extension = Path.GetExtension(path).ToLowerInvariant();
            byte[]? bytes;
            if (extension is ".exe" or ".dll")
            {
                bytes = ReadExecutableIcon(path);
                if (bytes == null)
                {
                    error = "No icon was found in that file.";
                    return null;
                }
            }
            else
            {
                var file = new FileInfo(path);
                if (!file.Exists || file.Length > SkinImporter.MaxFileBytes)
                {
                    error = "The image is missing or larger than 20 MB.";
                    return null;
                }

                bytes = File.ReadAllBytes(path);
            }

            return Decode(bytes, out error);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            error = $"The file could not be read:\n{ex.Message}";
            return null;
        }
    }

    public static SKBitmap Render(SKBitmap source, IconSettings settings)
    {
        using SKBitmap prepared = Prepare(source, settings);
        return Compose(prepared, settings);
    }

    // Background removal, auto-trim, flip and rotate. Their cost grows with the source picture,
    // so the window keeps the result while only the later settings change.
    public static SKBitmap Prepare(SKBitmap source, IconSettings settings)
    {
        SKBitmap picture = source.Copy(SKColorType.Rgba8888)
            ?? throw new InvalidOperationException("The picture could not be copied.");
        if (settings.RemoveBackground)
        {
            RemoveBackground(picture, Math.Clamp(settings.BackgroundTolerance, 0, 100),
                Math.Clamp(settings.EdgeFeather, 0, 5));
        }

        var whole = SKRectI.Create(0, 0, picture.Width, picture.Height);
        SKRectI crop = settings.AutoTrim ? FindContentBounds(picture) : whole;
        int quarterTurns = ((settings.RotationDegrees / 90 % 4) + 4) % 4;
        if (crop == whole && !settings.FlipHorizontal && quarterTurns == 0)
        {
            return picture;
        }

        using (picture)
        {
            return Reorient(picture, crop, settings.FlipHorizontal, quarterTurns);
        }
    }

    // Turns a prepared picture into the 256 px icon.
    public static SKBitmap Compose(SKBitmap prepared, IconSettings settings)
    {
        SKBitmap face = DrawFace(prepared, settings);
        if (!settings.DropShadow && !settings.OuterGlow)
        {
            return face;
        }

        using (face)
        {
            SKBitmap output = NewCanvasBitmap(CanvasSize);
            using var canvas = new SKCanvas(output);
            canvas.Clear(SKColors.Transparent);
            using SKImage image = SKImage.FromBitmap(face);
            if (settings.DropShadow)
            {
                DrawHalo(canvas, image, 5, 3.5f, new SKColor(0, 0, 0, 170));
            }

            if (settings.OuterGlow)
            {
                // Two passes, as one blurred copy is too faint to read as a glow.
                SKColor glow = RimColors(settings).Glow;
                DrawHalo(canvas, image, 0, 5, glow);
                DrawHalo(canvas, image, 0, 5, glow);
            }

            canvas.DrawImage(image, SKRect.Create(CanvasSize, CanvasSize), new SKSamplingOptions(SKFilterMode.Nearest));
            return output;
        }
    }

    // How far the source picture has to be enlarged to make the 256 px icon.
    public static IconClarity GetClarity(SKBitmap source, IconSettings settings)
    {
        using SKBitmap prepared = Prepare(source, settings);
        return GetPreparedClarity(prepared, settings);
    }

    public static IconClarity GetPreparedClarity(SKBitmap prepared, IconSettings settings)
    {
        float scale = Place(prepared, settings).Scale;
        return scale <= 1.001f ? IconClarity.Crisp : scale <= 2.001f ? IconClarity.Good : IconClarity.Soft;
    }

    // The smallest rectangle holding every pixel that is not fully transparent.
    public static SKRectI FindContentBounds(SKBitmap source)
    {
        var everything = SKRectI.Create(0, 0, source.Width, source.Height);
        if (source.ColorType is not (SKColorType.Rgba8888 or SKColorType.Bgra8888))
        {
            return everything;
        }

        ReadOnlySpan<byte> pixels = source.GetPixelSpan();
        int left = source.Width, top = source.Height, right = -1, bottom = -1;
        for (int y = 0; y < source.Height; y++)
        {
            int row = y * source.RowBytes;
            for (int x = 0; x < source.Width; x++)
            {
                if (pixels[row + (x * 4) + 3] != 0)
                {
                    left = Math.Min(left, x);
                    right = Math.Max(right, x);
                    top = Math.Min(top, y);
                    bottom = y;
                }
            }
        }

        return right < 0 ? everything : new SKRectI(left, top, right + 1, bottom + 1);
    }

    // 256 px on a checkerboard, then 64 and 32 px on a checkerboard and on a dark dock strip.
    public static SKBitmap RenderPreview(SKBitmap? icon)
    {
        var preview = new SKBitmap(new SKImageInfo(300, 480, SKColorType.Rgba8888, SKAlphaType.Premul));
        using var canvas = new SKCanvas(preview);
        canvas.Clear(SKColors.Transparent);
        DrawCheckerboard(canvas, preview.Width, 376);
        using (var strip = new SKPaint { Color = new SKColor(20, 22, 28), IsAntialias = true })
        {
            canvas.DrawRoundRect(SKRect.Create(40, 392, 220, 80), 14, 14, strip);
        }

        if (icon != null)
        {
            var whole = SKRectI.Create(0, 0, icon.Width, icon.Height);
            DrawScaled(canvas, icon, whole, SKRect.Create(22, 12, 256, 256));
            foreach (int top in new[] { 292, 400 })
            {
                DrawScaled(canvas, icon, whole, SKRect.Create(76, top, 64, 64));
                DrawScaled(canvas, icon, whole, SKRect.Create(188, top + 16, 32, 32));
            }
        }

        return preview;
    }

    private static void DrawCheckerboard(SKCanvas canvas, int width, int height)
    {
        using var light = new SKPaint { Color = new SKColor(196, 196, 196) };
        using var dark = new SKPaint { Color = new SKColor(150, 150, 150) };
        for (int y = 0; y < height; y += 8)
        {
            for (int x = 0; x < width; x += 8)
            {
                canvas.DrawRect(SKRect.Create(x, y, 8, 8), ((x / 8) + (y / 8)) % 2 == 0 ? light : dark);
            }
        }
    }

    public static byte[] EncodePng(SKBitmap icon)
    {
        using SKData png = icon.Encode(SKEncodedImageFormat.Png, 100);
        return png.ToArray();
    }

    public static byte[] EncodeIco(SKBitmap icon)
    {
        var frames = new List<(int Size, int Bits, byte[] Data)>();
        foreach (int size in IcoSizes)
        {
            using SKBitmap frame = NewCanvasBitmap(size);
            using (var canvas = new SKCanvas(frame))
            {
                canvas.Clear(SKColors.Transparent);
                DrawScaled(canvas, icon, SKRectI.Create(0, 0, icon.Width, icon.Height), SKRect.Create(size, size));
            }

            frames.Add((size, 32, EncodePng(frame)));
        }

        return BuildIco(frames);
    }

    public static string? ValidateName(string name)
    {
        // Skins and icons follow the same rules for a safe single file name.
        return SkinImporter.ValidateName(name) == null
            ? null
            : "That icon name is not allowed. Use 1 to 64 ordinary file name characters.";
    }

    public static IReadOnlyList<string> ExistingTargets(string iconsDir, string name, bool alsoIco)
    {
        return Targets(iconsDir, name, alsoIco).Where(File.Exists).ToList();
    }

    public static string? Export(SKBitmap icon, string iconsDir, string name, bool alsoIco, bool overwrite)
    {
        string? error = ValidateName(name);
        if (error != null)
        {
            return error;
        }

        if (string.IsNullOrWhiteSpace(iconsDir))
        {
            return "No Icons folder is set.";
        }

        if (!overwrite && ExistingTargets(iconsDir, name, alsoIco).Count > 0)
        {
            return $"An icon named '{name}' already exists.";
        }

        try
        {
            Directory.CreateDirectory(iconsDir);
            foreach (string target in Targets(iconsDir, name, alsoIco))
            {
                byte[] data = target.EndsWith(".ico", StringComparison.Ordinal) ? EncodeIco(icon) : EncodePng(icon);
                File.WriteAllBytes(target, data);
            }

            return null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            return $"The icon could not be written to {iconsDir}:\n{ex.Message}";
        }
    }

    private static IEnumerable<string> Targets(string iconsDir, string name, bool alsoIco)
    {
        yield return Path.Combine(iconsDir, name + ".png");
        if (alsoIco)
        {
            yield return Path.Combine(iconsDir, name + ".ico");
        }
    }

    private static SKBitmap NewCanvasBitmap(int size)
    {
        return new SKBitmap(new SKImageInfo(size, size, SKColorType.Rgba8888, SKAlphaType.Premul));
    }

    private static SKBitmap? Decode(byte[] bytes, out string? error)
    {
        // The size is read from the header first, so an oversized image is never decoded.
        // For an .ico, the codec picks its largest picture.
        using var stream = new MemoryStream(bytes);
        using SKCodec? codec = SKCodec.Create(stream);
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

        var info = new SKImageInfo(codec.Info.Width, codec.Info.Height, SKColorType.Rgba8888, SKAlphaType.Premul);
        var bitmap = new SKBitmap(info);
        SKCodecResult result = codec.GetPixels(info, bitmap.GetPixels());
        if (result is not (SKCodecResult.Success or SKCodecResult.IncompleteInput))
        {
            bitmap.Dispose();
            error = "The file is not a readable image.";
            return null;
        }

        bitmap.SetImmutable();
        error = null;
        return bitmap;
    }

    private static (SKRect Area, SKRect Destination, float Scale) Place(SKBitmap prepared, IconSettings settings)
    {
        float padding = CanvasSize * Math.Clamp(settings.Padding, 0, 30) / 100f;
        if (settings.DropShadow || settings.OuterGlow)
        {
            padding = Math.Max(padding, EffectMargin);
        }

        var area = new SKRect(padding, padding, CanvasSize - padding, CanvasSize - padding);

        float scale = area.Width / Math.Max(prepared.Width, prepared.Height) *
            Math.Clamp(settings.Zoom, 100, 300) / 100f;
        float width = prepared.Width * scale;
        float height = prepared.Height * scale;
        float centerX = area.MidX + (Math.Clamp(settings.PanX, -100, 100) / 100f * area.Width / 2f);
        float centerY = area.MidY + (Math.Clamp(settings.PanY, -100, 100) / 100f * area.Height / 2f);

        return (area, SKRect.Create(centerX - (width / 2f), centerY - (height / 2f), width, height), scale);
    }

    // Flood fills from the corners that share the most common corner color, then fades the kept edge.
    private static void RemoveBackground(SKBitmap picture, int tolerance, int feather)
    {
        int width = picture.Width, height = picture.Height, rowBytes = picture.RowBytes;
        byte[] pixels = picture.Bytes;

        int Offset(int index) => (index / width * rowBytes) + (index % width * 4);
        bool Matches(int index, int other)
        {
            int first = Offset(index), second = Offset(other);
            for (int channel = 0; channel < 4; channel++)
            {
                if (Math.Abs(pixels[first + channel] - pixels[second + channel]) > tolerance)
                {
                    return false;
                }
            }

            return true;
        }

        int[] corners = [0, width - 1, (height - 1) * width, (width * height) - 1];
        int background = corners.MaxBy(corner => corners.Count(other => Matches(other, corner)));
        if (pixels[Offset(background) + 3] == 0)
        {
            return;
        }

        var handled = new bool[width * height];
        var removed = new List<int>();
        Action<int> fill = index =>
        {
            if (!handled[index] && Matches(index, background))
            {
                handled[index] = true;
                removed.Add(index);
            }
        };

        foreach (int corner in corners)
        {
            fill(corner);
        }

        // The list grows while it is walked, so it is also the fill queue.
        for (int i = 0; i < removed.Count; i++)
        {
            VisitNeighbors(removed[i], width, height, fill);
        }

        List<int> edge = removed;
        for (int ring = 1; ring <= feather && edge.Count > 0; ring++)
        {
            var next = new List<int>();
            float keep = ring / (feather + 1f);
            Action<int> fade = index =>
            {
                if (handled[index])
                {
                    return;
                }

                handled[index] = true;
                next.Add(index);

                // The pixels are premultiplied, so all four channels fade together.
                int at = Offset(index);
                for (int channel = 0; channel < 4; channel++)
                {
                    pixels[at + channel] = (byte)(pixels[at + channel] * keep);
                }
            };

            foreach (int index in edge)
            {
                VisitNeighbors(index, width, height, fade);
            }

            edge = next;
        }

        foreach (int index in removed)
        {
            Array.Clear(pixels, Offset(index), 4);
        }

        Marshal.Copy(pixels, 0, picture.GetPixels(), pixels.Length);
        picture.NotifyPixelsChanged();
    }

    private static void VisitNeighbors(int index, int width, int height, Action<int> visit)
    {
        int x = index % width, y = index / width;
        if (x > 0)
        {
            visit(index - 1);
        }

        if (x < width - 1)
        {
            visit(index + 1);
        }

        if (y > 0)
        {
            visit(index - width);
        }

        if (y < height - 1)
        {
            visit(index + width);
        }
    }

    // Crops, mirrors, then turns in quarter steps, moving whole pixels only.
    private static SKBitmap Reorient(SKBitmap picture, SKRectI crop, bool flip, int quarterTurns)
    {
        bool sideways = quarterTurns % 2 != 0;
        var result = new SKBitmap(new SKImageInfo(sideways ? crop.Height : crop.Width,
            sideways ? crop.Width : crop.Height, SKColorType.Rgba8888, SKAlphaType.Premul));
        using var canvas = new SKCanvas(result);
        canvas.Clear(SKColors.Transparent);
        canvas.Translate(result.Width / 2f, result.Height / 2f);
        canvas.RotateDegrees(quarterTurns * 90);
        canvas.Scale(flip ? -1 : 1, 1);
        canvas.Translate(crop.Width / -2f, crop.Height / -2f);

        using var subset = new SKBitmap();
        if (picture.ExtractSubset(subset, crop))
        {
            using SKImage image = SKImage.FromBitmap(subset);
            canvas.DrawImage(image, SKRect.Create(crop.Width, crop.Height), new SKSamplingOptions(SKFilterMode.Nearest));
        }

        return result;
    }

    // The picture, tone, glass and rim, all inside the shape mask.
    private static SKBitmap DrawFace(SKBitmap prepared, IconSettings settings)
    {
        SKBitmap face = NewCanvasBitmap(CanvasSize);
        using var canvas = new SKCanvas(face);
        canvas.Clear(SKColors.Transparent);

        (SKRect area, SKRect destination, _) = Place(prepared, settings);
        using SKPath mask = BuildMask(area, settings);
        canvas.ClipPath(mask, SKClipOperation.Intersect, antialias: true);

        using SKColorFilter? tone = BuildToneFilter(settings);
        using SKPaint? paint = tone == null ? null : new SKPaint { ColorFilter = tone };
        DrawScaled(canvas, prepared, SKRectI.Create(0, 0, prepared.Width, prepared.Height), destination, paint);

        if (settings.GlassReflection)
        {
            DrawGlass(canvas, area);
        }

        if (settings.RimStyle != RimPreset.None)
        {
            DrawRim(canvas, mask, area, settings);
        }

        return face;
    }

    // Hue turn then saturation, scaled around mid grey for contrast and shifted for brightness.
    private static SKColorFilter? BuildToneFilter(IconSettings settings)
    {
        int hue = Math.Clamp(settings.HueShift, -180, 180);
        int saturation = Math.Clamp(settings.Saturation, -100, 100);
        int brightness = Math.Clamp(settings.Brightness, -100, 100);
        int contrast = Math.Clamp(settings.Contrast, -100, 100);
        if (hue == 0 && saturation == 0 && brightness == 0 && contrast == 0)
        {
            return null;
        }

        float cos = MathF.Cos(hue * MathF.PI / 180f);
        float sin = MathF.Sin(hue * MathF.PI / 180f);
        float[] turn =
        [
            0.213f + (0.787f * cos) - (0.213f * sin), 0.715f - (0.715f * cos) - (0.715f * sin), 0.072f - (0.072f * cos) + (0.928f * sin),
            0.213f - (0.213f * cos) + (0.143f * sin), 0.715f + (0.285f * cos) + (0.140f * sin), 0.072f - (0.072f * cos) - (0.283f * sin),
            0.213f - (0.213f * cos) - (0.787f * sin), 0.715f - (0.715f * cos) + (0.715f * sin), 0.072f + (0.928f * cos) + (0.072f * sin)
        ];
        float[] luma = [0.213f, 0.715f, 0.072f];
        float vivid = 1 + (saturation / 100f);
        float slope = 1 + (contrast / 100f);
        float shift = (0.5f * (1 - slope)) + (brightness / 200f);

        var matrix = new float[20];
        for (int row = 0; row < 3; row++)
        {
            for (int column = 0; column < 3; column++)
            {
                float value = 0;
                for (int k = 0; k < 3; k++)
                {
                    float saturate = (luma[k] * (1 - vivid)) + (row == k ? vivid : 0);
                    value += saturate * turn[(k * 3) + column];
                }

                matrix[(row * 5) + column] = slope * value;
            }

            matrix[(row * 5) + 4] = shift;
        }

        matrix[18] = 1;
        return SKColorFilter.CreateColorMatrix(matrix);
    }

    // SrcATop keeps the sheen on the picture only, so clear pixels stay clear.
    private static void DrawGlass(SKCanvas canvas, SKRect area)
    {
        float side = area.Top + (area.Height * 0.36f);
        using var sheen = new SKPath();
        sheen.MoveTo(area.Left, area.Top);
        sheen.LineTo(area.Right, area.Top);
        sheen.LineTo(area.Right, side);
        sheen.QuadTo(area.MidX, area.Top + (area.Height * 0.58f), area.Left, side);
        sheen.Close();

        using SKShader shader = SKShader.CreateLinearGradient(
            new SKPoint(area.MidX, area.Top), new SKPoint(area.MidX, area.MidY),
            [new SKColor(255, 255, 255, 150), new SKColor(255, 255, 255, 30)], null, SKShaderTileMode.Clamp);
        using var paint = new SKPaint { Shader = shader, IsAntialias = true, BlendMode = SKBlendMode.SrcATop };
        canvas.DrawPath(sheen, paint);
    }

    // The canvas is already clipped to the mask, so only the inner half of the doubled stroke shows.
    private static void DrawRim(SKCanvas canvas, SKPath mask, SKRect area, IconSettings settings)
    {
        (SKColor light, SKColor dark, _) = RimColors(settings);
        using SKShader shader = SKShader.CreateLinearGradient(
            new SKPoint(area.Left, area.Top), new SKPoint(area.Right, area.Bottom),
            [light, dark, light, dark], [0f, 0.4f, 0.65f, 1f], SKShaderTileMode.Clamp);
        using var paint = new SKPaint
        {
            Shader = shader,
            IsAntialias = true,
            Style = SKPaintStyle.Stroke,
            StrokeWidth = Math.Clamp(settings.RimThickness, 1, 12) * 2
        };
        canvas.DrawPath(mask, paint);
    }

    // With no rim the cyan set is returned, which gives Outer Glow its default color.
    private static (SKColor Light, SKColor Dark, SKColor Glow) RimColors(IconSettings settings)
    {
        var custom = new SKColor(settings.CustomRimColorArgb);
        return settings.RimStyle switch
        {
            RimPreset.Silver => (new SKColor(0xFFF5F7FA), new SKColor(0xFF7D8794), new SKColor(0xFFDCE3EC)),
            RimPreset.Gold => (new SKColor(0xFFFFF1B0), new SKColor(0xFFB8860B), new SKColor(0xFFFFC93C)),
            RimPreset.Black => (new SKColor(0xFF6B6F76), new SKColor(0xFF0A0B0D), SKColors.Black),
            RimPreset.Custom => (Mix(custom, SKColors.White, 0.5f), Mix(custom, SKColors.Black, 0.35f), custom),
            _ => (new SKColor(0xFF9BF6FF), new SKColor(0xFF00B8D4), new SKColor(0xFF00E5FF))
        };
    }

    private static SKColor Mix(SKColor from, SKColor to, float amount)
    {
        byte Blend(byte start, byte end) => (byte)(start + ((end - start) * amount));
        return new SKColor(Blend(from.Red, to.Red), Blend(from.Green, to.Green), Blend(from.Blue, to.Blue), from.Alpha);
    }

    private static void DrawHalo(SKCanvas canvas, SKImage image, float dy, float sigma, SKColor color)
    {
        using SKImageFilter filter = SKImageFilter.CreateDropShadowOnly(0, dy, sigma, sigma, color);
        using var paint = new SKPaint { ImageFilter = filter };
        canvas.DrawImage(image, SKRect.Create(CanvasSize, CanvasSize), new SKSamplingOptions(SKFilterMode.Nearest), paint);
    }

    private static SKPath BuildMask(SKRect area, IconSettings settings)
    {
        var path = new SKPath();
        float corner = Math.Min(Math.Clamp(settings.CornerRadius, 4, 64), area.Width / 2f);
        switch (settings.Shape)
        {
            case ShapeMask.RoundedSquare:
                path.AddRoundRect(area, corner, corner);
                break;
            case ShapeMask.Circle:
                path.AddOval(area);
                break;
            case ShapeMask.DiagonalChamfer:
                path.MoveTo(area.Left + corner, area.Top);
                path.LineTo(area.Right - corner, area.Top);
                path.LineTo(area.Right, area.Top + corner);
                path.LineTo(area.Right, area.Bottom - corner);
                path.LineTo(area.Right - corner, area.Bottom);
                path.LineTo(area.Left + corner, area.Bottom);
                path.LineTo(area.Left, area.Bottom - corner);
                path.LineTo(area.Left, area.Top + corner);
                path.Close();
                break;
            default:
                path.AddRect(area);
                break;
        }

        return path;
    }

    // Cubic sampling skips pixels on big reductions, so large pictures are halved first.
    private static void DrawScaled(SKCanvas canvas, SKBitmap source, SKRectI crop, SKRect destination,
        SKPaint? paint = null)
    {
        using var subset = new SKBitmap();
        if (!source.ExtractSubset(subset, crop))
        {
            return;
        }

        SKBitmap current = subset;
        float target = Math.Max(destination.Width, destination.Height);
        while (Math.Max(current.Width, current.Height) >= target * 2)
        {
            var half = new SKImageInfo(Math.Max(1, current.Width / 2), Math.Max(1, current.Height / 2),
                current.ColorType, current.AlphaType);
            SKBitmap? smaller = current.Resize(half, new SKSamplingOptions(SKFilterMode.Linear));
            if (smaller == null)
            {
                break;
            }

            if (current != subset)
            {
                current.Dispose();
            }

            current = smaller;
        }

        using (SKImage image = SKImage.FromBitmap(current))
        {
            canvas.DrawImage(image, destination, new SKSamplingOptions(SKCubicResampler.CatmullRom), paint);
        }

        if (current != subset)
        {
            current.Dispose();
        }
    }

    // ICONDIR header, one 16 byte entry per picture, then the pictures.
    private static byte[] BuildIco(IReadOnlyList<(int Size, int Bits, byte[] Data)> frames)
    {
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        writer.Write((ushort)0);
        writer.Write((ushort)1);
        writer.Write((ushort)frames.Count);

        int offset = 6 + (frames.Count * 16);
        foreach ((int size, int bits, byte[] data) in frames)
        {
            byte side = (byte)(size >= 256 ? 0 : size);
            writer.Write(side);
            writer.Write(side);
            writer.Write((byte)0);
            writer.Write((byte)0);
            writer.Write((ushort)1);
            writer.Write((ushort)bits);
            writer.Write(data.Length);
            writer.Write(offset);
            offset += data.Length;
        }

        foreach ((_, _, byte[] data) in frames)
        {
            writer.Write(data);
        }

        writer.Flush();
        return stream.ToArray();
    }

    // The file is mapped as data only, so none of its code runs.
    private static byte[]? ReadExecutableIcon(string path)
    {
        IntPtr module = LoadLibraryEx(Path.GetFullPath(path), IntPtr.Zero, LoadAsDataFile | LoadAsImageResource);
        if (module == IntPtr.Zero)
        {
            return null;
        }

        try
        {
            byte[]? icon = null;
            EnumResourceNames(module, RtGroupIcon, (handle, _, name, _) =>
            {
                icon = ReadLargestFromGroup(handle, name);
                return false;
            }, IntPtr.Zero);
            return icon;
        }
        finally
        {
            FreeLibrary(module);
        }
    }

    // A group lists every size of one icon; the biggest is wrapped as a one-picture .ico.
    private static byte[]? ReadLargestFromGroup(IntPtr module, IntPtr groupName)
    {
        byte[]? group = ReadResource(module, groupName, RtGroupIcon);
        if (group == null || group.Length < 6)
        {
            return null;
        }

        int count = BinaryPrimitives.ReadUInt16LittleEndian(group.AsSpan(4));
        int best = -1, bestScore = -1, bestSize = 0, bestBits = 0;
        for (int i = 0; i < count && 6 + ((i + 1) * 14) <= group.Length; i++)
        {
            int entry = 6 + (i * 14);
            int size = group[entry] == 0 ? 256 : group[entry];
            int bits = BinaryPrimitives.ReadUInt16LittleEndian(group.AsSpan(entry + 6));
            int score = (size * 100) + bits;
            if (score > bestScore)
            {
                (best, bestScore, bestSize, bestBits) = (entry, score, size, bits);
            }
        }

        if (best < 0)
        {
            return null;
        }

        IntPtr id = BinaryPrimitives.ReadUInt16LittleEndian(group.AsSpan(best + 12));
        byte[]? picture = ReadResource(module, id, RtIcon);
        return picture == null ? null : BuildIco([(bestSize, bestBits, picture)]);
    }

    private static byte[]? ReadResource(IntPtr module, IntPtr name, IntPtr type)
    {
        IntPtr found = FindResource(module, name, type);
        if (found == IntPtr.Zero)
        {
            return null;
        }

        uint size = SizeofResource(module, found);
        IntPtr data = LockResource(LoadResource(module, found));
        if (data == IntPtr.Zero || size == 0 || size > SkinImporter.MaxFileBytes)
        {
            return null;
        }

        var bytes = new byte[size];
        Marshal.Copy(data, bytes, 0, bytes.Length);
        return bytes;
    }

    private delegate bool EnumResourceNameCallback(IntPtr module, IntPtr type, IntPtr name, IntPtr parameter);

    [DllImport("kernel32.dll", EntryPoint = "LoadLibraryExW", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern IntPtr LoadLibraryEx(string fileName, IntPtr file, uint flags);

    [DllImport("kernel32.dll")]
    private static extern bool FreeLibrary(IntPtr module);

    [DllImport("kernel32.dll", EntryPoint = "EnumResourceNamesW")]
    private static extern bool EnumResourceNames(IntPtr module, IntPtr type, EnumResourceNameCallback callback, IntPtr parameter);

    [DllImport("kernel32.dll", EntryPoint = "FindResourceW")]
    private static extern IntPtr FindResource(IntPtr module, IntPtr name, IntPtr type);

    [DllImport("kernel32.dll")]
    private static extern uint SizeofResource(IntPtr module, IntPtr resource);

    [DllImport("kernel32.dll")]
    private static extern IntPtr LoadResource(IntPtr module, IntPtr resource);

    [DllImport("kernel32.dll")]
    private static extern IntPtr LockResource(IntPtr resource);
}
