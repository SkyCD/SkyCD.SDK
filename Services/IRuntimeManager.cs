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

    /// <summary>Gets the executable, prefix arguments, and environment for a custom package manager launch.</summary>
    /// <returns>The launch settings, or null if the package manager is unavailable.</returns>
    Task<RuntimeManagerLaunch?> ResolveManagerLaunchAsync(
        RuntimeKind kind, string runtimePath, CancellationToken cancellationToken = default);

    /// <summary>Runs the resolved runtime executable with the host's runtime defaults.</summary>
    /// <param name="kind">The runtime to run.</param>
    /// <param name="runtimePath">A path returned by <see cref="ResolveRuntimePathAsync"/>.</param>
    /// <param name="arguments">Arguments to pass directly to the runtime executable.</param>
    /// <param name="workingDirectory">The working directory for the process.</param>
    /// <param name="environment">Additional environment entries. Host settings take precedence and null removes an inherited entry.</param>
    /// <param name="cancellationToken">Cancels the process and its descendants.</param>
    /// <returns>The process exit code, or null if the runtime is unavailable or could not start.</returns>
    Task<int?> RunRuntimeAsync(
        RuntimeKind kind, string runtimePath, IReadOnlyList<string> arguments, string workingDirectory,
        IReadOnlyDictionary<string, string?>? environment = null, CancellationToken cancellationToken = default);

    /// <summary>Starts a runtime process that SkyCD restarts after a nonzero exit.</summary>
    /// <param name="kind">The runtime to run.</param>
    /// <param name="runtimePath">A path returned by <see cref="ResolveRuntimePathAsync"/>.</param>
    /// <param name="arguments">Arguments to pass directly to the runtime executable.</param>
    /// <param name="workingDirectory">The working directory for the process.</param>
    /// <param name="environment">Additional environment entries. Host settings take precedence and null removes an inherited entry.</param>
    /// <param name="cancellationToken">Cancels startup. The returned handle controls the service lifetime.</param>
    /// <returns>A handle to the running service, or null if the runtime is unavailable or could not start.</returns>
    Task<IRuntimeServiceHandle?> StartRuntimeServiceAsync(
        RuntimeKind kind, string runtimePath, IReadOnlyList<string> arguments, string workingDirectory,
        IReadOnlyDictionary<string, string?>? environment = null, CancellationToken cancellationToken = default);

    /// <summary>Runs a package manager with the host's runtime defaults.</summary>
    /// <param name="kind">The runtime whose package manager should run.</param>
    /// <param name="runtimePath">A path returned by <see cref="ResolveRuntimePathAsync"/>.</param>
    /// <param name="arguments">Arguments to append after the host's prefix arguments.</param>
    /// <param name="workingDirectory">The working directory for the process.</param>
    /// <param name="environment">Additional environment entries. Host settings take precedence and null removes an inherited entry.</param>
    /// <param name="cancellationToken">Cancels the process and its descendants.</param>
    /// <returns>The process exit code, or null if the package manager is unavailable or could not start.</returns>
    Task<int?> RunManagerAsync(
        RuntimeKind kind, string runtimePath, IReadOnlyList<string> arguments, string workingDirectory,
        IReadOnlyDictionary<string, string?>? environment = null, CancellationToken cancellationToken = default);
}
