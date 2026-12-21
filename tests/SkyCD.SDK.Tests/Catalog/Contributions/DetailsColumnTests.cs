using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using SkyCD.SDK.Catalog.Contributions.Columns;
using SkyCD.SDK.Catalog.Contributions.Columns.Exceptions;
using SkyCD.SDK.Catalog.Items;
using Xunit;

namespace SkyCD.SDK.Tests.Catalog.Contributions;

public sealed class DetailsColumnTests
{
    [Fact]
    public void ContributionDisplaysValuesAndBuildsComposableFilters()
    {
        IDetailsColumn column = new NameColumn();
        var files = new[]
        {
            new CatalogItem("1", "Report", CatalogItemKind.File),
            new CatalogItem("2", "Report", CatalogItemKind.Folder),
            new CatalogItem("3", "Photo", CatalogItemKind.File)
        };

        Assert.Equal("Report", column.GetValue(files[0]));
        Assert.True(column.IsVisibleInDetails);
        Assert.Equal([CatalogComparisonMethod.Equals], column.SupportedExpressions);
        var filter = column.BuildFilter(CatalogComparisonMethod.Equals, "Report");
        Assert.NotNull(filter);
        Assert.Equal("1", Assert.Single(files.AsQueryable()
            .Where(item => item.Kind == CatalogItemKind.File)
            .Where(filter)).Id);
        Assert.Throws<UnsupportedCatalogComparisonException>(() =>
            column.BuildFilter(CatalogComparisonMethod.GreaterThan, "Report"));
    }

    private sealed class NameColumn : IDetailsColumn
    {
        public string Key => "name";
        public string Title => "Name";
        public int Order => 0;
        public IReadOnlyCollection<CatalogComparisonMethod> SupportedExpressions => [CatalogComparisonMethod.Equals];
        public string? GetValue(CatalogItem item) => item.Name;

        public Expression<Func<CatalogItem, bool>> BuildFilter(CatalogComparisonMethod comparisonMethod, string searchTerm) =>
            comparisonMethod == CatalogComparisonMethod.Equals
                ? item => item.Name == searchTerm
                : throw new UnsupportedCatalogComparisonException(comparisonMethod);
    }
}
