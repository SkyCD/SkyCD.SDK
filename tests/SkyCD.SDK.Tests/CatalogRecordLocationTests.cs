using System.Collections.Generic;
using System.Text.Json;
using SkyCD.SDK.Capabilities.Catalog;
using SkyCD.SDK.Capabilities.Properties;
using Xunit;

namespace SkyCD.SDK.Tests;

public sealed class CatalogRecordLocationTests
{
    [Fact]
    public void ReadsTypedLocationBeforeAndAfterCatalogRecordRoundTrip()
    {
        var location = new ItemLocation { SourceId = "rack-1", Name = "Archive", Floor = "2", IsGeographic = false };
        var record = new CatalogRecord("item", "Item", CatalogRecordKind.File)
        {
            Properties = new Dictionary<string, object?> { [KnownPropertyKeys.ItemLocation] = location }
        };

        Assert.Same(location, Assert.IsType<ItemLocation>(record.Properties[KnownPropertyKeys.ItemLocation]));

        var json = JsonSerializer.Serialize(record, JsonSerializerOptions.Web);
        var restored = JsonSerializer.Deserialize<CatalogRecord>(json, JsonSerializerOptions.Web);

        Assert.NotNull(restored);
        Assert.Equal(location, Assert.IsType<ItemLocation>(restored.Properties[KnownPropertyKeys.ItemLocation]));
    }

    [Fact]
    public void MalformedLocationRemainsAvailableAsRawData()
    {
        const string json = """
            {"id":"entry","name":"Entry","kind":0,"properties":{"skycd.item_location":{"latitude":"unknown"}}}
            """;
        var record = JsonSerializer.Deserialize<CatalogRecord>(json, JsonSerializerOptions.Web);

        Assert.NotNull(record);
        Assert.IsType<JsonElement>(record.Properties[KnownPropertyKeys.ItemLocation]);
    }
}
