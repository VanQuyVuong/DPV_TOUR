using DPV.Application.Common.Interfaces;
using DPV.Infrastructure.Persistence.MongoDB.Configuration;
using MongoDB.Driver;

namespace DPV.Infrastructure.Persistence.MongoDB.Repositories;

/// <summary>
/// Holds the ambient MongoDB client session for the active async flow so repositories
/// transparently participate in multi-document ACID transactions on Replica Set rs0.
/// </summary>
internal static class MongoTransactionContext
{
    private static readonly AsyncLocal<IClientSessionHandle?> CurrentSessionHolder = new();

    public static IClientSessionHandle? CurrentSession
    {
        get => CurrentSessionHolder.Value;
        set => CurrentSessionHolder.Value = value;
    }
}

public sealed class MongoTransactionUnitOfWork : ITransactionUnitOfWork
{
    private static readonly TimeSpan DefaultTransactionTimeout = TimeSpan.FromSeconds(25);
    private static readonly TransactionOptions DefaultTransactionOptions = new(
        readConcern: ReadConcern.Snapshot,
        readPreference: ReadPreference.Primary,
        writeConcern: WriteConcern.WMajority);

    private readonly MongoDbContext _context;

    public MongoTransactionUnitOfWork(MongoDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<TResult> ExecuteInTransactionAsync<TResult>(
        Func<CancellationToken, Task<TResult>> operation,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(operation);

        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        linkedCts.CancelAfter(DefaultTransactionTimeout);

        using var session = await _context.Client.StartSessionAsync(cancellationToken: linkedCts.Token);
        var previousSession = MongoTransactionContext.CurrentSession;

        try
        {
            // WithTransactionAsync handles automatic retries on TransientTransactionError (e.g., WriteConflict)
            // and UnknownTransactionCommitResult while aborting immediately on business exceptions.
            return await session.WithTransactionAsync(
                async (activeSession, ct) =>
                {
                    MongoTransactionContext.CurrentSession = activeSession;
                    return await operation(ct);
                },
                DefaultTransactionOptions,
                linkedCts.Token);
        }
        finally
        {
            MongoTransactionContext.CurrentSession = previousSession;
        }
    }
}
