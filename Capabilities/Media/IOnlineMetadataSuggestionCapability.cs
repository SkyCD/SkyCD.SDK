using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SkyCD.SDK.Capabilities.Media;

/// <summary>Optional provider record suggestions for a metadata gatherer.</summary>
public interface IOnlineMetadataSuggestionCapability : IMetadataGatherer
{
    /// <summary>The catalog property that holds a confirmed provider ID.</summary>
    string ProviderIdProperty { get; }

    /// <summary>Returns possible matches from the information available to the provider, without confirming a match.</summary>
    /// <param name="fileName">Cataloged file name.</param>
    /// <param name="properties">Available entry and captured metadata, keyed by catalog property name.</param>
    /// <param name="cancellationToken">Token for canceling the operation.</param>
    Task<IReadOnlyList<OnlineMetadataCandidate>> SuggestAsync(string fileName,
        IReadOnlyDictionary<string, string> properties, CancellationToken cancellationToken);
}

/// <summary>One possible provider record.</summary>
/// <param name="ProviderId">Stable ID in the format expected by the provider's direct lookup.</param>
/// <param name="Title">Display title.</param>
/// <param name="Details">Distinguishing information, such as a year or work type, when available.</param>
/// <param name="IsExactTitleMatch">Whether the provider title matches the requested title exactly after normalization.</param>
/// <param name="CanApplyAutomatically">Whether the provider considers this candidate safe to apply without confirmation.</param>
public sealed record OnlineMetadataCandidate(string ProviderId, string Title, string? Details,
    bool IsExactTitleMatch = false, bool CanApplyAutomatically = false);
