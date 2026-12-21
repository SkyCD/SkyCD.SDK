using System.IO;
using SkyCD.SDK.Sources.Live.Localization;

namespace SkyCD.SDK.Sources.Live.Exceptions.Listing;

/// <summary>The remote server did not return a usable directory listing.</summary>
public sealed class LiveSourceListingNotSupportedException(string path, string stage, string scheme) : IOException(
    scheme.ToLowerInvariant() switch
    {
        "ftp" => LiveSourceMessages.Format(LiveSourceMessageKeys.FtpListingNotSupported, path),
        "smb" => LiveSourceMessages.Format(LiveSourceMessageKeys.SmbListingNotSupported, path),
        "webdav" or "webdavs" => LiveSourceMessages.Format(LiveSourceMessageKeys.WebDavListingNotSupported, path),
        _ => LiveSourceMessages.Format(
            LiveSourceMessageKeys.ListingNotSupported, scheme.ToUpperInvariant(), path),
    })
{
    /// <summary>The directory path that could not be listed.</summary>
    public string Path { get; } = path;

    /// <summary>The scan stage that requested the listing.</summary>
    public string Stage { get; } = stage;
}
