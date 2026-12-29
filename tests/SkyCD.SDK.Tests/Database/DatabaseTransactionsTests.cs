using System;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Database;
using Xunit;

namespace SkyCD.SDK.Tests.Database;

public sealed class DatabaseTransactionsTests
{
    [Fact]
    public async Task ResultlessOverloadForwardsTheWorkAndOptionalRollback()
    {
        var host = new RecordingTransactions();
        IDatabaseTransactions transactions = host;
        using var cancellation = new CancellationTokenSource();
        var called = false;
        Func<Task> onRollback = () => Task.CompletedTask;

        await transactions.InTransactionAsync(token =>
        {
            Assert.Equal(cancellation.Token, token);
            called = true;
            return Task.CompletedTask;
        }, onRollback, cancellation.Token);

        Assert.True(called);
        Assert.Same(onRollback, host.OnRollback);
    }

    private sealed class RecordingTransactions : IDatabaseTransactions
    {
        internal Func<Task>? OnRollback { get; private set; }

        public Task<TResult> InTransactionAsync<TResult>(Func<CancellationToken, Task<TResult>> operation,
            Func<Task>? onRollback = null, CancellationToken cancellationToken = default)
        {
            OnRollback = onRollback;
            return operation(cancellationToken);
        }
    }
}
