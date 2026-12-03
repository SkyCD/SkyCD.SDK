using System.Collections.Generic;

namespace SkyCD.SDK.Capabilities.Sources.RemoteCatalog;

/// <summary>Capability a plugin implements to contribute one or more remote catalog protocols.</summary>
public interface IRemoteCatalogConnectorProvider : IPluginCapability
{
    /// <summary>The connectors this plugin contributes; each serves one URI scheme.</summary>
    IReadOnlyList<IRemoteCatalogConnector> Connectors { get; }
}
