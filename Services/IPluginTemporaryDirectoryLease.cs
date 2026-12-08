using System;

namespace SkyCD.SDK.Services;

/// <summary>Owns a temporary directory and deletes its contents when disposed.</summary>
public interface IPluginTemporaryDirectoryLease : IDisposable
{
    /// <summary>Gets the absolute path of the leased directory.</summary>
    string Path { get; }
}
