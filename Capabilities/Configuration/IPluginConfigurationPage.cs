using System.Threading;
using System.Threading.Tasks;

namespace SkyCD.SDK.Capabilities.Configuration;

/// <summary>A host-bound configuration page available to any plugin.</summary>
public interface IPluginConfigurationPage
{
    /// <summary>Gets the page title shown in Options.</summary>
    string Title { get; }

    /// <summary>Gets the optional parent group in Options.</summary>
    string? Group { get; }

    /// <summary>Gets the relative order among plugin pages.</summary>
    int Order { get; }

    /// <summary>Creates an isolated draft using the owning plugin's current settings.</summary>
    Task<PluginConfigurationPage> CreatePageAsync(CancellationToken cancellationToken = default);

    /// <summary>Opens the page in Options and completes when the dialog closes. An unavailable page or host UI completes without opening a dialog.</summary>
    Task OpenAsync(CancellationToken cancellationToken = default);
}
