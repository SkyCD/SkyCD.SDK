using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SkyCD.SDK.Capabilities.Mcp;

/// <summary>Runs a local Model Context Protocol server for SkyCD tools.</summary>
public interface IMcpServerCapability : IPluginCapability
{
    /// <summary>The active MCP endpoint, or null when the listener is stopped.</summary>
    string? BaseUrl { get; }

    /// <summary>Starts or updates the server. A null exposure selection exposes every available tool.</summary>
    Task ApplyConfigurationAsync(int port, IReadOnlyCollection<string>? exposedTools, IMcpToolProvider tools,
        CancellationToken cancellationToken = default);

    /// <summary>Stops the listener and releases its resources.</summary>
    Task StopAsync(CancellationToken cancellationToken = default);
}
