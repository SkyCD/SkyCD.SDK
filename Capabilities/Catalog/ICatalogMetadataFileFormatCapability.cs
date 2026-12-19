namespace SkyCD.SDK.Capabilities.Catalog;

/// <summary>Marks a file format writer that preserves catalog-wide metadata in its output.</summary>
/// <remarks>
/// Catalog metadata travels as catalog properties. The host reports catalog property loss for writers
/// that do not declare this capability.
/// </remarks>
public interface ICatalogMetadataFileFormatCapability : IPluginCapability
{
}
