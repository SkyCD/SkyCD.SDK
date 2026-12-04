using System;

namespace SkyCD.SDK.Capabilities.Sources.RemoteCatalog;

/// <summary>A confirmed SFTP host key for one endpoint.</summary>
/// <param name="Host">Host the key belongs to.</param>
/// <param name="Port">Port the key belongs to.</param>
/// <param name="Fingerprint">Confirmed fingerprint.</param>
/// <param name="KeyName">Algorithm name.</param>
/// <param name="TrustedUtc">When the user confirmed the key.</param>
public sealed record SftpHostKeyRecord(
    string Host,
    int Port,
    string Fingerprint,
    string KeyName,
    DateTime TrustedUtc);
