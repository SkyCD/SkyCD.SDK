using System.IO;

namespace SkyCD.SDK.Capabilities.Sources.RemoteCatalog;

/// <summary>A remote directory does not exist on the server.</summary>
public sealed class RemoteDirectoryNotFoundException(string path)
    : DirectoryNotFoundException(
        RemoteCatalogMessages.Format(RemoteCatalogMessageKeys.DirectoryNotFound, path))
{
}
