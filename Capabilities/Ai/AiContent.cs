using System;

namespace SkyCD.SDK.Capabilities.Ai;

/// <summary>One explicitly supplied or generated content part.</summary>
public abstract record AiContent
{
    private AiContent() { }

    /// <summary>A textual content part. Use a specific MIME type for structured text.</summary>
    public sealed record Text(string Value, string MediaType = "text/plain") : AiContent;

    /// <summary>In-memory content identified by a MIME type.</summary>
    /// <param name="MediaType">The MIME type of the bytes.</param>
    /// <param name="Data">The content bytes. Callers keep the backing memory unchanged during the request.</param>
    /// <param name="Name">An optional display filename.</param>
    public sealed record Binary(string MediaType, ReadOnlyMemory<byte> Data, string? Name = null) : AiContent;
}
