using System;

namespace SkyCD.SDK.UI.StatusBar;

/// <summary>A status-bar progress operation. Dispose to clear it and restore the previous display.</summary>
/// <remarks>Report values from zero to the supplied maximum. Indeterminate operations ignore reports.</remarks>
public interface IStatusBarProgress : IProgress<double>, IDisposable
{
}
