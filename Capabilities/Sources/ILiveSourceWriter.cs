using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Models;

namespace SkyCD.SDK.Capabilities.Sources;

/// <summary>Writes records within a registered live source folder until that registration ends.</summary>
public interface ILiveSourceWriter
{
    /// <summary>Inserts or updates the source item with the supplied ID within the registered folder.</summary>
    /// <remarks>
    /// SkyCD controls the resulting catalog ID and parent. Committed inserts enter the metadata pipeline
    /// when collection is enabled.
    /// Upserting the registered folder's own ID as a folder item updates the supplied fields within
    /// its nested live source configuration.
    /// SkyCD protects declared secrets and preserves the folder's placement and host-managed settings.
    /// A null configuration field value removes that field.
    /// </remarks>
    Task UpsertAsync(CatalogItem record, CancellationToken cancellationToken = default);

    /// <summary>Removes the source item with the supplied ID from the registered folder.</summary>
    Task DeleteAsync(string sourceRecordId,
        CancellationToken cancellationToken = default);

}
