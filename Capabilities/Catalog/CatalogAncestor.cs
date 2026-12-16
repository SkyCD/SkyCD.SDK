namespace SkyCD.SDK.Capabilities.Catalog;

/// <summary>One ancestor of a record in the original catalog hierarchy.</summary>
public sealed record CatalogAncestor(string Name, CatalogRecordKind Kind, bool IsRoot);
