using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.UI.Configuration;

namespace SkyCD.SDK.Catalog.Contributions.PropertiesTabs;

/// <summary>A per-entry Properties tab that optionally participates in the dialog's editing lifecycle.</summary>
/// <remarks>Read-only tabs and tabs with independent actions need only provide content. Editable tabs
/// override the change tracking, validation, commit and abort methods to manage their draft.</remarks>
public interface ICatalogItemPropertiesTabInstance : IPluginConfigurationPageInstance
{
    bool IConfigurationArea.IsChanged => false;

    Task<bool> IConfigurationArea.ValidateAsync(CancellationToken cancellationToken) => Task.FromResult(true);

    Task IPluginConfigurationPageInstance.CommitAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    Task IPluginConfigurationPageInstance.AbortAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
