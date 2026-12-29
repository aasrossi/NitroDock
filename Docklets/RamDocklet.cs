using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using NitroDock.Models;
using SkiaSharp;

namespace NitroDock.Docklets;

public readonly record struct MemoryStats(ulong TotalBytes, ulong AvailableBytes, int Percent)
{
    public ulong UsedBytes => TotalBytes > AvailableBytes ? TotalBytes - AvailableBytes : 0;
}

public readonly record struct ProcessMemory(string Name, long WorkingSetBytes);

public sealed class RamDocklet : IDocklet
{
    public const string RamTypeId = "builtin.ram";

    private const int TopProcessCount = 3;
    private const ulong BytesPerMb = 1024 * 1024;
    private const double BytesPerGb = 1024d * 1024d * 1024d;
    private const uint ProcessSetQuota = 0x0100;
    private const uint ProcessQueryLimitedInformation = 0x1000;

    private static readonly TimeSpan BadgeDuration = TimeSpan.FromSeconds(3);
    private static readonly TimeSpan TopCacheDuration = TimeSpan.FromSeconds(2);
    private static readonly SKColor DialColor = new(18, 22, 32, 225);
    private static readonly SKColor TrackColor = new(255, 255, 255, 40);
    private static readonly SKColor LabelColor = new(255, 255, 255, 170);
    private static readonly SKColor BadgeColor = new(76, 217, 100);
    private static readonly SKColor LowColor = new(0, 229, 255);
    private static readonly SKColor MediumColor = new(255, 179, 0);
    private static readonly SKColor HighColor = new(255, 72, 72);
    private static readonly SKTypeface GaugeTypeface =
        SKTypeface.FromFamilyName("Segoe UI", SKFontStyle.Bold);

    private readonly TimeProvider _time;
    private IReadOnlyList<ProcessMemory> _top = [];
    private long? _topReadAt;
    private long? _trimmedAt;
    private long _freedMb;

    public RamDocklet()
        : this(TimeProvider.System)
    {
    }

    public RamDocklet(TimeProvider time)
    {
        _time = time;
    }

    public string TypeId => RamTypeId;

    public string DisplayName => "RAM Monitor";

    public int UpdateIntervalMs => 1000;

    // Non-null for a few seconds after a trim.
    public string? StatusBadge =>
        _trimmedAt is long at && _time.GetElapsedTime(at) < BadgeDuration
            ? string.Create(CultureInfo.InvariantCulture, $"-{_freedMb}MB")
            : null;

    public static bool TryReadMemory(out MemoryStats stats)
    {
        var status = new MemoryStatusEx { Length = (uint)Marshal.SizeOf<MemoryStatusEx>() };
        if (!GlobalMemoryStatusEx(ref status))
        {
            stats = default;
            return false;
        }

        stats = new MemoryStats(status.TotalPhys, status.AvailPhys, (int)Math.Min(status.MemoryLoad, 100u));
        return true;
    }

    public static SKColor ArcColor(int percent)
    {
        if (percent > 85)
        {
            return HighColor;
        }

        return percent >= 70 ? MediumColor : LowColor;
    }

    public static void RenderGauge(SKCanvas canvas, SKRect bounds, int percent, string? statusBadge)
    {
        float radius = (Math.Min(bounds.Width, bounds.Height) / 2f) - 1f;
        if (radius <= 0f)
        {
            return;
        }

        percent = Math.Clamp(percent, 0, 100);
        float x = bounds.MidX;
        float y = bounds.MidY;

        using var paint = new SKPaint { IsAntialias = true, Color = DialColor };
        canvas.DrawCircle(x, y, radius, paint);

        float stroke = radius * 0.15f;
        float arcRadius = radius - (stroke / 2f) - (radius * 0.05f);
        paint.Style = SKPaintStyle.Stroke;
        paint.StrokeWidth = stroke;
        paint.Color = TrackColor;
        canvas.DrawCircle(x, y, arcRadius, paint);

        if (percent > 0)
        {
            paint.StrokeCap = SKStrokeCap.Round;
            paint.Color = ArcColor(percent);
            var oval = new SKRect(x - arcRadius, y - arcRadius, x + arcRadius, y + arcRadius);
            canvas.DrawArc(oval, -90f, percent * 3.6f, false, paint);
        }

        paint.Style = SKPaintStyle.Fill;
        paint.Color = SKColors.White;
        using var font = new SKFont(GaugeTypeface) { Subpixel = true };
        string value = string.Create(CultureInfo.InvariantCulture, $"{percent}%");
        DrawCenteredText(canvas, value, x, y - (radius * 0.1f), radius * 1.25f, radius * 0.56f, font, paint);

        paint.Color = statusBadge == null ? LabelColor : BadgeColor;
        DrawCenteredText(
            canvas, statusBadge ?? "RAM", x, y + (radius * 0.35f), radius * 1.15f, radius * 0.32f, font, paint);
    }

