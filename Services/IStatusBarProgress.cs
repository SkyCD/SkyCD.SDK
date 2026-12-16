using System;

namespace SkyCD.SDK.Services;

/// <summary>A status-bar progress operation. Dispose to clear it and restore the previous display.</summary>
/// <remarks>Report fractions from 0 to 1.</remarks>
public interface IStatusBarProgress : IProgress<double>, IDisposable
{
}
