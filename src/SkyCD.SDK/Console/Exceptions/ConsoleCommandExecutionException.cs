using System;
using System.Text.Json.Nodes;

namespace SkyCD.SDK.Console.Exceptions;

/// <summary>A command could not return successful JSON output.</summary>
public sealed class ConsoleCommandExecutionException(string commandPath, int exitCode, string diagnostic,
    string? clientMessage = null, JsonNode? jsonOutput = null, Exception? innerException = null)
    : Exception($"CLI command '{commandPath}' failed with exit code {exitCode}.", innerException)
{
    /// <summary>The command path that was requested.</summary>
    public string CommandPath { get; } = commandPath;

    /// <summary>The console exit code.</summary>
    public int ExitCode { get; } = exitCode;

    /// <summary>The console diagnostic, which may contain local details.</summary>
    public string Diagnostic { get; } = diagnostic;

    /// <summary>The parsed JSON written to standard output before the failure, when available.</summary>
    public JsonNode? JsonOutput { get; } = jsonOutput;

    /// <summary>An optional message suitable for display to a remote caller.</summary>
    public string? ClientMessage { get; } = clientMessage;
}
