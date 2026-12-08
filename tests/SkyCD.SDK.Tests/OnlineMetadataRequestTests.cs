using System.Collections.Generic;
using SkyCD.SDK.Capabilities.Media;
using Xunit;

namespace SkyCD.SDK.Tests;

public sealed class OnlineMetadataRequestTests
{
    [Fact]
    public void SourceIdentifierCanBeTheOnlyLookupInput()
    {
        var request = new OnlineMetadataRequest(null, null, "en");
        Assert.False(request.HasLookup);
        Assert.True((request with
        {
            SourceIdentifiers = new Dictionary<string, string> { ["imdb"] = "tt0133093" }
        }).HasLookup);
    }

    [Theory]
    [InlineData("https://example.org/books", true)]
    [InlineData("http://catalog.EXAMPLE.ORG:8080/", true)]
    [InlineData("https://example.net/", true)]
    [InlineData("https://notexample.org/", false)]
    [InlineData("https://example.org.other.net/", false)]
    [InlineData("https://example.org@other.net/", false)]
    [InlineData("ftp://example.org/", false)]
    [InlineData("//example.org/books", false)]
    [InlineData(null, false)]
    public void MatchesHostChecksHttpDomainsAndSubdomains(string? url, bool expected) =>
        Assert.Equal(expected, OnlineMetadataRequest.MatchesHost(url, "EXAMPLE.org", "example.net"));
}
