using System;

namespace SkyCD.SDK.Capabilities.Accounts;

/// <summary>A downloadable installer or supporting file for an owned product.</summary>
public sealed record AccountCatalogDownload(string Label, Uri Url, bool IsInstaller);
