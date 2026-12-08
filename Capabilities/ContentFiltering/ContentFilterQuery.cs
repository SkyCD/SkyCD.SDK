namespace SkyCD.SDK.Capabilities.ContentFiltering;

/// <summary>
/// Metadata for a file being added or scanned. <see cref="FullPath"/> is the local
/// filesystem path when the file is directly readable and null for remote entries.
/// </summary>
public sealed record ContentFilterQuery(
    string FileName,
    string? FullPath,
    long Size,
    string? MimeType);
