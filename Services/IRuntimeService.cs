using System;
using System.Threading;
using System.Threading.Tasks;

namespace SkyCD.SDK.Services;

/// <summary>Resolves external runtimes for plugin subprocesses.</summary>
public interface IRuntimeService
{
    /// <summary>
    /// Finds a compatible runtime or provisions one in SkyCD's per-user storage.
    /// </summary>
    /// <param name="kind">The runtime and its companion package manager.</param>
    /// <param name="minimumVersion">Inclusive lower bound, or null.</param>
    /// <param name="maximumVersionExclusive">Exclusive upper bound, or null.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The resolved installation.</returns>
    Task<RuntimeInstallation> ResolveAsync(
        RuntimeKind kind,
        Version? minimumVersion = null,
        Version? maximumVersionExclusive = null,
        CancellationToken cancellationToken = default);
}
