using System;

namespace SkyCD.SDK.Capabilities.Cli;

/// <summary>A command could not return successful JSON output.</summary>
public sealed class CliCommandExecutionException(string commandPath, int exitCode, string diagnostic,
    string? clientMessage = null, Exception? innerException = null)
    : Exception($"CLI command '{commandPath}' failed with exit code {exitCode}.", innerException)
{
    /// <summary>The command path that was requested.</summary>
    public string CommandPath { get; } = commandPath;

    /// <summary>The CLI exit code.</summary>
    public int ExitCode { get; } = exitCode;

    /// <summary>The CLI diagnostic, which may contain local details.</summary>
    public string Diagnostic { get; } = diagnostic;

    /// <summary>An optional message suitable for display to a remote caller.</summary>
    public string? ClientMessage { get; } = clientMessage;
}
