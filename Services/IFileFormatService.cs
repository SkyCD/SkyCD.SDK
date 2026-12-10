using System.Collections.Generic;
using SkyCD.SDK.Capabilities.FileFormats;

namespace SkyCD.SDK.Services;

/// <summary>Finds file-format readers and routes partial catalog writes to file-format plugins.</summary>
/// <remarks>
/// Pass the original records from a single <see cref="ICatalogService.ReadDocumentsAsync"/> snapshot.
/// Each part can contain any subset of that snapshot. The host retains private catalog properties.
/// </remarks>
public interface IFileFormatService
{
    /// <summary>Gets the formats that support reading.</summary>
    IReadOnlyList<FileFormatDescriptor> ReadableFormats { get; }

    /// <summary>Gets the formats that support writing, including export-only formats.</summary>
    IReadOnlyList<FileFormatDescriptor> WritableFormats { get; }

    /// <summary>Gets the formats intended only for exporting.</summary>
    IReadOnlyList<FileFormatDescriptor> ExportOnlyFormats { get; }

    /// <summary>Gets the active catalog's format when writable, or the highest-priority writable format.</summary>
    string? DefaultWritingFormatId { get; }

    /// <summary>Gets the active catalog's format when eligible for export, or the highest-priority export format.</summary>
    string? DefaultExportFormatId { get; }

    /// <summary>Gets the installed reader for the specified file name.</summary>
    IFileFormatPluginCapability GetReader(string fileName);

    /// <summary>Gets the installed writer for the specified format ID.</summary>
    IFileFormatWriter GetWriter(string formatId);
}
