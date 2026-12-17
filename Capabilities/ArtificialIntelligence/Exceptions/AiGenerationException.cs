using System;

namespace SkyCD.SDK.Capabilities.ArtificialIntelligence.Exceptions;

/// <summary>Base class for failures reported by an AI service.</summary>
public abstract class AiGenerationException : InvalidOperationException
{
    /// <summary>Creates a failure with a safe message and optional underlying cause.</summary>
    protected AiGenerationException(string message, Exception? inner = null) : base(message, inner)
    {
    }
}
