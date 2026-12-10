using System.Collections.Generic;

namespace SkyCD.SDK.Capabilities.Catalog;

/// <summary>Reports the result of publishing staged catalog files.</summary>
/// <param name="PublishedPartSizes">The byte sizes of the published files, in part order.</param>
/// <param name="CleanupFailed">Whether the host could not completely clean up its temporary files.</param>
public sealed record CatalogExportPublication(IReadOnlyList<long> PublishedPartSizes, bool CleanupFailed)
{
    /// <summary>Gets the number of files published from the beginning of the part list.</summary>
    public int PublishedCount => PublishedPartSizes.Count;
}
