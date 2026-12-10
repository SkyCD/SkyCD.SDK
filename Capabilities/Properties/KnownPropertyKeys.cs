namespace SkyCD.SDK.Capabilities.Properties;

/// <summary>Stable keys for properties shared by catalog and metadata readers and writers.</summary>
public static partial class KnownPropertyKeys
{
    /// <summary>A typed catalog item location.</summary>
    public const string ItemLocation = "skycd.item_location";

    /// <summary>A catalog comment.</summary>
    public const string Comment = "Comment";

    /// <summary>A catalog description.</summary>
    public const string Description = "Description";

    /// <summary>A normalized one-to-five star rating.</summary>
    public const string Rating = "Rating";

    /// <summary>Catalog tags stored as delimited text.</summary>
    public const string Tags = "skycd.tags";

    /// <summary>The item name recorded by the source.</summary>
    public const string Name = "Name";

    /// <summary>The item size in bytes.</summary>
    public const string Size = "Size";

    /// <summary>The timestamp of the last modification.</summary>
    public const string LastWriteTime = "LastWriteTime";

    /// <summary>The timestamp of the last access.</summary>
    public const string LastAccessTime = "LastAccessTime";

    /// <summary>The source creation timestamp.</summary>
    public const string CreationTime = "CreationTime";

    /// <summary>The source file system attributes.</summary>
    public const string Attributes = "Attributes";

    /// <summary>The item icon identifier or glyph.</summary>
    public const string Icon = "Icon";

    /// <summary>The full source path of an item.</summary>
    public const string FullName = "FullName";

    /// <summary>The full original directory path.</summary>
    public const string RealDirectoryFullName = "RealDirectoryFullName";

    /// <summary>The original directory name.</summary>
    public const string RealDirectoryName = "RealDirectoryName";

    /// <summary>The source volume root path.</summary>
    public const string RootDirectory = "RootDirectory";

    /// <summary>The source drive type.</summary>
    public const string DriveType = "DriveType";

    /// <summary>The file system volume label.</summary>
    public const string VolumeLabel = "VolumeLabel";

    /// <summary>The free space in bytes available to the scanning user.</summary>
    public const string AvailableFreeSpace = "AvailableFreeSpace";

    /// <summary>The total free space on the volume in bytes.</summary>
    public const string TotalFreeSpace = "TotalFreeSpace";

    /// <summary>The total volume capacity in bytes.</summary>
    public const string TotalSize = "TotalSize";

    /// <summary>The file system format of the volume.</summary>
    public const string DriveFormat = "DriveFormat";

    /// <summary>The title of the content, such as a book or film title.</summary>
    public const string Title = "Title";

    /// <summary>The resolved MIME media type stored on a catalog item.</summary>
    public const string MimeType = "mimetype";

    /// <summary>The metadata schema field used by MIME detection providers.</summary>
    public const string DetectedMimeType = "MimeType";

    /// <summary>The cover artwork or poster for an item.</summary>
    public const string CoverImage = "skycd.cover_image";

    /// <summary>A thumbnail derived from the item contents.</summary>
    public const string Thumbnail = "skycd.thumbnail";

    /// <summary>A display name the catalog may use in place of the file name.</summary>
    public const string PreferredName = "skycd.preferred_name";
}
