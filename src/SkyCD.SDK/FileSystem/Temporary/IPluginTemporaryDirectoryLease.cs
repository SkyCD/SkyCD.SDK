using System;
using System.IO;

namespace SkyCD.SDK.FileSystem.Temporary;

/// <summary>Owns a temporary directory and deletes its contents when disposed.</summary>
public interface IPluginTemporaryDirectoryLease : IDisposable
{
    /// <summary>Gets the absolute path of the leased directory.</summary>
    string Path { get; }

    /// <summary>Resolves a relative file path for a library that needs a physical path. Creates no file.</summary>
    string GetFilePath(string relativePath);

    /// <summary>Creates a new file at a relative path. The caller must close the stream before disposing the lease.</summary>
    Stream CreateFile(string relativePath);

    /// <summary>Creates a relative subdirectory and returns its absolute path.</summary>
    string CreateSubdirectory(string relativePath);
}
