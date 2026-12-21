using System;
using System.Linq;
using SkyCD.SDK.Database.Catalog.Items;
using SkyCD.SDK.Database.Catalog.Queries;
using SkyCD.SDK.Database.Catalog.Queries.Exceptions;
using Xunit;

namespace SkyCD.SDK.Tests.Database.Catalog.Queries;

public sealed class CatalogQueryExtensionsTests
{
    [Fact]
    public void ToAsyncEnumerableRejectsSynchronousQueries()
    {
        var query = Array.Empty<CatalogItem>().AsQueryable();

        Assert.Throws<CatalogQueryAsyncEnumerationNotSupportedException>(() => query.ToAsyncEnumerable());
    }
}
