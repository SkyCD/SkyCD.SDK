using System.Collections.Generic;

namespace SkyCD.SDK.Capabilities.Ui;

/// <summary>Contributes icons to the desktop application's status bar.</summary>
public interface IStatusBarContribution : IPluginCapability
{
    /// <summary>The icons owned by this capability, in display order.</summary>
    IReadOnlyList<StatusBarIcon> Icons { get; }
}
