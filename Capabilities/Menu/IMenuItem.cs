using System.Threading;
using System.Threading.Tasks;

namespace SkyCD.SDK.Capabilities.Menu;

/// <summary>Describes a plugin-provided menu command, its availability, and execution.</summary>
public interface IMenuItem
{
    /// <summary>Gets the stable command identifier.</summary>
    string CommandId { get; }

    /// <summary>Gets the localized menu title.</summary>
    string Title { get; }

    /// <summary>Gets the host menu or context-menu submenu. An empty value places a context-menu item directly.</summary>
    string Location => "";

    /// <summary>Gets the display order within the location.</summary>
    int Order => 0;

    /// <summary>Gets an optional localized status-bar description.</summary>
    string? Description => null;

    /// <summary>Gets whether the command requires exactly one selected local file.</summary>
    bool RequiresLocalFile => false;

    /// <summary>Gets whether the command requires a writable catalog file format.</summary>
    bool RequiresWritableFormat => false;

    /// <summary>
    /// Checks availability when the selection changes, when the menu opens, or before execution.
    /// Implementations must be fast and free of side effects.
    /// </summary>
    bool CanExecute(MenuCommandAvailabilityContext context) => true;

    /// <summary>Executes this menu item with the current catalog and selection.</summary>
    Task Execute(MenuCommandContext context, CancellationToken cancellationToken = default);
}
