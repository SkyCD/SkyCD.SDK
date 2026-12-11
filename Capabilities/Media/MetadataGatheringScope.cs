using System;

namespace SkyCD.SDK.Capabilities.Media;

/// <summary>Operations for which a metadata gatherer can supply facts.</summary>
[Flags]
public enum MetadataGatheringScope
{
    /// <summary>Explicit metadata enrichment of an entry.</summary>
    Lookup = 1,

    /// <summary>Metadata capture while a file is scanned.</summary>
    File = 2,

    /// <summary>Metadata capture while a media root is scanned.</summary>
    Target = 4,

    /// <summary>Contribution of extra sources for indexing.</summary>
    Index = 8,

    /// <summary>Refines a generic file MIME type before other gatherers run.</summary>
    MimeDetection = 16
}
