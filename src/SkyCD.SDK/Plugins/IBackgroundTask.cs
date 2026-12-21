using System.Threading;
using System.Threading.Tasks;

namespace SkyCD.SDK.Plugins;

/// <summary>A standalone worker executed by the application's background host.</summary>
/// <remarks>Implement this on a separate class from plugin capabilities.</remarks>
public interface IBackgroundTask
{
    /// <summary>
    /// Seconds between runs, measured from the end of the last run, including failed runs.
    /// Use zero to run once per plugin load.
    /// </summary>
    int RescheduleInterval { get; }

    /// <summary>Runs the work until it completes, fails, or the host requests cancellation.</summary>
    Task RunAsync(CancellationToken cancellationToken);
}
