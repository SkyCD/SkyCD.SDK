namespace SkyCD.SDK.Capabilities.Sources;

/// <summary>A plugin-defined model of the configuration persisted on a live source folder.</summary>
public interface ILiveSourceConfigurationModel
{
    /// <summary>Whether the live source is enabled for this folder.</summary>
    bool IsEnabled { get; }
}
