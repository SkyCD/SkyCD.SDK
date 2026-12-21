using System.Collections.Generic;
using SkyCD.SDK.Plugins;

namespace SkyCD.SDK.UI.StatusBar;

/// <summary>Contributes icons to the desktop application's status bar.</summary>
public interface IStatusBarContributionCapability : IPluginCapability
{
    /// <summary>The icons owned by this capability, in display order.</summary>
    IReadOnlyList<StatusBarIcon> Icons { get; }
}
