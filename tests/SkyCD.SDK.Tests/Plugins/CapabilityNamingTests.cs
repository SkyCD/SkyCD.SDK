using SkyCD.SDK.Plugins;
using Xunit;

namespace SkyCD.SDK.Tests.Plugins;

public sealed class CapabilityNamingTests
{
    [Fact]
    public void AllPluginCapabilitiesUseTheCapabilitySuffix()
    {
        var marker = typeof(IPluginCapability);
        var capabilities = marker.Assembly.GetExportedTypes()
            .Where(type => type.IsInterface && marker.IsAssignableFrom(type));

        Assert.NotEmpty(capabilities);
        Assert.All(capabilities, type => Assert.EndsWith("Capability", type.Name));
    }
}
