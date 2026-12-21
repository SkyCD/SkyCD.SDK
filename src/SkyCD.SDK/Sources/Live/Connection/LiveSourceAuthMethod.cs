namespace SkyCD.SDK.Sources.Live.Connection;

/// <summary>How a remote catalog connector authenticates the user.</summary>
public enum LiveSourceAuthMethod
{
    /// <summary>Username and password (or an anonymous session).</summary>
    Password = 0,

    /// <summary>Username and a private key file.</summary>
    PrivateKey = 1,
}
