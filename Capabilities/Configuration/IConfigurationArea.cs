using System;
using System.Threading;
using System.Threading.Tasks;

namespace SkyCD.SDK.Capabilities.Configuration;

/// <summary>An editable, isolated configuration area for one host configuration session.</summary>
/// <remarks>The host accesses the area's content on its UI thread and can validate it without requiring a
/// view in headless mode. The host disposes the area when its configuration session ends.</remarks>
public interface IConfigurationArea : IDisposable
{
    /// <summary>Gets the area's cached, embeddable UI control. In the desktop host this is an Avalonia Control.</summary>
    object Content { get; }

    /// <summary>Gets whether the area contains changes relative to its initial or last saved state.</summary>
    bool IsChanged { get; }

    /// <summary>Validates the area and updates its own validation errors without persisting settings or mutating running capabilities.</summary>
    /// <returns>True when the area can be accepted; otherwise false.</returns>
    Task<bool> ValidateAsync(CancellationToken cancellationToken = default);
}
