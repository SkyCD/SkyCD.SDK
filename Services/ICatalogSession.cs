using System;
using SkyCD.SDK.Capabilities.Catalog;

namespace SkyCD.SDK.Services;

/// <summary>Exposes the lifecycle of the catalog being edited in the host.</summary>
public interface ICatalogSession
{
    /// <summary>True when the host has an active catalog, including an unsaved catalog.</summary>
    bool IsOpen { get; }

    /// <summary>Occurs when the active catalog opens, closes, or changes its saved path.</summary>
    event EventHandler? Changed;

    /// <summary>Adds a status to the active catalog if the same status has not been defined.</summary>
    /// <remarks>Existing definitions are preserved. The operation has no effect when no catalog is open.</remarks>
    void EnsureStatus(CatalogStatusDefinition status);
}
