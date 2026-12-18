namespace SkyCD.SDK.Capabilities.Sources;

/// <summary>Reads the enabled state of an Internet source configuration model.</summary>
public static class LiveSourceRefreshSettings
{
    /// <summary>Returns true if the source's configuration enables refresh.</summary>
    public static bool IsEnabled(ILiveSourceConfigurationModel? configuration) => configuration?.IsEnabled == true;
}
