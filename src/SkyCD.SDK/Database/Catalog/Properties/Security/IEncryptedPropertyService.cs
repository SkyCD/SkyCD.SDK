namespace SkyCD.SDK.Database.Catalog.Properties.Security;

/// <summary>
/// Host service for reading and preparing protected property values within the current
/// host-managed property protection operation.
/// </summary>
public interface IEncryptedPropertyService
{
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
