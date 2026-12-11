using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SkyCD.SDK.Capabilities.Media;

/// <summary>Gathers facts about a catalog entry using the input available to the plugin.</summary>
public interface IMetadataGatherer : IPluginCapability
{
    /// <summary>Stable provider identifier used for configuration and provenance.</summary>
    string SourceId { get; }

    /// <summary>Human-readable provider name.</summary>
    string DisplayName { get; }

    /// <summary>Optional domains the gatherer recognizes when an entry includes a URL.</summary>
    IReadOnlyList<string> KnownHosts => [];

    /// <summary>The operations that can schedule this gatherer.</summary>
    MetadataGatheringScope Scopes => MetadataGatheringScope.Lookup;

    /// <summary>Supported file extensions, including the leading dot. A wildcard matches any extension.</summary>
    IReadOnlyList<string> SupportedExtensions => [];

    /// <summary>Supported file MIME types. A wildcard matches any MIME type.</summary>
    IReadOnlyList<string> SupportedContentTypes => [];

    /// <summary>Descending selection priority.</summary>
    int GatheringPriority => 0;

    /// <summary>Whether this gatherer runs only on explicit metadata requests.</summary>
    bool IsOptIn => false;

    /// <summary>Stable identity for the gatherer's cached metadata.</summary>
    string OutputSchemaId => SourceId;

    /// <summary>Positive version of the gatherer's cached metadata.</summary>
    int OutputSchemaVersion => 1;

    /// <summary>Output property keys in display order.</summary>
    IReadOnlyList<string> OutputPropertyKeys => [];

    /// <summary>Optional unit symbols for declared output properties.</summary>
    IReadOnlyDictionary<string, string>? OutputUnits => null;

    /// <summary>Stable identity for cached metadata for the root's numbered parts, when supported.</summary>
    string? PartSchemaId => null;

    /// <summary>Positive version of the metadata for the root's numbered parts.</summary>
    int PartSchemaVersion => 1;

    /// <summary>Declared output keys for the root's numbered parts in display order.</summary>
    IReadOnlyList<string> PartPropertyKeys => [];

    /// <summary>Optional unit symbols for declared properties of the root's numbered parts.</summary>
    IReadOnlyDictionary<string, string>? PartUnits => null;

    /// <summary>Quickly checks whether the gatherer accepts the target and the supplied input facts.</summary>
    /// <remarks>
    /// Read facts already available on the target, input, or <paramref name="properties"/> without modifying them.
    /// The host supplies the file MIME type under <c>mimetype</c> and the known byte length as a <see cref="long"/>
    /// in <c>Length</c>. Perform I/O during gathering.
    /// </remarks>
    bool IsSupported(MetadataTarget target, MetadataGatheringInput input, IDictionary<string, object> properties) =>
        input.MediaRoot is not null ? Scopes.HasFlag(MetadataGatheringScope.Target) :
        input.FileName is null || target.Kind == MetadataTargetKind.FilePath;

    /// <summary>Publishes metadata in the supplied properties for this item and for later gatherers.</summary>
    /// <remarks>
    /// For declared schema fields, use the field key. The host infers the type from the value:
    /// string, long, double, bool, DateTimeOffset, or MediaPreviewArtifact. Use
    /// <see cref="MetadataPropertyNames"/> for fields with defined catalog behavior.
    /// Throw an exception if gathering fails. Return <see cref="MetadataGatheringResult.Skip"/>
    /// when the gatherer intentionally declines the input.
    /// </remarks>
    Task<MetadataGatheringResult> GatherAsync(MetadataTarget target, IDictionary<string, object> properties,
        CancellationToken cancellationToken);

    /// <summary>Gathers metadata with the host-provided inputs for a scan or indexing operation.</summary>
    /// <remarks>
    /// Write all applicable fields, including images, to <paramref name="properties"/>.
    /// Check file signatures or other source data here when needed. Return
    /// <see cref="MetadataGatheringResult.Skip"/> if the source format does not match.
    /// Throw an exception if gathering fails.
    /// </remarks>
    Task<MetadataGatheringResult> GatherAsync(MetadataTarget target, IDictionary<string, object> properties,
        MetadataGatheringInput input, CancellationToken cancellationToken) =>
        GatherAsync(target, properties, cancellationToken);
}
