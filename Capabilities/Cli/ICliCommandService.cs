using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace SkyCD.SDK.Capabilities.Cli;

/// <summary>Provides programmatic access to commands the host makes available for automation.</summary>
public interface ICliCommandService
{
    /// <summary>Lists available built-in and plugin commands and their argument schemas.</summary>
    Task<IReadOnlyList<CliCommandDescriptor>> ListCommandsAsync(CancellationToken cancellationToken = default);

    /// <summary>Executes an available command with named arguments or an args array.</summary>
    Task<CliCommandResult> ExecuteAsync(string commandPath,
        IReadOnlyDictionary<string, JsonNode?>? arguments = null, CancellationToken cancellationToken = default);
}
