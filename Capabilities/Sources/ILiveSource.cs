using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Catalog;

namespace SkyCD.SDK.Capabilities.Sources;

/// <summary>Runs a live source for catalog folders assigned to one of its supported source types.</summary>
public interface ILiveSource : IPluginCapability
{
    /// <summary>Gets the stable source type IDs this plugin handles.</summary>
    IReadOnlyCollection<string> SupportedFolderTypes { get; }

    /// <summary>Starts work for the assigned folder using its host-issued write token.</summary>
    Task RegisterAsync(CatalogRecord folder, ICatalogMediaToken token, CancellationToken cancellationToken);

    /// <summary>Stops work for a folder whose write token has already been revoked.</summary>
    Task UnregisterAsync(ICatalogMediaToken token, CancellationToken cancellationToken);
}
