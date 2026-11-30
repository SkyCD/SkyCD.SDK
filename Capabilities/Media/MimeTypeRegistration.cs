using System.Collections.Generic;

namespace SkyCD.SDK.Capabilities.Media;

/// <summary>A media type and the file extensions associated with it by the host.</summary>
/// <param name="MimeType">The lowercase type and subtype, without parameters.</param>
/// <param name="Extensions">Distinct lowercase extensions that include the leading dot.</param>
public sealed record MimeTypeRegistration(string MimeType, IReadOnlyList<string> Extensions);
