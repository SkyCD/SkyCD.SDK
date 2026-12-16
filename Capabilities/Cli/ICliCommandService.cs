using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace SkyCD.SDK.Capabilities.Cli;

/// <summary>Provides programmatic access to commands the host makes available for automation.</summary>
public interface ICliCommandService
{
    /// <summary>Lists built-in and registered plugin commands that implement <see cref="ISupportsJsonOutput"/>, with their argument schemas.</summary>
    IReadOnlyList<CliCommandDescriptor> AvailableCommands { get; }

    /// <summary>Executes an available command with named arguments or an args array.</summary>
    Task<CliCommandResult> ExecuteAsync(string commandPath,
        IReadOnlyDictionary<string, JsonNode?>? arguments = null, CancellationToken cancellationToken = default);
}
