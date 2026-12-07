using SkyCD.SDK.Services;
using Xunit;

namespace SkyCD.SDK.Tests;

public sealed class UnavailablePluginIconResolverTests
{
    [Fact]
    public void SharedResolverReportsUnavailableArtwork()
    {
        Assert.Same(UnavailablePluginIconResolver.Instance, UnavailablePluginIconResolver.Instance);
        Assert.Throws<PluginIconResolutionException>(() => UnavailablePluginIconResolver.Instance.ResolveEmoji("🌐"));
        Assert.Throws<PluginIconResolutionException>(() => UnavailablePluginIconResolver.Instance.ResolveImage([1]));
    }
}
