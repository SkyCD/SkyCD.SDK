using System.Collections.Generic;

namespace SkyCD.SDK.Capabilities.Ai;

/// <summary>A generation request with ordered content parts.</summary>
/// <param name="TargetId">An explicit target selected from the corresponding API.</param>
/// <param name="Instructions">Task instructions supplied by the requesting plugin.</param>
/// <param name="Input">Untrusted content to process as data.</param>
/// <param name="OutputMediaTypes">Acceptable concrete output MIME types, in preference order.</param>
public sealed record AiGenerationRequest(
    string TargetId,
    string Instructions,
    IReadOnlyList<AiContent> Input,
    IReadOnlyList<string> OutputMediaTypes);
