using System.Collections.Generic;
using System.Text.Json;
using SkyCD.SDK.Capabilities.Properties;
using Xunit;

namespace SkyCD.SDK.Tests;

public sealed class PropertiesCollectionTests
{
    [Fact]
    public void CollectingWritesKeepLongerTextFirstNumberAndMergedTags()
    {
        IDictionary<string, object?> properties = new PropertiesCollection(collecting: true);

        properties[KnownPropertyKeys.Comment] = "small";
        properties[KnownPropertyKeys.Comment] = " longer\0 text ";
        properties[KnownPropertyKeys.Comment] = " ";
        properties[KnownPropertyKeys.Rating] = 0;
        properties[KnownPropertyKeys.Rating] = 2;
        properties[KnownPropertyKeys.Rating] = 5L;
        properties[KnownPropertyKeys.Tags] = "Archive; photos";
        properties[KnownPropertyKeys.Tags] = "PHOTOS, video";
        properties["Count"] = 0;
        properties["Count"] = 10;
        properties["Missing"] = null;

        Assert.Equal("longer text", properties[KnownPropertyKeys.Comment]);
        Assert.Equal(2L, properties[KnownPropertyKeys.Rating]);
        Assert.Equal("Archive; photos; video", properties[KnownPropertyKeys.Tags]);
        Assert.Equal(0, properties["Count"]);
        Assert.False(properties.ContainsKey("Missing"));
    }

    [Fact]
    public void CollectingWritesCanReplaceMimeTypeWithAShorterValue()
    {
        var properties = new PropertiesCollection(collecting: true)
        {
            [KnownPropertyKeys.MimeType] = "application/octet-stream"
        };

        properties[KnownPropertyKeys.MimeType] = "video/mp4";
        properties[KnownPropertyKeys.MimeType] = " ";

        Assert.Equal("video/mp4", properties[KnownPropertyKeys.MimeType]);
    }

    [Fact]
    public void EditingWritesAndJsonRoundTripPreserveExplicitNull()
    {
        var properties = new PropertiesCollection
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
