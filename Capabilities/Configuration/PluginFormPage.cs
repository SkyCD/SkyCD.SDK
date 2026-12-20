using System;
using System.Threading;
using System.Threading.Tasks;

namespace SkyCD.SDK.Capabilities.Configuration;

/// <summary>
/// One dynamic setup-form draft whose accepted values are text field values. Use
/// <see cref="IPluginConfigurationPage{TSettings}"/> for typed plugin settings pages.
/// </summary>
public sealed class PluginFormPage(
    Func<object> createContent,
    Func<CancellationToken, Task<PluginFormResult>> acceptAsync,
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

    /// <summary>Validates and snapshots the form without saving it.</summary>
    public Task<PluginFormResult> AcceptAsync(CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        cancellationToken.ThrowIfCancellationRequested();
        return acceptAsync(cancellationToken);
    }

    /// <summary>Releases resources without accepting the form.</summary>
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
