namespace SkyCD.SDK.Sources.Live.Configuration;

/// <summary>A plugin-defined model of the configuration persisted on a live source folder.</summary>
/// <remarks>Declare ordinary properties using CLR naming conventions. The host serializes their names to camel-case JSON automatically.</remarks>
public interface ILiveSourceConfigurationModel
{
    /// <summary>Whether the live source is enabled for this folder.</summary>
    bool IsEnabled { get; }
}
