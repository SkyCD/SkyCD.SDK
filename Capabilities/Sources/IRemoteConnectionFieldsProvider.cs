namespace SkyCD.SDK.Capabilities.Sources;

/// <summary>Allows a protocol connector to request extra fields in the host's connection form.</summary>
public interface IRemoteConnectionFieldsProvider
{
    /// <summary>Returns the fields and interactions supported by this connector's protocol.</summary>
    RemoteConnectionFields GetConnectionFields();
}
