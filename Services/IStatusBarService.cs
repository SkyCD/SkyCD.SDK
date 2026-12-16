using System;

namespace SkyCD.SDK.Services;

/// <summary>Temporarily displays plugin activity in the desktop status bar.</summary>
public interface IStatusBarService
{
    /// <summary>Shows text until the returned handle is disposed.</summary>
    IDisposable ShowText(string text);

    /// <summary>Shows a progress bar until the returned handle is disposed.</summary>
    IStatusBarProgress ShowProgress(string? text = null);
}
