using System.Text.Json;
using SkyCD.SDK.Capabilities.Properties;
using Xunit;

namespace SkyCD.SDK.Tests;

public sealed class PropertiesCollectionTests
{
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
