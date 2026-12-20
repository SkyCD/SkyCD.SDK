namespace SkyCD.SDK.Capabilities.Sources;

/// <summary>Host-owned configuration and target details for a live source setup session.</summary>
public interface ILiveSourceConfigurationContext
{
    /// <summary>Gets the selected folder type ID from the source's supported folder types.</summary>
    string FolderType { get; }

    /// <summary>Gets the current catalog path, or null if the catalog has no saved path.</summary>
    string? CatalogPath { get; }

    /// <summary>Gets the target parent ID, or null for the catalog root.</summary>
    string? CatalogParentId { get; }

    /// <summary>Gets the initial configuration or assigns the validated configuration when the area commits.</summary>
    /// <remarks>May be null for a new folder. A supplied model must match the source's
    /// <see cref="ILiveSource.ConfigurationModelType"/>. The host persists the submitted model when the folder is created.</remarks>
    ILiveSourceConfigurationModel? Configuration { get; set; }
}
