using System.Threading;
using System.Threading.Tasks;

namespace SkyCD.SDK.Capabilities.Sources;

/// <summary>Host surface for importing generic source records independently of file capture.</summary>
public interface ISourceRecordHostApi
{
    /// <summary>Gets the current catalog path, or null when no catalog is open.</summary>
    string? CatalogPath { get; }

    /// <summary>Imports records after checking the expected catalog and paths, deduplicating by catalog, source and record identifier.</summary>
    Task ImportSourceRecordsAsync(SourceRecordImport request, CancellationToken cancellationToken = default);
}
