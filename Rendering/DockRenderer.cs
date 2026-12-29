using NitroDock.Models;
using NitroDock.Services;
using SkiaSharp;

namespace NitroDock.Rendering;

public sealed class DockRenderer
{
    private static readonly SKSamplingOptions HighQualitySampling =
        new(SKFilterMode.Linear, SKMipmapMode.Linear);

    private const float FeatherSigma = 5f;
    private const float FeatherInset = 10f;
    private const float BounceScale = 0.2f;
    private const float IndicatorLength = 14f;
    private const float IndicatorThickness = 4f;
    private const float DividerThickness = 4f;
    private const float DividerEndInset = 4f;

    private readonly SkinManager _skinManager;
    private readonly IconService _iconService;

    public DockRenderer(SkinManager skinManager, IconService iconService, DockletManager? docklets = null)
    {
        _skinManager = skinManager;
        _iconService = iconService;
        Docklets = docklets ?? new DockletManager();
    }

    public DockletManager Docklets { get; }

    public SKBitmap Render(
        DockInstanceConfig config,
        DockLayout layout,
        int hoveredSlotIndex,
        bool recycleBinHasItems = false,
        float recycleBinAnimProgress = 0f,
        int? dragInsertIndex = null,
        int? dropTargetSlotIndex = null,
        IReadOnlySet<string>? runningItemIds = null)
    {
        int width = Math.Max(1, layout.DockSize.Width);
        int height = Math.Max(1, layout.DockSize.Height);

        var bitmap = new SKBitmap(width, height, SKColorType.Bgra8888, SKAlphaType.Premul);
        using var canvas = new SKCanvas(bitmap);
        canvas.Clear(SKColors.Transparent);

        var fullRect = new SKRect(0, 0, width, height);
        using SKPath clipPath = CreateDockShapePath(fullRect, config.CornerStyle, config.CornerRadius);

        // 1. Clipped dock background surface
        canvas.Save();
        canvas.ClipPath(clipPath, SKClipOperation.Intersect, antialias: true);

        LoadedSkin skin = _skinManager.GetSkin(config.SkinName);
        DrawDockBackground(canvas, fullRect, config, layout, skin);

        // 2. Virtual Icon Container slots (drawn directly on the SkiaSharp surface)
        DrawSlotContainers(canvas, config, layout, hoveredSlotIndex, skin.Kind == SkinKind.BuiltInGlassShelf);

        // 3. Beveled divider bars between slots
        if (config.ShowSlotDividers)
        {
            DrawSlotDividers(canvas, layout, skin);
        }

        canvas.Restore();

        // 4. Clean subtle outer rim matching corner style
        DrawDockRim(canvas, clipPath, skin.Kind == SkinKind.BuiltInGlassShelf);

        // 5. Icons drawn crisp and unclipped at IconOpacity
        DrawIcons(canvas, config, layout, hoveredSlotIndex, recycleBinHasItems, recycleBinAnimProgress);
        DrawMinimizedWindows(canvas, config, layout, hoveredSlotIndex);

        // 6. Running-app indicators
        if (config.ShowRunningIndicators && runningItemIds != null)
        {
            DrawRunningIndicators(canvas, config.Edge, layout, runningItemIds);
        }

        // 7. Drag-and-drop cues
        DrawDragCues(canvas, layout, dragInsertIndex, dropTargetSlotIndex);

        return bitmap;
    }

    public static SKPath CreateDockShapePath(SKRect rect, CornerStyle style, int configuredRadius)
    {
        var path = new SKPath();
        float maxR = Math.Min(rect.Width, rect.Height) / 2f;
        float r = Math.Clamp(configuredRadius, 0f, maxR);

        switch (style)
        {
            case CornerStyle.Square:
                path.AddRect(rect);
                break;

            case CornerStyle.Diagonal:
                // Symmetrical 45-degree chamfer on all 4 corners
                float c = Math.Clamp(configuredRadius * 0.65f, 4f, maxR * 0.75f);
                path.MoveTo(rect.Left + c, rect.Top);
                path.LineTo(rect.Right - c, rect.Top);
                path.LineTo(rect.Right, rect.Top + c);
                path.LineTo(rect.Right, rect.Bottom - c);
                path.LineTo(rect.Right - c, rect.Bottom);
                path.LineTo(rect.Left + c, rect.Bottom);
                path.LineTo(rect.Left, rect.Bottom - c);
                path.LineTo(rect.Left, rect.Top + c);
                path.Close();
                break;

            case CornerStyle.Rounded:
            default:
                path.AddRoundRect(rect, r, r);
                break;
        }

        return path;
    }

