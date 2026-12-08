using System;

namespace SkyCD.SDK.Services;

/// <summary>Owns a temporary directory and all files created in it, including sidecars.</summary>
public interface IPluginTemporaryFile : IDisposable
{
    /// <summary>Gets the absolute path reserved for the caller's file.</summary>
    string Path { get; }
}
