namespace SkyCD.SDK.Properties;

/// <summary>Stable keys for properties shared by catalog and metadata readers and writers.</summary>
public static partial class KnownPropertyKeys
{
    /// <summary>A typed catalog item location.</summary>
    public const string ItemLocation = "skycd.item_location";

    /// <summary>The plugin-defined type of a live source folder.</summary>
    public const string LiveSourceType = "skycd.live_source_type";

    /// <summary>The object containing a live source folder's plugin configuration.</summary>
    public const string LiveSourceConfiguration = "skycd.live_source_configuration";

    /// <summary>The ID assigned by a live source to one of its records.</summary>
    public const string LiveSourceRecordId = "skycd.live_source_record_id";

    /// <summary>The plugin ID of the live source that owns a record.</summary>
    public const string LiveSourceOwner = "skycd.live_source_owner";

    /// <summary>A catalog comment.</summary>
    public const string Comment = "comment";

    /// <summary>A catalog description.</summary>
    public const string Description = "description";

    /// <summary>A copyright, license or usage-rights statement.</summary>
    public const string Rights = "rights";

    /// <summary>A normalized one-to-five star rating.</summary>
    public const string Rating = "rating";

    /// <summary>Catalog tags stored as delimited text.</summary>
    public const string Tags = "skycd.tags";

    /// <summary>The item name recorded by the source.</summary>
    public const string Name = "name";

    /// <summary>The item size in bytes.</summary>
    public const string Size = "size";

    /// <summary>The timestamp of the last modification.</summary>
    public const string LastWriteTime = "last_write_time";

    /// <summary>The timestamp of the last access.</summary>
    public const string LastAccessTime = "last_access_time";

    /// <summary>The source creation timestamp.</summary>
    public const string CreationTime = "creation_time";

    /// <summary>The source file system attributes.</summary>
    public const string Attributes = "attributes";

    /// <summary>The item icon identifier or glyph.</summary>
    public const string Icon = "icon";

    /// <summary>The full source path of an item.</summary>
    public const string FullName = "full_name";

    /// <summary>The full original directory path.</summary>
    public const string RealDirectoryFullName = "real_directory_full_name";

    /// <summary>The original directory name.</summary>
    public const string RealDirectoryName = "real_directory_name";

    /// <summary>The source volume root path.</summary>
    public const string RootDirectory = "root_directory";

    /// <summary>The source drive type.</summary>
    public const string DriveType = "drive_type";

    /// <summary>The file system volume label.</summary>
    public const string VolumeLabel = "volume_label";

    /// <summary>The free space in bytes available to the scanning user.</summary>
    public const string AvailableFreeSpace = "available_free_space";

    /// <summary>The total free space on the volume in bytes.</summary>
    public const string TotalFreeSpace = "total_free_space";

    /// <summary>The total volume capacity in bytes.</summary>
    public const string TotalSize = "total_size";

    /// <summary>The file system format of the volume.</summary>
    public const string DriveFormat = "drive_format";

    /// <summary>The title of the content, such as a book or film title.</summary>
    public const string Title = "title";

    /// <summary>The MIME media type collected by detectors and stored on a catalog item.</summary>
    public const string MimeType = "mimetype";

    /// <summary>The encoded image bytes of the cover artwork or poster for an item.</summary>
    public const string CoverImage = "skycd.cover_image";

    /// <summary>Encoded thumbnail image bytes or a plain-text preview when an image is unavailable.</summary>
    public const string Thumbnail = "skycd.thumbnail";

    /// <summary>A display name the catalog may use in place of the file name.</summary>
    public const string PreferredName = "skycd.preferred_name";
}
