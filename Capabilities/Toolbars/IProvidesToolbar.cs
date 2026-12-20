using System.Collections.Generic;

namespace SkyCD.SDK.Capabilities.Toolbars;

/// <summary>Contributes switchable toolbars that reference the plugin's context-menu commands.</summary>
public interface IProvidesToolbar : IPluginCapability
{
    /// <summary>Gets the toolbars this plugin contributes.</summary>
    IReadOnlyList<ToolbarContribution> Toolbars { get; }
}
