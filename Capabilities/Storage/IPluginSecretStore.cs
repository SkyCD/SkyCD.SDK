using System.Threading;
using System.Threading.Tasks;

namespace SkyCD.SDK.Capabilities.Storage;

/// <summary>OS-protected, device-local secrets scoped to the receiving plugin. Only opaque references may enter catalogs or exports; never secret values.</summary>
public interface IPluginSecretStore
{
    /// <summary>Stores a secret and returns an opaque random reference. Values must not appear in paths or logs.</summary>
    Task<string> StoreAsync(string value, CancellationToken cancellationToken = default);

    /// <summary>Reads a plugin-scoped reference, or returns null when it no longer exists on this device.</summary>
    Task<string?> ReadAsync(string reference, CancellationToken cancellationToken = default);

    /// <summary>Removes a plugin-scoped reference. Missing secrets are ignored.</summary>
    Task RemoveAsync(string reference, CancellationToken cancellationToken = default);
}
