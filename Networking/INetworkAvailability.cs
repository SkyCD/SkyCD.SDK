using System;

namespace SkyCD.SDK.Networking;

/// <summary>Exposes the host's network availability signal to plugins.</summary>
public interface INetworkAvailability
{
    /// <summary>Whether the host currently has a network connection. Individual endpoints may still be unreachable.</summary>
    bool IsOnline { get; }

    /// <summary>Raised when the host goes online or offline. Read <see cref="IsOnline"/> for the current state.</summary>
    event EventHandler? ChangedState;
}
