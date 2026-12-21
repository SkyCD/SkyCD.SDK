using System.Collections.Generic;

namespace SkyCD.SDK.Capabilities.Toolbars;

/// <summary>A switchable toolbar contributed by a plugin.</summary>
public interface IToolbar
{
    /// <summary>Gets the stable toolbar identifier used to persist its layout.</summary>
    string Id { get; }

    /// <summary>Gets the localized toolbar title.</summary>
    string Title { get; }

    /// <summary>Gets the display order among contributed toolbars.</summary>
    int Order => 0;

    /// <summary>Gets the buttons in their default display order.</summary>
    IReadOnlyList<IToolbarButton> Buttons { get; }
}
