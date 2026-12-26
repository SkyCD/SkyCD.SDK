using SkyCD.SDK.Localization.AutomaticTranslation;
using Xunit;

namespace SkyCD.SDK.Tests.Localization;

public sealed class AutomaticTranslationMethodTests
{
    [Fact]
    public void ExistingMethodConstructionLeavesIconEmpty()
    {
        var method = new AutomaticTranslationMethod("free", "Free");
        var (id, name) = method;

        Assert.Equal("free", id);
        Assert.Equal("Free", name);
        Assert.Empty(method.Icon);
    }

    [Fact]
    public void MethodsFromOneProviderCanSupplyDifferentArtwork()
    {
        var freeIcon = "<svg xmlns='http://www.w3.org/2000/svg'><circle cx='8' cy='8' r='8'/></svg>"u8.ToArray();
        var proIcon = "<svg xmlns='http://www.w3.org/2000/svg'><rect width='16' height='16'/></svg>"u8.ToArray();

        var free = new AutomaticTranslationMethod("free", "Free") { Icon = freeIcon };
        var pro = new AutomaticTranslationMethod("pro", "Pro") { Icon = proIcon };

        Assert.Equal(freeIcon, free.Icon);
        Assert.Equal(proIcon, pro.Icon);
    }
}
