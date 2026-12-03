namespace SkyCD.SDK.Capabilities.Logging;

/// <summary>Opt-in hook for a capability that writes diagnostics through the application logger.</summary>
public interface IPluginLoggerConsumer : IPluginCapability
{
    /// <summary>Receives a logger before the host exposes the capability for execution.</summary>
    void InitializeLogger(IPluginLogger logger);
}
