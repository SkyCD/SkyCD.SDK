using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

using SkyCD.SDK.Capabilities.Cli;
using SkyCD.SDK.Capabilities.Cli.Exceptions;

namespace SkyCD.SDK.Services;

/// <summary>Provides programmatic access to commands the host makes available for automation.</summary>
public interface ICliCommandService
{
    /// <summary>Lists built-in and registered plugin commands that implement <see cref="ISupportsJsonOutput"/>, with their argument schemas.</summary>
    IReadOnlyList<CliCommandDescriptor> AvailableCommands { get; }

    /// <summary>Executes an available command with named arguments or an args array.</summary>
    /// <returns>The command's JSON output, or null when it emits no value.</returns>
    /// <exception cref="CliCommandExecutionException">
    /// The command is unavailable, fails, or emits invalid JSON. On failure, any valid JSON output is available
    /// through <see cref="CliCommandExecutionException.JsonOutput"/>.
    /// </exception>
    Task<JsonNode?> ExecuteAsync(string commandPath,
        IReadOnlyDictionary<string, JsonNode?>? arguments = null, CancellationToken cancellationToken = default);
}
