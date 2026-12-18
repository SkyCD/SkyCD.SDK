using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Models;

namespace SkyCD.SDK.Capabilities.Configuration;

/// <summary>
/// Capability contract for plugins that expose one or more configuration pages to the host's Options dialog.
/// </summary>
/// <typeparam name="TSettings">The typed settings model persisted for this plugin.</typeparam>
public interface IPluginConfigurationCapability<TSettings> : IPluginCapability
    where TSettings : class, IModel, new()
{
    /// <summary>
    /// Gets the descriptors of the contributed configuration pages in sidebar order.
    /// </summary>
    IReadOnlyList<PluginConfigurationDescriptor> Configurations { get; }

    /// <summary>
    /// Creates an isolated draft of the requested page. Must not open a window, save settings or change
    /// consumers; any plugin-side work belongs to the page's accept callback.
    /// </summary>
    Task<PluginConfigurationPage<TSettings>> CreatePageAsync(
        PluginConfigurationRequest<TSettings> request,
        CancellationToken cancellationToken = default);
}
