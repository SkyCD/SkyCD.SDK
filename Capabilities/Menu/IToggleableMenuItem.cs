namespace SkyCD.SDK.Capabilities.Menu;

/// <summary>A menu contribution whose activation state can be displayed by the host.</summary>
public interface IToggleableMenuItem : IMenuItem
{
    /// <summary>Gets whether the contribution is currently activated.</summary>
    bool IsActivated { get; }
}
