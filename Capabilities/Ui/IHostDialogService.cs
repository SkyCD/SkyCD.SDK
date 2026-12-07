using System;
using System.Threading.Tasks;

namespace SkyCD.SDK.Capabilities.Ui;

/// <summary>
/// A request to show a plugin-built control inside a host-owned dialog window.
/// <paramref name="CreateContent"/> receives a callback that a closing button calls with its stable ID.
/// The host owns window chrome, modality and disposal.
/// </summary>
public sealed record HostWindowRequest(
    string Title,
    int Width,
    int Height,
    Func<Action<string>, object> CreateContent);

/// <summary>
/// Shows plugin UI in a host-managed window. A public capability constructor can request this service
/// as its sole parameter. Headless hosts supply a service that declines to open windows.
/// </summary>
public interface IHostDialogService
{
    /// <summary>Shows the plugin content modally and returns the ID of the button that closed it.</summary>
    /// <returns>The button ID, or <see langword="null"/> when dismissed without a button or unavailable.</returns>
    Task<string?> ShowAsync(HostWindowRequest request);

    /// <summary>Shows a standard question. Returns Cancel when the host cannot show a dialog.</summary>
    Task<QuestionResult> AskAsync(QuestionRequest request) => Task.FromResult(QuestionResult.Cancel);
}
