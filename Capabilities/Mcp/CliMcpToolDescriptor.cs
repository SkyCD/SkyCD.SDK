using System.Text.Json.Nodes;

namespace SkyCD.SDK.Capabilities.Mcp;

/// <summary>A command exposed as a tool, including its endpoint and argument schema.</summary>
public sealed record CliMcpToolDescriptor(
    string Name,
    string Url,
    string CommandPath,
    JsonObject InputSchema,
    JsonObject OutputSchema)
{
    /// <summary>A human-readable description of the command.</summary>
    public string? Description { get; init; }
}
