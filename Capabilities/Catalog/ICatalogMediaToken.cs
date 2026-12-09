namespace SkyCD.SDK.Capabilities.Catalog;

/// <summary>
/// A host-issued handle for mutations by a live source within its registered folder.
/// The host revokes the handle when the source unregisters or the catalog changes.
/// </summary>
public interface ICatalogMediaToken;
