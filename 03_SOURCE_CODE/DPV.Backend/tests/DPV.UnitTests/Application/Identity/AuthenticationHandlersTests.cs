using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Identity.Commands;
using DPV.Application.Features.Identity.Queries;
using DPV.Domain.Entities;

namespace DPV.UnitTests.Application.Identity;

public sealed class AuthenticationHandlersTests
{
    [Fact]
    public async Task Register_ValidInput_CreatesAccountAndRoleAssignmentInTransaction()
    {
        var clock = new FakeDateTimeProvider(new DateTime(2026, 12, 16, 1, 0, 0, DateTimeKind.Utc));
        var store = new InMemoryAuthStore();
        var handler = new RegisterCommandHandler(store, store, store, new FakePasswordHasher(), clock);

        var result = await handler.HandleAsync(new RegisterCommand("khachhang01", "  TestUser@Example.COM ", "Password123"));

        Assert.Equal("khachhang01", result.Username);
        Assert.Equal("testuser@example.com", result.Email);
        Assert.Equal(Account.ActiveStatus, result.Status);
        Assert.False(result.EmailVerified);
        Assert.Equal([Role.CustomerRoleCode], result.Roles);

        Assert.Single(store.Accounts);
        Assert.Single(store.Assignments);
        Assert.Equal(result.AccountId, store.Assignments[0].AccountId);
        Assert.Equal(store.CustomerRole.Id, store.Assignments[0].RoleId);
        Assert.NotEqual("Password123", store.Accounts[0].PasswordHash);
        Assert.Equal(1, store.CommittedTransactions);
    }

    [Fact]
    public async Task Register_DuplicateUsername_ThrowsConflict()
    {
        var clock = new FakeDateTimeProvider(DateTime.UtcNow);
        var store = new InMemoryAuthStore();
        var handler = new RegisterCommandHandler(store, store, store, new FakePasswordHasher(), clock);

        await handler.HandleAsync(new RegisterCommand("dupuser", "first@example.com", "Password123"));

        var ex = await Assert.ThrowsAsync<ConflictAppException>(() =>
            handler.HandleAsync(new RegisterCommand("dupuser", "second@example.com", "Password123")));

        Assert.Equal("USERNAME_ALREADY_EXISTS", ex.ErrorCode);
    }

    [Fact]
    public async Task Register_DuplicateEmail_ThrowsConflict()
    {
        var clock = new FakeDateTimeProvider(DateTime.UtcNow);
        var store = new InMemoryAuthStore();
        var handler = new RegisterCommandHandler(store, store, store, new FakePasswordHasher(), clock);

        await handler.HandleAsync(new RegisterCommand("user1", "same@example.com", "Password123"));

        var ex = await Assert.ThrowsAsync<ConflictAppException>(() =>
            handler.HandleAsync(new RegisterCommand("user2", "SAME@example.com", "Password123")));

        Assert.Equal("EMAIL_ALREADY_EXISTS", ex.ErrorCode);
    }

    [Fact]
    public async Task Register_WhenRoleAssignmentFails_RollsBackAccountCreation()
    {
        var clock = new FakeDateTimeProvider(DateTime.UtcNow);
        var store = new InMemoryAuthStore { FailNextRoleAssignment = true };
        var handler = new RegisterCommandHandler(store, store, store, new FakePasswordHasher(), clock);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            handler.HandleAsync(new RegisterCommand("rollbackuser", "rollback@example.com", "Password123")));

