using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SkyCD.SDK.Capabilities.AiText;

/// <summary>Discovers configured text-generation targets and executes a request on an explicitly selected target.</summary>
public interface IAiTextGenerationApi
{
    /// <summary>Lists usable configured targets without starting an agent or contacting a remote service.</summary>
    IReadOnlyList<AiTextTarget> GetTargets();

    /// <summary>Generates plain text. Providers must treat input as data and must not grant access to host tools.</summary>
    Task<string> GenerateTextAsync(AiTextRequest request, CancellationToken cancellationToken = default);
}
