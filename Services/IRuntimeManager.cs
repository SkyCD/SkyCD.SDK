using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SkyCD.SDK.Services;

/// <summary>Resolves external runtimes for plugin subprocesses.</summary>
public interface IRuntimeManager
{
    /// <summary>
    /// Resolves the selected runtime or provisions the latest compatible stable release in SkyCD's per-user storage.
    /// </summary>
    /// <param name="kind">The runtime to resolve.</param>
    /// <param name="minimumVersion">Optional inclusive minimum version.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The absolute executable path, or null if the selected runtime is below the minimum version.</returns>
    Task<string?> ResolveRuntimePathAsync(RuntimeKind kind, Version? minimumVersion = null, CancellationToken cancellationToken = default);

    /// <summary>Gets the package manager executable for a path returned by <see cref="ResolveRuntimePathAsync"/>.</summary>
    /// <returns>The absolute executable path, or null if the package manager is unavailable.</returns>
    Task<string?> ResolveManagerPathAsync(RuntimeKind kind, string runtimePath, CancellationToken cancellationToken = default);

    /// <summary>Gets the arguments to place before the plugin's package manager arguments.</summary>
    /// <returns>The prefix arguments, or null if the package manager is unavailable.</returns>
    Task<IReadOnlyList<string>?> ResolveManagerArgsAsync(RuntimeKind kind, string runtimePath, CancellationToken cancellationToken = default);
}
