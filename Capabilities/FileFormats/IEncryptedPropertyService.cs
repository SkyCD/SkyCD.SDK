using System;

namespace SkyCD.SDK.Capabilities.FileFormats;

/// <summary>
/// Host service for file-format capabilities that handle catalog properties in a custom
/// payload. Call it during the current file-format read or write operation.
/// </summary>
public interface IEncryptedPropertyService
{
    /// <summary>
    /// Gets the protected-property scope for records in application-scoped plugin storage.
    /// This scope uses the local installation and does not depend on the current catalog password.
    /// </summary>
    IEncryptedPropertyService ApplicationData => throw new NotSupportedException();

    /// <summary>
    /// Decrypts a protected value using the current read operation's password. Returns
    /// the original value when it is plaintext or when it remains locked.
    /// </summary>
    object? Parse(string propertyName, object? value);

    /// <summary>
    /// Protects a declared secret for storage using the current write operation's password.
    /// Passes through public values and preserves previously encrypted values.
    /// </summary>
    object? Prepare(string propertyName, object? value);

    /// <summary>
    /// Determines whether the value is stored as a protected property envelope.
    /// </summary>
    bool IsPropertyEncrypted(object? value);
}
