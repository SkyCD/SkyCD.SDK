using System.IO;
using SkyCD.SDK.Sources.Live.Localization;

namespace SkyCD.SDK.Sources.Live.Exceptions.Authentication;

/// <summary>The remote server rejected the supplied credentials.</summary>
public sealed class LiveSourceAuthenticationException(string scheme) : IOException(
    scheme.ToLowerInvariant() switch
    {
        "ftp" => LiveSourceMessages.Get(LiveSourceMessageKeys.FtpAuthenticationFailed),
        "smb" => LiveSourceMessages.Get(LiveSourceMessageKeys.SmbAuthenticationFailed),
        "webdav" or "webdavs" => LiveSourceMessages.Get(LiveSourceMessageKeys.WebDavAuthenticationFailed),
        _ => LiveSourceMessages.Format(
            LiveSourceMessageKeys.AuthenticationFailed, scheme.ToUpperInvariant()),
    })
{
}
