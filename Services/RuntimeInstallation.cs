using System;
using System.Collections.Generic;

namespace SkyCD.SDK.Services;

/// <summary>The absolute executable paths and package manager command for a resolved runtime.</summary>
/// <param name="ExecutablePath">The runtime executable.</param>
/// <param name="Version">The version reported by the runtime.</param>
/// <param name="PackageManagerPath">The executable used to invoke the package manager.</param>
/// <param name="PackageManagerArguments">Arguments to prepend to package manager commands.</param>
public sealed record RuntimeInstallation(
    string ExecutablePath,
    Version Version,
    string PackageManagerPath,
    IReadOnlyList<string> PackageManagerArguments);
