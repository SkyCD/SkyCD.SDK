namespace SkyCD.SDK.Capabilities.Sources.RemoteCatalog;

/// <summary>Connection settings for a live folder backed by a remote catalog connector.</summary>
/// <remarks>Serialize this value into the folder property and declare that property in the source's secret properties.</remarks>
public sealed record RemoteCatalogConnection(RemoteLocation Location, RemoteCredentials Credentials)
{
    /// <summary>The protected folder property containing the serialized connection.</summary>
    public const string PropertyName = "skycd.remote_connection";
}
