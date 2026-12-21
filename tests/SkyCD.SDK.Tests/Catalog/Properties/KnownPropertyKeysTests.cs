using SkyCD.SDK.Catalog.Properties;
using Xunit;

namespace SkyCD.SDK.Tests.Catalog.Properties;

public sealed class KnownPropertyKeysTests
{
    [Fact]
    public void RightsKeyHasStableCatalogName() =>
        Assert.Equal("rights", KnownPropertyKeys.Rights);
}
