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

        using var session = await _context.Client.StartSessionAsync(cancellationToken: cancellationToken);
        var previousSession = MongoTransactionContext.CurrentSession;

        try
        {
            MongoTransactionContext.CurrentSession = session;
            session.StartTransaction();

            var result = await operation(cancellationToken);

            await session.CommitTransactionAsync(cancellationToken);
            return result;
        }
        catch
        {
            if (session.IsInTransaction)
            {
                await session.AbortTransactionAsync(CancellationToken.None);
            }

            throw;
        }
        finally
        {
            MongoTransactionContext.CurrentSession = previousSession;
        }
    }
}
