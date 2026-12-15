using System.Threading;
using System.Threading.Tasks;

namespace SkyCD.SDK.Services;

/// <summary>A snapshot of one plugin-owned property on one entry in the active catalog.</summary>
public interface ICatalogItemProperty
{
    /// <summary>The property's value when the snapshot was opened, or null if absent.</summary>
    string? Value { get; }

    /// <summary>
    /// Writes a value if the entry and its property still match this snapshot.
    /// Returns false if the active catalog or entry changed or another writer updated the property.
    /// A null value removes the property. Open a new snapshot before retrying or making another edit.
    /// </summary>
    Task<bool> TrySetAsync(string? value, CancellationToken cancellationToken = default);
}
