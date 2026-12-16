using DPV.Domain.Entities;

namespace DPV.Application.Common.Interfaces;

public interface IDateTimeProvider
{
    DateTime UtcNow { get; }
}

public interface ITransactionUnitOfWork
{
    Task<TResult> ExecuteInTransactionAsync<TResult>(
        Func<CancellationToken, Task<TResult>> operation,
        CancellationToken cancellationToken = default);
}

public interface IAccountRepository
{
    string GenerateId();
    Task<Account?> GetByIdAsync(string accountId, CancellationToken cancellationToken = default);
    Task<Account?> GetByEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default);
    Task<Account?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default);
    Task<bool> ExistsByEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default);
    Task<bool> ExistsByUsernameAsync(string username, CancellationToken cancellationToken = default);
    Task CreateAsync(Account account, CancellationToken cancellationToken = default);
    Task UpdateLoginStateAsync(Account account, CancellationToken cancellationToken = default);
}

public interface IRoleRepository
{
    string GenerateAssignmentId();
    Task<Role?> GetByCodeAsync(string roleCode, CancellationToken cancellationToken = default);
    Task AssignRoleAsync(AccountRoleAssignment assignment, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<string>> GetActiveRoleCodesByAccountIdAsync(
        string accountId,
        DateTime utcNow,
        CancellationToken cancellationToken = default);
}
