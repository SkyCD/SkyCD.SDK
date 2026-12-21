using System.IO;
using SkyCD.SDK.Sources.RemoteCatalog;

namespace SkyCD.SDK.Sources.RemoteCatalog.Exceptions;

/// <summary>The remote server rejected the supplied credentials.</summary>
public sealed class RemoteAuthenticationException(string scheme) : IOException(
    scheme.ToLowerInvariant() switch
    {
        "ftp" => RemoteCatalogMessages.Get(RemoteCatalogMessageKeys.FtpAuthenticationFailed),
        "smb" => RemoteCatalogMessages.Get(RemoteCatalogMessageKeys.SmbAuthenticationFailed),
        "webdav" or "webdavs" => RemoteCatalogMessages.Get(RemoteCatalogMessageKeys.WebDavAuthenticationFailed),
        _ => RemoteCatalogMessages.Format(
            RemoteCatalogMessageKeys.AuthenticationFailed, scheme.ToUpperInvariant()),
    })
{
}
