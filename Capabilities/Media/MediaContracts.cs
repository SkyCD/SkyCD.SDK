using System;
using System.Collections.Generic;

namespace SkyCD.SDK.Capabilities.Media;

/// <summary>File provider matching, selection priority, and declared output properties.</summary>
/// <param name="SchemaId">Stable provider-local identity used by the metadata cache.</param>
/// <param name="SchemaVersion">Positive version used by the metadata cache.</param>
/// <param name="PropertyKeys">Stable output keys in display order.</param>
/// <param name="Units">Optional unit symbols by declared key, such as s or px.</param>
public sealed record MediaDescriptor(string SchemaId, int SchemaVersion, IReadOnlyList<string> PropertyKeys,
    IReadOnlyDictionary<string, string>? Units = null)
{
    /// <summary>Supported file extensions, including the leading dot. A wildcard matches any extension.</summary>
    public IReadOnlyList<string> Extensions { get; init; } = [];

    /// <summary>Supported MIME types. A wildcard matches any MIME type.</summary>
    public IReadOnlyList<string> ContentTypes { get; init; } = [];

    /// <summary>Descending selection priority.</summary>
    public int Priority { get; init; }

    /// <summary>Whether the provider runs only when explicitly selected.</summary>
    public bool IsOptIn { get; init; }
}

/// <summary>Operation completion fraction, from zero to one.</summary>
public sealed record MediaProgress(double Fraction);
/// <summary>A data artifact described by MIME type, independent of UI and persistence.</summary>
public sealed record MediaPreviewArtifact(string ContentType, ReadOnlyMemory<byte> Data);
