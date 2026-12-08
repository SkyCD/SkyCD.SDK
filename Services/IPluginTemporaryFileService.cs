namespace SkyCD.SDK.Services;

/// <summary>Provides operation-scoped paths for plugins that use file-based libraries.</summary>
public interface IPluginTemporaryFileService
{
    /// <summary>
    /// Reserves a file path in a private temporary directory. The caller creates the file and
    /// releases any open handles before disposing the lease.
    /// </summary>
    /// <param name="fileName">A single file name, including any extension required by the library.</param>
    IPluginTemporaryFileLease Create(string fileName);
}
