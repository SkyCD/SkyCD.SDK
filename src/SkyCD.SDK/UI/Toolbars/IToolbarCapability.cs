using System.Collections.Generic;
using SkyCD.SDK.Plugins;

namespace SkyCD.SDK.UI.Toolbars;

/// <summary>Contributes switchable toolbars with independently executable buttons.</summary>
public interface IToolbarCapability : IPluginCapability
{
    /// <summary>Gets the toolbars this plugin contributes.</summary>
    IReadOnlyList<IToolbar> Toolbars { get; }
}
