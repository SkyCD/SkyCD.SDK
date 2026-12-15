using SkyCD.SDK.Services;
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

    /// <summary>Gets a snapshot of the explicitly provided, display-safe formatting values.</summary>
    public static object[] GetArguments(Exception exception)
    {
        ArgumentNullException.ThrowIfNull(exception);
        if (exception is not IExceptionTranslationArguments source)
        {
            return [];
        }

        try
        {
            var arguments = source.TranslationArguments.ToArray();
            // Drop the entire list on an unsupported value to preserve positional semantics.
            return arguments.All(static argument => argument is string or bool or
                sbyte or byte or short or ushort or int or uint or long or ulong or
                Half or float or double or decimal) ? arguments : [];
        }
        catch (Exception)
        {
            // Accessing plugin-provided values must never replace the original failure.
            return [];
        }
    }

    /// <summary>Finds a message in a plugin's catalog using caller-supplied values or the exception's opt-in values.</summary>
    /// <returns>The translated message, or <see langword="null"/> when the provider has no usable entry.</returns>
    public static string? FindExceptionTranslation(this ITranslationService provider, Exception exception,
        params object[] arguments)
    {
        ArgumentNullException.ThrowIfNull(provider);
        ArgumentNullException.ThrowIfNull(exception);
        var key = FromType(exception.GetType());
        var text = provider.Format(key, arguments.Length == 0 ? GetArguments(exception) : arguments);
        return text == key ? null : text;
    }
}
