using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using SkyCD.SDK.Localization;
using SkyCD.SDK.Plugins;
using SkyCD.SDK.Tests.TestSupport;
using Xunit;

namespace SkyCD.SDK.Tests.Localization;

public sealed class ExceptionTranslationKeyTests
{
    [Fact]
    public void KeysUseNamespaceAndConcreteType()
    {
        Assert.Equal("exceptions.system.io.file_not_found_exception",
            ExceptionTranslationKey.FromType(typeof(FileNotFoundException)));
        Assert.Equal("exceptions.sky_cd.sdk.tests.localization.exception_translation_key_tests.example_exception",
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
        Assert.Equal(failure, PluginFailure.Create(typeof(ExceptionTranslationKeyTests), "read", exception));
        var json = JsonSerializer.Serialize(failure);
        Assert.DoesNotContain(nameof(PluginFailure.TranslationKey), json);
        Assert.DoesNotContain("Private diagnostic", json);
        Assert.DoesNotContain("private-path", json);
    }

    [Fact]
    public void OptInValuesAreSnapshottedForLocalDisplayOnly()
    {
        object[] values = [42, "Catalog A"];
        var exception = new ExampleException(values);
        var failure = PluginFailure.Create(GetType(), "read", exception);
        var translations = new FileCatalog();
        Assert.Equal("Catalog A has a limit of 42 items.", translations.FindExceptionTranslation(exception));
        Assert.Equal("Catalog B has a limit of 10 items.", translations.FindExceptionTranslation(exception, 10, "Catalog B"));

        values[1] = "Changed after the failure";
        Assert.Equal(new object[] { 42, "Catalog A" }, failure.TranslationArguments);
        var next = PluginFailure.Create(GetType(), "read", exception);
        Assert.Equal(failure.Fingerprint, next.Fingerprint);
        Assert.Equal(JsonSerializer.Serialize(failure), JsonSerializer.Serialize(next));
        Assert.DoesNotContain("Catalog A", JsonSerializer.Serialize(failure));
        Assert.DoesNotContain(nameof(PluginFailure.TranslationArguments), JsonSerializer.Serialize(failure));
    }

    [Fact]
    public void UnsupportedOrThrowingArgumentsDoNotReplaceTheFailure()
    {
        Assert.Empty(PluginFailure.Create(GetType(), "read", new ExampleException([1, new object()])).TranslationArguments);
        Assert.Empty(PluginFailure.Create(GetType(), "read", new ThrowingArgumentsException()).TranslationArguments);
    }

    private sealed class ExampleException(IReadOnlyList<object> arguments) : Exception, IExceptionTranslationArguments
    {
        public IReadOnlyList<object> TranslationArguments => arguments;
    }

    private sealed class ThrowingArgumentsException : Exception, IExceptionTranslationArguments
    {
        public IReadOnlyList<object> TranslationArguments => throw new InvalidOperationException();
    }

    private sealed class FileCatalog : CatalogTranslationService
    {
        public override string Format(string key, params object[] arguments) =>
            key switch
            {
                "exceptions.system.io.file_not_found_exception" => $"Missing {arguments[0]}",
                "exceptions.sky_cd.sdk.tests.localization.exception_translation_key_tests.example_exception" =>
                    $"{arguments[1]} has a limit of {arguments[0]} items.",
                _ => key
            };
    }
}
