using System;
using System.Threading;
using System.Threading.Tasks;

namespace SkyCD.SDK.Database;

/// <summary>Controls a transaction in the database scope owned by this instance.</summary>
/// <remarks>
/// Ordinary commands on participating tables use the active transaction, including commands on previously
/// obtained handles. Queries participate when they execute. Reads in the transaction see its uncommitted
/// changes, and other instances cannot see those changes until commit. Use one transaction at a time per
/// instance and issue its commands sequentially.
/// </remarks>
public interface IDatabaseTransactions
{
    /// <summary>Begins a transaction in this database scope.</summary>
    /// <exception cref="InvalidOperationException">This instance already has an active transaction.</exception>
    /// <exception cref="NotSupportedException">This database scope does not support transactions.</exception>
    Task BeginTransactionAsync(CancellationToken cancellationToken = default) =>
        throw new NotSupportedException("This database scope does not support transactions.");

    /// <summary>Finishes the active transaction and atomically publishes its changes.</summary>
    /// <remarks>
    /// Only a successful commit publishes change notifications. A failed or canceled commit publishes
    /// no changes and ends the transaction.
    /// </remarks>
    /// <exception cref="InvalidOperationException">There is no active transaction on this instance.</exception>
    /// <exception cref="NotSupportedException">This database scope does not support transactions.</exception>
    Task CommitTransactionAsync(CancellationToken cancellationToken = default) =>
        throw new NotSupportedException("This database scope does not support transactions.");

    /// <summary>Finishes the active transaction and discards its uncommitted changes.</summary>
    /// <remarks>Calling this method with no active transaction has no effect on a supported scope.</remarks>
    /// <exception cref="NotSupportedException">This database scope does not support transactions.</exception>
    Task RollbackTransactionAsync() =>
        throw new NotSupportedException("This database scope does not support transactions.");
}
