using System.ComponentModel;

namespace SkyCD.SDK.Sources.Live.Configuration;

/// <summary>The endpoint currently entered in a host connection form.</summary>
public interface ILiveSourceConnectionEndpoint : INotifyPropertyChanged
{
    /// <summary>Host currently entered in the form, or an empty string.</summary>
    string Host { get; }

    /// <summary>Port currently entered in the form.</summary>
    int Port { get; }
}
