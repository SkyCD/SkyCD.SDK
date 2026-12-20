using System.Text.Json;
using SkyCD.SDK.Models;
using SkyCD.SDK.Models.Search;
using Xunit;

namespace SkyCD.SDK.Tests;

public sealed class CatalogSearchQueryJsonTests
{
    [Fact]
    public void ReadsLegacyVersionOneQueryWithoutChangingPredicates()
    {
        const string json = """
            {"version":1,"sortKey":"Name","sortDescending":false,"scope":{"rootId":"folder","includeDescendants":false,"immediateChildrenOnly":true,"types":["File"]},"root":{"combination":"All","predicates":[],"groups":[{"combination":"Any","predicates":[{"field":"Contributed","operator":"Equals","key":"rating","value":5,"values":null},{"field":"QuickFind","operator":"Contains","key":null,"value":"photo","values":null}],"groups":[]}]},"skip":0,"take":200,"duplicateFilter":"None","hashAlgorithm":"None"}
            """;
        var query = CatalogSearchQueryJson.Deserialize(json);
        Assert.Equal(AdvancedFindSortKey.Name, query.SortKey);
        Assert.Equal("folder", query.Scope.RootId);
        Assert.True(query.Scope.ImmediateChildrenOnly);
        Assert.Equal(CatalogItemKind.File, Assert.Single(query.Scope.Types!));
        var group = Assert.Single(query.Root.Groups);
        Assert.Equal(CatalogQueryCombination.Any, group.Combination);
        Assert.Equal(AdvancedCatalogField.Contributed, group.Predicates[0].Field);
        Assert.Equal("rating", group.Predicates[0].Key);
        Assert.Equal(5L, Assert.IsType<long>(group.Predicates[0].Value));
        Assert.Equal("photo", group.Predicates[1].Value);
        Assert.Equal(json, CatalogSearchQueryJson.Serialize(query));
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("{\"version\":2,\"scope\":{},\"root\":{}}")]
    [InlineData("{\"version\":1,\"scope\":null,\"root\":{}}")]
    public void RejectsUnsupportedOrMalformedQueries(string json) =>
        Assert.Throws<JsonException>(() => CatalogSearchQueryJson.Deserialize(json));
}
