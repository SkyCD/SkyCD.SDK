namespace SkyCD.SDK.Capabilities.Logging;

/// <summary>Opt-in hook for a capability that writes diagnostics through the application logger.</summary>
/// <remarks>New capabilities should request <see cref="ILogger"/> in their constructor.</remarks>
public interface IPluginLoggerConsumer : IPluginCapability
{
    /// <summary>Receives a logger before the host exposes the capability for execution.</summary>
    void InitializeLogger(IPluginLogger logger);
}
