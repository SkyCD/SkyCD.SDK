using System.Threading;
using System.Threading.Tasks;

namespace SkyCD.SDK.Capabilities.Configuration;

/// <summary>A configuration page contributed by a plugin and available through the host UI service.</summary>
public interface IPluginConfigurationPage
{
    /// <summary>Gets the page title shown in Options.</summary>
    string Title { get; }

    /// <summary>Gets the optional parent group in Options.</summary>
    string? Group => null;

    /// <summary>Gets the relative order among plugin pages.</summary>
    int Order => 0;

    /// <summary>Creates an isolated page instance for an Options session.</summary>
    Task<IPluginConfigurationPageInstance> CreatePageAsync(CancellationToken cancellationToken = default);

    /// <summary>Opens the page in Options and completes when the dialog closes. An unavailable page or host UI completes without opening a dialog.</summary>
    Task OpenAsync(CancellationToken cancellationToken = default);
}
