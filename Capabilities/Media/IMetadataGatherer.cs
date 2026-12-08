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
    System.Collections.Generic.IReadOnlyList<string> KnownHosts => [];

    /// <summary>Gathers facts and may edit the input properties for later gatherers.</summary>
    Task<MetadataGatheringResult> GatherAsync(MetadataRequest request, CancellationToken cancellationToken);
}
