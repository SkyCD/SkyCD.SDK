using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SkyCD.SDK.Capabilities.Ui;

/// <summary>A live status-bar icon owned by a plugin.</summary>
public sealed class StatusBarIcon : INotifyPropertyChanged
{
    private bool isVisible = true;
    private string tooltip = string.Empty;
    private byte[] icon = [];

    /// <summary>Whether the host displays the icon.</summary>
    public bool IsVisible
    {
        get => isVisible;
        set => SetField(ref isVisible, value);
    }

    /// <summary>The localized tooltip and accessible name.</summary>
    public string Tooltip
    {
        get => tooltip;
        set => SetField(ref tooltip, value);
    }

    /// <summary>The encoded image bytes. Assign a new array to change the artwork.</summary>
    public byte[] Icon
    {
        get => icon;
        set => SetField(ref icon, value);
    }

    /// <summary>Raised after an icon property changes.</summary>
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>Raised when the host reports a single click or keyboard activation.</summary>
    public event EventHandler? Click;

    /// <summary>Raised when the host reports a double click.</summary>
    public event EventHandler? DoubleClick;

    /// <summary>Reports a click on the icon.</summary>
    public void OnClick() => Click?.Invoke(this, EventArgs.Empty);

    /// <summary>Reports a double click on the icon.</summary>
    public void OnDoubleClick() => DoubleClick?.Invoke(this, EventArgs.Empty);

    private void SetField<T>(ref T field, T value, [CallerMemberName] string? property = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return;
        }

        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property));
    }
}
