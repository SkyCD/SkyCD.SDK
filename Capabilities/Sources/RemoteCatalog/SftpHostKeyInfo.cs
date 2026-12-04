namespace SkyCD.SDK.Capabilities.Sources.RemoteCatalog;

/// <summary>A host key presented by an SFTP server.</summary>
/// <param name="Fingerprint">Formatted key fingerprint.</param>
/// <param name="KeyName">Algorithm name, for example <c>ssh-ed25519</c>.</param>
public sealed record SftpHostKeyInfo(string Fingerprint, string KeyName)
{
    /// <summary>Formats a raw SHA-256 fingerprint with the standard prefix.</summary>
    /// <param name="fingerPrintSha256">Base64 SHA-256 fingerprint without a prefix.</param>
    /// <returns>The fingerprint prefixed with <c>SHA256:</c>.</returns>
    public static string FormatFingerprint(string fingerPrintSha256) => "SHA256:" + fingerPrintSha256;
}
