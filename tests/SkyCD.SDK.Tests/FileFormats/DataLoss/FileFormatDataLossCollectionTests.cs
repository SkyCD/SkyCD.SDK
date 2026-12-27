using SkyCD.SDK.FileFormats.DataLoss;
using SkyCD.SDK.Tests.TestSupport;
using Xunit;

namespace SkyCD.SDK.Tests.FileFormats.DataLoss;

public sealed class FileFormatDataLossCollectionTests
{
    [Fact]
    public void RepeatedLossesAreAggregatedIntoOneCountPerCategory()
    {
        var loss = new FileFormatDataLossCollection();
        for (var index = 0; index < 100_000; index++)
        {
            loss.Add(FileFormatDataLossCategories.EntryProperties);
        }

        loss.Add(FileFormatDataLossCategories.EntryProperties, 10);
        loss.Add(FileFormatDataLossCategories.CatalogMetadata, 4);

        Assert.Equal(2, loss.Count);
        Assert.Equal(100_010L, loss[FileFormatDataLossCategories.EntryProperties]);
        Assert.Equal(4L, loss[FileFormatDataLossCategories.CatalogMetadata]);
        Assert.True(loss.HasLoss);
    }

    [Fact]
    public void AssessmentsCombineWithoutRetainingIndividualItems()
    {
        var first = new FileFormatDataLossCollection();
        first.Add(FileFormatDataLossCategories.EntryIds, 3_000_000_000);
        first.Add(FileFormatDataLossCategories.Statuses, 0);
        var second = new FileFormatDataLossCollection();
        second.Add(FileFormatDataLossCategories.EntryIds);
        second.Add(FileFormatDataLossCategories.EntryNames, 2);

        first.AddRange(second);

        Assert.Equal(3, first.Count);
        Assert.Equal(3_000_000_001L, first[FileFormatDataLossCategories.EntryIds]);
        Assert.Equal(0L, first[FileFormatDataLossCategories.Statuses]);
        Assert.Equal(2L, first[FileFormatDataLossCategories.EntryNames]);
    }

    [Fact]
    public void CustomReasonsAggregateSeparatelyFromStandardCategories()
    {
        const string recordLimit = "The format supports at most 10,000 entries";
        const string nameLength = "Record names are truncated";
        const string encoding = "Names cannot be represented in Windows-1252";
        const string compatibility = "Older readers may not recognize these property names";
        var first = new FileFormatDataLossCollection();
        first.Add(recordLimit, 50L);
        first.Add(nameLength);
        first.Add(FileFormatDataLossCategories.EntryIds);
        first.Add("EntryIds");
        first.Add(encoding, 7L);
        first.Add(compatibility);
        first.Add(recordLimit, 5);
        first.Add(compatibility, 2);
        var second = new FileFormatDataLossCollection();
        second.Add(recordLimit, 20L);
        second.Add(nameLength, 3L);
        second.Add(FileFormatDataLossCategories.EntryIds, 2L);

        first.AddRange(second);

        Assert.Equal(6, first.Count);
        Assert.Equal(75L, first[recordLimit]);
        Assert.Equal(4L, first[nameLength]);
        Assert.Equal(3L, first[FileFormatDataLossCategories.EntryIds]);
        Assert.Equal(1L, first["EntryIds"]);
        Assert.Equal(7L, first[encoding]);
        Assert.Equal(3L, first[compatibility]);
        Assert.Equal(75L, first.CustomReasonCounts[recordLimit]);
        Assert.Equal(3L, first.CategoryCounts[FileFormatDataLossCategories.EntryIds]);
    }

    [Fact]
    public void MergeOverflowLeavesTheAssessmentUnchanged()
    {
        var loss = new FileFormatDataLossCollection();
        loss.Add(FileFormatDataLossCategories.EntryIds, 5L);
        loss.Add("Record limit", long.MaxValue);
        var other = new FileFormatDataLossCollection();
        other.Add(FileFormatDataLossCategories.EntryIds);
        other.Add("Record limit");

        Assert.Throws<OverflowException>(() => loss.AddRange(other));
        Assert.Equal(5L, loss[FileFormatDataLossCategories.EntryIds]);
        Assert.Equal(long.MaxValue, loss["Record limit"]);
    }

    [Fact]
    public void ZeroAcknowledgesCategoryWithoutReportableLoss()
    {
        var loss = new FileFormatDataLossCollection();
        Assert.False(loss.HasLoss);
        Assert.False(loss.ContainsKey(FileFormatDataLossCategories.Statuses));

        loss.Add(FileFormatDataLossCategories.Statuses, 0);

        Assert.True(loss.ContainsKey(FileFormatDataLossCategories.Statuses));
        Assert.False(loss.HasLoss);
    }

    [Fact]
    public void TranslatedItemsShowAggregatedCountsAndSkipZeroReasons()
    {
        var loss = new FileFormatDataLossCollection();
        loss.Add(FileFormatDataLossCategories.EntryNames, 2);
        loss.Add(FileFormatDataLossCategories.EntryNames, 3);
        loss.Add(FileFormatDataLossCategories.Statuses, 0);
        loss.Add("plugins.fileformat.example.record_limit", 8);
        loss.Add("Names were truncated", 3);
        loss.Add("Unused reason", 0);

        Assert.Equal(new[]
        {
            "5 · Elementų pavadinimai",
            "8 · Viršytas įrašų limitas",
            "3 · Names were truncated"
        }, loss.GetTranslatedItems(new LossTranslationService()));
    }

    [Fact]
    public void TranslatedItemsFallBackToReadableTextWhenKeysAreUnavailable()
    {
        var loss = new FileFormatDataLossCollection();
        loss.Add(FileFormatDataLossCategories.EntryNames, 2);
        loss.Add("Names were truncated", 3);

        var expected = new[] { "entry names (2)", "Names were truncated (3)" };
        Assert.Equal(expected, loss.GetTranslatedItems(new CatalogTranslationService()));
        Assert.Equal(expected, loss.GetTranslatedItems(key => key, (key, _) => key));
    }

    private sealed class LossTranslationService : CatalogTranslationService
    {
        public override string Get(string key) => key switch
        {
            "core.file_formats.data_loss.categories.entry_names" => "Elementų pavadinimai",
            "plugins.fileformat.example.record_limit" => "Viršytas įrašų limitas",
            _ => key
        };

        public override string Format(string key, params object[] arguments) =>
            key == "core.file_formats.data_loss.item_line"
                ? $"{arguments[1]} · {arguments[0]}"
                : base.Format(key, arguments);
    }

    [Fact]
    public void InvalidCategoriesAndCountsAreRejectedWithoutChangingTheCollection()
    {
        var loss = new FileFormatDataLossCollection();
        Assert.Throws<ArgumentOutOfRangeException>(() => loss.Add((FileFormatDataLossCategories)int.MaxValue));
        Assert.Throws<ArgumentOutOfRangeException>(() => loss.Add(FileFormatDataLossCategories.EntryIds, -1));
        Assert.Throws<ArgumentException>(() => loss.Add(" "));
        Assert.Throws<ArgumentOutOfRangeException>(() => loss.Add("Truncated records", -1));
        Assert.Equal(0, loss.Count);

        loss.Add(FileFormatDataLossCategories.EntryIds, long.MaxValue);
        Assert.Throws<OverflowException>(() => loss.Add(FileFormatDataLossCategories.EntryIds));
        Assert.Equal(long.MaxValue, loss[FileFormatDataLossCategories.EntryIds]);
    }
}
