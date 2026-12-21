using SkyCD.SDK.Catalog.Contributions.Decorations;
using SkyCD.SDK.Catalog.Items;
using Xunit;

namespace SkyCD.SDK.Tests.Catalog.Contributions;

public sealed class CatalogItemDecorationTests
{
    [Fact]
    public void Decoration_CarriesBadgeMetadataAndEvaluatesSupportForEachItem()
    {
        ICatalogItemDecoration decoration = new FileDecoration();

        Assert.True(decoration.IsSupported(new CatalogItem("file", "File", CatalogItemKind.File)));
        Assert.False(decoration.IsSupported(new CatalogItem("folder", "Folder", CatalogItemKind.Folder)));
        Assert.Equal("Loan", decoration.BadgeText);
        Assert.Equal("↗", decoration.BadgeIcon);
        Assert.Equal("Borrowed", decoration.Tooltip);
        Assert.True(decoration.Attention);
    }

    private sealed class FileDecoration : ICatalogItemDecoration
    {
        public bool IsSupported(CatalogItem entry) => entry.Kind == CatalogItemKind.File;
        public string? BadgeText => "Loan";
        public string? BadgeIcon => "↗";
        public string? Tooltip => "Borrowed";
        public bool Attention => true;
    }
}