        Assert.Empty(store.Accounts);
        Assert.Empty(store.Assignments);
        Assert.Equal(1, store.AbortedTransactions);
        Assert.Equal(0, store.CommittedTransactions);
    }

    [Fact]
    public async Task Login_FiveFailedAttempts_LocksFor15Minutes_AndUnlocksAutomaticallyAfterExpiry()
    {
        var start = new DateTime(2026, 12, 16, 1, 0, 0, DateTimeKind.Utc);
        var clock = new FakeDateTimeProvider(start);
        var store = new InMemoryAuthStore();
        var hasher = new FakePasswordHasher();
        var register = new RegisterCommandHandler(store, store, store, hasher, clock);
        var login = new LoginCommandHandler(store, store, hasher, new FakeTokenService(), clock);

        await register.HandleAsync(new RegisterCommand("lockuser", "lock@example.com", "Password123"));

        for (var i = 1; i <= 4; i++)
        {
            var err = await Assert.ThrowsAsync<UnauthorizedAppException>(() =>
                login.HandleAsync(new LoginCommand("lockuser", "WrongPass1")));
            Assert.Equal("INVALID_CREDENTIALS", err.ErrorCode);
            Assert.Equal(i, store.Accounts[0].FailedLoginCount);
            Assert.Null(store.Accounts[0].LockedUntilUtc);
        }

        // 5th failure triggers 15-minute temporary lock without altering trang_thai
        var lockEx = await Assert.ThrowsAsync<LockedAppException>(() =>
            login.HandleAsync(new LoginCommand("lockuser", "WrongPass1")));
        Assert.Equal("ACCOUNT_LOCKED", lockEx.ErrorCode);
        Assert.Equal(start.AddMinutes(15), store.Accounts[0].LockedUntilUtc);
        Assert.Equal(Account.ActiveStatus, store.Accounts[0].Status);

        // Even with the right password during lock window, login is rejected
        clock.Advance(TimeSpan.FromMinutes(10));
        await Assert.ThrowsAsync<LockedAppException>(() =>
            login.HandleAsync(new LoginCommand("lockuser", "Password123")));

        // After 15 minutes, account automatically unlocks and resets counters on success
        clock.Advance(TimeSpan.FromMinutes(6));
        var success = await login.HandleAsync(new LoginCommand("lockuser", "Password123"));
        Assert.False(string.IsNullOrWhiteSpace(success.AccessToken));
        Assert.Equal(0, store.Accounts[0].FailedLoginCount);
        Assert.Null(store.Accounts[0].LockedUntilUtc);
        Assert.Equal(clock.UtcNow, store.Accounts[0].LastLoginAtUtc);
    }

    [Fact]
    public async Task Login_InactiveAccount_IsRejectedWithForbidden()
    {
        var clock = new FakeDateTimeProvider(DateTime.UtcNow);
        var store = new InMemoryAuthStore();
        var hasher = new FakePasswordHasher();
        store.Accounts.Add(new Account(
            id: store.GenerateId(),
            username: "inactive01",
            email: "inactive@example.com",
            passwordHash: hasher.Hash("Password123"),
            status: "DA_KHOA",
            isEmailVerified: false,
            phoneNumber: null,
            failedLoginCount: 0,
            lockedUntilUtc: null,
            lastLoginAtUtc: null,
            createdAtUtc: clock.UtcNow,
            updatedAtUtc: clock.UtcNow));

        var login = new LoginCommandHandler(store, store, hasher, new FakeTokenService(), clock);

        var ex = await Assert.ThrowsAsync<ForbiddenAppException>(() =>
            login.HandleAsync(new LoginCommand("inactive01", "Password123")));

        Assert.Equal("ACCOUNT_NOT_ACTIVE", ex.ErrorCode);
    }

    [Fact]
    public async Task Login_WithEmailInsteadOfUsername_IsRejected()
    {
        var clock = new FakeDateTimeProvider(DateTime.UtcNow);
        var store = new InMemoryAuthStore();
        var hasher = new FakePasswordHasher();
        var register = new RegisterCommandHandler(store, store, store, hasher, clock);
        var login = new LoginCommandHandler(store, store, hasher, new FakeTokenService(), clock);

        await register.HandleAsync(new RegisterCommand("onlyusername", "onlyemail@example.com", "Password123"));

        var ex = await Assert.ThrowsAsync<UnauthorizedAppException>(() =>
            login.HandleAsync(new LoginCommand("onlyemail@example.com", "Password123")));

        Assert.Equal("INVALID_CREDENTIALS", ex.ErrorCode);
    }

    [Fact]
    public async Task GetCurrentUser_ReturnsAuthenticatedAccountWithoutPasswordHash()
    {
        var clock = new FakeDateTimeProvider(DateTime.UtcNow);
        var store = new InMemoryAuthStore();
        var hasher = new FakePasswordHasher();
        var register = new RegisterCommandHandler(store, store, store, hasher, clock);
        var created = await register.HandleAsync(new RegisterCommand("meuser", "me@example.com", "Password123"));

        var currentUser = new FakeCurrentUserService(true, created.AccountId, created.Email, [Role.CustomerRoleCode]);
        var query = new GetCurrentUserQueryHandler(currentUser, store, store, clock);

        var me = await query.HandleAsync(new GetCurrentUserQuery());

        Assert.Equal(created.AccountId, me.AccountId);
        Assert.Equal("meuser", me.Username);
        Assert.Equal("me@example.com", me.Email);
        Assert.Equal([Role.CustomerRoleCode], me.Roles);
        Assert.False(me.EmailVerified);
    }

    private sealed class FakeDateTimeProvider(DateTime initialUtc) : IDateTimeProvider
    {
        public DateTime UtcNow { get; private set; } = initialUtc;
        public void Advance(TimeSpan delta) => UtcNow = UtcNow.Add(delta);
    }

    private sealed class FakePasswordHasher : IPasswordHasher
    {
        public string Hash(string plainPassword) => $"HASH::{plainPassword}";
        public bool Verify(string plainPassword, string passwordHash) => passwordHash == $"HASH::{plainPassword}";
    }

    private sealed class FakeTokenService : ITokenService
    {
        public AccessTokenResult GenerateAccessToken(Account account, IReadOnlyList<string> roleCodes) =>
            new($"jwt.{account.Id}.{string.Join(",", roleCodes)}", 900, DateTime.UtcNow.AddMinutes(15));
    }

    private sealed class FakeCurrentUserService(
        bool isAuthenticated,
        string? accountId,
        string? email,
        IReadOnlyList<string> roles) : ICurrentUserService
    {
        public bool IsAuthenticated => isAuthenticated;
        public string? AccountId => accountId;
        public string? Email => email;
        public IReadOnlyList<string> Roles => roles;
    }

    private sealed class InMemoryAuthStore : IAccountRepository, IRoleRepository, ITransactionUnitOfWork
    {
        private int _seq = 1;
        public Role CustomerRole { get; } = new("676000000000000000000001", Role.CustomerRoleCode, "Khách hàng");
        public List<Account> Accounts { get; } = [];
        public List<AccountRoleAssignment> Assignments { get; } = [];
        public bool FailNextRoleAssignment { get; set; }
        public int CommittedTransactions { get; private set; }
        public int AbortedTransactions { get; private set; }

        public string GenerateId() => $"67600000000000000001{_seq++:D4}";
        public string GenerateAssignmentId() => $"67600000000000000002{_seq++:D4}";

        public Task<Account?> GetByIdAsync(string accountId, CancellationToken ct = default) =>
            Task.FromResult(Accounts.FirstOrDefault(a => a.Id == accountId));

        public Task<Account?> GetByEmailAsync(string normalizedEmail, CancellationToken ct = default) =>
            Task.FromResult(Accounts.FirstOrDefault(a => a.Email == normalizedEmail));

        public Task<Account?> GetByUsernameAsync(string username, CancellationToken ct = default) =>
            Task.FromResult(Accounts.FirstOrDefault(a => a.Username == username));

        public Task<bool> ExistsByEmailAsync(string normalizedEmail, CancellationToken ct = default) =>
            Task.FromResult(Accounts.Any(a => a.Email == normalizedEmail));

        public Task<bool> ExistsByUsernameAsync(string username, CancellationToken ct = default) =>
            Task.FromResult(Accounts.Any(a => a.Username == username));

        public Task CreateAsync(Account account, CancellationToken ct = default)
        {
            Accounts.Add(account);
            return Task.CompletedTask;
        }

        public Task UpdateLoginStateAsync(Account account, CancellationToken ct = default) => Task.CompletedTask;

        public Task<Role?> GetByCodeAsync(string roleCode, CancellationToken ct = default) =>
            Task.FromResult<Role?>(roleCode == CustomerRole.Code ? CustomerRole : null);

        public Task AssignRoleAsync(AccountRoleAssignment assignment, CancellationToken ct = default)
        {
            if (FailNextRoleAssignment)
            {
                FailNextRoleAssignment = false;
                throw new InvalidOperationException("Simulated failure assigning role.");
            }

            Assignments.Add(assignment);
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<string>> GetActiveRoleCodesByAccountIdAsync(
            string accountId,
            DateTime utcNow,
            CancellationToken ct = default)
        {
            var codes = Assignments
                .Where(a => a.AccountId == accountId && a.IsEffective(utcNow))
                .Select(a => a.RoleId == CustomerRole.Id ? CustomerRole.Code : string.Empty)
                .Where(c => !string.IsNullOrEmpty(c))
                .ToList();
            return Task.FromResult<IReadOnlyList<string>>(codes);
        }

        public async Task<TResult> ExecuteInTransactionAsync<TResult>(
            Func<CancellationToken, Task<TResult>> operation,
            CancellationToken ct = default)
        {
            var accountsSnapshot = Accounts.ToList();
            var assignmentsSnapshot = Assignments.ToList();
            try
            {
                var result = await operation(ct);
                CommittedTransactions++;
                return result;
            }
            catch
            {
                Accounts.Clear();
                Accounts.AddRange(accountsSnapshot);
                Assignments.Clear();
                Assignments.AddRange(assignmentsSnapshot);
                AbortedTransactions++;
                throw;
            }
        }
    }
}
