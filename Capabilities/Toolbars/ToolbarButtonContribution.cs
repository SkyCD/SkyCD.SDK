namespace SkyCD.SDK.Capabilities.Toolbars;

/// <summary>A context-menu command and the host icon used to represent it.</summary>
public sealed record ToolbarButtonContribution(string CommandId, string IconKey)
{
    /// <summary>Optional localized button label. Defaults to the context-menu command title.</summary>
    public string? Label { get; init; }

    /// <summary>Optional localized status-bar description. Defaults to the context-menu command description.</summary>
    public string? Description { get; init; }
}
