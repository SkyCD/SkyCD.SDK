using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities;

namespace SkyCD.SDK.Capabilities.ContentFiltering;

/// <summary>
/// File exclusion evaluated while files are added or scanned. A capability is
/// consulted only while <see cref="IsConfigured"/> is true. The host treats filter failures
/// as an abstention and continues evaluating any remaining filters.
/// </summary>
public interface IContentFilterCapability : IPluginCapability
{
    /// <summary>Whether the filter is ready to evaluate files. Always-on filters can use the default.</summary>
    bool IsConfigured => true;

    /// <summary>Returns true to exclude the file, or false to let it proceed.</summary>
    Task<bool> ShouldExcludeAsync(
        ContentFilterQuery query,
        CancellationToken cancellationToken = default);
}
