using System;
using System.Threading.Tasks;

namespace SkyCD.SDK.Services;

/// <summary>A host-supervised runtime process. Disposing this handle stops the process and prevents restarts.</summary>
public interface IRuntimeServiceHandle : IAsyncDisposable
{
    /// <summary>Completes when the service stops or exits successfully.</summary>
    Task Completion { get; }
}
