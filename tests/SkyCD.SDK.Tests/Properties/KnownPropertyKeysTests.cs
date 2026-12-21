using SkyCD.SDK.Properties;
using Xunit;

namespace SkyCD.SDK.Tests.Properties;

public sealed class KnownPropertyKeysTests
{
    [Fact]
    public void RightsKeyHasStableCatalogName() =>
        Assert.Equal("rights", KnownPropertyKeys.Rights);
}
