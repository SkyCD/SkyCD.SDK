using System;
using System.Text.RegularExpressions;

namespace SkyCD.SDK.Capabilities.Sources.RemoteCatalog;

/// <summary>Removes credentials and secrets from diagnostic text before it is shown or logged.</summary>
public static partial class SecretSanitizer
{
    [GeneratedRegex(@"\b(?<protocol>[a-zA-Z][a-zA-Z0-9+.-]*://)(?<user>[^:/\s]+):(?<password>[^@\s]+)@", RegexOptions.IgnoreCase)]
    private static partial Regex UriCredentialsRegex();

    [GeneratedRegex(@"(?<key>(?:password|pwd|secret|token|apikey|api_key|access_token|auth_token)\s*=\s*)(?<val>[^;\s&]+)", RegexOptions.IgnoreCase)]
    private static partial Regex KeyValueSecretsRegex();

    [GeneratedRegex(@"(?<key>""?(?:password|pwd|secret|token|apikey|api_key|access_token|auth_token)""?\s*:\s*""?)(?<val>[^"",\s}]+)", RegexOptions.IgnoreCase)]
    private static partial Regex JsonSecretsRegex();

    /// <summary>Replaces embedded credentials and secret key/value pairs with a mask.</summary>
    /// <param name="text">Diagnostic text that may contain secrets.</param>
    /// <returns>The sanitized text; an empty string when the input is null or empty.</returns>
    public static string Sanitize(string? text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return string.Empty;
        }

        var result = UriCredentialsRegex().Replace(text, "${protocol}${user}:***@");
        result = KeyValueSecretsRegex().Replace(result, "${key}***");
        result = JsonSecretsRegex().Replace(result, "${key}***");
        return result;
    }
}
