using System.Collections.Generic;
using SkyCD.SDK.Plugins;

namespace SkyCD.SDK.UI.Configuration;

/// <summary>Capability contract for plugins that contribute configuration pages to Options.</summary>
public interface IPluginConfigurationCapability : IPluginCapability
{
    /// <summary>Gets the configuration pages keyed by their stable IDs within the owning plugin.</summary>
    /// <remarks>Each page independently determines how it loads, validates and persists its configuration.</remarks>
    IReadOnlyDictionary<string, IPluginConfigurationPage> ConfigurationPages { get; }
}
