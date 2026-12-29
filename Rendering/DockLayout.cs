using NitroDock.Models;
using NitroDock.Services;

namespace NitroDock.Rendering;

public enum DockHitZone
{
    None,
    DockSurface,
    ContainerBorder,
    Icon,
    Window
}

public sealed record DockSlotLayout(
    int Index,
    DockItemConfig Item,
    Rectangle SlotRect,
    Rectangle IconRect);

// A minimized window's slot. Its index continues on from the pinned slots.
public sealed record DockWindowSlot(
    int Index,
    MinimizedWindowEntry Window,
    Rectangle SlotRect,
    Rectangle IconRect);

public sealed record DockHitResult(
    DockHitZone Zone,
    int SlotIndex,
    DockItemConfig? Item,
    MinimizedWindowEntry? Window = null);

public sealed class DockLayout
{
    private const int WindowSeparatorThickness = 2;

    public Size DockSize { get; }
    public bool IsVertical { get; }
    public IReadOnlyList<DockSlotLayout> Slots { get; }
    public IReadOnlyList<(Point Start, Point End)> DividerLines { get; }
    public IReadOnlyList<DockWindowSlot> WindowSlots { get; }
    // Empty unless minimized windows follow pinned items.
    public Rectangle WindowSeparator { get; }

    private DockLayout(
        Size dockSize,
        bool isVertical,
        List<DockSlotLayout> slots,
        List<(Point Start, Point End)> dividerLines,
        List<DockWindowSlot>? windowSlots = null,
        Rectangle windowSeparator = default)
    {
        DockSize = dockSize;
        IsVertical = isVertical;
        Slots = slots;
        DividerLines = dividerLines;
        WindowSlots = windowSlots ?? [];
        WindowSeparator = windowSeparator;
    }

    public static DockLayout Calculate(
        DockInstanceConfig config,
        IReadOnlyList<MinimizedWindowEntry>? windows = null,
        int maxMainSpan = int.MaxValue)
    {
        bool isVertical = config.Edge is DockEdge.Left or DockEdge.Right;
        int containerSize = Math.Clamp(config.ContainerSize, 36, 128);
        int iconSize = Math.Clamp(config.IconSize, 24, containerSize - 4);
        int spacing = Math.Clamp(config.IconSpacing, 4, 32);
        int crossPad = Math.Clamp(config.DockPaddingCross, 2, 24);

        var visibleItems = config.Items
            .Where(i => config.ShowConfigButton || i.Kind != DockItemKind.ConfigButton)
            .ToList();

        var slots = new List<DockSlotLayout>(visibleItems.Count);
        var dividers = new List<(Point Start, Point End)>();

        if (visibleItems.Count == 0 && (windows == null || windows.Count == 0))
        {
            int minSpan = containerSize + (spacing * 2);
            int cross = containerSize + (crossPad * 2);
            Size emptySize = isVertical ? new Size(cross, minSpan) : new Size(minSpan, cross);
            return new DockLayout(emptySize, isVertical, slots, dividers);
        }

        // Tight edge-to-edge layout matching NitroDockX:
        // First container starts IconSpacing from the top/left edge,
        // last container ends IconSpacing from the bottom/right edge.
        int cursor = spacing;
        int crossSpan = containerSize + (crossPad * 2);
        int iconInset = (containerSize - iconSize) / 2;

        for (int i = 0; i < visibleItems.Count; i++)
        {
            DockItemConfig item = visibleItems[i];
            int itemMainSpan = item.Kind == DockItemKind.Separator ? Math.Max(10, spacing) : containerSize;

            Rectangle slotRect = isVertical
                ? new Rectangle(crossPad, cursor, containerSize, itemMainSpan)
                : new Rectangle(cursor, crossPad, itemMainSpan, containerSize);

            Rectangle iconRect = item.Kind == DockItemKind.Separator
                ? slotRect
                : new Rectangle(slotRect.X + iconInset, slotRect.Y + iconInset, iconSize, iconSize);

            slots.Add(new DockSlotLayout(i, item, slotRect, iconRect));

            if (i < visibleItems.Count - 1)
            {
                int dividerPos = cursor + itemMainSpan + (spacing / 2);
                if (isVertical)
                {
                    dividers.Add((new Point(crossPad + 4, dividerPos), new Point(crossSpan - crossPad - 4, dividerPos)));
                }
                else
                {
                    dividers.Add((new Point(dividerPos, crossPad + 4), new Point(dividerPos, crossSpan - crossPad - 4)));
                }
            }

            cursor += itemMainSpan + spacing;
        }

        var windowSlots = new List<DockWindowSlot>();
        Rectangle separator = Rectangle.Empty;
        int lead = slots.Count > 0 ? WindowSeparatorThickness + spacing : 0;

        foreach (MinimizedWindowEntry window in windows ?? [])
        {
            // Windows that would run past the monitor are not drawn.
            if (cursor + lead + containerSize + spacing > maxMainSpan)
            {
                break;
            }

            if (lead > 0)
            {
                separator = isVertical
                    ? new Rectangle(crossPad + 4, cursor, containerSize - 8, WindowSeparatorThickness)
                    : new Rectangle(cursor, crossPad + 4, WindowSeparatorThickness, containerSize - 8);
                cursor += lead;
                lead = 0;
            }

            Rectangle slotRect = isVertical
                ? new Rectangle(crossPad, cursor, containerSize, containerSize)
                : new Rectangle(cursor, crossPad, containerSize, containerSize);
            var iconRect = new Rectangle(slotRect.X + iconInset, slotRect.Y + iconInset, iconSize, iconSize);
            windowSlots.Add(new DockWindowSlot(slots.Count + windowSlots.Count, window, slotRect, iconRect));
            cursor += containerSize + spacing;
        }

        int totalMainSpan = cursor;
        Size dockSize = isVertical ? new Size(crossSpan, totalMainSpan) : new Size(totalMainSpan, crossSpan);
        return new DockLayout(dockSize, isVertical, slots, dividers, windowSlots, separator);
    }

