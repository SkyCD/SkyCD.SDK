namespace SkyCD.SDK.Capabilities.Sources;

/// <summary>Determines which Add to List section offers a live source.</summary>
public enum LiveSourceType
{
    /// <summary>A source that collects entries from a remote service or connection.</summary>
    InternetSource,

    /// <summary>A source that produces entries, such as a motion detector.</summary>
    SourceFactory
}
