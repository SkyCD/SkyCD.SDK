using SkyCD.SDK.Database.Catalog.Processing.Indexing;
using SkyCD.SDK.Database.Catalog.Properties;
using Xunit;

namespace SkyCD.SDK.Tests.Database.Catalog.Processing.Indexing;

public sealed class IndexWorkItemTests
{
    [Fact]
    public void WorkItemsHaveIndependentPropertyCollections()
    {
        var first = new IndexWorkItem("first", 0, _ => Task.FromResult<Stream>(new MemoryStream()));
        var second = new IndexWorkItem("second", 0, _ => Task.FromResult<Stream>(new MemoryStream()));

        first.Properties["title"] = "Example";
        first.Properties["nullable"] = null;

        Assert.Equal("Example", first.Properties.GetValue<string>("title"));
        Assert.True(first.Properties.ContainsKey("nullable"));
        Assert.Empty(second.Properties);
    }

    [Fact]
    public void WorkItemsAcceptTheSharedPropertyCollection()
    {
        var properties = new PropertiesCollection { ["size"] = 42L };
        var item = new IndexWorkItem("file", 42, _ => Task.FromResult<Stream>(new MemoryStream()))
        {
            Properties = properties
        };

        Assert.Same(properties, item.Properties);
        Assert.Equal(42L, item.Properties.GetValue<long>("size"));
    }
}
