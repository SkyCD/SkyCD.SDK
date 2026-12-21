using System;

namespace SkyCD.SDK.FileSystem.Temporary;

/// <summary>Owns a temporary directory and deletes its contents, including sidecars, when disposed.</summary>
public interface IPluginTemporaryFileLease : IDisposable
{
    /// <summary>Gets the absolute path reserved for the caller's file.</summary>
    string Path { get; }
}
