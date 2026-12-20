using System;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Models;

namespace SkyCD.SDK.Capabilities.Configuration;

/// <summary>
/// One Options-session draft. The desktop host accesses Content on its UI thread; headless hosts
/// can read the draft without creating UI. Neither creation nor acceptance may persist settings
/// or mutate running capabilities. The host owns persistence and disposes the page on close.
/// </summary>
public abstract class PluginConfigurationPage(
    Func<object> createContent,
    Func<CancellationToken, Task<PluginConfigurationResult>> acceptAsync,
    Action? dispose = null) : IDisposable
{
    private object? content;
    private bool disposed;

    /// <summary>Gets the cached embeddable Avalonia Control (never a Window) in the desktop host.</summary>
    public object Content
    {
        get
        {
            ObjectDisposedException.ThrowIf(disposed, this);
            return content ??= createContent();
        }
    }

    /// <summary>Validates and snapshots the draft without saving it. May be called again after a failed Save.</summary>
    public Task<PluginConfigurationResult> AcceptAsync(CancellationToken cancellationToken = default)
    {
        EnsureCanAccept(cancellationToken);
        return acceptAsync(cancellationToken);
    }

    /// <summary>Checks that the draft is still available for acceptance.</summary>
    protected void EnsureCanAccept(CancellationToken cancellationToken)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        cancellationToken.ThrowIfCancellationRequested();
    }

    /// <summary>Releases resources without accepting the draft.</summary>
    public void Dispose()
    {
        if (disposed) return;
        disposed = true;
        var ownedContent = content;
        content = null;
        try { dispose?.Invoke(); }
        finally { (ownedContent as IDisposable)?.Dispose(); }
    }
}

/// <summary>An Options-session draft with a strongly typed settings model.</summary>
/// <typeparam name="TSettings">The typed settings model persisted for this plugin.</typeparam>
public sealed class PluginConfigurationPage<TSettings>(
    Func<object> createContent,
    Func<CancellationToken, Task<PluginConfigurationResult<TSettings>>> acceptAsync,
    Action? dispose = null) : PluginConfigurationPage(createContent,
        async token => await acceptAsync(token).ConfigureAwait(false), dispose)
    where TSettings : class, IModel, new()
{
    /// <summary>Validates and snapshots the typed draft without saving it.</summary>
    public new Task<PluginConfigurationResult<TSettings>> AcceptAsync(CancellationToken cancellationToken = default)
    {
        EnsureCanAccept(cancellationToken);
        return acceptAsync(cancellationToken);
    }
}
