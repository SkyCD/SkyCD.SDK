using System;
using System.Threading.Tasks;

namespace SkyCD.SDK.Capabilities.Ui;

/// <summary>
/// A request to show a plugin-built control inside a host-owned dialog window. <see cref="CreateContent"/>
/// returns an embeddable control (never a Window), matching the <c>PluginConfigurationPage</c> precedent, so
/// the host owns window chrome, modality and disposal and a headless host can decline to render.
/// </summary>
public sealed record HostWindowRequest(
    string Title,
    int Width,
    int Height,
    Func<object> CreateContent);

/// <summary>
/// Shows plugin UI in a host-managed window. A public capability constructor can request this service
/// as its sole parameter. Headless hosts supply a service that declines to open windows.
/// </summary>
public interface IHostDialogService
{
    /// <summary>Shows the plugin content modally in a host window and completes when the window closes.</summary>
    Task ShowAsync(HostWindowRequest request);

    /// <summary>Shows a standard question. Returns Cancel when the host cannot show a dialog.</summary>
    Task<QuestionResult> AskAsync(QuestionRequest request) => Task.FromResult(QuestionResult.Cancel);
}
