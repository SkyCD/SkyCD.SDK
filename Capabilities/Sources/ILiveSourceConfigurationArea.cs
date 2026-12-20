using SkyCD.SDK.Capabilities.Configuration;

namespace SkyCD.SDK.Capabilities.Sources;

/// <summary>An editable live-source configuration area whose accepted settings are persisted by the host.</summary>
public interface ILiveSourceConfigurationArea : IConfigurationArea
{
    /// <summary>Gets a snapshot of the validated configuration matching the source's <see cref="ILiveSource.ConfigurationModelType"/>.</summary>
    /// <remarks>The host calls this after successful validation and persists the returned model on the folder.
    /// This operation must neither modify the catalog nor mutate the initial configuration supplied by the host.</remarks>
    ILiveSourceConfigurationModel GetConfiguration();
}
