using System.Threading;
using System.Threading.Tasks;

namespace SkyCD.SDK.Services;

/// <summary>Opens configuration pages contributed by the plugin that receives this service.</summary>
public interface IUserConfigurationService
{
    /// <summary>
    /// Opens Options at the supplied
    /// <see cref="Capabilities.Configuration.PluginConfigurationDescriptor.ConfigurationId"/>
    /// and completes when the dialog closes. An unavailable page or host UI completes without opening a dialog.
    /// </summary>
    /// <param name="pageId">The ID of a page contributed by the calling plugin.</param>
    /// <param name="cancellationToken">Cancels the request before the host starts opening the dialog.</param>
    Task OpenPageAsync(string pageId, CancellationToken cancellationToken = default);
}
