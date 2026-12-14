using System.Collections.Generic;

namespace SkyCD.SDK.Services;

/// <summary>A command that a plugin can launch through a runtime resolved by SkyCD.</summary>
/// <param name="ExecutablePath">The absolute executable path.</param>
/// <param name="PrefixArguments">Arguments to add before the plugin's own arguments.</param>
public sealed record RuntimeLaunchCommand(string ExecutablePath, IReadOnlyList<string> PrefixArguments);
