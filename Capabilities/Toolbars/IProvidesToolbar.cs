using System.Collections.Generic;

namespace SkyCD.SDK.Capabilities.Toolbars;

/// <summary>Contributes switchable toolbars with independently executable buttons.</summary>
public interface IProvidesToolbar : IPluginCapability
{
    /// <summary>Gets the toolbars this plugin contributes.</summary>
    IReadOnlyList<IToolbar> Toolbars { get; }
}