    public static string FormatTooltip(MemoryStats stats, IReadOnlyList<ProcessMemory> top)
    {
        CultureInfo culture = CultureInfo.CurrentCulture;
        var text = new StringBuilder();
        text.Append(culture, $"RAM: {stats.UsedBytes / BytesPerGb:0.0} / {stats.TotalBytes / BytesPerGb:0.0} GB ({stats.Percent}%)");
        text.Append(culture, $"\nAvailable: {stats.AvailableBytes / BytesPerGb:0.0} GB");
        foreach (ProcessMemory process in top)
        {
            text.Append(culture, $"\n{process.Name}: {process.WorkingSetBytes / (double)BytesPerMb:0} MB");
        }

        text.Append("\nClick to trim idle RAM");
        return text.ToString();
    }

    // Keeps the trim away from the system processes and from other sign-in sessions.
    public static bool CanTrim(int processId, int sessionId, int ownSessionId) =>
        processId is not (0 or 4) && sessionId == ownSessionId;

    public void Render(SKCanvas canvas, SKRect bounds, DockItemConfig item)
    {
        bool read = TryReadMemory(out MemoryStats stats);
        RenderGauge(canvas, bounds, stats.Percent, read ? StatusBadge : "n/a");
    }

    public string GetTooltip(DockItemConfig item) =>
        TryReadMemory(out MemoryStats stats)
            ? FormatTooltip(stats, ReadTopProcesses())
            : "RAM: not available";

    public void OnClick(DockItemConfig item, Form owner) => TrimIdleRam();

    // Asks Windows to page out idle memory; programs load it back when they need it.
    public long TrimIdleRam()
    {
        if (!TryReadMemory(out MemoryStats before))
        {
            return 0;
        }

        int ownSession;
        using (Process current = Process.GetCurrentProcess())
        {
            ownSession = current.SessionId;
        }

        foreach (Process process in Process.GetProcesses())
        {
            using (process)
            {
                try
                {
                    if (CanTrim(process.Id, process.SessionId, ownSession))
                    {
                        EmptyProcessWorkingSet(process.Id);
                    }
                }
                catch (Exception ex) when (ex is InvalidOperationException or Win32Exception)
                {
                    // The process ended or refused access.
                }
            }
        }

        if (!TryReadMemory(out MemoryStats after))
        {
            after = before;
        }

        return RecordTrim(before.AvailableBytes, after.AvailableBytes);
    }

    // Stores the freed amount for the badge and returns it in MB.
    public long RecordTrim(ulong availableBefore, ulong availableAfter)
    {
        _freedMb = availableAfter > availableBefore ? (long)((availableAfter - availableBefore) / BytesPerMb) : 0;
        _trimmedAt = _time.GetTimestamp();
        _topReadAt = null;
        return _freedMb;
    }

    private IReadOnlyList<ProcessMemory> ReadTopProcesses()
    {
        if (_topReadAt is long at && _time.GetElapsedTime(at) < TopCacheDuration)
        {
            return _top;
        }

        var found = new List<ProcessMemory>();
        foreach (Process process in Process.GetProcesses())
        {
            using (process)
            {
                try
                {
                    found.Add(new ProcessMemory(process.ProcessName, process.WorkingSet64));
                }
                catch (Exception ex) when (ex is InvalidOperationException or Win32Exception)
                {
                    // The process ended or refused access.
                }
            }
        }

        _top = found.OrderByDescending(p => p.WorkingSetBytes).Take(TopProcessCount).ToList();
        _topReadAt = _time.GetTimestamp();
        return _top;
    }

    private static void EmptyProcessWorkingSet(int processId)
    {
        IntPtr handle = OpenProcess(ProcessSetQuota | ProcessQueryLimitedInformation, false, processId);
        if (handle == IntPtr.Zero)
        {
            return;
        }

        try
        {
            EmptyWorkingSet(handle);
        }
        finally
        {
            CloseHandle(handle);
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

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GlobalMemoryStatusEx(ref MemoryStatusEx status);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern IntPtr OpenProcess(
        uint desiredAccess, [MarshalAs(UnmanagedType.Bool)] bool inheritHandle, int processId);

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool CloseHandle(IntPtr handle);

    [DllImport("psapi.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool EmptyWorkingSet(IntPtr process);

    [StructLayout(LayoutKind.Sequential)]
    private struct MemoryStatusEx
    {
        public uint Length;
        public uint MemoryLoad;
        public ulong TotalPhys;
        public ulong AvailPhys;
        public ulong TotalPageFile;
        public ulong AvailPageFile;
        public ulong TotalVirtual;
        public ulong AvailVirtual;
        public ulong AvailExtendedVirtual;
    }
}
