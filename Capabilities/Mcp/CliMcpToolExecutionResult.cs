using System.Text.Json.Nodes;

namespace SkyCD.SDK.Capabilities.Mcp;

/// <summary>The result of invoking a command through the tool provider.</summary>
public sealed record CliMcpToolExecutionResult(
    bool Success,
    int ExitCode,
    JsonObject? Data,
    string? Error)
{
    /// <summary>An error message suitable for an MCP client.</summary>
    [System.Text.Json.Serialization.JsonIgnore]
    public string? ClientError { get; init; }
}
