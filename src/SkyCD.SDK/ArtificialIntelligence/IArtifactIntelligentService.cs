using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.ArtificialIntelligence.Exceptions.Connection;
using SkyCD.SDK.ArtificialIntelligence.Models;

namespace SkyCD.SDK.ArtificialIntelligence;

/// <summary>Provides the AI services configured in the host to plugin constructors.</summary>
public interface IArtifactIntelligentService
{
    /// <summary>Reads a snapshot of available services keyed by their host-qualified IDs without contacting their backends.</summary>
    IReadOnlyDictionary<string, IArtificialIntelligenceService> AvailableServices { get; }

    /// <summary>Sends a request using the currently available service identified by <paramref name="aiServiceId"/>.</summary>
    /// <exception cref="AiTargetUnavailableException">The ID no longer identifies an available service.</exception>
    Task<AIResponse> AskAsync(string aiServiceId, string text, string? instructions = null, AttachedFile[]? files = null,
        CancellationToken cancellationToken = default);
}
