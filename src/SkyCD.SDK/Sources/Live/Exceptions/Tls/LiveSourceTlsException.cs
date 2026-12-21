using System;
using System.IO;

namespace SkyCD.SDK.Sources.Live.Exceptions.Tls;

/// <summary>
/// Base of every TLS negotiation failure: the requested protection was not established and the
/// connection must not fall back to plaintext. Fatal for the whole scan, never retried.
/// </summary>
public abstract class LiveSourceTlsException : IOException
{
    private protected LiveSourceTlsException(string target, string message, Exception? innerException = null)
        : base(message, innerException)
    {
        Target = target;
    }

    /// <summary>The server whose TLS negotiation failed.</summary>
    public string Target { get; }
}
