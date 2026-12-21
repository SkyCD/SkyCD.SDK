using System.Text.Json;
using SkyCD.SDK.Database.Catalog.Properties;
using Xunit;

namespace SkyCD.SDK.Tests.Database.Catalog.Properties;

public sealed class PropertiesCollectionTests
{
    [Fact]
    public void TypedLookupReturnsTheStoredInstanceOrDefault()
    {
        var model = new object();
        var values = new System.Collections.Generic.Dictionary<string, object?>
        {
            ["model"] = model,
            ["count"] = 4,
            ["empty"] = null
        };
        var snapshot = new PropertiesCollection(values);
        var insensitive = new PropertiesCollection(new System.Collections.Generic.Dictionary<string, object?>(System.StringComparer.OrdinalIgnoreCase) { ["Title"] = "Test" });
        Assert.Equal("Test", insensitive.GetValue<string>("title"));
        Assert.Same(model, snapshot.GetValue<object>("model"));
        Assert.Equal(4, snapshot.GetValue<int>("count"));
        Assert.Null(snapshot.GetValue<string>("model"));
        Assert.Null(snapshot.GetValue<object>("empty"));
        Assert.Null(snapshot.GetValue<object>("missing"));

        IPropertiesCollection editable = new PropertiesCollection { ["model"] = model };
        Assert.Same(model, editable.GetValue<object>("model"));
        Assert.Null(editable.GetValue<string>("model"));
    }

    [Fact]
    public void EditingWritesAndJsonRoundTripPreserveExplicitNull()
    {
        IPropertiesCollection properties = new PropertiesCollection
        {
            [KnownPropertyKeys.Comment] = "before"
        };
        properties[KnownPropertyKeys.Comment] = null;

        var restored = JsonSerializer.Deserialize<PropertiesCollection>(JsonSerializer.Serialize(properties));

        Assert.NotNull(restored);
        Assert.True(restored.ContainsKey(KnownPropertyKeys.Comment));
        Assert.Null(restored[KnownPropertyKeys.Comment]);
    }
}
