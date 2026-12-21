using System;

namespace SkyCD.SDK.Database.Catalog.Queries.Exceptions;

/// <summary>The query does not expose an asynchronous sequence.</summary>
public sealed class CatalogQueryAsyncEnumerationNotSupportedException()
    : NotSupportedException("The query does not support asynchronous enumeration.");