    private static void DrawDockBackground(
        SKCanvas canvas,
        SKRect rect,
        DockInstanceConfig config,
        DockLayout layout,
        LoadedSkin skin)
    {
        byte bgAlpha = GetBackgroundAlpha(config);
        if (bgAlpha == 0)
        {
            return;
        }

        if (skin.Kind == SkinKind.BuiltInGlassShelf)
        {
            DrawGlassShelfBackground(canvas, rect, layout.IsVertical, bgAlpha);
            return;
        }

        if (skin.Kind == SkinKind.RocketDockNineSlice && skin.BackgroundImage != null)
        {
            using var paint = new SKPaint { IsAntialias = true, Color = new SKColor(255, 255, 255, bgAlpha) };
            DrawNineSlice(canvas, skin.BackgroundImage, rect, skin.LeftMargin, skin.TopMargin, skin.RightMargin, skin.BottomMargin, paint);
            return;
        }

        if (skin.Kind == SkinKind.NitroSkinImage && skin.BackgroundBitmap != null && skin.BackgroundImage != null)
        {
            using var paint = new SKPaint { IsAntialias = true, Color = new SKColor(255, 255, 255, bgAlpha) };
            SkinFitMode fitMode = skin.PreferredFitMode ?? config.SkinFitMode;

            if (fitMode == SkinFitMode.Tile)
            {
                using var shader = SKShader.CreateBitmap(skin.BackgroundBitmap, SKShaderTileMode.Repeat, SKShaderTileMode.Repeat);
                paint.Shader = shader;
                canvas.DrawRect(rect, paint);
            }
            else if (fitMode == SkinFitMode.Stretch)
            {
                canvas.DrawImage(skin.BackgroundImage, rect, HighQualitySampling, paint);
            }
            else
            {
                float scale = fitMode == SkinFitMode.Zoom
                    ? Math.Max(rect.Width / skin.BackgroundBitmap.Width, rect.Height / skin.BackgroundBitmap.Height)
                    : 1f;
                float dw = skin.BackgroundBitmap.Width * scale;
                float dh = skin.BackgroundBitmap.Height * scale;
                var dest = new SKRect(
                    rect.MidX - dw / 2f,
                    rect.MidY - dh / 2f,
                    rect.MidX + dw / 2f,
                    rect.MidY + dh / 2f);
                canvas.DrawImage(skin.BackgroundImage, dest, HighQualitySampling, paint);
            }
            return;
        }

        // Built-in DarkSlate gradient fallback
        using var basePaint = new SKPaint
        {
            IsAntialias = true,
            Shader = SKShader.CreateLinearGradient(
                new SKPoint(rect.Left, rect.Top),
                new SKPoint(rect.Right, rect.Bottom),
                [new SKColor(0x23, 0x29, 0x33, bgAlpha), new SKColor(0x14, 0x18, 0x20, bgAlpha)],
                SKShaderTileMode.Clamp)
        };
        canvas.DrawRect(rect, basePaint);
    }

