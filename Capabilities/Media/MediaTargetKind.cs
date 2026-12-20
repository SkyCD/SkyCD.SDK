namespace SkyCD.SDK.Capabilities.Media;

/// <summary>
/// The kind of catalog medium a capture reads. Media in SkyCD are catalog roots, so a target is not
/// necessarily a mounted drive: it can be a folder, a single file, a network location, an optical disc or a
/// folder filled by a plugin source. A capability reports the kinds it reads through
/// <see cref="IMetadataGatherer.IsSupported"/>.
/// </summary>
public enum MediaTargetKind
{
    /// <summary>A mounted volume with a filesystem, such as a fixed disk, a USB stick or a network-mapped drive.</summary>
    Volume,

    /// <summary>An optical drive, including discs that expose no filesystem, such as an audio CD.</summary>
    OpticalDisc,

    /// <summary>A local folder added as a media root.</summary>
    Folder,

    /// <summary>A single file added as a media root.</summary>
    File,

    /// <summary>A remote folder reached through a network connector, such as SMB, SFTP, FTP or WebDAV.</summary>
    NetworkFolder,

    /// <summary>A URL-addressed network resource added as a media root.</summary>
    NetworkResource,

    /// <summary>
    /// A catalog folder whose entries a plugin source produces or imports (an account catalog or a capture
    /// source factory), so the folder has no location of its own.
    /// </summary>
    SourceFolder
}
