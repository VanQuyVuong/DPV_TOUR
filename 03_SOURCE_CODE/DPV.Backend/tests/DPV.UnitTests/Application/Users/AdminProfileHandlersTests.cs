using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Users.Commands;
using DPV.Application.Features.Users.DTOs;
using DPV.Application.Features.Users.Queries;
using DPV.Domain.Entities;

namespace DPV.UnitTests.Application.Users;

public sealed class AdminProfileHandlersTests
{
    [Fact]
    public async Task GetAdminSelfProfile_WithoutStaffProfile_ReturnsAccountAndPrivilegedPolicy()
    {
        var clock = new FakeClock(new DateTime(2026, 12, 17, 9, 0, 0, DateTimeKind.Utc));
        var store = new FakeAdminProfileStore();
        store.SeedProfile("acc-admin", "demo_admin", "demo.admin@dpv-tour.local", Account.ActiveStatus, null, null, clock.UtcNow);

        var handler = new GetAdminSelfProfileQueryHandler(
            new FakeCurrentUser(true, "acc-admin", "demo.admin@dpv-tour.local", [Role.AdminRoleCode]),
            store,
            clock);

        var profile = await handler.HandleAsync(new GetAdminSelfProfileQuery());

        Assert.Equal("acc-admin", profile.Account.AccountId);
        Assert.Equal("demo_admin", profile.Account.Username);
        Assert.Null(profile.StaffProfile);
        Assert.False(profile.PrivilegedPolicy.WebPrivilegedCreationEnabled);
        Assert.Equal([Role.CustomerRoleCode], profile.PrivilegedPolicy.PublicSignupAllowedRoles);
    }

    [Fact]
    public async Task GetAdminSelfProfile_Unauthenticated_Throws401()
    {
        var clock = new FakeClock(new DateTime(2026, 12, 17, 9, 0, 0, DateTimeKind.Utc));
        var handler = new GetAdminSelfProfileQueryHandler(
            new FakeCurrentUser(false, null, null, []),
            new FakeAdminProfileStore(),
            clock);

        var ex = await Assert.ThrowsAsync<UnauthorizedAppException>(() =>
            handler.HandleAsync(new GetAdminSelfProfileQuery()));

        Assert.Equal(401, ex.StatusCode);
    }

    [Fact]
    public async Task UpdateAdminSelfProfile_PhoneOnlyWithoutStaffProfile_UpdatesPhoneAndWritesAudit()
    {
        var clock = new FakeClock(new DateTime(2026, 12, 17, 9, 0, 0, DateTimeKind.Utc));
        var store = new FakeAdminProfileStore();
        store.SeedProfile("acc-admin", "demo_admin", "demo.admin@dpv-tour.local", Account.ActiveStatus, "0901000000", null, clock.UtcNow.AddDays(-1));

        var handler = new UpdateAdminSelfProfileCommandHandler(
            new FakeCurrentUser(true, "acc-admin", "demo.admin@dpv-tour.local", [Role.AdminRoleCode]),
            store, store, store, clock);

        var result = await handler.HandleAsync(new UpdateAdminSelfProfileCommand(
            PhoneNumber: " 0909888777 ",
            PhoneNumberProvided: true,
            IpAddress: "127.0.0.1",
            CorrelationId: "corr-prof-1"));

        Assert.Equal("0909888777", result.Profile.Account.PhoneNumber);
        Assert.Null(result.Profile.StaffProfile);
        Assert.Single(store.AuditLogs);
        Assert.Equal(AdminAuditActions.UpdateAdminProfile, store.AuditLogs[0].Action);
        Assert.Equal("0901000000", store.AuditLogs[0].OldData?["so_dien_thoai"]);
        Assert.Equal("0909888777", store.AuditLogs[0].NewData?["so_dien_thoai"]);
    }

