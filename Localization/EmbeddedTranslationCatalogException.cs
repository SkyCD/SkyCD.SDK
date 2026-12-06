using System;

namespace SkyCD.SDK.Localization;

/// <summary>Raised when an embedded translation catalog cannot be served.</summary>
public sealed class EmbeddedTranslationCatalogException(string detail)
    : InvalidOperationException($"Embedded translation catalog error: {detail}.");
