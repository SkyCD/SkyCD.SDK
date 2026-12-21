using System;
using System.IO;
using SkyCD.SDK.Sources.RemoteCatalog;

namespace SkyCD.SDK.Sources.RemoteCatalog.Exceptions;

/// <summary>A connection to a remote catalog server could not be established.</summary>
public sealed class RemoteConnectionException(
    string scheme,
    string target,
    Exception? innerException = null,
    string? detail = null)
    : IOException(FormatMessage(scheme, target, detail), innerException)
{
    private static string FormatMessage(string scheme, string target, string? detail)
    {
        var message = scheme.ToLowerInvariant() switch
        {
            "ftp" => RemoteCatalogMessages.Format(RemoteCatalogMessageKeys.FtpConnectionFailed, target),
            "smb" => RemoteCatalogMessages.Format(RemoteCatalogMessageKeys.SmbConnectionFailed, target),
            "webdav" or "webdavs" => RemoteCatalogMessages.Format(RemoteCatalogMessageKeys.WebDavConnectionFailed, target),
            _ => RemoteCatalogMessages.Format(
                RemoteCatalogMessageKeys.ConnectionFailed, scheme.ToUpperInvariant(), target),
        };
        return message + detail;
    }
}
