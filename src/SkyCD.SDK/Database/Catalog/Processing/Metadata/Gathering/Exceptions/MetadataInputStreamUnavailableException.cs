using System;

namespace SkyCD.SDK.Database.Catalog.Processing.Metadata.Gathering.Exceptions;

/// <summary>The metadata gathering input has no file stream available.</summary>
public sealed class MetadataInputStreamUnavailableException : InvalidOperationException
{
    /// <summary>Creates the exception for an invocation that supplies no file stream.</summary>
    public MetadataInputStreamUnavailableException() : base("No file stream is available for this metadata gathering input.")
    {
    }
}
