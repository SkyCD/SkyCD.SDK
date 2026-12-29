using System;
using System.Threading;
using System.Threading.Tasks;

namespace SkyCD.SDK.Database;

/// <summary>Executes operations in the database scope owned by this instance.</summary>
/// <remarks>
/// Ordinary commands on participating tables use the active transaction, including commands on previously
/// obtained handles. Queries participate when they execute. Reads in the transaction see its uncommitted
/// changes, and other instances cannot see those changes until commit.
/// </remarks>
public interface IDatabaseTransactions
{
    /// <summary>Runs a callback and commits its changes when it completes successfully.</summary>
    /// <inheritdoc cref="InTransactionAsync{TResult}"/>
    Task InTransactionAsync(Func<CancellationToken, Task> operation, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(operation);
        return InTransactionAsync(async token =>
        {
            await operation(token).ConfigureAwait(false);
            return true;
        }, cancellationToken);
    }

    /// <summary>Runs a callback and returns its result after the transaction commits.</summary>
    /// <typeparam name="TResult">The result produced by the callback.</typeparam>
    /// <param name="operation">The callback to run using the active transaction.</param>
    /// <param name="cancellationToken">Cancels the operation before commit.</param>
    /// <remarks>
    /// Await all work and materialize deferred queries inside the callback. Issue commands sequentially.
    /// A callback failure, cancellation before commit, or failed commit rolls back the changes. Only a
    /// successful commit publishes change notifications.
    /// </remarks>
    /// <exception cref="InvalidOperationException">This instance already has an active transaction.</exception>
    /// <exception cref="NotSupportedException">This database scope does not support transactions.</exception>
    Task<TResult> InTransactionAsync<TResult>(Func<CancellationToken, Task<TResult>> operation,
        CancellationToken cancellationToken = default) =>
        throw new NotSupportedException("This database scope does not support transactions.");
}
