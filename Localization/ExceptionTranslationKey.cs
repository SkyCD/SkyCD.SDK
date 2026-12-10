using System;
using System.Linq;
using System.Text.Json;

namespace SkyCD.SDK.Localization;

/// <summary>Derives exception catalog keys from concrete CLR types.</summary>
public static class ExceptionTranslationKey
{
    /// <summary>Converts a type to an <c>exceptions</c> key with lower-snake-case namespace and type segments.</summary>
    public static string FromType(Type exceptionType)
    {
        ArgumentNullException.ThrowIfNull(exceptionType);
        if (exceptionType.IsGenericType)
        {
            exceptionType = exceptionType.GetGenericTypeDefinition();
        }

        var segments = (exceptionType.FullName ?? exceptionType.Name).Split(['.', '+']);
        return "exceptions." + string.Join('.', segments.Select(JsonNamingPolicy.SnakeCaseLower.ConvertName));
    }

    /// <summary>Finds a message in a plugin's catalog using the supplied safe formatting arguments.</summary>
    /// <returns>The translated message, or <see langword="null"/> when the provider has no usable entry.</returns>
    public static string? FindExceptionTranslation(this ITranslationProvider provider, Exception exception,
        params object[] arguments)
    {
        ArgumentNullException.ThrowIfNull(provider);
        ArgumentNullException.ThrowIfNull(exception);
        var key = FromType(exception.GetType());
        var text = provider.Format(key, arguments);
        return text == key ? null : text;
    }
}
