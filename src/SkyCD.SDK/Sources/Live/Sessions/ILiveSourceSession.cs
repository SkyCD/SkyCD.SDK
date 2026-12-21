using System;
using System.Collections.Generic;

namespace SkyCD.SDK.Sources.Live.Sessions;

/// <summary>An open remote catalog connection that lists directories.</summary>
public interface ILiveSourceSession : IDisposable
{
    /// <summary>Lists the entries of one directory.</summary>
    /// <param name="path">Absolute directory path inside the remote server.</param>
    /// <returns>The entries reported by the server; directories and files are both included.</returns>
    IReadOnlyList<LiveSourceEntry> ListDirectory(string path);
}
