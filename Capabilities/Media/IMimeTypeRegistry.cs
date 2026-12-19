using System.Collections.Generic;

namespace SkyCD.SDK.Capabilities.Media;

/// <summary>Provides the MIME type and extension associations available in the host.</summary>
public interface IMimeTypeRegistry
{
    /// <summary>
    /// Returns a read-only snapshot of the current registry. Each MIME type appears once.
    /// An extension can appear under multiple types, and a type can have no extensions.
    /// </summary>
    IReadOnlyList<MimeTypeRegistration> MimeTypes { get; }
}