    private static void DrawGlassShelfBackground(SKCanvas canvas, SKRect rect, bool isVertical, byte bgAlpha)
    {
        // Subtle frosted tint in our exact NitroDock bar shape, so the slot shelves stand out
        byte topAlpha = (byte)(bgAlpha * 0.16f);
        byte botAlpha = (byte)(bgAlpha * 0.26f);

        using var glassPaint = new SKPaint
        {
            IsAntialias = true,
            Shader = SKShader.CreateLinearGradient(
                new SKPoint(rect.Left, rect.Top),
                isVertical ? new SKPoint(rect.Right, rect.Top) : new SKPoint(rect.Left, rect.Bottom),
                [new SKColor(0x52, 0x6A, 0x86, topAlpha), new SKColor(0x1E, 0x2A, 0x3B, botAlpha)],
                SKShaderTileMode.Clamp)
        };
        canvas.DrawRect(rect, glassPaint);

        // Specular frosted highlight band along leading edge
        SKRect highlightRect = isVertical
            ? new SKRect(rect.Left, rect.Top, rect.Left + rect.Width * 0.36f, rect.Bottom)
            : new SKRect(rect.Left, rect.Top, rect.Right, rect.Top + rect.Height * 0.36f);

        using var sheen = new SKPaint
        {
            IsAntialias = true,
            Shader = SKShader.CreateLinearGradient(
                new SKPoint(highlightRect.Left, highlightRect.Top),
                isVertical ? new SKPoint(highlightRect.Right, highlightRect.Top) : new SKPoint(highlightRect.Left, highlightRect.Bottom),
                [new SKColor(255, 255, 255, (byte)(bgAlpha * 0.14f)), new SKColor(255, 255, 255, 0)],
                SKShaderTileMode.Clamp)
        };
        canvas.DrawRect(highlightRect, sheen);
    }

    private void DrawSlotContainers(
        SKCanvas canvas,
        DockInstanceConfig config,
        DockLayout layout,
        int hoveredSlotIndex,
        bool isGlassShelf)
    {
        SKColor glowColor = GetGlowColor(config);
        byte bgAlpha = GetBackgroundAlpha(config);

        foreach (DockSlotLayout slot in layout.Slots)
        {
            if (slot.Item.Kind == DockItemKind.Separator)
            {
                continue;
            }

            var slotRect = new SKRect(slot.SlotRect.Left, slot.SlotRect.Top, slot.SlotRect.Right, slot.SlotRect.Bottom);

            DrawSlotBackground(canvas, config, slot.Item, slotRect);

            if (isGlassShelf)
            {
                DrawGlassShelfLedge(canvas, slotRect, bgAlpha);
            }

            // Hover glow (ON by default, cyan)
            if (config.HoverGlowEnabled && slot.Index == hoveredSlotIndex)
            {
                DrawHoverGlow(canvas, slotRect, glowColor);
            }
        }

        if (isGlassShelf)
        {
            foreach (DockWindowSlot slot in layout.WindowSlots)
            {
                var slotRect = new SKRect(slot.SlotRect.Left, slot.SlotRect.Top, slot.SlotRect.Right, slot.SlotRect.Bottom);
                DrawGlassShelfLedge(canvas, slotRect, bgAlpha);
            }
        }
    }

    private static byte GetBackgroundAlpha(DockInstanceConfig config)
    {
        return (byte)Math.Clamp((int)Math.Round(config.BackgroundOpacity * 255f), 0, 255);
    }

