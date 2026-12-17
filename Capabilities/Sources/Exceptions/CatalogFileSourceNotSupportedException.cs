using System;

namespace SkyCD.SDK.Capabilities.Sources.Exceptions;

/// <summary>Indicates that a catalog file source does not serve a record.</summary>
public sealed class CatalogFileSourceNotSupportedException(string name)
    : NotSupportedException($"The file source does not support '{name}'.");
