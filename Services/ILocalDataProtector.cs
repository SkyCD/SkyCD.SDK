namespace SkyCD.SDK.Services;

/// <summary>Protects data for local use on this SkyCD installation.</summary>
public interface ILocalDataProtector
{
    /// <summary>Protects data for the specified purpose.</summary>
    byte[] Protect(byte[] plaintext, byte[] purpose);

    /// <summary>Unprotects data previously protected for the same purpose.</summary>
    byte[] Unprotect(byte[] ciphertext, byte[] purpose);
}
