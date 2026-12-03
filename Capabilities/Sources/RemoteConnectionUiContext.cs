using System;

namespace SkyCD.SDK.Capabilities.Sources;

/// <summary>Host services scoped to the currently selected connection form.</summary>
public sealed record RemoteConnectionUiContext(
    string Scheme,
    IRemoteConnectionTlsSettings TlsSettings,
    Func<object?> CreateStandardAction);
