using System.Collections.Generic;

namespace SkyCD.SDK.Capabilities.Configuration;

/// <summary>Capability contract for plugins that contribute configuration pages to Options.</summary>
public interface IPluginConfigurationCapability : IPluginCapability
{
    /// <summary>Gets the configuration pages keyed by their stable IDs within the owning plugin.</summary>
    /// <remarks>Each page independently determines how it loads, validates and persists its configuration.</remarks>
    IReadOnlyDictionary<string, IPluginConfigurationPage> ConfigurationPages { get; }
}
