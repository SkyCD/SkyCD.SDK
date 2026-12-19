using System;
using SkyCD.SDK.Models;

namespace SkyCD.SDK.Capabilities.Catalog;

/// <summary>
/// A details-list column contributed by a plugin. <see cref="SelectValue"/> is invoked once per entry
/// during projection; a null result renders as blank. <see cref="Order"/> breaks ties across contributors.
/// </summary>
public sealed record DetailsColumnContribution(
    string Key,
    string Title,
    int Order,
    Func<CatalogItem, string?> SelectValue);
