using System.Globalization;
using NitroDock.Models;
using SkiaSharp;

namespace NitroDock.Docklets;

public sealed class ClockDocklet : IDocklet
{
    public const string ClockTypeId = "builtin.clock";
    public const string AnalogMode = "analog";
    public const string Digital12Mode = "digital";
    public const string Digital24Mode = "digital24";

    private static readonly SKColor DialColor = new(18, 22, 32, 225);
    private static readonly SKColor RimColor = new(255, 255, 255, 90);
    private static readonly SKColor SecondColor = new(0, 229, 255);
    private static readonly SKTypeface DigitalTypeface =
        SKTypeface.FromFamilyName("Segoe UI", SKFontStyle.Bold);

    private readonly TimeProvider _time;

    public ClockDocklet()
        : this(TimeProvider.System)
    {
    }

    public ClockDocklet(TimeProvider time)
    {
        _time = time;
    }

    public string TypeId => ClockTypeId;

    public string DisplayName => "Clock";

    public int UpdateIntervalMs => 1000;

    public static string NormalizeMode(string? arguments)
    {
        string mode = arguments?.Trim() ?? string.Empty;
        if (mode.Equals(Digital12Mode, StringComparison.OrdinalIgnoreCase))
        {
            return Digital12Mode;
        }

        return mode.Equals(Digital24Mode, StringComparison.OrdinalIgnoreCase) ? Digital24Mode : AnalogMode;
    }

    public void Render(SKCanvas canvas, SKRect bounds, DockItemConfig item)
    {
        DateTime now = _time.GetLocalNow().DateTime;
        string mode = NormalizeMode(item.Arguments);
        if (mode == AnalogMode)
        {
            DrawAnalog(canvas, bounds, now);
        }
        else
        {
            DrawDigital(canvas, bounds, now, mode == Digital24Mode);
        }
    }

    public string GetTooltip(DockItemConfig item) =>
        _time.GetLocalNow().DateTime.ToString("f", CultureInfo.CurrentCulture);

    public void OnClick(DockItemConfig item, Form owner)
    {
        // The clock has no click action; its settings are on the right-click menu.
    }

    private static void DrawAnalog(SKCanvas canvas, SKRect bounds, DateTime now)
    {
        float x = bounds.MidX;
        float y = bounds.MidY;
        float radius = (Math.Min(bounds.Width, bounds.Height) / 2f) - 1f;

        using var paint = new SKPaint { IsAntialias = true, Color = DialColor };
        canvas.DrawCircle(x, y, radius, paint);

        paint.Style = SKPaintStyle.Stroke;
        paint.StrokeCap = SKStrokeCap.Round;
        paint.Color = RimColor;
        paint.StrokeWidth = radius * 0.07f;
        canvas.DrawCircle(x, y, radius - (paint.StrokeWidth / 2f), paint);

        paint.Color = SKColors.White.WithAlpha(190);
        for (int hour = 0; hour < 12; hour++)
        {
            bool quarter = hour % 3 == 0;
            paint.StrokeWidth = radius * (quarter ? 0.08f : 0.045f);
            DrawRadial(canvas, x, y, hour * 30f, radius * (quarter ? 0.66f : 0.74f), radius * 0.82f, paint);
        }

        paint.Color = SKColors.White;
        paint.StrokeWidth = radius * 0.11f;
        DrawRadial(canvas, x, y, ((now.Hour % 12) + (now.Minute / 60f)) * 30f, 0f, radius * 0.48f, paint);
        paint.StrokeWidth = radius * 0.07f;
        DrawRadial(canvas, x, y, (now.Minute + (now.Second / 60f)) * 6f, 0f, radius * 0.7f, paint);
        paint.Color = SecondColor;
        paint.StrokeWidth = radius * 0.045f;
        DrawRadial(canvas, x, y, now.Second * 6f, -radius * 0.15f, radius * 0.78f, paint);

        paint.Style = SKPaintStyle.Fill;
        canvas.DrawCircle(x, y, radius * 0.08f, paint);
    }

    // Degrees run clockwise from 12 o'clock.
    private static void DrawRadial(
        SKCanvas canvas, float x, float y, float degrees, float from, float to, SKPaint paint)
    {
        float radians = degrees * MathF.PI / 180f;
        float dx = MathF.Sin(radians);
        float dy = -MathF.Cos(radians);
        canvas.DrawLine(x + (dx * from), y + (dy * from), x + (dx * to), y + (dy * to), paint);
    }

    private static void DrawDigital(SKCanvas canvas, SKRect bounds, DateTime now, bool use24Hour)
    {
        SKRect face = SKRect.Inflate(bounds, -1f, -bounds.Height * 0.12f);
        using var paint = new SKPaint { IsAntialias = true, Color = DialColor };
        canvas.DrawRoundRect(face, face.Height * 0.2f, face.Height * 0.2f, paint);

        using var font = new SKFont(DigitalTypeface) { Subpixel = true };
        paint.Color = SKColors.White;
        string time = now.ToString(use24Hour ? "HH:mm" : "h:mm", CultureInfo.InvariantCulture);
        float timeY = use24Hour ? face.MidY : face.Top + (face.Height * 0.36f);
        DrawCenteredText(canvas, time, face.MidX, timeY, face.Width * 0.86f, face.Height * 0.46f, font, paint);

        if (!use24Hour)
        {
            paint.Color = SecondColor;
            string half = now.ToString("tt", CultureInfo.InvariantCulture);
            float halfY = face.Top + (face.Height * 0.76f);
            DrawCenteredText(canvas, half, face.MidX, halfY, face.Width * 0.6f, face.Height * 0.28f, font, paint);
        }
    }

    private static void DrawCenteredText(
        SKCanvas canvas, string text, float x, float y, float maxWidth, float size, SKFont font, SKPaint paint)
    {
        font.Size = size;
        float width = font.MeasureText(text);
        if (width > maxWidth)
        {
            font.Size = size * maxWidth / width;
        }

        font.GetFontMetrics(out SKFontMetrics metrics);
        canvas.DrawText(text, x, y - ((metrics.Ascent + metrics.Descent) / 2f), SKTextAlign.Center, font, paint);
    }
}
