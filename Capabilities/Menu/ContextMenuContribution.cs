using System;

namespace SkyCD.SDK.Capabilities.Menu;

/// <summary>
/// Describes a context-menu contribution shown in the browser list and catalog tree context menus.
/// A null or empty <paramref name="Submenu"/> places the item directly in the context menu; otherwise the
/// item is grouped under a submenu titled with that value. <paramref name="RequiresLocalFile"/> and
/// <paramref name="RequiresWritableFormat"/> carry the same availability meaning as on
/// <see cref="MenuContribution"/>.
/// </summary>
public sealed record ContextMenuContribution(
    string CommandId,
    string Title,
    int Order = 0,
    string? Submenu = null,
    bool RequiresLocalFile = false,
    bool RequiresWritableFormat = false)
{
    /// <summary>Optional localized status-bar description of what this command does.</summary>
    public string? Description { get; init; }

    /// <summary>
    /// Optional synchronous availability check. The host calls it when the context menu opens and before
    /// execution. Keep the check fast and free of side effects.
    /// </summary>
    public Func<MenuCommandAvailabilityContext, bool>? CanExecute { get; init; }
}
