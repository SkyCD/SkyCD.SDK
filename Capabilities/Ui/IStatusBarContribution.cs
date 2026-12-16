namespace SkyCD.SDK.Capabilities.Ui;

/// <summary>Contributes content to the desktop application's status bar.</summary>
public interface IStatusBarContribution : IPluginCapability
{
    /// <summary>
    /// Creates a fresh, compact desktop control, or returns null to omit the contribution.
    /// The desktop host calls this on its UI thread when it refreshes the active plugin set.
    /// A contribution can update its own content while attached and must release subscriptions on detach.
    /// </summary>
    object? CreateStatusBarContent();
}
