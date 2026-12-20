using System;
using System.Threading;
using System.Threading.Tasks;

namespace SkyCD.SDK.Capabilities.Configuration;

/// <summary>An editable, isolated instance of a plugin configuration page for one Options session.</summary>
/// <remarks>The host accesses the instance's content on its UI thread and can validate and commit it without
/// requiring a view in headless mode. The host validates every changed instance before committing any changed
/// instance, aborts uncommitted changes on cancellation, and disposes each instance on close.</remarks>
public interface IPluginConfigurationPageInstance : IDisposable
{
    /// <summary>Gets the instance's cached, embeddable UI control. In the desktop host this is an Avalonia Control.</summary>
    object Content { get; }

    /// <summary>Gets whether the instance contains changes that have not been committed.</summary>
    bool IsChanged { get; }

    /// <summary>Validates the instance without persisting settings or mutating running capabilities.</summary>
    Task<PluginConfigurationValidationResult> ValidateAsync(CancellationToken cancellationToken = default);

    /// <summary>Persists the validated changes to the owning plugin's database and clears the changed state after a successful save.</summary>
    Task CommitAsync(CancellationToken cancellationToken = default);

    /// <summary>Reverts uncommitted changes and releases any resources reserved for them. Isolated instances can use the default implementation.</summary>
    Task AbortAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
}
