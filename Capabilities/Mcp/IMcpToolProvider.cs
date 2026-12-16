using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace SkyCD.SDK.Capabilities.Mcp;

/// <summary>Exposes host tool discovery and invocation to an MCP server capability.</summary>
public interface IMcpToolProvider
{
    /// <summary>Lists all available tools before applying the server's exposure selection.</summary>
    Task<IReadOnlyList<CliMcpToolDescriptor>> ListToolsAsync(CancellationToken cancellationToken = default);

    /// <summary>Invokes a tool with the supplied JSON arguments.</summary>
    Task<CliMcpToolExecutionResult> InvokeToolAsync(string toolName,
        IReadOnlyDictionary<string, JsonNode?>? input = null, CancellationToken cancellationToken = default);
}
