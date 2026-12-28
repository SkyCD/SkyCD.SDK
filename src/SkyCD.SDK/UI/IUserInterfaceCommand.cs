using SkyCD.SDK.UI.Menu;
using SkyCD.SDK.UI.Toolbars;

namespace SkyCD.SDK.UI;

/// <summary>A command that can be contributed to a menu, a toolbar, or both.</summary>
/// <remarks>
/// Implement the inherited metadata, artwork, and callbacks once to share them across both placements.
/// Use <see cref="ShowIconInMenu"/> to control menu artwork visibility.
/// Toolbar placements require a nonempty icon.
/// </remarks>
public interface IUserInterfaceCommand : IPositionedMenuItem, IToolbarButton
{
    /// <summary>Gets whether the shared icon should also appear in the menu.</summary>
    bool ShowIconInMenu => false;
}
