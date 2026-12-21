using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using SkyCD.SDK.Database.Collections;

namespace SkyCD.SDK.Database.Catalog.Processing.Metadata.MimeTypes;

/// <summary>Queryable read-only collection of the host's effective MIME type mappings.</summary>
/// <remarks>Each MIME type is a unique case-insensitive identifier.</remarks>
public interface IMimeTypeCollection : IQueryableCollection<MimeTypeMapping, string>
{
    bool ICollection<MimeTypeMapping>.IsReadOnly => true;

    bool ICollection<MimeTypeMapping>.Contains(MimeTypeMapping item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return FindById(item.Id) is not null;
    }

    void ICollection<MimeTypeMapping>.Add(MimeTypeMapping item) =>
        throw new NotSupportedException("The MIME type collection is read-only.");

    void ICollection<MimeTypeMapping>.Clear() =>
        throw new NotSupportedException("The MIME type collection is read-only.");

    bool ICollection<MimeTypeMapping>.Remove(MimeTypeMapping item) =>
        throw new NotSupportedException("The MIME type collection is read-only.");

    /// <summary>Captures a dictionary of MIME type identifiers and detached extension arrays.</summary>
    IReadOnlyDictionary<string, string[]> AsDictionary() =>
        new ReadOnlyDictionary<string, string[]>(this.ToDictionary(
            mapping => mapping.MimeType, mapping => mapping.Extensions.ToArray(), StringComparer.OrdinalIgnoreCase));
}
