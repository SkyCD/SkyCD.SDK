using System;
using System.Diagnostics.CodeAnalysis;

namespace SkyCD.SDK.Capabilities.Media;

/// <summary>Input for gathering metadata about an entry from the available file and properties.</summary>
public sealed record MetadataRequest(string? Query, string? Url, string Language) : MetadataContext
{
    /// <summary>Optional file available for the duration of this call.</summary>
    public MetadataFile? File { get; init; }

    /// <summary>Descriptor of the cataloged file, when this is a file scan.</summary>
    public MediaItem? Item { get; init; }

    /// <summary>Validated path for gatherers that require local OS metadata access.</summary>
    public string? LocalPath { get; init; }

    /// <summary>Root of a volume, folder, or other cataloged medium, when available.</summary>
    public MediaTarget? Target { get; init; }

    /// <summary>Optional progress reporter for the active gatherer.</summary>
    public IProgress<MediaProgress>? Progress { get; init; }

    /// <summary>True only for an http(s) absolute URL, so a malformed value never reaches a source.</summary>
    public static bool IsAbsoluteHttpUrl(string? url) => TryParseHttpUrl(url, out _);

    /// <summary>
    /// True when an absolute HTTP(S) URL has a host equal to or a subdomain of one of the supplied domains.
    /// Domain comparisons ignore case.
    /// </summary>
    public static bool MatchesHost(string? url, params string[] domains)
    {
        if (!TryParseHttpUrl(url, out var parsed))
        {
            return false;
        }

        foreach (var domain in domains)
        {
            if (parsed.Host.Equals(domain, StringComparison.OrdinalIgnoreCase)
                || parsed.Host.EndsWith("." + domain, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }

    private static bool TryParseHttpUrl(string? url,
        [NotNullWhen(true)] out Uri? parsed) =>
        Uri.TryCreate(url, UriKind.Absolute, out parsed)
        && (parsed.Scheme == Uri.UriSchemeHttp || parsed.Scheme == Uri.UriSchemeHttps);
}

/// <summary>The file type and bounded range-read access for a metadata request.</summary>
public sealed record MetadataFile(string? ContentType, IMediaSource Source);
