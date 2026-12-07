using System;
using System.Threading.Tasks;

namespace SkyCD.SDK.Capabilities.Ui;

/// <summary>
/// Shows plugin UI in a host-managed window. A public capability constructor can request this service
/// as its sole parameter. Headless hosts supply a service that declines to open windows.
/// </summary>
public interface IHostDialogService
{
    /// <summary>Shows the plugin content modally and returns the result of the button that closed it.</summary>
    /// <param name="title">The host window title.</param>
    /// <param name="width">The initial host window width.</param>
    /// <param name="height">The initial host window height.</param>
    /// <param name="createContent">Creates an embeddable control. It receives a callback that a closing button calls with its result.</param>
    /// <returns>The button result, or <see cref="QuestionResult.Cancel"/> when dismissed or unavailable.</returns>
    Task<QuestionResult> ShowAsync(string title, int width, int height,
        Func<Action<QuestionResult>, object> createContent);

    /// <summary>Shows a standard question. Returns Cancel when the host cannot show a dialog.</summary>
    Task<QuestionResult> AskAsync(QuestionRequest request) => Task.FromResult(QuestionResult.Cancel);
}
