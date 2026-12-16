using System;

namespace SkyCD.SDK.Services;

/// <summary>Temporarily displays plugin activity in the desktop status bar.</summary>
public interface IStatusBarService
{
    /// <summary>Shows text until the returned handle is disposed.</summary>
    IDisposable ShowMessage(string text);

    /// <summary>Shows a progress bar until the returned handle is disposed.</summary>
    /// <param name="maximum">A finite positive total, or null for indeterminate progress.</param>
    /// <param name="text">Optional text shown beside the progress bar.</param>
    IStatusBarProgress ShowProgress(double? maximum = null, string? text = null);
}
