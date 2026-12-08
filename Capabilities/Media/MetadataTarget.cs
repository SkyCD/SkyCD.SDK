using System;
using System.Diagnostics.CodeAnalysis;

namespace SkyCD.SDK.Capabilities.Media;

/// <summary>A read-only value identifying the item a gatherer should inspect.</summary>
public sealed record MetadataTarget(MetadataTargetKind Kind, string Value)
{
    /// <summary>Creates a text target, such as a title or a catalog label.</summary>
    public static MetadataTarget Text(string value) => new(MetadataTargetKind.Text, value);

    /// <summary>Creates a filesystem target, such as a file, folder, or mounted volume path.</summary>
    public static MetadataTarget FilePath(string value) => new(MetadataTargetKind.FilePath, value);

    /// <summary>Creates a URL target.</summary>
    public static MetadataTarget Url(string value) => new(MetadataTargetKind.Url, value);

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
