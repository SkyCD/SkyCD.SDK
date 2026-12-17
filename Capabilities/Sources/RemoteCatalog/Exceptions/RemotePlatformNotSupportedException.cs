namespace SkyCD.SDK.Capabilities.Sources.RemoteCatalog.Exceptions;

/// <summary>The connector cannot run on the current operating system.</summary>
public sealed class RemotePlatformNotSupportedException(string scheme) : System.NotSupportedException(
    RemoteCatalogMessages.Format(RemoteCatalogMessageKeys.PlatformNotSupported, scheme.ToUpperInvariant()))
{
}