    // A shallow 3D glass shelf seen slightly from above, anchored to the bottom of the slot.
    private static void DrawGlassShelfLedge(SKCanvas canvas, SKRect slotRect, byte bgAlpha)
    {
        float leftFront = slotRect.Left - 3f;
        float rightFront = slotRect.Right + 3f;
        float deckHeight = Math.Clamp(slotRect.Height * 0.20f, 8f, 18f);
        float lipHeight = Math.Clamp(slotRect.Height * 0.065f, 3f, 6f);
        float backInset = Math.Clamp(slotRect.Width * 0.10f, 4f, 12f);
        float yFrontTop = slotRect.Bottom - lipHeight - 1f;
        float yBack = yFrontTop - deckHeight;
        float yFrontBot = yFrontTop + lipHeight;

        SKColor Fade(byte red, byte green, byte blue, int alpha) => new(red, green, blue, (byte)(alpha * bgAlpha / 255));

        SKShader Vertical(float top, float bottom, SKColor from, SKColor to) => SKShader.CreateLinearGradient(
            new SKPoint(leftFront, top), new SKPoint(leftFront, bottom), [from, to], SKShaderTileMode.Clamp);

        // Soft drop shadow under the front lip
        var shadow = new SKRect(leftFront, yFrontBot, rightFront, yFrontBot + lipHeight);
        using SKShader shadowShader = Vertical(shadow.Top, shadow.Bottom, Fade(0, 0, 0, 110), Fade(0, 0, 0, 0));
        using var shadowPaint = new SKPaint { IsAntialias = true, Shader = shadowShader };
        canvas.DrawRect(shadow, shadowPaint);

        // Top deck
        using var deck = new SKPath();
        deck.MoveTo(leftFront, yFrontTop);
        deck.LineTo(leftFront + backInset, yBack);
        deck.LineTo(rightFront - backInset, yBack);
        deck.LineTo(rightFront, yFrontTop);
        using SKShader deckShader = Vertical(yBack, yFrontTop, Fade(150, 200, 240, 50), Fade(225, 242, 255, 125));
        using var deckPaint = new SKPaint { IsAntialias = true, Shader = deckShader };
        canvas.DrawPath(deck, deckPaint);

        // The path is left open, so the stroke lights only the back and angled side edges.
        using var edgePaint = new SKPaint { IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeWidth = 1f, Color = Fade(235, 248, 255, 130) };
        canvas.DrawPath(deck, edgePaint);

        // Front glass thickness
        var lip = new SKRect(leftFront, yFrontTop, rightFront, yFrontBot);
        using SKShader lipShader = Vertical(lip.Top, lip.Bottom, Fade(195, 228, 252, 185), Fade(70, 125, 180, 140));
        using var lipPaint = new SKPaint { IsAntialias = true, Shader = lipShader };
        canvas.DrawRect(lip, lipPaint);

        // Crisp bevel along the top of the lip and a refraction line along its bottom
        using var bevelPaint = new SKPaint { Color = Fade(255, 255, 255, 235) };
        canvas.DrawRect(new SKRect(leftFront, yFrontTop, rightFront, yFrontTop + 1f), bevelPaint);
        using var refractionPaint = new SKPaint { Color = Fade(12, 28, 50, 150) };
        canvas.DrawRect(new SKRect(leftFront, yFrontBot - 1f, rightFront, yFrontBot), refractionPaint);
    }

    private static SKColor GetGlowColor(DockInstanceConfig config)
    {
        return SKColor.TryParse(config.HoverGlowColorHex, out SKColor parsed)
            ? parsed
            : new SKColor(0x00, 0xE5, 0xFF);
    }

    private static void DrawHoverGlow(SKCanvas canvas, SKRect slotRect, SKColor glowColor)
    {
        float radius = Math.Max(slotRect.Width, slotRect.Height) * 0.65f;
        using var glowPaint = new SKPaint
        {
            IsAntialias = true,
            Shader = SKShader.CreateRadialGradient(
                new SKPoint(slotRect.MidX, slotRect.MidY),
                radius,
                [glowColor.WithAlpha(115), glowColor.WithAlpha(35), glowColor.WithAlpha(0)],
                [0f, 0.55f, 1f],
                SKShaderTileMode.Clamp)
        };
        canvas.DrawRoundRect(slotRect, 8, 8, glowPaint);

        using var hoverRim = new SKPaint
        {
            IsAntialias = true,
            Style = SKPaintStyle.Stroke,
            StrokeWidth = 1.25f,
            Color = glowColor.WithAlpha(155)
        };
        canvas.DrawRoundRect(slotRect, 6, 6, hoverRim);
    }

    public static SKRect GetMinimizeBadgeRect(Rectangle iconRect)
    {
        float size = Math.Max(12f, iconRect.Width * 0.32f);
        return new SKRect(iconRect.Right - size, iconRect.Bottom - size, iconRect.Right, iconRect.Bottom);
    }

