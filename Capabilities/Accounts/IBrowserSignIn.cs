using System;
using System.Collections.Generic;
using System.Net;
using System.Threading;
using System.Threading.Tasks;

namespace SkyCD.SDK.Capabilities.Accounts;

/// <summary>A plugin capability providing an isolated browser session for interactive HTTPS sign-in.</summary>
public interface IBrowserSignIn : IPluginCapability
{
    /// <summary>Returns origin-scoped cookies after validation, or null if the user closes the browser.</summary>
    Task<IReadOnlyList<Cookie>?> SignInAsync(Uri signInUrl,
        Func<IReadOnlyList<Cookie>, CancellationToken, Task<bool>> hasSignedIn, CancellationToken cancellationToken);
}
