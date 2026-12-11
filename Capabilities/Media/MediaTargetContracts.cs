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
    IReadOnlyDictionary<string, string?>? Settings = null);

/// <summary>
/// Selection order and the virtual item extension a capability publishes. <paramref name="PrimaryExtension"/>,
/// without a leading dot, lets the host show the item format a medium produces (the <c>cda</c> track entries of
/// an audio CD); media capabilities have no file-format descriptor, so this is shown with the plugin details.
/// </summary>
public sealed record MediaTargetDescriptor(int Priority = 0, string? PrimaryExtension = null);

/// <summary>One numbered child of a medium, such as an audio track, with its own properties.</summary>
public sealed record MediaTargetPart(int Number, IReadOnlyDictionary<string, object> Properties);

/// <summary>Declares the output and optional numbered children of a captured medium.</summary>
/// <param name="SchemaId">Stable provider-local identity for the medium's cache record.</param>
/// <param name="SchemaVersion">Positive version for the medium's cache record.</param>
/// <param name="PropertyKeys">Keys of the medium's declared properties in display order.</param>
/// <param name="Units">Optional unit symbols for the medium's declared properties.</param>
public sealed record MediaTargetCapture(string SchemaId, int SchemaVersion, IReadOnlyList<string> PropertyKeys,
    IReadOnlyDictionary<string, string>? Units = null)
{
    /// <summary>Stable provider-local identity for numbered child cache records.</summary>
    public string? PartSchemaId { get; init; }

    /// <summary>Positive version for numbered child cache records.</summary>
    public int PartSchemaVersion { get; init; } = 1;

    /// <summary>Keys of the children's declared properties in display order.</summary>
    public IReadOnlyList<string> PartPropertyKeys { get; init; } = [];

    /// <summary>Optional unit symbols for the children's declared properties.</summary>
    public IReadOnlyDictionary<string, string>? PartUnits { get; init; }

    /// <summary>The numbered children and their captured properties.</summary>
    public IReadOnlyList<MediaTargetPart>? Parts { get; init; }
}
