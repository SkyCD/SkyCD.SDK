using System;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Database.Catalog.Items;

namespace SkyCD.SDK.Database.Catalog;

/// <summary>Provides catalog-level access and authorized mutations for a specific catalog.</summary>
/// <remarks>
/// A transaction covers the authorized item and property commands issued through this catalog instance.
/// Committing updates the catalog's working state. Saving the catalog to its backing file follows the usual
/// catalog save workflow. Dispose the catalog to release access to its properties and items. Temporary
/// catalog storage is deleted on disposal.
/// </remarks>
public interface ICatalog : ICatalogObject, IDisposable, ITransactionalDatabase
{
    /// <summary>Gets the file name of the catalog file this catalog represents, or null when it has no backing file.</summary>
    /// <remarks>The value is the file name without a directory. New, temporary and independent catalogs return null.</remarks>
    string? FileName => null;

    /// <summary>Gets the ID of the file format that will be used to save the catalog, or null when no save format is known.</summary>
    /// <remarks>
    /// The host's displayed catalog reports the active format after the catalog is opened or saved.
    /// Temporary, independent and unknown-format snapshot catalogs return null.
    /// </remarks>
    string? FileFormatId => null;

    /// <summary>Gets whether the catalog has changes that have not been saved to its backing file.</summary>
    /// <remarks>
    /// The host's displayed catalog returns true after item or catalog property edits until the catalog is saved.
    /// Temporary, independent and file-format snapshot catalogs return false.
    /// </remarks>
    bool HasUnsavedChanges => false;

    /// <summary>Gets the queryable collection of items in this catalog.</summary>
    ICatalogItemsCollection Items { get; }

    /// <summary>Persists the current catalog-level properties.</summary>
    /// <remarks>
    /// The host protects declared secrets and preserves values with no active model provider.
    /// Plugins may save properties on the catalogs they own.
    /// </remarks>
    new Task SaveAsync(CancellationToken cancellationToken = default);
}
