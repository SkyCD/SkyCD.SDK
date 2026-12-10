using System;
using System.Collections.Generic;

namespace SkyCD.SDK.Capabilities.Media;

/// <summary>Declares the property keys a provider can produce for a given schema version.</summary>
/// <param name="Id">Stable provider-local schema identity.</param>
/// <param name="Version">Positive schema version.</param>
/// <param name="PropertyKeys">Stable property keys in display order.</param>
/// <param name="Units">Optional unit symbols by declared key, such as s or px.</param>
public sealed record MediaMetadataSchema(string Id, int Version, IReadOnlyList<string> PropertyKeys,
    IReadOnlyDictionary<string, string>? Units = null);
/// <summary>
/// Supported extensions/MIME types, output schema and descending selection priority. The <c>*</c> entry
/// matches any source. Opt-in providers are listed among an item's providers but are never executed by an
/// implicit extraction pass, so expensive whole-source work only runs on an explicit request.
/// </summary>
public sealed record MediaDescriptor(IReadOnlyList<string> Extensions, IReadOnlyList<string> ContentTypes,
    MediaMetadataSchema Schema, int Priority = 0, bool IsOptIn = false);
/// <summary>Operation completion fraction, from zero to one.</summary>
public sealed record MediaProgress(double Fraction);
/// <summary>A data artifact described by MIME type, independent of UI and persistence.</summary>
public sealed record MediaPreviewArtifact(string ContentType, ReadOnlyMemory<byte> Data);
