using System.Collections.Generic;
using System.Text.Json;
using SkyCD.SDK.Capabilities.Catalog;
using SkyCD.SDK.Capabilities.Properties;
using Xunit;

namespace SkyCD.SDK.Tests;

public sealed class ItemLocationPropertiesTests
{
    [Fact]
    public void ReadsTypedLocationBeforeAndAfterCatalogRecordRoundTrip()
    {
        var location = new ItemLocation { SourceId = "rack-1", Name = "Archive", Floor = "2", IsGeographic = false };
        var record = new CatalogRecord("item", "Item", CatalogRecordKind.File)
        {
            Properties = new Dictionary<string, object?> { [KnownPropertyKeys.ItemLocation] = location }
        };

        Assert.Same(location, record.Properties.GetItemLocation());

        var json = JsonSerializer.Serialize(record, JsonSerializerOptions.Web);
        var restored = JsonSerializer.Deserialize<CatalogRecord>(json, JsonSerializerOptions.Web);

        Assert.NotNull(restored);
        Assert.Equal(location, restored.Properties.GetItemLocation());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ReadsLocationFromMaterializedJsonProperties(bool usePropertiesCollection)
    {
        IDictionary<string, object?> fields = usePropertiesCollection
            ? new PropertiesCollection()
            : new Dictionary<string, object?>();
        fields["name"] = "Archive";
        fields["latitude"] = 54L;
        IPropertiesCollection properties = new PropertiesCollection
        {
            [KnownPropertyKeys.ItemLocation] = fields
        };

        Assert.Equal(new ItemLocation { Name = "Archive", Latitude = 54 }, properties.GetItemLocation());
    }

    [Fact]
    public void ReturnsNullForMissingOrMalformedLocation()
    {
        var properties = new PropertiesCollection();
        Assert.Null(properties.GetItemLocation());

        using var malformed = JsonDocument.Parse("""{"latitude":"unknown"}""");
        properties[KnownPropertyKeys.ItemLocation] = malformed.RootElement;
        Assert.Null(properties.GetItemLocation());
    }
}
