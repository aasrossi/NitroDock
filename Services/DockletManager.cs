using System.Reflection;
using System.Runtime.Loader;
using NitroDock.Docklets;
using NitroDock.Models;
using SkiaSharp;

namespace NitroDock.Services;

public sealed record DockletInfo(IDocklet Docklet, string TypeId, string DisplayName, int UpdateIntervalMs);

/// <summary>
/// Holds the built-in and DLL docklets. Calls into a docklet are guarded so it cannot take the dock down.
/// </summary>
public sealed class DockletManager
{
    // Lets a 1000 ms docklet refresh on a timer tick that arrives slightly early.
    private const int TickSlackMs = 100;

    private readonly List<DockletInfo> _available = [];
    private readonly List<string> _failedFiles = [];

    public DockletManager()
    {
        Register(new ClockDocklet());
        Register(new RamDocklet());
    }

    public IReadOnlyList<DockletInfo> Available => _available;

    public IReadOnlyList<string> FailedFiles => _failedFiles;

    public DockletInfo? Find(string? typeId) =>
        _available.Find(info => info.TypeId.Equals(typeId, StringComparison.OrdinalIgnoreCase));

    // The first docklet to claim a TypeId keeps it, so a DLL cannot replace the built-in clock.
    public void Register(IDocklet docklet)
    {
        string typeId = docklet.TypeId;
        if (string.IsNullOrWhiteSpace(typeId) || Find(typeId) != null)
        {
            return;
        }

        string name = docklet.DisplayName;
        _available.Add(new DockletInfo(
            docklet, typeId, string.IsNullOrWhiteSpace(name) ? typeId : name, docklet.UpdateIntervalMs));
    }

    public void LoadFromDirectory(string directory)
    {
        string[] files;
        try
        {
            if (!Directory.Exists(directory))
            {
                return;
            }

            files = Directory.GetFiles(directory, "*.dll");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return;
        }

        Array.Sort(files, StringComparer.OrdinalIgnoreCase);
        foreach (string file in files)
        {
            bool loaded;
            try
            {
                loaded = RegisterFrom(AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.GetFullPath(file)));
            }
            catch (Exception)
            {
                loaded = false;
            }

            if (!loaded)
            {
                _failedFiles.Add(Path.GetFileName(file));
            }
        }
    }

    // Returns false when any type in the assembly could not be loaded or created.
    public bool RegisterFrom(Assembly assembly)
    {
        bool complete = true;
        Type[] types;
        try
        {
            types = assembly.GetTypes();
        }
        catch (ReflectionTypeLoadException ex)
        {
            types = ex.Types.OfType<Type>().ToArray();
            complete = false;
        }

        foreach (Type type in types)
        {
            try
            {
                if (type.IsVisible && !type.IsAbstract && !type.ContainsGenericParameters &&
                    typeof(IDocklet).IsAssignableFrom(type) && type.GetConstructor(Type.EmptyTypes) != null)
                {
                    Register((IDocklet)Activator.CreateInstance(type)!);
                }
            }
            catch (Exception)
            {
                complete = false;
            }
        }

        return complete;
    }

    public bool TryRender(SKCanvas canvas, SKRect bounds, DockItemConfig item)
    {
        DockletInfo? info = Find(item.TargetPath);
        if (info == null)
        {
            return false;
        }

        int saved = canvas.Save();
        try
        {
            info.Docklet.Render(canvas, bounds, item);
            return true;
        }
        catch (Exception)
        {
            return false;
        }
        finally
        {
            canvas.RestoreToCount(saved);
        }
    }

    public string GetTooltip(DockItemConfig item)
    {
        DockletInfo? info = Find(item.TargetPath);
        if (info == null)
        {
            return $"{item.Label} (not available)";
        }

        try
        {
            string tooltip = info.Docklet.GetTooltip(item);
            return string.IsNullOrEmpty(tooltip) ? item.Label : tooltip;
        }
        catch (Exception)
        {
            return item.Label;
        }
    }

    // Returns false when the docklet threw.
    public bool Click(DockItemConfig item, Form owner)
    {
        try
        {
            Find(item.TargetPath)?.Docklet.OnClick(item, owner);
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    // Shortest interval among the docklets on a dock, or null when none of them updates.
    public int? GetRefreshIntervalMs(IEnumerable<DockItemConfig> items)
    {
        int? shortest = null;
        foreach (DockItemConfig item in items)
        {
            if (item.Kind == DockItemKind.Docklet &&
                Find(item.TargetPath) is { UpdateIntervalMs: > 0 } info &&
                (shortest == null || info.UpdateIntervalMs < shortest))
            {
                shortest = info.UpdateIntervalMs;
            }
        }

        return shortest;
    }

    public static bool IsRefreshDue(long nowMs, long lastMs, int intervalMs) =>
        nowMs - lastMs >= intervalMs - TickSlackMs;
}
