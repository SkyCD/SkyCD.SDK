namespace SkyCD.SDK.Capabilities.Sources.RemoteCatalog;

/// <summary>Trust state of an SFTP server host key.</summary>
public enum SftpHostKeyState
{
    /// <summary>The server key has never been confirmed.</summary>
    Unknown = 0,

    /// <summary>The presented key matches the confirmed record.</summary>
    Trusted = 1,

    /// <summary>The presented key differs from the confirmed record.</summary>
    Changed = 2,
}
