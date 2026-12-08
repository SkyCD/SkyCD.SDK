using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities;

namespace SkyCD.SDK.Capabilities.ContentFiltering;

/// <summary>
/// File exclusion evaluated while files are added or scanned. The host consults enabled
/// filters until one excludes the file, and continues past filters that fail.
/// </summary>
public interface IContentFilterCapability : IPluginCapability
{
    /// <summary>Returns true to exclude the file, or false to let it proceed.</summary>
    Task<bool> ShouldExcludeAsync(
        ContentFilterQuery query,
        CancellationToken cancellationToken = default);
}
