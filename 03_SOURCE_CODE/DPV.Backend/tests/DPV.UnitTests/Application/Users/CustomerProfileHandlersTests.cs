using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Users.Commands;
using DPV.Application.Features.Users.Queries;
using DPV.Domain.Entities;

namespace DPV.UnitTests.Application.Users;

public sealed class CustomerProfileHandlersTests
{
    [Fact]
    public async Task GetMyProfile_AutoCreatesCustomerWithSequentialCode()
    {
        var repo = new InMemoryCustomerProfileRepository();
        var user = new FakeCurrentUser("acc-1");

        var handler = new GetMyProfileQueryHandler(user, repo);
        var profile = await handler.HandleAsync(new GetMyProfileQuery(), CancellationToken.None);

        Assert.Equal("acc-1", profile.AccountId);
        Assert.Equal("KH-000001", profile.CustomerCode);
    }

    [Fact]
    public async Task UpdateMyProfile_UpdatesFieldsAndKeepsCode()
    {
        var repo = new InMemoryCustomerProfileRepository();
        var user = new FakeCurrentUser("acc-1");

        var handler = new UpdateMyProfileCommandHandler(user, repo);
        var updated = await handler.HandleAsync(
            new UpdateMyProfileCommand("Nguyễn Văn A", null, "NAM", "0901234567", "Hà Nội", "Việt Nam"),
            CancellationToken.None);

        Assert.Equal("KH-000001", updated.CustomerCode);
        Assert.Equal("Nguyễn Văn A", updated.FullName);
        Assert.Equal("0901234567", updated.Phone);
    }

    private sealed class FakeCurrentUser(string accountId) : ICurrentUserService
    {
        public bool IsAuthenticated => true;
        public string? AccountId => accountId;
        public string? Email => $"{accountId}@test.local";
        public IReadOnlyList<string> Roles => ["KHACH_HANG"];
        public string? CorrelationId => "corr-1";
        public string? IpAddress => "127.0.0.1";
    }

    private sealed class InMemoryCustomerProfileRepository : ICustomerProfileRepository
    {
        private readonly Dictionary<string, CustomerProfile> _byAccount = new();
        private int _seq;

        public Task<CustomerProfile?> GetByAccountIdAsync(string accountId, CancellationToken cancellationToken) =>
            Task.FromResult(_byAccount.GetValueOrDefault(accountId));

        public Task<CustomerProfile> EnsureByAccountIdAsync(string accountId, string defaultFullName, CancellationToken cancellationToken)
        {
            if (_byAccount.TryGetValue(accountId, out var existing)) return Task.FromResult(existing);
            _seq++;
            var created = new CustomerProfile
            {
                Id = $"kh-{_seq}",
                AccountId = accountId,
                CustomerCode = $"KH-{_seq:D6}",
                FullName = defaultFullName,
                CreatedAtUtc = DateTime.UtcNow
            };
            _byAccount[accountId] = created;
            return Task.FromResult(created);
        }

        public async Task<CustomerProfile> UpsertByAccountIdAsync(
            string accountId,
            string fullName,
            DateTime? dateOfBirthUtc,
            string? gender,
            string? phone,
            string? address,
            string? nationality,
            CancellationToken cancellationToken)
        {
            var profile = await EnsureByAccountIdAsync(accountId, fullName, cancellationToken);
            profile.FullName = fullName;
            profile.DateOfBirthUtc = dateOfBirthUtc;
            profile.Gender = gender;
            profile.Phone = phone;
            profile.Address = address;
            profile.Nationality = nationality;
            return profile;
        }
    }
}
