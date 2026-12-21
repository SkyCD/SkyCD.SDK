using System.IO;
using SkyCD.SDK.Sources.RemoteCatalog;

namespace SkyCD.SDK.Sources.RemoteCatalog.Exceptions;

/// <summary>A remote directory does not exist on the server.</summary>
public sealed class RemoteDirectoryNotFoundException(string path)
    : DirectoryNotFoundException(
        RemoteCatalogMessages.Format(RemoteCatalogMessageKeys.DirectoryNotFound, path))
{
}