    [Fact]
    public async Task UpdateAdminSelfProfile_StaffFieldsWhenNoStaffProfile_Throws409()
    {
        var clock = new FakeClock(new DateTime(2026, 12, 17, 9, 0, 0, DateTimeKind.Utc));
        var store = new FakeAdminProfileStore();
        store.SeedProfile("acc-admin", "demo_admin", "demo.admin@dpv-tour.local", Account.ActiveStatus, null, null, clock.UtcNow);

        var handler = new UpdateAdminSelfProfileCommandHandler(
            new FakeCurrentUser(true, "acc-admin", "demo.admin@dpv-tour.local", [Role.AdminRoleCode]),
            store, store, store, clock);

        var ex = await Assert.ThrowsAsync<ConflictAppException>(() =>
            handler.HandleAsync(new UpdateAdminSelfProfileCommand(
                FullName: "Nguyen Van Admin",
                FullNameProvided: true)));

        Assert.Equal(409, ex.StatusCode);
        Assert.Equal("STAFF_PROFILE_NOT_FOUND", ex.ErrorCode);
    }

    [Fact]
    public async Task UpdateAdminSelfProfile_WithStaffProfile_UpdatesBothAccountAndStaffAndWritesAudit()
    {
        var clock = new FakeClock(new DateTime(2026, 12, 17, 9, 0, 0, DateTimeKind.Utc));
        var store = new FakeAdminProfileStore();
        var staff = new AdminStaffProfileDetailDto(
            StaffProfileId: "staff-1",
            StaffCode: "NS-ADM-01",
            FullName: "Admin Cũ",
            BirthDateUtc: new DateTime(1995, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            Gender: "Nam",
            PhoneNumber: "0901000000",
            Address: "Hà Nội",
            JoinedAtUtc: clock.UtcNow.AddYears(-1),
            Status: "DANG_LAM_VIEC",
            Note: null);
        store.SeedProfile("acc-admin", "demo_admin", "demo.admin@dpv-tour.local", Account.ActiveStatus, "0901000000", staff, clock.UtcNow.AddDays(-2));

        var handler = new UpdateAdminSelfProfileCommandHandler(
            new FakeCurrentUser(true, "acc-admin", "demo.admin@dpv-tour.local", [Role.AdminRoleCode]),
            store, store, store, clock);

        var result = await handler.HandleAsync(new UpdateAdminSelfProfileCommand(
            PhoneNumber: "0912345678",
            PhoneNumberProvided: true,
            FullName: "Nguyễn Quản Trị",
            FullNameProvided: true,
            Address: "TP. Hồ Chí Minh",
            AddressProvided: true));

        Assert.Equal("0912345678", result.Profile.Account.PhoneNumber);
        Assert.NotNull(result.Profile.StaffProfile);
        Assert.Equal("Nguyễn Quản Trị", result.Profile.StaffProfile.FullName);
        Assert.Equal("0912345678", result.Profile.StaffProfile.PhoneNumber);
        Assert.Equal("TP. Hồ Chí Minh", result.Profile.StaffProfile.Address);
        Assert.Single(store.AuditLogs);
        Assert.Equal(AdminAuditActions.UpdateAdminProfile, store.AuditLogs[0].Action);
    }

    [Fact]
    public async Task UpdateAdminSelfProfile_EmptyPayloadOrInvalidPhone_Throws400ValidationError()
    {
        var clock = new FakeClock(new DateTime(2026, 12, 17, 9, 0, 0, DateTimeKind.Utc));
        var store = new FakeAdminProfileStore();
        var handler = new UpdateAdminSelfProfileCommandHandler(
            new FakeCurrentUser(true, "acc-admin", "demo.admin@dpv-tour.local", [Role.AdminRoleCode]),
            store, store, store, clock);

        var ex1 = await Assert.ThrowsAsync<ValidationAppException>(() =>
            handler.HandleAsync(new UpdateAdminSelfProfileCommand()));
        Assert.Equal(400, ex1.StatusCode);

        var ex2 = await Assert.ThrowsAsync<ValidationAppException>(() =>
            handler.HandleAsync(new UpdateAdminSelfProfileCommand(PhoneNumber: "abc", PhoneNumberProvided: true)));
        Assert.Equal(400, ex2.StatusCode);
    }

    private sealed class FakeClock(DateTime utcNow) : IDateTimeProvider
    {
        public DateTime UtcNow { get; } = utcNow;
    }

    private sealed class FakeCurrentUser(bool isAuthenticated, string? accountId, string? email, IReadOnlyList<string> roles) : ICurrentUserService
    {
        public bool IsAuthenticated { get; } = isAuthenticated;
        public string? AccountId { get; } = accountId;
        public string? Email { get; } = email;
        public IReadOnlyList<string> Roles { get; } = roles;
    }

    private sealed class FakeAdminProfileStore : IAdminProfileRepository, ISystemAuditLogRepository, ITransactionUnitOfWork
    {
        private int _seq;
        private readonly Dictionary<string, AdminSelfProfileDto> _profiles = new(StringComparer.Ordinal);
        public List<SystemAuditLog> AuditLogs { get; } = [];

        public string GenerateId() => $"audit-{++_seq}";

        public void SeedProfile(string accountId, string username, string email, string status, string? phone, AdminStaffProfileDetailDto? staff, DateTime now)
        {
            _profiles[accountId] = new AdminSelfProfileDto(
                Account: new AdminSelfAccountDto(accountId, username, email, status, true, phone, 0, now, now, now),
                ActiveRoles: [new AdminAccountRoleDto(Role.AdminRoleCode, "Quản trị viên", now, null)],
                StaffProfile: staff,
                PrivilegedPolicy: new PrivilegedProvisioningPolicyDto(
                    PublicSignupAllowedRoles: [Role.CustomerRoleCode],
                    PrivilegedBootstrapMethod: "BACKEND_CLI_SEED_ADMIN",
                    WebPrivilegedCreationEnabled: false,
                    BootstrapCommandHint: "dotnet run -- --seed-admin",
                    ActiveAdminCount: 1,
                    InternalRoleCounts: [new InternalRoleCountDto(Role.AdminRoleCode, "Quản trị viên", 1)]));
        }

        public Task<TResult> ExecuteInTransactionAsync<TResult>(Func<CancellationToken, Task<TResult>> operation, CancellationToken ct = default) =>
            operation(ct);

        public Task<AdminSelfProfileDto?> GetAdminSelfProfileAsync(string accountId, DateTime utcNow, CancellationToken ct = default) =>
            Task.FromResult(_profiles.TryGetValue(accountId, out var p) ? p : null);

        public Task UpdateAccountContactAsync(string accountId, string? phoneNumber, DateTime updatedAtUtc, CancellationToken ct = default)
        {
            if (_profiles.TryGetValue(accountId, out var current))
            {
                _profiles[accountId] = current with
                {
                    Account = current.Account with { PhoneNumber = phoneNumber, UpdatedAtUtc = updatedAtUtc }
                };
            }
            return Task.CompletedTask;
        }

        public Task UpdateLinkedStaffProfileAsync(
            string staffProfileId,
            string fullName,
            DateTime? birthDateUtc,
            string? gender,
            string? phoneNumber,
            string? address,
            string? note,
            CancellationToken ct = default)
        {
            var kvp = _profiles.FirstOrDefault(p => p.Value.StaffProfile?.StaffProfileId == staffProfileId);
            if (kvp.Key is not null && kvp.Value.StaffProfile is not null)
            {
                _profiles[kvp.Key] = kvp.Value with
                {
                    StaffProfile = kvp.Value.StaffProfile with
                    {
                        FullName = fullName,
                        BirthDateUtc = birthDateUtc,
                        Gender = gender,
                        PhoneNumber = phoneNumber,
                        Address = address,
                        Note = note
                    }
                };
            }
            return Task.CompletedTask;
        }

        public Task CreateAsync(SystemAuditLog auditLog, CancellationToken ct = default)
        {
            AuditLogs.Add(auditLog);
            return Task.CompletedTask;
        }
    }
}
