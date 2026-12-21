using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Database.Catalog.Processing.Metadata.Gathering;

namespace SkyCD.SDK.Database.Catalog.Processing.Metadata.Suggestions;

/// <summary>Optional provider record suggestions for a metadata gatherer.</summary>
public interface IMetadataSuggestionsCapability : IMetadataGathererCapability
{
    /// <summary>The catalog property that holds a confirmed provider ID.</summary>
    string ProviderIdProperty { get; }

    /// <summary>Returns possible matches from the information available to the provider, without confirming a match.</summary>
    /// <param name="fileName">Cataloged file name.</param>
    /// <param name="properties">Available entry and captured metadata, keyed by catalog property name.</param>
    /// <param name="cancellationToken">Token for canceling the operation.</param>
    Task<IReadOnlyList<MetadataSuggestion>> SuggestAsync(string fileName,
        IReadOnlyDictionary<string, string> properties, CancellationToken cancellationToken);
}
