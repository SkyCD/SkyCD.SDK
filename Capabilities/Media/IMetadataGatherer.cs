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

    /// <summary>Descending selection priority.</summary>
    int GatheringPriority => 0;

    /// <summary>Whether this gatherer runs only on explicit metadata requests.</summary>
    bool IsOptIn => false;

    /// <summary>
    /// Catalog property keys the gatherer can supply in response to a targeted metadata request.
    /// Gatherers with no declared keys can still participate in general metadata collection.
    /// </summary>
    IReadOnlyList<string> OutputPropertyKeys => [];

    /// <summary>Quickly checks whether the gatherer accepts the target and the supplied input facts.</summary>
    /// <remarks>
    /// Use the source information on <paramref name="input"/>. Perform I/O during gathering.
    /// </remarks>
    bool IsSupported(MetadataGatheringInput input) =>
        input.FileName is null && input.MediaRoot is null && input.IndexSource is null;

    /// <summary>Publishes metadata in the supplied properties for this item and for later gatherers.</summary>
    /// <remarks>
    /// The host infers the type from the value:
    /// string, long, double, bool, DateTimeOffset, or an encoded byte array. Use
    /// <see cref="Properties.KnownPropertyKeys"/> for fields with defined catalog behavior.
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
