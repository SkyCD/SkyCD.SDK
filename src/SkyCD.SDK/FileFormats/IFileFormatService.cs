using System.Collections.Generic;
using SkyCD.SDK.FileFormats.Reading;
using SkyCD.SDK.FileFormats.Writing;

namespace SkyCD.SDK.FileFormats;

/// <summary>Finds file-format readers and routes partial catalog writes to file-format plugins.</summary>
/// <remarks>
/// Supply the repository for the desired output. Temporary catalog repositories allow callers to prepare parts
/// without changing the catalog displayed by the application.
/// </remarks>
public interface IFileFormatService
{
    /// <summary>Gets the formats that support reading.</summary>
    IReadOnlyList<FileFormatDescriptor> ReadableFormats { get; }

    /// <summary>Gets the formats that support writing, including export-only formats.</summary>
    IReadOnlyList<FileFormatDescriptor> WritableFormats { get; }

    /// <summary>Gets the formats intended only for exporting.</summary>
    IReadOnlyList<FileFormatDescriptor> ExportOnlyFormats { get; }

    /// <summary>Gets the current saved catalog file path to initialize file-oriented workflows, if available.</summary>
    string? CurrentCatalogFilePath => null;

    /// <summary>Gets the active catalog's format when available in Save As, or the highest-priority Save As format.</summary>
    string? DefaultWritingFormatId { get; }

    /// <summary>Gets the active catalog's format when eligible for export, or the highest-priority export format.</summary>
    string? DefaultExportFormatId { get; }

    /// <summary>Gets the installed reader for the specified file name.</summary>
    IFileReaderCapability GetReader(string fileName);

    /// <summary>Gets the installed writer for the specified format ID.</summary>
    IFileWriterCapability GetWriter(string formatId);
}
