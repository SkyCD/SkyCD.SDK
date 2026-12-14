using System;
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
    Task<string?> ResolvePathAsync(RuntimeKind kind, Version? minimumVersion = null, CancellationToken cancellationToken = default);

    /// <summary>Gets the command for launching the package manager of a previously resolved runtime.</summary>
    /// <param name="kind">The runtime whose package manager is needed.</param>
    /// <param name="runtimePath">The executable path returned by <see cref="ResolvePathAsync"/>.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The executable and prefix arguments, or null if the package manager is unavailable.</returns>
    Task<RuntimeLaunchCommand?> ResolvePackageManagerCommandAsync(RuntimeKind kind, string runtimePath, CancellationToken cancellationToken = default);
}
