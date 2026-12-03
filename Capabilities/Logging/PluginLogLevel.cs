namespace SkyCD.SDK.Capabilities.Logging;

/// <summary>Severity of a plugin diagnostic or the minimum severity accepted by a host.</summary>
public enum PluginLogLevel
{
    /// <summary>Fine-grained diagnostic detail.</summary>
    Trace,
    /// <summary>Diagnostic detail for troubleshooting.</summary>
    Debug,
    /// <summary>Normal progress and outcomes.</summary>
    Information,
    /// <summary>Unexpected but recoverable conditions.</summary>
    Warning,
    /// <summary>Operation failures.</summary>
    Error,
    /// <summary>Failures that prevent continued operation.</summary>
    Critical,
    /// <summary>Turns off logging when used as a minimum level.</summary>
    None
}
