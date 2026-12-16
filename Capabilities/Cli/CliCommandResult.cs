using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace SkyCD.SDK.Capabilities.Cli;

/// <summary>The result of executing an automation command.</summary>
/// <param name="Success">Whether execution succeeded.</param>
/// <param name="ExitCode">The CLI exit code.</param>
/// <param name="Data">The structured command output.</param>
/// <param name="Error">The command diagnostic output.</param>
public sealed record CliCommandResult(bool Success, int ExitCode, JsonObject? Data, string? Error)
{
    /// <summary>An optional diagnostic suitable for display to a remote caller.</summary>
    [JsonIgnore]
    public string? ClientError { get; init; }
}
