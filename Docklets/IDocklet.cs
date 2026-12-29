using NitroDock.Models;
using SkiaSharp;

namespace NitroDock.Docklets;

/// <summary>
/// A live dock slot. Implementations in Docklets\*.dll need a public parameterless constructor.
/// </summary>
public interface IDocklet
{
    string TypeId { get; }

    string DisplayName { get; }

    int UpdateIntervalMs { get; }

    void Render(SKCanvas canvas, SKRect bounds, DockItemConfig item);

    string GetTooltip(DockItemConfig item);

    void OnClick(DockItemConfig item, Form owner);
}
