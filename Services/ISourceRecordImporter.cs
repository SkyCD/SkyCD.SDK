using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Sources;

namespace SkyCD.SDK.Services;

/// <summary>Constructor-injected service for importing generic source records independently of file capture.</summary>
public interface ISourceRecordImporter
{
    /// <summary>Gets the writable catalog path, or null when no writable catalog is available.</summary>
    string? CatalogPath { get; }

    /// <summary>Imports records after checking the expected catalog and paths, deduplicating by catalog, source and record identifier.</summary>
    Task ImportAsync(SourceRecordImport request, CancellationToken cancellationToken = default);
}
