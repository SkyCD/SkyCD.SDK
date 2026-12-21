using System.IO;
using SkyCD.SDK.Sources.Live.Localization;

namespace SkyCD.SDK.Sources.Live.Exceptions.Listing;

/// <summary>A remote directory does not exist on the server.</summary>
public sealed class LiveSourceDirectoryNotFoundException(string path)
    : DirectoryNotFoundException(
        LiveSourceMessages.Format(LiveSourceMessageKeys.DirectoryNotFound, path))
{
}
