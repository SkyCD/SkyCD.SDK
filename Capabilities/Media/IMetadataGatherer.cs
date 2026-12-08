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

    /// <summary>Supported file types and typed output schema, when this gatherer participates in file scans.</summary>
    MediaDescriptor? FileDescriptor => null;

    /// <summary>Settings for capturing a media root, when this gatherer participates in root scans.</summary>
    MediaTargetDescriptor? TargetDescriptor => null;

    /// <summary>Whether file scans require bounded data instead of a local path.</summary>
    bool UsesFileSource => false;

    /// <summary>Whether this gatherer supports the supplied media root.</summary>
    bool SupportsTarget(MetadataTarget target) => TargetDescriptor is not null;

    /// <summary>Whether this gatherer supports the supplied media root and its typed source facts.</summary>
    bool SupportsTarget(MetadataTarget target, MediaTarget mediaRoot) => SupportsTarget(target);

    /// <summary>Gathers facts and may edit the input properties for later gatherers.</summary>
    Task<MetadataGatheringResult> GatherAsync(MetadataTarget target, IDictionary<string, string> properties,
        CancellationToken cancellationToken);

    /// <summary>Gathers metadata with the host-provided inputs for a scan or indexing operation.</summary>
    Task<MetadataGatheringResult> GatherAsync(MetadataTarget target, IDictionary<string, string> properties,
        MetadataGatheringInput input, CancellationToken cancellationToken) =>
        GatherAsync(target, properties, cancellationToken);
}
