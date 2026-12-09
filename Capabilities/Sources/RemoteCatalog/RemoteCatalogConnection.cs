namespace SkyCD.SDK.Capabilities.Sources.RemoteCatalog;

/// <summary>Connection settings for a live folder backed by a remote catalog connector.</summary>
/// <remarks>Serialize this value into the folder property. Declare the property as secret if credentials are supplied.</remarks>
/// <param name="Location">The location to open with the connector.</param>
/// <param name="Credentials">The credentials to supply, or null when the connector manages them.</param>
public sealed record RemoteCatalogConnection(RemoteLocation Location, RemoteCredentials? Credentials = null)
{
    /// <summary>The folder property containing the serialized connection.</summary>
    public const string PropertyName = "skycd.remote_connection";
}