    public DockHitResult HitTest(Point point)
    {
        if (point.X < 0 || point.Y < 0 || point.X >= DockSize.Width || point.Y >= DockSize.Height)
        {
            return new DockHitResult(DockHitZone.None, -1, null);
        }

        foreach (DockSlotLayout slot in Slots)
        {
            if (slot.SlotRect.Contains(point))
            {
                if (slot.IconRect.Contains(point))
                {
                    return new DockHitResult(DockHitZone.Icon, slot.Index, slot.Item);
                }

                return new DockHitResult(DockHitZone.ContainerBorder, slot.Index, slot.Item);
            }
        }

        foreach (DockWindowSlot slot in WindowSlots)
        {
            if (slot.SlotRect.Contains(point))
            {
                return new DockHitResult(DockHitZone.Window, slot.Index, null, slot.Window);
            }
        }

        return new DockHitResult(DockHitZone.DockSurface, -1, null);
    }

    // Returns 0..Slots.Count: the visible position a dragged item would be inserted at.
    public int CalculateInsertIndex(Point clientPoint)
    {
        int position = IsVertical ? clientPoint.Y : clientPoint.X;
        foreach (DockSlotLayout slot in Slots)
        {
            int middle = IsVertical
                ? slot.SlotRect.Top + slot.SlotRect.Height / 2
                : slot.SlotRect.Left + slot.SlotRect.Width / 2;

            if (position < middle)
            {
                return slot.Index;
            }
        }

        return Slots.Count;
    }

    public bool IsStillHovering(int slotIndex, Point clientPoint)
    {
        return slotIndex >= 0 && HitTest(clientPoint).SlotIndex == slotIndex;
    }

    // Maps a visible insert position to the full item list, which may hold a hidden Config button.
    public int ToItemIndex(IList<DockItemConfig> items, int insertIndex)
    {
        int index = insertIndex < Slots.Count ? items.IndexOf(Slots[Math.Max(0, insertIndex)].Item) : -1;
        return index >= 0 ? index : items.Count;
    }

    public static bool MoveToInsertIndex(List<DockItemConfig> items, DockItemConfig item, int itemInsertIndex)
    {
        int source = items.IndexOf(item);
        if (source < 0)
        {
            return false;
        }

        // Removing the source first shifts every later position down by one.
        int target = Math.Clamp(itemInsertIndex > source ? itemInsertIndex - 1 : itemInsertIndex, 0, items.Count - 1);
        if (target == source)
        {
            return false;
        }

        items.RemoveAt(source);
        items.Insert(target, item);
        return true;
    }

    public bool IsOutsideBy(Point clientPoint, int distance)
    {
        int dx = Math.Max(Math.Max(-clientPoint.X, clientPoint.X - (DockSize.Width - 1)), 0);
        int dy = Math.Max(Math.Max(-clientPoint.Y, clientPoint.Y - (DockSize.Height - 1)), 0);
        return (dx * dx) + (dy * dy) > distance * distance;
    }

    public static bool CanReorder(DockItemConfig item, bool lockItems)
    {
        return !lockItems && item.Kind != DockItemKind.ConfigButton;
    }

    // The longest a dock can be on its monitor without running off it.
    public static int GetMaxMainSpan(DockInstanceConfig config)
    {
        Rectangle area = FindScreen(config).WorkingArea;
        int length = config.Edge is DockEdge.Left or DockEdge.Right ? area.Height : area.Width;
        return length - (2 * Math.Abs(config.CenterOffset));
    }

    private static Screen FindScreen(DockInstanceConfig config)
    {
        return Screen.AllScreens.FirstOrDefault(s =>
            !string.IsNullOrWhiteSpace(config.MonitorDeviceName) &&
            s.DeviceName.Equals(config.MonitorDeviceName, StringComparison.OrdinalIgnoreCase))
            ?? Screen.PrimaryScreen
            ?? Screen.AllScreens[0];
    }

    public const int MinEdgeOffset = 1;
    public const int MaxEdgeOffset = 35;

    // The lowest setting sits flush on the edge; above it the value is the gap in pixels.
    public static int GetEdgeGap(int edgeOffset)
    {
        int clamped = Math.Clamp(edgeOffset, MinEdgeOffset, MaxEdgeOffset);
        return clamped == MinEdgeOffset ? 0 : clamped;
    }

    public Point CalculateScreenLocation(DockInstanceConfig config)
    {
        Rectangle bounds = FindScreen(config).WorkingArea;
        int gap = GetEdgeGap(config.EdgeOffset);
        int x;
        int y;

        switch (config.Edge)
        {
            case DockEdge.Left:
                x = bounds.Left + gap;
                y = bounds.Top + (bounds.Height - DockSize.Height) / 2 + config.CenterOffset;
                break;

            case DockEdge.Right:
                x = bounds.Right - DockSize.Width - gap;
                y = bounds.Top + (bounds.Height - DockSize.Height) / 2 + config.CenterOffset;
                break;

            case DockEdge.Top:
                x = bounds.Left + (bounds.Width - DockSize.Width) / 2 + config.CenterOffset;
                y = bounds.Top + gap;
                break;

            case DockEdge.Bottom:
            default:
                x = bounds.Left + (bounds.Width - DockSize.Width) / 2 + config.CenterOffset;
                y = bounds.Bottom - DockSize.Height - gap;
                break;
        }

        return new Point(x, y);
    }
}
