namespace SkyCD.SDK.Capabilities.Menu;

/// <summary>A menu item contributed inside an existing host menu.</summary>
public interface IAttachesToExistingMenu : IMenuItem
{
    /// <summary>Gets the stable identifier of the host menu that will contain this item.</summary>
    string Location { get; }

    /// <summary>Gets the display order among contributions attached to the same host menu.</summary>
    int Order => 0;
}
