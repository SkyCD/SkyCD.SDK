using System.Collections.ObjectModel;
using SkyCD.SDK.Database.Collections;

namespace SkyCD.SDK.Database.Catalog.Processing.Metadata.MimeTypes;

/// <summary>A MIME type and its associated file extensions.</summary>
/// <param name="MimeType">The canonical lowercase MIME type without parameters.</param>
/// <param name="Extensions">Distinct lowercase extensions with leading dots. May be empty or shared by multiple types.</param>
public sealed record MimeTypeMapping(string MimeType, ReadOnlyCollection<string> Extensions) : IModel<string>
{
    /// <summary>The MIME type is the model's stable identifier.</summary>
    public string Id => MimeType;
}
