namespace SkyCD.SDK.Capabilities.Media;

/// <summary>How to interpret a metadata target's string value.</summary>
public enum MetadataTargetKind
{
    /// <summary>A plain string, such as a title.</summary>
    Text,

    /// <summary>A filesystem path.</summary>
    FilePath,

    /// <summary>A URL.</summary>
    Url
}
