using System.Collections.Generic;

namespace SkyCD.SDK.Services;

/// <summary>Host-provided settings for launching the package manager associated with a runtime.</summary>
/// <param name="ExecutablePath">The absolute executable path.</param>
/// <param name="PrefixArguments">Arguments to add before package manager arguments.</param>
/// <param name="Environment">Environment entries to set. A null value removes an inherited entry.</param>
public sealed record RuntimeManagerLaunch(
    string ExecutablePath,
    IReadOnlyList<string> PrefixArguments,
    IReadOnlyDictionary<string, string?> Environment);
