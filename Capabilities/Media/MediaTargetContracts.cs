using System;
using System.Collections.Generic;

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

/// <summary>
/// One media root handed to a capture. This contract carries the root location because OS identity APIs, disc
/// readers and remote clients are addressed through it. Locations in this target must never be persisted or
/// shown by a plugin.
/// <paramref name="Location"/> is the address the root is opened through: a filesystem or device path, a UNC
/// path or a URL; it is null for a <see cref="MediaTargetKind.SourceFolder"/>, which has no address.
/// <paramref name="Name"/> is the catalog name of the root.
/// <paramref name="Facts"/> holds the facts the host already knows about the root, using the same keys as the
/// catalog entry properties (for example <c>VolumeLabel</c>, <c>DriveType</c> or <c>URL</c>), and may be empty.
/// <paramref name="Settings"/> holds the persisted settings of the plugin being asked, resolved by the host
/// per provider, because a capture may run outside any plugin configuration session.
/// </summary>
public sealed record MediaTarget(MediaTargetKind Kind, string? Location = null, string? Name = null,
    IReadOnlyDictionary<string, string?>? Facts = null,
    IReadOnlyDictionary<string, string?>? Settings = null)
{
    /// <summary>
    /// Names of direct file children found in the current catalog scan. An empty list describes a
    /// scanned root without files. Null indicates a request for immediate root facts.
    /// </summary>
    public IReadOnlyList<string>? ScannedChildNames { get; init; }
}
