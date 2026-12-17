using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Users.Commands;
using DPV.Application.Features.Users.Queries;
using DPV.Domain.Entities;

namespace DPV.UnitTests.Application.Users;

public sealed class CustomerProfileHandlersTests
{
    [Fact]
    public async Task GetMyProfile_ReturnsOnlyCurrentUserProfile()
    {
        var repo = new InMemoryCustomerProfileRepository(
            new CustomerProfile("p1", "acc1", "Nguyen Van A", "0901111111"),
            new CustomerProfile("p2", "acc2", "Tran Thi B", "0902222222"));

        var handler = new GetMyProfileQueryHandler(
            new FakeCurrentUserService(true, "acc1", "a@example.com"),
            repo);

        var result = await handler.HandleAsync(new GetMyProfileQuery(), CancellationToken.None);

        Assert.Equal("acc1", result.AccountId);
        Assert.Equal("Nguyen Van A", result.FullName);
        Assert.Equal("a@example.com", result.Email);
    }

    [Fact]
    public async Task GetMyProfile_ThrowsUnauthorized_WhenNotAuthenticated()
    {
        var handler = new GetMyProfileQueryHandler(
            new FakeCurrentUserService(false, null, null),
            new InMemoryCustomerProfileRepository());

        await Assert.ThrowsAsync<UnauthorizedAppException>(() =>
            handler.HandleAsync(new GetMyProfileQuery(), CancellationToken.None));
    }

    [Fact]
    public async Task UpdateMyProfile_UpdatesOnlyCurrentUserAndPreventsDuplicates()
    {
        var repo = new InMemoryCustomerProfileRepository(
            new CustomerProfile("p1", "acc1", "Old Name", "0900000000"),
            new CustomerProfile("p2", "acc2", "Other User", "0999999999"));

        var handler = new UpdateMyProfileCommandHandler(
            new FakeCurrentUserService(true, "acc1", "a@example.com"),
            repo);

        var updated = await handler.HandleAsync(
            new UpdateMyProfileCommand("  New Name  ", " 0912345678 "),
            CancellationToken.None);

        Assert.Equal("acc1", updated.AccountId);
        Assert.Equal("New Name", updated.FullName);
        Assert.Equal("0912345678", updated.Phone);
        Assert.Equal(2, repo.Count);
        Assert.Equal("Other User", (await repo.GetByAccountIdAsync("acc2", CancellationToken.None))!.FullName);
    }

    [Fact]
    public async Task UpdateMyProfile_ThrowsValidationException_WhenFullNameIsEmpty()
    {
        var handler = new UpdateMyProfileCommandHandler(
            new FakeCurrentUserService(true, "acc1", "a@example.com"),
            new InMemoryCustomerProfileRepository());

        await Assert.ThrowsAsync<ValidationAppException>(() =>
            handler.HandleAsync(new UpdateMyProfileCommand("   ", "0912345678"), CancellationToken.None));
    }

    private sealed class FakeCurrentUserService : ICurrentUserService
    {
        public bool IsAuthenticated { get; }
        public string? AccountId { get; }
        public string? Email { get; }
        public IReadOnlyList<string> Roles { get; } = ["KHACH_HANG"];

        public FakeCurrentUserService(bool isAuthenticated, string? accountId, string? email)
        {
            IsAuthenticated = isAuthenticated;
            AccountId = accountId;
            Email = email;
        }
    }

    private sealed class InMemoryCustomerProfileRepository : ICustomerProfileRepository
    {
        private readonly Dictionary<string, CustomerProfile> _byAccountId = new(StringComparer.Ordinal);

        public InMemoryCustomerProfileRepository(params CustomerProfile[] seed)
        {
            foreach (var profile in seed)
            {
                _byAccountId[profile.AccountId] = profile;
            }
        }

        public int Count => _byAccountId.Count;

        public Task<CustomerProfile?> GetByAccountIdAsync(string accountId, CancellationToken cancellationToken) =>
            Task.FromResult(_byAccountId.TryGetValue(accountId, out var profile) ? profile : null);

        public Task<CustomerProfile> UpsertByAccountIdAsync(
            string accountId,
            string fullName,
            string? phone,
            CancellationToken cancellationToken)
        {
            if (_byAccountId.TryGetValue(accountId, out var existing))
            {
                existing.UpdateDetails(fullName, phone);
                return Task.FromResult(existing);
            }

            var created = new CustomerProfile(Guid.NewGuid().ToString("N"), accountId, fullName, phone);
            _byAccountId[accountId] = created;
            return Task.FromResult(created);
        }
    }
}
