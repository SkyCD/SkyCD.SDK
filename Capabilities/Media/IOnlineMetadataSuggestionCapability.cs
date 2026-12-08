using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SkyCD.SDK.Capabilities.Media;

/// <summary>Optional provider record suggestions for a metadata gatherer.</summary>
public interface IOnlineMetadataSuggestionCapability : IMetadataGatherer
{
    /// <summary>The catalog property that holds a confirmed provider ID.</summary>
    string ProviderIdProperty { get; }

    /// <summary>Whether suggestions require a positive anime classification.</summary>
    bool RequiresAnimeClassification { get; }

    /// <summary>Returns possible matches from the information available to the provider, without confirming a match.</summary>
    Task<IReadOnlyList<OnlineMetadataCandidate>> SuggestAsync(OnlineMetadataSuggestionRequest request,
        CancellationToken cancellationToken);
}

/// <summary>Catalog information available before a provider ID is known.</summary>
/// <param name="Title">Title of the catalog entry.</param>
/// <param name="Year">Known release year, if available.</param>
/// <param name="MediaType">Known work type (for example movie or series), if available.</param>
/// <param name="IsAnime">Positive or negative classification, or null when unknown.</param>
public sealed record OnlineMetadataSuggestionRequest(string Title, int? Year = null, string? MediaType = null,
    bool? IsAnime = null);

/// <summary>One possible provider record.</summary>
/// <param name="ProviderId">Stable ID in the format expected by the provider's direct lookup.</param>
/// <param name="Title">Display title.</param>
/// <param name="Details">Distinguishing information, such as a year or work type, when available.</param>
/// <param name="IsExactTitleMatch">Whether the provider title matches the requested title exactly after normalization.</param>
public sealed record OnlineMetadataCandidate(string ProviderId, string Title, string? Details,
    bool IsExactTitleMatch);
