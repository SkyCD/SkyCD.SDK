using System.Collections.Generic;

namespace SkyCD.SDK.Capabilities.Catalog;

/// <summary>
/// Result of one plugin post-import pass: user-facing warnings and how many entries the plugin acted on.
/// A null result means the plugin found nothing to do.
/// </summary>
public sealed record ImportOutcome(IReadOnlyList<string> Warnings, int AffectedEntries);
