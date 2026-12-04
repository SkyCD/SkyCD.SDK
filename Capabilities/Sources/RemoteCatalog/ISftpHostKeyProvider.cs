namespace SkyCD.SDK.Capabilities.Sources.RemoteCatalog;

/// <summary>A connector that can expose SFTP host-key trust decisions to the host UI.</summary>
public interface ISftpHostKeyProvider
{
    /// <summary>The trust service used for SFTP connections.</summary>
    SftpHostKeyService HostKeys { get; }
}
