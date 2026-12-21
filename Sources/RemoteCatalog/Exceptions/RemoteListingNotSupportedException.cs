using System.IO;
using SkyCD.SDK.Sources.RemoteCatalog;

namespace SkyCD.SDK.Sources.RemoteCatalog.Exceptions;

/// <summary>The remote server did not return a usable directory listing.</summary>
public sealed class RemoteListingNotSupportedException(string path, string stage, string scheme) : IOException(
    scheme.ToLowerInvariant() switch
    {
        "ftp" => RemoteCatalogMessages.Format(RemoteCatalogMessageKeys.FtpListingNotSupported, path),
        "smb" => RemoteCatalogMessages.Format(RemoteCatalogMessageKeys.SmbListingNotSupported, path),
        "webdav" or "webdavs" => RemoteCatalogMessages.Format(RemoteCatalogMessageKeys.WebDavListingNotSupported, path),
        _ => RemoteCatalogMessages.Format(
            RemoteCatalogMessageKeys.ListingNotSupported, scheme.ToUpperInvariant(), path),
    })
{
    /// <summary>The directory path that could not be listed.</summary>
    public string Path { get; } = path;

    /// <summary>The scan stage that requested the listing.</summary>
    public string Stage { get; } = stage;
}
