using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Plugins;
using SkyCD.SDK.Database.Catalog.Properties;

namespace SkyCD.SDK.Database.Catalog.Processing.Metadata.Gathering;

/// <summary>Gathers facts about a catalog entry using the input available to the plugin.</summary>
public interface IMetadataGathererCapability : IPluginCapability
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

    /// <summary>Quickly checks whether the gatherer accepts the supplied input facts.</summary>
    /// <remarks>
    /// Use the source information on <paramref name="input"/>. Perform I/O during gathering.
    /// </remarks>
    bool IsSupported(MetadataGatheringInput input) =>
        input.FileName is null && input.IndexSource is null &&
        (input.Path is null || Uri.TryCreate(input.Path, UriKind.Absolute, out var uri) && !uri.IsFile);

    /// <summary>Publishes metadata in the supplied properties for this item and for later gatherers.</summary>
    /// <remarks>
    /// The host infers the type from the value:
    /// string, long, double, bool, DateTimeOffset, or an encoded byte array. Use
    /// <see cref="Properties.KnownPropertyKeys"/> for fields with defined catalog behavior.
    /// Throw an exception if gathering fails. Return <see cref="MetadataGatheringResult.Skip"/>
    /// when the gatherer intentionally declines the input.
    /// </remarks>
    Task<MetadataGatheringResult> GatherAsync(MetadataGatheringInput input, IDictionary<string, object> properties,
        CancellationToken cancellationToken);
}
