using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Configuration;

namespace SkyCD.SDK.Capabilities.Sources;

/// <summary>Optional source factory capability providing plugin-owned setup UI.</summary>
public interface ISourceFactorySetupCapability : ISourceFactoryPluginCapability
{
    /// <summary>Creates a plugin-owned embeddable page whose acceptance yields nonsecret settings and whose disposal cancels previews and releases resources.</summary>
    Task<PluginConfigurationPage> CreateSetupPageAsync(SourceSetupContext context,
        CancellationToken cancellationToken = default);
}
