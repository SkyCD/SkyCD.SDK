using SkyCD.SDK.FileFormats.DataLoss;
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
        var first = new FileFormatDataLossCollection
        {
            { FileFormatDataLossCategories.EntryIds, 3_000_000_000 },
            { FileFormatDataLossCategories.Statuses, 0 }
        };
        var second = new FileFormatDataLossCollection
        {
            FileFormatDataLossCategories.EntryIds,
            { FileFormatDataLossCategories.EntryNames, 2 }
        };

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
        var first = new FileFormatDataLossCollection
        {
            { recordLimit, 50L },
            nameLength,
            FileFormatDataLossCategories.EntryIds,
            "EntryIds",
            { encoding, 7L },
            compatibility
        };
        first.Add(recordLimit, 5);
        first.Add(compatibility, 2);
        var second = new FileFormatDataLossCollection
        {
            { recordLimit, 20L },
            { nameLength, 3L },
            { FileFormatDataLossCategories.EntryIds, 2L }
        };

        first.AddRange(second);

        Assert.Equal(6, first.Count);
        Assert.Equal(75L, first[recordLimit]);
        Assert.Equal(4L, first[nameLength]);
        Assert.Equal(3L, first[FileFormatDataLossCategories.EntryIds]);
        Assert.Equal(1L, first["EntryIds"]);
        Assert.Equal(7L, first[encoding]);
        Assert.Equal(3L, first[compatibility]);
        Assert.Contains(first, item => item.Key is string reason && reason == recordLimit && item.Value == 75);
        Assert.Contains(first, item => item.Key is FileFormatDataLossCategories category &&
            category == FileFormatDataLossCategories.EntryIds && item.Value == 3);
    }

    [Fact]
    public void MergeOverflowLeavesTheAssessmentUnchanged()
    {
        var loss = new FileFormatDataLossCollection
        {
            { FileFormatDataLossCategories.EntryIds, 5L },
            { "Record limit", long.MaxValue }
        };
        var other = new FileFormatDataLossCollection
        {
            FileFormatDataLossCategories.EntryIds,
            "Record limit"
        };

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
    public void InvalidCategoriesAndCountsAreRejectedWithoutChangingTheCollection()
    {
        var loss = new FileFormatDataLossCollection();
        Assert.Throws<ArgumentOutOfRangeException>(() => loss.Add((FileFormatDataLossCategories)int.MaxValue));
        Assert.Throws<ArgumentOutOfRangeException>(() => loss.Add(FileFormatDataLossCategories.EntryIds, -1));
        Assert.Throws<ArgumentException>(() => loss.Add(" "));
        Assert.Throws<ArgumentOutOfRangeException>(() => loss.Add("Truncated records", -1));
        Assert.Empty(loss);

        loss.Add(FileFormatDataLossCategories.EntryIds, long.MaxValue);
        Assert.Throws<OverflowException>(() => loss.Add(FileFormatDataLossCategories.EntryIds));
        Assert.Equal(long.MaxValue, loss[FileFormatDataLossCategories.EntryIds]);
    }
}
