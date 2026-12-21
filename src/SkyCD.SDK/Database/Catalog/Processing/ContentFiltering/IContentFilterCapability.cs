using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Plugins;

namespace SkyCD.SDK.Database.Catalog.Processing.ContentFiltering;

/// <summary>
/// File exclusion evaluated while files are added or scanned. The host consults enabled
/// filters until one excludes the file, and continues past filters that fail.
/// </summary>
public interface IContentFilterCapability : IPluginCapability
{
    /// <summary>Returns true to exclude the file, or false to let it proceed.</summary>
    /// <param name="fileName">File name as it appears in the source.</param>
    /// <param name="fullPath">Readable local path when available, otherwise null.</param>
    /// <param name="size">File size in bytes.</param>
    /// <param name="mimeType">MIME type, or application/octet-stream when unknown.</param>
    /// <param name="cancellationToken">Token for canceling the operation.</param>
    Task<bool> ShouldExcludeAsync(
        string fileName,
        string? fullPath,
        long size,
        string mimeType,
        CancellationToken cancellationToken = default);
}
