namespace SkyCD.SDK.Database.Catalog.Processing.Indexing;

/// <summary>Accepts additional sources from the current indexing callback.</summary>
public interface IIndexWorkItemQueue
{
    /// <summary>Adds an item to index after the callback completes.</summary>
    void Enqueue(IndexWorkItem item) => Enqueue(new IndexWorkItemSet([item]));

    /// <summary>Adds a set of items and transfers ownership of its cleanup to the host.</summary>
    void Enqueue(IndexWorkItemSet items);
}
