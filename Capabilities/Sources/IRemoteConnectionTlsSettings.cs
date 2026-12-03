using System.ComponentModel;

namespace SkyCD.SDK.Capabilities.Sources;

/// <summary>The draft TLS setting for a connector that provides its own TLS editor.</summary>
public interface IRemoteConnectionTlsSettings : INotifyPropertyChanged
{
    /// <summary>Localized choices in the same order used by <see cref="TlsModeIndex"/>.</summary>
    string[] TlsModeNames { get; }

    /// <summary>The zero-based index of the selected TLS mode.</summary>
    int TlsModeIndex { get; set; }
}
