using System;

namespace SkyCD.SDK.Capabilities.Sources;

/// <summary>Optional editors and related interactions that the host provides for a remote connection.</summary>
[Flags]
public enum RemoteConnectionFields
{
    /// <summary>Use the shared host, port, path, username and password fields.</summary>
    None = 0,

    /// <summary>Offer anonymous authentication alongside username and password.</summary>
    AnonymousAuthentication = 1 << 0,

    /// <summary>Offer private-key authentication with a key file and optional passphrase.</summary>
    PrivateKeyAuthentication = 1 << 1,

    /// <summary>Offer a Windows account domain field.</summary>
    AccountDomain = 1 << 2,

    /// <summary>Offer an explicit, implicit or disabled TLS selector.</summary>
    TlsMode = 1 << 3,

    /// <summary>Show the SSH host key and the controls for checking and trusting it.</summary>
    SshHostKeyVerification = 1 << 4,

    /// <summary>Label the shared path field as a network share path.</summary>
    SharePath = 1 << 5,
}
