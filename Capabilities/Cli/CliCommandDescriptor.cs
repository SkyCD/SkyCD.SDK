using System.Text.Json.Nodes;

namespace SkyCD.SDK.Capabilities.Cli;

/// <summary>Describes a command exposed for automation.</summary>
/// <param name="CommandPath">The space-separated command path.</param>
/// <param name="InputSchema">The JSON schema for named arguments.</param>
/// <param name="OutputSchema">The JSON schema for the command's output.</param>
public sealed record CliCommandDescriptor(string CommandPath, JsonObject InputSchema, JsonObject OutputSchema)
{
    /// <summary>A human-readable description of the command.</summary>
    public string? Description { get; init; }
}
