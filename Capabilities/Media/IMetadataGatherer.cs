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

    /// <summary>Supported file types and declared output properties, when this gatherer participates in file scans.</summary>
    MediaDescriptor? FileDescriptor => null;

    /// <summary>Settings for capturing a media root, when this gatherer participates in root scans.</summary>
    MediaTargetDescriptor? TargetDescriptor => null;

    /// <summary>Whether this gatherer supports the supplied media root.</summary>
    bool SupportsTarget(MetadataTarget target) => TargetDescriptor is not null;

    /// <summary>Quickly checks whether the gatherer accepts the target and the supplied input facts.</summary>
    /// <remarks>
    /// Read facts already available on the target, input, or <paramref name="properties"/> without modifying them.
    /// The host supplies the file MIME type as <c>ContentType</c> and the known byte length as a <see cref="long"/>
    /// in <c>Length</c>. Perform I/O during gathering.
    /// </remarks>
    bool IsSupported(MetadataTarget target, MetadataGatheringInput input, IDictionary<string, object> properties) =>
        input.MediaRoot is not null ? SupportsTarget(target) :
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
