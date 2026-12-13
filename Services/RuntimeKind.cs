namespace SkyCD.SDK.Services;

/// <summary>A runtime that SkyCD can provide to plugins.</summary>
public enum RuntimeKind
{
    /// <summary>Node.js with npm.</summary>
    NodeJs,

    /// <summary>Python with uv.</summary>
    Python
}
