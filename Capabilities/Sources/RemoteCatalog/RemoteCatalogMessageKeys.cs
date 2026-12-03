namespace SkyCD.SDK.Capabilities.Sources.RemoteCatalog;

/// <summary>Stable message keys shared with the host localization catalogs.</summary>
public static class RemoteCatalogMessageKeys
{
    /// <summary>The remote protocol is not supported.</summary>
    public const string SchemeNotSupported = "core.text.RemoteSchemeNotSupported";

    /// <summary>Authentication failed for a generic remote protocol.</summary>
    public const string AuthenticationFailed = "core.text.RemoteAuthenticationFailed";

    /// <summary>A connection to a generic remote server failed.</summary>
    public const string ConnectionFailed = "core.text.RemoteConnectionFailed";

    /// <summary>A generic remote server did not return a directory listing.</summary>
    public const string ListingNotSupported = "core.text.RemoteListingNotSupported";

    /// <summary>FTP authentication failed.</summary>
    public const string FtpAuthenticationFailed = "core.text.FtpAuthenticationFailed";

    /// <summary>A connection to an FTP server failed.</summary>
    public const string FtpConnectionFailed = "core.text.FtpConnectionFailed";

    /// <summary>The FTP server did not return a directory listing.</summary>
    public const string FtpListingNotSupported = "core.text.FtpListingNotSupported";

    /// <summary>The remote directory was not found.</summary>
    public const string DirectoryNotFound = "core.text.RemoteDirectoryNotFound";

    /// <summary>The SSH host key is unknown.</summary>
    public const string HostKeyUnknown = "core.text.RemoteHostKeyUnknown";

    /// <summary>The SSH host key changed.</summary>
    public const string HostKeyChanged = "core.text.RemoteHostKeyChanged";

    /// <summary>The TLS certificate could not be validated.</summary>
    public const string CertificateValidationFailed = "core.text.RemoteCertificateValidationFailed";

    /// <summary>The TLS handshake failed.</summary>
    public const string TlsHandshakeFailed = "core.text.RemoteTlsHandshakeFailed";

    /// <summary>The server rejected the TLS upgrade.</summary>
    public const string TlsUpgradeRejected = "core.text.RemoteTlsUpgradeRejected";

    /// <summary>The server rejected the protected data channel.</summary>
    public const string TlsDataProtectionRejected = "core.text.RemoteTlsDataProtectionRejected";

    /// <summary>A connection to an SMB server failed.</summary>
    public const string SmbConnectionFailed = "core.text.SmbConnectionFailed";

    /// <summary>SMB authentication failed.</summary>
    public const string SmbAuthenticationFailed = "core.text.SmbAuthenticationFailed";

    /// <summary>The SMB server did not return a directory listing.</summary>
    public const string SmbListingNotSupported = "core.text.SmbListingNotSupported";

    /// <summary>The requested port is not supported by the connector.</summary>
    public const string PortNotSupported = "core.text.RemotePortNotSupported";

    /// <summary>The platform is not supported by the connector.</summary>
    public const string PlatformNotSupported = "core.text.RemotePlatformNotSupported";

    /// <summary>A connection to a WebDAV server failed.</summary>
    public const string WebDavConnectionFailed = "core.text.WebDavConnectionFailed";

    /// <summary>WebDAV authentication failed.</summary>
    public const string WebDavAuthenticationFailed = "core.text.WebDavAuthenticationFailed";

    /// <summary>The WebDAV server did not return a directory listing.</summary>
    public const string WebDavListingNotSupported = "core.text.WebDavListingNotSupported";
}
