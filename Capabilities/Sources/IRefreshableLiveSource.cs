using System;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Catalog;

namespace SkyCD.SDK.Capabilities.Sources;

/// <summary>Handles an explicit Refresh command while a folder from this source is being viewed.</summary>
public interface IRefreshableLiveSource : ILiveSource
{
    /// <summary>Refreshes the registered source folder and optionally reports progress from 0 to 100.</summary>
    Task RefreshAsync(string folderId, ICatalogMediaToken token, IProgress<int>? progress,
        CancellationToken cancellationToken);
}
