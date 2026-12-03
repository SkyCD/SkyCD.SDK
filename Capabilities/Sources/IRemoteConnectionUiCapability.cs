using System.Collections.Generic;

namespace SkyCD.SDK.Capabilities.Sources;

/// <summary>Contributes controls to a desktop host's remote connection form.</summary>
public interface IRemoteConnectionUiCapability : IPluginCapability
{
    /// <summary>The URI schemes for which this capability supplies UI.</summary>
    IReadOnlyCollection<string> Schemes { get; }

    /// <summary>Creates a fresh Avalonia control for the selected scheme, or returns null.</summary>
    /// <remarks>The host calls this on its UI thread. The control can use a plugin-owned data context.</remarks>
    object? CreateConnectionFields(RemoteConnectionUiContext context) => null;

    /// <summary>Creates an Avalonia action control, uses the supplied standard action factory, or returns null.</summary>
    /// <remarks>The factory may return null if the host has no standard action for the scheme.</remarks>
    object? CreateConnectionActions(RemoteConnectionUiContext context) => context.CreateStandardAction();
}
