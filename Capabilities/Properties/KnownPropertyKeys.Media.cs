namespace SkyCD.SDK.Capabilities.Properties;

public static partial class KnownPropertyKeys
{
    /// <summary>The image or video width in pixels.</summary>
    public const string Width = "Width";

    /// <summary>The image or video height in pixels.</summary>
    public const string Height = "Height";

    /// <summary>The detected image or document format.</summary>
    public const string Format = "Format";

    /// <summary>The detected audio or video container format.</summary>
    public const string Container = "Container";

    /// <summary>The media duration in seconds.</summary>
    public const string Duration = "Duration";

    /// <summary>The media bitrate in kilobits per second.</summary>
    public const string Bitrate = "Bitrate";

    /// <summary>The number of bits per sample or channel, according to the media schema.</summary>
    public const string BitDepth = "BitDepth";

    /// <summary>The source image orientation.</summary>
    public const string Orientation = "Orientation";

    /// <summary>The rotation in degrees.</summary>
    public const string RotationDegrees = "RotationDegrees";

    /// <summary>The number of frames in an image.</summary>
    public const string FrameCount = "FrameCount";

    /// <summary>The number of video frames per second.</summary>
    public const string FrameRate = "FrameRate";

    /// <summary>Whether an image has an alpha channel.</summary>
    public const string HasAlpha = "HasAlpha";

    /// <summary>Whether an image is animated.</summary>
    public const string IsAnimated = "IsAnimated";

    /// <summary>The capture timestamp recorded by the device.</summary>
    public const string CapturedAt = "CapturedAt";

    /// <summary>The camera manufacturer.</summary>
    public const string CameraMake = "CameraMake";

    /// <summary>The camera model.</summary>
    public const string CameraModel = "CameraModel";

    /// <summary>The lens model.</summary>
    public const string LensModel = "LensModel";

    /// <summary>The camera ISO sensitivity.</summary>
    public const string Iso = "Iso";

    /// <summary>The lens aperture at capture.</summary>
    public const string Aperture = "Aperture";

    /// <summary>The exposure time at capture.</summary>
    public const string ExposureTime = "ExposureTime";

    /// <summary>The focal length in millimeters.</summary>
    public const string FocalLength = "FocalLength";

    /// <summary>The software identified in the embedded metadata.</summary>
    public const string Software = "Software";

    /// <summary>The color mode reported by the source.</summary>
    public const string ColorMode = "ColorMode";

    /// <summary>The number of layers in a layered image or document.</summary>
    public const string LayerCount = "LayerCount";

    /// <summary>The codec of the video stream.</summary>
    public const string VideoCodec = "VideoCodec";

    /// <summary>The codec of the audio stream.</summary>
    public const string AudioCodec = "AudioCodec";

    /// <summary>The number of video streams in the container.</summary>
    public const string VideoStreamCount = "VideoStreamCount";

    /// <summary>The number of audio streams in the container.</summary>
    public const string AudioStreamCount = "AudioStreamCount";

    /// <summary>The audio sample rate in hertz.</summary>
    public const string SampleRate = "SampleRate";

    /// <summary>The number of audio channels.</summary>
    public const string Channels = "Channels";

    /// <summary>Whether the source reports embedded cover artwork.</summary>
    public const string HasCoverArt = "HasCoverArt";

    /// <summary>The source of the embedded tags, such as ID3 or Vorbis comments.</summary>
    public const string TagSource = "TagSource";

    /// <summary>The credited artist.</summary>
    public const string Artist = "Artist";

    /// <summary>The album title.</summary>
    public const string Album = "Album";

    /// <summary>The artist credited for the album.</summary>
    public const string AlbumArtist = "AlbumArtist";

    /// <summary>The credited author.</summary>
    public const string Author = "Author";

    /// <summary>The content genre.</summary>
    public const string Genre = "Genre";

    /// <summary>The year reported by the media metadata.</summary>
    public const string Year = "Year";

    /// <summary>The track number on the disc or release.</summary>
    public const string TrackNumber = "TrackNumber";

    /// <summary>The total number of tracks reported by the source.</summary>
    public const string TrackCount = "TrackCount";

    /// <summary>The disc number within the release.</summary>
    public const string DiscNumber = "DiscNumber";

    /// <summary>The total number of discs reported by the source.</summary>
    public const string DiscCount = "DiscCount";

    /// <summary>The MusicBrainz recording identifier.</summary>
    public const string MusicBrainzRecordingId = "MusicBrainzRecordingId";

    /// <summary>The MusicBrainz disc identifier.</summary>
    public const string MusicBrainzDiscId = "MusicBrainzDiscId";

    /// <summary>The CDDB disc identifier.</summary>
    public const string CddbDiscId = "CddbDiscId";

    /// <summary>The IMDb title identifier.</summary>
    public const string ImdbId = "ImdbId";

    /// <summary>The AniDB title identifier.</summary>
    public const string AniDbId = "AniDbId";
}
