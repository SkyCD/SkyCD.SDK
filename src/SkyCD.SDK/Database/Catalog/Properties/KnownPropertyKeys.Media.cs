namespace SkyCD.SDK.Database.Catalog.Properties;

public static partial class KnownPropertyKeys
{
    /// <summary>The image or video width in pixels.</summary>
    public const string Width = "width";

    /// <summary>The image or video height in pixels.</summary>
    public const string Height = "height";

    /// <summary>The detected image or document format.</summary>
    public const string Format = "format";

    /// <summary>A bounded plain-text excerpt of the document body for catalog search.</summary>
    public const string TextExcerpt = "TextExcerpt";

    /// <summary>The detected audio or video container format.</summary>
    public const string Container = "container";

    /// <summary>The media duration in seconds.</summary>
    public const string Duration = "duration";

    /// <summary>Bit rate in bits per second.</summary>
    public const string Bitrate = "bitrate";

    /// <summary>The number of bits per sample or channel.</summary>
    public const string BitDepth = "bit_depth";

    /// <summary>The source image orientation.</summary>
    public const string Orientation = "orientation";

    /// <summary>The rotation in degrees.</summary>
    public const string RotationDegrees = "rotation_degrees";

    /// <summary>The number of frames in an image.</summary>
    public const string FrameCount = "frame_count";

    /// <summary>The number of video frames per second.</summary>
    public const string FrameRate = "frame_rate";

    /// <summary>Whether an image has an alpha channel.</summary>
    public const string HasAlpha = "has_alpha";

    /// <summary>Whether an image is animated.</summary>
    public const string IsAnimated = "is_animated";

    /// <summary>The capture timestamp recorded by the device.</summary>
    public const string CapturedAt = "captured_at";

    /// <summary>The camera manufacturer.</summary>
    public const string CameraMake = "camera_make";

    /// <summary>The camera model.</summary>
    public const string CameraModel = "camera_model";

    /// <summary>The lens model.</summary>
    public const string LensModel = "lens_model";

    /// <summary>The camera ISO sensitivity.</summary>
    public const string Iso = "iso";

    /// <summary>The lens aperture at capture as a numeric f-number.</summary>
    public const string Aperture = "aperture";

    /// <summary>The exposure time at capture in seconds.</summary>
    public const string ExposureTime = "exposure_time";

    /// <summary>The focal length in millimeters.</summary>
    public const string FocalLength = "focal_length";

    /// <summary>The software identified in the embedded metadata.</summary>
    public const string Software = "software";

    /// <summary>The color mode reported by the source.</summary>
    public const string ColorMode = "color_mode";

    /// <summary>The number of layers in a layered image or document.</summary>
    public const string LayerCount = "layer_count";

    /// <summary>The codec of the video stream.</summary>
    public const string VideoCodec = "video_codec";

    /// <summary>The codec of the audio stream.</summary>
    public const string AudioCodec = "audio_codec";

    /// <summary>The number of video streams in the container.</summary>
    public const string VideoStreamCount = "video_stream_count";

    /// <summary>The number of audio streams in the container.</summary>
    public const string AudioStreamCount = "audio_stream_count";

    /// <summary>The audio sample rate in hertz.</summary>
    public const string SampleRate = "sample_rate";

    /// <summary>The number of audio channels.</summary>
    public const string Channels = "channels";

    /// <summary>Whether the source reports embedded cover artwork.</summary>
    public const string HasCoverArt = "has_cover_art";

    /// <summary>The source of the embedded tags, such as ID3 or Vorbis comments.</summary>
    public const string TagSource = "tag_source";

    /// <summary>The credited artist.</summary>
    public const string Artist = "artist";

    /// <summary>The album title.</summary>
    public const string Album = "album";

    /// <summary>The artist credited for the album.</summary>
    public const string AlbumArtist = "album_artist";

    /// <summary>The credited author.</summary>
    public const string Author = "author";

    /// <summary>The content genre.</summary>
    public const string Genre = "genre";

    /// <summary>The year reported by the media metadata.</summary>
    public const string Year = "year";

    /// <summary>The track number on the disc or release.</summary>
    public const string TrackNumber = "track_number";

    /// <summary>The total number of tracks reported by the source.</summary>
    public const string TrackCount = "track_count";

    /// <summary>The disc number within the release.</summary>
    public const string DiscNumber = "disc_number";

    /// <summary>The total number of discs reported by the source.</summary>
    public const string DiscCount = "disc_count";
}
