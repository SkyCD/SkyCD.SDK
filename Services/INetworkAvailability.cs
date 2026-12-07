namespace SkyCD.SDK.Services;

/// <summary>Exposes the host's network availability signal to plugins.</summary>
public interface INetworkAvailability
{
    /// <summary>Whether the host currently has a network connection. Individual endpoints may still be unreachable.</summary>
    bool IsOnline { get; }
}
