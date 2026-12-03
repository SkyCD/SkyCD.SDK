namespace SkyCD.SDK.Capabilities.Logging;

/// <summary>Plugin logging verbosity. Numeric values match the SkyCD --log-level option.</summary>
public enum PluginLogLevel
{
    /// <summary>Turns off logging when used as a minimum level.</summary>
    None = 0,
    /// <summary>Failures that prevent continued operation.</summary>
    Critical = 1,
    /// <summary>Operation failures.</summary>
    Error = 2,
    /// <summary>Unexpected but recoverable conditions.</summary>
    Warning = 3,
    /// <summary>Normal progress and outcomes.</summary>
    Information = 4,
    /// <summary>Diagnostic detail for troubleshooting.</summary>
    Debug = 5,
    /// <summary>Fine-grained diagnostic detail.</summary>
    Trace = 6
}
