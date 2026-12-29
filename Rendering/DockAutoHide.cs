using NitroDock.Models;

namespace NitroDock.Rendering;

// Screen math for auto-hide. Progress 0 is fully shown and 1 is fully hidden.
public static class DockAutoHide
{
    public const int TriggerThickness = 2;

    public static int ClampDelay(int milliseconds)
    {
        return Math.Clamp(milliseconds, 0, 10000);
    }

    public static int ClampDuration(int milliseconds)
    {
        return Math.Clamp(milliseconds, 0, 2000);
    }

    public static float Advance(float progress, bool hiding, int elapsedMs, int durationMs)
    {
        if (durationMs <= 0)
        {
            return hiding ? 1f : 0f;
        }

        float step = (float)elapsedMs / durationMs;
        return Math.Clamp(hiding ? progress + step : progress - step, 0f, 1f);
    }

    // The part of the dock still on screen, and where that part starts inside the dock bitmap.
    public static (Rectangle Visible, Point Source) GetSlide(Rectangle shown, DockEdge edge, float progress)
    {
        int length = edge is DockEdge.Left or DockEdge.Right ? shown.Width : shown.Height;
        int hidden = (int)Math.Round(length * Math.Clamp(progress, 0f, 1f));

        return edge switch
        {
            DockEdge.Left => (new Rectangle(shown.X, shown.Y, shown.Width - hidden, shown.Height), new Point(hidden, 0)),
            DockEdge.Right => (new Rectangle(shown.X + hidden, shown.Y, shown.Width - hidden, shown.Height), Point.Empty),
            DockEdge.Top => (new Rectangle(shown.X, shown.Y, shown.Width, shown.Height - hidden), new Point(0, hidden)),
            _ => (new Rectangle(shown.X, shown.Y + hidden, shown.Width, shown.Height - hidden), Point.Empty)
        };
    }

    // A thin strip on the monitor's own edge, as long as the dock.
    public static Rectangle GetTriggerStrip(Rectangle screenBounds, Rectangle shown, DockEdge edge)
    {
        Rectangle strip = edge switch
        {
            DockEdge.Left => new Rectangle(screenBounds.Left, shown.Top, TriggerThickness, shown.Height),
            DockEdge.Right => new Rectangle(screenBounds.Right - TriggerThickness, shown.Top, TriggerThickness, shown.Height),
            DockEdge.Top => new Rectangle(shown.Left, screenBounds.Top, shown.Width, TriggerThickness),
            _ => new Rectangle(shown.Left, screenBounds.Bottom - TriggerThickness, shown.Width, TriggerThickness)
        };

        return Rectangle.Intersect(strip, screenBounds);
    }

    // The shown dock plus any gap (taskbar or edge offset) between it and its screen edge.
    public static Rectangle GetKeepOpenArea(Rectangle screenBounds, Rectangle shown, DockEdge edge)
    {
        Rectangle strip = GetTriggerStrip(screenBounds, shown, edge);
        return strip.IsEmpty ? shown : Rectangle.Union(shown, strip);
    }
}
