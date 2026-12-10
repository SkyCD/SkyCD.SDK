using System;
using System.IO;
using System.Text.Json;
using SkyCD.SDK.Localization;
using SkyCD.SDK.Plugins;
using Xunit;

namespace SkyCD.SDK.Tests;

public sealed class ExceptionTranslationKeyTests
{
    [Fact]
    public void KeysUseNamespaceAndConcreteType()
    {
        Assert.Equal("exceptions.system.io.file_not_found_exception",
            ExceptionTranslationKey.FromType(typeof(FileNotFoundException)));
        Assert.Equal("exceptions.sky_cd.sdk.tests.exception_translation_key_tests.example_exception",
            ExceptionTranslationKey.FromType(typeof(ExampleException)));
    }

    [Fact]
    public void PluginLookupReceivesOnlyExplicitFormattingArguments()
    {
        var translations = new FileCatalog();
        var exception = new FileNotFoundException("Private diagnostic", "private-path");

        Assert.Equal("Missing catalog", translations.FindExceptionTranslation(exception, "catalog"));
        Assert.Null(translations.FindExceptionTranslation(new InvalidOperationException("Private diagnostic")));
    }

    [Fact]
    public void FailureKeyIsAvailableLocallyWithoutChangingSerializedDiagnostics()
    {
        var exception = new FileNotFoundException("Private diagnostic", "private-path");
        var failure = PluginFailure.Create(typeof(ExceptionTranslationKeyTests), "read", exception);

        Assert.Equal("exceptions.system.io.file_not_found_exception", failure.TranslationKey);
        var json = JsonSerializer.Serialize(failure);
        Assert.DoesNotContain(nameof(PluginFailure.TranslationKey), json);
        Assert.DoesNotContain("Private diagnostic", json);
        Assert.DoesNotContain("private-path", json);
    }

    private sealed class ExampleException : Exception;

    private sealed class FileCatalog : ITranslationProvider
    {
        public string Format(string key, params object[] arguments) =>
            key == "exceptions.system.io.file_not_found_exception" ? $"Missing {arguments[0]}" : key;
    }
}
