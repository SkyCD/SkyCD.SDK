using SkyCD.SDK.Capabilities.Catalog;
using SkyCD.SDK.Models;
using Xunit;

namespace SkyCD.SDK.Tests;

public sealed class CatalogItemDecorationTests
{
    [Fact]
    public void Decoration_CarriesBadgeMetadataAndEvaluatesSupportForEachItem()
    {
        var decoration = new CatalogItemDecoration(
            item => item.Kind == CatalogItemKind.File,
            "Loan", "↗", "Borrowed", true);

        Assert.True(decoration.IsSupported(new CatalogItem("file", "File", CatalogItemKind.File)));
        Assert.False(decoration.IsSupported(new CatalogItem("folder", "Folder", CatalogItemKind.Folder)));
        Assert.Equal("Loan", decoration.BadgeText);
        Assert.Equal("↗", decoration.BadgeIcon);
        Assert.Equal("Borrowed", decoration.Tooltip);
        Assert.True(decoration.Attention);
    }
}
