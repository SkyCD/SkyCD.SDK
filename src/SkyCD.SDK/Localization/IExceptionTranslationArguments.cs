using System.Collections.Generic;

namespace SkyCD.SDK.Localization;

/// <summary>Opts an exception into supplying positional values for its localized display message.</summary>
public interface IExceptionTranslationArguments
{
    /// <summary>
    /// Gets the display-safe values in template order. Use strings, booleans, or built-in numeric values.
    /// Supply only values intended for local display, such as a display name or a limit.
    /// Exclude secrets, raw diagnostic messages, and inner exception details.
    /// </summary>
    IReadOnlyList<object> TranslationArguments { get; }
}
