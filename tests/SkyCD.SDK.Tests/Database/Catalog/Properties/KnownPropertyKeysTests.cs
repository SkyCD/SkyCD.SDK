using SkyCD.SDK.Database.Catalog.Properties;
using Xunit;

namespace SkyCD.SDK.Tests.Database.Catalog.Properties;

public sealed class KnownPropertyKeysTests
{
    [Fact]
    public void RightsKeyHasStableCatalogName() =>
        Assert.Equal("rights", KnownPropertyKeys.Rights);
}