    private void DrawMinimizedWindows(SKCanvas canvas, DockInstanceConfig config, DockLayout layout, int hoveredSlotIndex)
    {
        Rectangle line = layout.WindowSeparator;
        if (!line.IsEmpty)
        {
            using var linePaint = new SKPaint { Color = new SKColor(255, 255, 255, 110) };
            canvas.DrawRect(new SKRect(line.Left, line.Top, line.Right, line.Bottom), linePaint);
        }

        byte iconAlpha = (byte)Math.Clamp((int)Math.Round(config.IconOpacity * 255f), 0, 255);
        using var iconPaint = new SKPaint { IsAntialias = true, Color = new SKColor(255, 255, 255, iconAlpha) };
        using var badgeFill = new SKPaint { IsAntialias = true, Color = new SKColor(0x10, 0x18, 0x24, 235) };
        using var badgeRim = new SKPaint
        {
            IsAntialias = true,
            Style = SKPaintStyle.Stroke,
            StrokeWidth = 1f,
            Color = new SKColor(255, 255, 255, 170)
        };
        using var badgeBar = new SKPaint { Color = SKColors.White };

        foreach (DockWindowSlot slot in layout.WindowSlots)
        {
            bool hovered = slot.Index == hoveredSlotIndex;
            if (hovered && config.HoverGlowEnabled)
            {
                var slotRect = new SKRect(slot.SlotRect.Left, slot.SlotRect.Top, slot.SlotRect.Right, slot.SlotRect.Bottom);
                DrawHoverGlow(canvas, slotRect, GetGlowColor(config));
            }

            // A closed window's icon is disposed at once, but the layout may lag behind a drag.
            if (slot.Window.Icon.Handle != IntPtr.Zero)
            {
                var dest = new SKRect(slot.IconRect.Left, slot.IconRect.Top, slot.IconRect.Right, slot.IconRect.Bottom);
                if (hovered && config.HoverZoomEnabled)
                {
                    float expand = dest.Width * 0.14f;
                    dest.Inflate(expand, expand);
                }

                canvas.DrawImage(slot.Window.Icon, dest, HighQualitySampling, iconPaint);
            }

            SKRect badge = GetMinimizeBadgeRect(slot.IconRect);
            canvas.DrawRoundRect(badge, 3, 3, badgeFill);
            canvas.DrawRoundRect(badge, 3, 3, badgeRim);
            canvas.DrawRect(new SKRect(badge.Left + 3, badge.Bottom - 5, badge.Right - 3, badge.Bottom - 3), badgeBar);
        }
    }

    private void DrawSlotBackground(SKCanvas canvas, DockInstanceConfig config, DockItemConfig item, SKRect slotRect)
    {
        byte tintAlpha = config.ShowSlotContainers
            ? (byte)Math.Clamp((int)(item.ContainerOpacity * 90f), 0, 80)
            : (byte)0;
        SKImage? texture = string.IsNullOrWhiteSpace(item.ContainerTexturePath)
            ? null
            : _iconService.GetTexture(item.ContainerTexturePath);

        if (!item.ContainerBackColorArgb.HasValue && tintAlpha == 0 && texture == null)
        {
            return;
        }

        canvas.SaveLayer(slotRect, null);

        // Optional per-slot custom background color
        if (item.ContainerBackColorArgb.HasValue)
        {
            var c = Color.FromArgb(item.ContainerBackColorArgb.Value);
            using var colorPaint = new SKPaint
            {
                IsAntialias = true,
                Color = new SKColor(c.R, c.G, c.B, c.A)
            };
            canvas.DrawRoundRect(slotRect, 6, 6, colorPaint);
        }
        else if (tintAlpha > 0)
        {
            using var tintPaint = new SKPaint
            {
                IsAntialias = true,
                Color = new SKColor(0x0E, 0x13, 0x1B, tintAlpha)
            };
            canvas.DrawRoundRect(slotRect, 6, 6, tintPaint);
        }

        // Optional per-slot custom background texture
        if (texture != null)
        {
            canvas.Save();
            using var clip = new SKPath();
            clip.AddRoundRect(slotRect, 6, 6);
            canvas.ClipPath(clip, antialias: true);
            canvas.DrawImage(texture, slotRect, HighQualitySampling);
            canvas.Restore();
        }

        FeatherSlotEdges(canvas, slotRect);
        canvas.Restore();
    }

    // The mask needs its own DstIn layer: a blurred shape drawn directly with DstIn fades nothing.
    private static void FeatherSlotEdges(SKCanvas canvas, SKRect slotRect)
    {
        using var layerPaint = new SKPaint { BlendMode = SKBlendMode.DstIn };
        canvas.SaveLayer(slotRect, layerPaint);

        using var blur = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, FeatherSigma);
        using var maskPaint = new SKPaint { IsAntialias = true, Color = SKColors.White, MaskFilter = blur };
        float inset = Math.Min(FeatherInset, Math.Min(slotRect.Width, slotRect.Height) / 4f);
        var core = new SKRect(slotRect.Left + inset, slotRect.Top + inset, slotRect.Right - inset, slotRect.Bottom - inset);
        canvas.DrawRoundRect(core, 6, 6, maskPaint);

