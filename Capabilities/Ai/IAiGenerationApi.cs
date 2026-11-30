using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SkyCD.SDK.Capabilities.Ai;

/// <summary>Discovers configured models and agents and sends requests to a selected target.</summary>
public interface IAiGenerationApi
{
    /// <summary>Reports available targets using local configuration and previously discovered capabilities.</summary>
    IReadOnlyList<AiGenerationTarget> GetTargets();

    /// <summary>Generates ordered output parts in the requested media types.</summary>
    /// <remarks>
    /// Reject unsupported requests before sending their inputs. Process only explicit input and do not
    /// attach host files, catalog context, or host tools.
    /// </remarks>
    Task<IReadOnlyList<AiContent>> GenerateAsync(AiGenerationRequest request, CancellationToken cancellationToken = default);
}
