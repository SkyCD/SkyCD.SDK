using SkyCD.SDK.Sources.Live;
using SkyCD.SDK.UI.Configuration;

namespace SkyCD.SDK.Sources.Live.Configuration;

/// <summary>An editable live-source configuration area whose accepted settings are persisted by the host.</summary>
public interface ILiveSourceConfigurationArea : IConfigurationArea
{
    /// <summary>Gets a snapshot of the validated configuration matching the source's <see cref="ILiveSourceCapability.ConfigurationModelType"/>.</summary>
    /// <remarks>The host reads this after successful validation and persists the model on the folder.
    /// Reading this property must neither modify the catalog nor mutate the initial configuration supplied by the host.</remarks>
    ILiveSourceConfigurationModel Configuration { get; }
}