        canvas.Restore();
    }

    private static void ApplyBounce(ref SKRect dest, Rectangle slot, float progress)
    {
        float pulse = 1f + BounceScale * MathF.Sin(MathF.PI * Math.Clamp(progress, 0f, 1f));
        float largestInSlot = Math.Min(slot.Width / dest.Width, slot.Height / dest.Height);
        float scale = Math.Max(1f, Math.Min(pulse, largestInSlot));
        float expand = dest.Width * (scale - 1f) / 2f;
        dest.Inflate(expand, expand);
    }

    private static void DrawSlotDividers(SKCanvas canvas, DockLayout layout, LoadedSkin skin)
    {
        bool isGlassShelf = skin.Kind == SkinKind.BuiltInGlassShelf;
        SKColor light = isGlassShelf ? new SKColor(0xDC, 0xEC, 0xFF) : new SKColor(0x8A, 0x9B, 0xB0);
        SKColor dark = isGlassShelf ? new SKColor(0x7F, 0x9C, 0xBE) : new SKColor(0x4A, 0x59, 0x6B);
        float half = DividerThickness / 2f;

        using var shadowBlur = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, 0.8f);
        using var shadowPaint = new SKPaint { IsAntialias = true, Color = new SKColor(0, 0, 0, 110), MaskFilter = shadowBlur };
        using var highlightPaint = new SKPaint { IsAntialias = true, StrokeWidth = 1f, Color = new SKColor(255, 255, 255, 120) };

        foreach ((Point start, Point end) in layout.DividerLines)
        {
            SKRect pill = layout.IsVertical
                ? new SKRect(start.X + DividerEndInset, start.Y - half, end.X - DividerEndInset, start.Y + half)
                : new SKRect(start.X - half, start.Y + DividerEndInset, start.X + half, end.Y - DividerEndInset);

            SKRect shadow = pill;
            shadow.Offset(layout.IsVertical ? 0f : 1f, layout.IsVertical ? 1f : 0f);
            canvas.DrawRoundRect(shadow, half, half, shadowPaint);

            using var gradient = SKShader.CreateLinearGradient(
                new SKPoint(pill.Left, pill.Top),
                layout.IsVertical ? new SKPoint(pill.Left, pill.Bottom) : new SKPoint(pill.Right, pill.Top),
                new[] { light, dark },
                SKShaderTileMode.Clamp);
            using var fillPaint = new SKPaint { IsAntialias = true, Shader = gradient };
            canvas.DrawRoundRect(pill, half, half, fillPaint);

            if (layout.IsVertical)
            {
                canvas.DrawLine(pill.Left + half, pill.Top + 0.5f, pill.Right - half, pill.Top + 0.5f, highlightPaint);
            }
            else
            {
                canvas.DrawLine(pill.Left + 0.5f, pill.Top + half, pill.Left + 0.5f, pill.Bottom - half, highlightPaint);
            }
        }
    }

    private static void DrawDockRim(SKCanvas canvas, SKPath clipPath, bool isGlassShelf)
    {
        using var rimPaint = new SKPaint
        {
            IsAntialias = true,
            Style = SKPaintStyle.Stroke,
            StrokeWidth = 1.25f,
            Color = isGlassShelf
                ? new SKColor(220, 240, 255, 130)
                : new SKColor(255, 255, 255, 58)
        };
        canvas.DrawPath(clipPath, rimPaint);
    }

    public static SKRect GetIndicatorRect(Rectangle slot, DockEdge edge, Size dockSize)
    {
        const float half = IndicatorThickness / 2f;
        float x = slot.Left + slot.Width / 2f;
        float y = slot.Top + slot.Height / 2f;

        // Centred in the padding between the slot and the dock side that faces the screen edge.
        switch (edge)
        {
            case DockEdge.Left:
                x = Math.Max(slot.Left / 2f, half + 1f);
                break;

            case DockEdge.Right:
                x = Math.Min((slot.Right + dockSize.Width) / 2f, dockSize.Width - half - 1f);
                break;

            case DockEdge.Top:
                y = Math.Max(slot.Top / 2f, half + 1f);
                break;

            default:
                y = Math.Min((slot.Bottom + dockSize.Height) / 2f, dockSize.Height - half - 1f);
                break;
        }

        bool vertical = edge is DockEdge.Left or DockEdge.Right;
        float halfWidth = vertical ? half : IndicatorLength / 2f;
        float halfHeight = vertical ? IndicatorLength / 2f : half;
        return new SKRect(x - halfWidth, y - halfHeight, x + halfWidth, y + halfHeight);
    }

    private static void DrawRunningIndicators(SKCanvas canvas, DockEdge edge, DockLayout layout, IReadOnlySet<string> runningItemIds)
    {
        var cyan = new SKColor(0x00, 0xE5, 0xFF);
        using var blur = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, 2.5f);
        using var glowPaint = new SKPaint { IsAntialias = true, Color = cyan.WithAlpha(170), MaskFilter = blur };
        using var pillPaint = new SKPaint { IsAntialias = true, Color = new SKColor(0xB8, 0xF6, 0xFF) };
        const float radius = IndicatorThickness / 2f;

        foreach (DockSlotLayout slot in layout.Slots)
        {
            if (runningItemIds.Contains(slot.Item.Id))
            {
                SKRect pill = GetIndicatorRect(slot.SlotRect, edge, layout.DockSize);
                canvas.DrawRoundRect(pill, radius, radius, glowPaint);
                canvas.DrawRoundRect(pill, radius, radius, pillPaint);
            }
        }
    }

    private static void DrawDragCues(SKCanvas canvas, DockLayout layout, int? insertIndex, int? targetSlotIndex)
    {
        var cyan = new SKColor(0x00, 0xE5, 0xFF);

        if (targetSlotIndex is int target && target >= 0 && target < layout.Slots.Count)
        {
            Rectangle slot = layout.Slots[target].SlotRect;
            using var ringPaint = new SKPaint { IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeWidth = 2f, Color = cyan };
            canvas.DrawRoundRect(new SKRect(slot.Left + 1, slot.Top + 1, slot.Right - 1, slot.Bottom - 1), 7, 7, ringPaint);
        }

        if (insertIndex is int insert && insert >= 0 && insert <= layout.Slots.Count)
        {
            using var linePaint = new SKPaint { Color = cyan };
            canvas.DrawRect(GetInsertionLine(layout, insert), linePaint);
        }
    }

    private static SKRect GetInsertionLine(DockLayout layout, int insertIndex)
    {
        bool vertical = layout.IsVertical;
        int length = vertical ? layout.DockSize.Height : layout.DockSize.Width;
        int position = length / 2;
        int crossStart = 4;
        int crossEnd = (vertical ? layout.DockSize.Width : layout.DockSize.Height) - 4;

        if (layout.Slots.Count > 0)
        {
            // Midway between the neighbouring slots, or between the outer slot and the dock edge.
            int before = 0;
            if (insertIndex > 0)
            {
                Rectangle previous = layout.Slots[insertIndex - 1].SlotRect;
                before = vertical ? previous.Bottom : previous.Right;
            }

            // Pinned items end at the separator when minimized windows follow them.
            Rectangle separator = layout.WindowSeparator;
            int after = separator.IsEmpty ? length : (vertical ? separator.Top : separator.Left);
            if (insertIndex < layout.Slots.Count)
            {
                Rectangle next = layout.Slots[insertIndex].SlotRect;
                after = vertical ? next.Top : next.Left;
            }

            position = (before + after) / 2;
            Rectangle first = layout.Slots[0].SlotRect;
            crossStart = (vertical ? first.Left : first.Top) + 2;
            crossEnd = (vertical ? first.Right : first.Bottom) - 2;
        }

        return vertical
            ? new SKRect(crossStart, position - 1, crossEnd, position + 1)
            : new SKRect(position - 1, crossStart, position + 1, crossEnd);
    }

    private void DrawIcons(
        SKCanvas canvas,
        DockInstanceConfig config,
        DockLayout layout,
        int hoveredSlotIndex,
        bool recycleBinHasItems,
        float recycleBinAnimProgress)
    {
        byte iconAlpha = (byte)Math.Clamp((int)Math.Round(config.IconOpacity * 255f), 0, 255);
        using var iconPaint = new SKPaint
        {
            IsAntialias = true,
            Color = new SKColor(255, 255, 255, iconAlpha)
        };

        foreach (DockSlotLayout slot in layout.Slots)
        {
            if (slot.Item.Kind == DockItemKind.Separator)
            {
                continue;
            }

            var dest = new SKRect(slot.IconRect.Left, slot.IconRect.Top, slot.IconRect.Right, slot.IconRect.Bottom);

            // Optional RocketDock hover zoom (OFF by default)
            if (config.HoverZoomEnabled && slot.Index == hoveredSlotIndex)
            {
                float expand = dest.Width * 0.14f;
                dest.Inflate(expand, expand);
            }

            if (slot.Item.Kind == DockItemKind.Docklet)
            {
                DrawDocklet(canvas, dest, slot.Item, iconPaint);
                continue;
            }

            if (slot.Item.Kind == DockItemKind.RecycleBin)
            {
                ApplyBounce(ref dest, slot.SlotRect, recycleBinAnimProgress);
            }

            SKImage iconImg = _iconService.GetItemIcon(slot.Item, recycleBinHasItems);
            canvas.DrawImage(iconImg, dest, HighQualitySampling, iconPaint);
        }
    }

    // The layer applies Icon Opacity to everything the docklet draws.
    private void DrawDocklet(SKCanvas canvas, SKRect dest, DockItemConfig item, SKPaint paint)
    {
        int saved = canvas.Save();
        canvas.ClipRect(dest);
        canvas.SaveLayer(paint);
        if (!Docklets.TryRender(canvas, dest, item))
        {
            DrawMissingDocklet(canvas, dest);
        }

        canvas.RestoreToCount(saved);
    }

    private static void DrawMissingDocklet(SKCanvas canvas, SKRect dest)
    {
        using var paint = new SKPaint { IsAntialias = true, Color = new SKColor(18, 22, 32, 200) };
        canvas.DrawRoundRect(dest, 6f, 6f, paint);

        paint.Color = SKColors.White;
        using var font = new SKFont { Size = dest.Height * 0.6f };
        canvas.DrawText("?", dest.MidX, dest.MidY + (font.Size * 0.35f), SKTextAlign.Center, font, paint);
    }

    public static void DrawNineSlice(
        SKCanvas canvas,
        SKImage img,
        SKRect dest,
        int left,
        int top,
        int right,
        int bottom,
        SKPaint paint)
    {
        int w = img.Width;
        int h = img.Height;

        if (left == 0 && top == 0 && right == 0 && bottom == 0)
        {
            canvas.DrawImage(img, dest, HighQualitySampling, paint);
            return;
        }

        float dl = Math.Min(left, dest.Width / 2f);
        float dr = Math.Min(right, dest.Width / 2f);
        float dt = Math.Min(top, dest.Height / 2f);
        float db = Math.Min(bottom, dest.Height / 2f);

        float[] sx = [0, left, w - right, w];
        float[] sy = [0, top, h - bottom, h];
        float[] dx = [dest.Left, dest.Left + dl, dest.Right - dr, dest.Right];
        float[] dy = [dest.Top, dest.Top + dt, dest.Bottom - db, dest.Bottom];

        for (int row = 0; row < 3; row++)
        {
            for (int col = 0; col < 3; col++)
            {
                var srcCell = new SKRect(sx[col], sy[row], sx[col + 1], sy[row + 1]);
                var dstCell = new SKRect(dx[col], dy[row], dx[col + 1], dy[row + 1]);
                if (srcCell.Width > 0 && srcCell.Height > 0 && dstCell.Width > 0 && dstCell.Height > 0)
                {
                    canvas.DrawImage(img, srcCell, dstCell, HighQualitySampling, paint);
                }
            }
        }
    }
}
