namespace SkyCD.SDK.Capabilities.Logging;

/// <summary>Host-provided diagnostics for a single plugin capability.</summary>
/// <remarks>Legacy callback contract. New capabilities should request <see cref="ILogger"/> in their constructor.</remarks>
public interface IPluginLogger
{
    /// <summary>The minimum severity selected by the host for application logging.</summary>
    PluginLogLevel MinimumLevel { get; }

    /// <summary>Reports whether a diagnostic at this severity can reach a configured sink.</summary>
    bool IsEnabled(PluginLogLevel level);

    /// <summary>Writes a diagnostic message when the host enables its severity.</summary>
    /// <remarks>Messages should omit credentials, catalog contents and sensitive paths.</remarks>
    void Log(PluginLogLevel level, string message);
}
