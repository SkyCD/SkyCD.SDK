using System;
using System.IO;
using SkyCD.SDK.Sources.Live.Localization;

namespace SkyCD.SDK.Sources.Live.Exceptions.Connection;

/// <summary>A connection to a remote catalog server could not be established.</summary>
public sealed class LiveSourceConnectionException(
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
            "ftp" => LiveSourceMessages.Format(LiveSourceMessageKeys.FtpConnectionFailed, target),
            "smb" => LiveSourceMessages.Format(LiveSourceMessageKeys.SmbConnectionFailed, target),
            "webdav" or "webdavs" => LiveSourceMessages.Format(LiveSourceMessageKeys.WebDavConnectionFailed, target),
            _ => LiveSourceMessages.Format(
                LiveSourceMessageKeys.ConnectionFailed, scheme.ToUpperInvariant(), target),
        };
        return message + detail;
    }
}
