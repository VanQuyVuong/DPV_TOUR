using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Identity.Commands;
using DPV.Application.Features.Identity.Queries;
using DPV.Domain.Entities;

namespace DPV.UnitTests.Application.Identity;

public sealed class AuthenticationHandlersTests
{
    private static readonly OtpPolicySettings DefaultOtpPolicy = new(
        CodeLength: 6,
        OtpExpiryMinutes: 5,
        MaxFailedAttempts: 5,
        ResendCooldownSeconds: 60,
        MaxSendsPerHour: 5,
        PendingRegistrationExpiryMinutes: 30);

    [Fact]
    public async Task RequestAndVerifyOtp_ValidFlow_CreatesVerifiedCustomerAndRoleInTransactionWithoutJwt()
    {
        var clock = new FakeDateTimeProvider(new DateTime(2026, 12, 16, 1, 0, 0, DateTimeKind.Utc));
        var store = new InMemoryAuthStore();
        var hasher = new FakePasswordHasher();
        var otpService = new FakeOtpService(DefaultOtpPolicy, "654321");
        var emailService = new FakeEmailService();

        var requestHandler = new RequestRegisterOtpCommandHandler(store, store, hasher, otpService, emailService, clock);
        var verifyHandler = new VerifyRegisterOtpCommandHandler(store, store, store, otpService, store, clock);

        var requestResult = await requestHandler.HandleAsync(
            new RequestRegisterOtpCommand("khachhang01", "  TestUser@Example.COM ", "Password123"));

        Assert.Equal("testuser@example.com", requestResult.Email);
        Assert.Equal(300, requestResult.OtpExpiresInSeconds);
        Assert.Equal(60, requestResult.ResendAfterSeconds);
        Assert.Empty(store.Accounts);
        Assert.Empty(store.Assignments);
        Assert.Single(store.PendingRegistrations);
        Assert.Single(emailService.SentEmails);
        Assert.Equal("654321", emailService.SentEmails[0].OtpCode);
        Assert.NotEqual("Password123", store.PendingRegistrations[0].PasswordHash);
        Assert.NotEqual("654321", store.PendingRegistrations[0].OtpHash);
        Assert.Equal(PendingRegistration.DeliveryStatusSent, store.PendingRegistrations[0].DeliveryStatus);
        Assert.Equal(1, store.PendingRegistrations[0].SendCount);

        clock.Advance(TimeSpan.FromMinutes(1));
        var verifyResult = await verifyHandler.HandleAsync(
            new VerifyRegisterOtpCommand("TESTUSER@example.com", "654321"));

        Assert.Equal("khachhang01", verifyResult.Username);
        Assert.Equal("testuser@example.com", verifyResult.Email);
        Assert.Equal(Account.ActiveStatus, verifyResult.Status);
        Assert.True(verifyResult.EmailVerified);
        Assert.Equal([Role.CustomerRoleCode], verifyResult.Roles);
        Assert.Single(store.Accounts);
        Assert.Single(store.Assignments);
        Assert.Empty(store.PendingRegistrations);
        Assert.Equal(1, store.CommittedTransactions);
    }

    [Fact]
    public async Task RequestOtp_LevelAAntiEnumeration_ExistingUsernameOrEmailReturnsGenericWithoutSendingEmail()
    {
        var clock = new FakeDateTimeProvider(new DateTime(2026, 12, 16, 1, 0, 0, DateTimeKind.Utc));
        var store = new InMemoryAuthStore();
        var hasher = new FakePasswordHasher();
        var otpService = new FakeOtpService(DefaultOtpPolicy, "111111", "222222", "333333");
        var emailService = new FakeEmailService();

        var requestHandler = new RequestRegisterOtpCommandHandler(store, store, hasher, otpService, emailService, clock);
        var verifyHandler = new VerifyRegisterOtpCommandHandler(store, store, store, otpService, store, clock);

        await requestHandler.HandleAsync(new RequestRegisterOtpCommand("existing_user", "existing@dpv.vn", "Password123"));
        await verifyHandler.HandleAsync(new VerifyRegisterOtpCommand("existing@dpv.vn", "111111"));
        Assert.Single(emailService.SentEmails);

        var dupEmailResult = await requestHandler.HandleAsync(
            new RequestRegisterOtpCommand("brand_new_user", "EXISTING@dpv.vn", "Password123"));
        Assert.Equal("existing@dpv.vn", dupEmailResult.Email);
        Assert.Single(emailService.SentEmails);
        Assert.Empty(store.PendingRegistrations);

        var dupUserResult = await requestHandler.HandleAsync(
            new RequestRegisterOtpCommand("existing_user", "new@dpv.vn", "Password123"));
        Assert.Equal("new@dpv.vn", dupUserResult.Email);
        Assert.Single(emailService.SentEmails);
        Assert.Empty(store.PendingRegistrations);
    }

    [Fact]
    public async Task RequestOtp_ActivePendingExists_DoesNotOverwriteOrSendDuplicateEmail()
    {
        var clock = new FakeDateTimeProvider(new DateTime(2026, 12, 16, 1, 0, 0, DateTimeKind.Utc));
        var store = new InMemoryAuthStore();
        var otpService = new FakeOtpService(DefaultOtpPolicy, "111222", "999888");
        var emailService = new FakeEmailService();
        var requestHandler = new RequestRegisterOtpCommandHandler(
            store, store, new FakePasswordHasher(), otpService, emailService, clock);

        await requestHandler.HandleAsync(new RequestRegisterOtpCommand("user_first", "same@dpv.vn", "Password123"));
        var originalHash = store.PendingRegistrations[0].PasswordHash;
        var originalOtpHash = store.PendingRegistrations[0].OtpHash;

        clock.Advance(TimeSpan.FromSeconds(10));
        await requestHandler.HandleAsync(new RequestRegisterOtpCommand("attacker_user", "same@dpv.vn", "OtherPass123"));

        Assert.Single(emailService.SentEmails);
        Assert.Single(store.PendingRegistrations);
        Assert.Equal("user_first", store.PendingRegistrations[0].Username);
        Assert.Equal(originalHash, store.PendingRegistrations[0].PasswordHash);
        Assert.Equal(originalOtpHash, store.PendingRegistrations[0].OtpHash);
    }

    [Fact]
    public async Task RequestOtp_WhenSmtpFails_DeletesPendingRecordAndThrows503()
    {
        var clock = new FakeDateTimeProvider(new DateTime(2026, 12, 16, 1, 0, 0, DateTimeKind.Utc));
        var store = new InMemoryAuthStore();
        var emailService = new FakeEmailService { FailNextSend = true };
        var requestHandler = new RequestRegisterOtpCommandHandler(
            store, store, new FakePasswordHasher(), new FakeOtpService(DefaultOtpPolicy, "123456"), emailService, clock);

        var ex = await Assert.ThrowsAsync<ServiceUnavailableAppException>(() =>
            requestHandler.HandleAsync(new RequestRegisterOtpCommand("smtpfail01", "smtpfail@dpv.vn", "Password123")));

        Assert.Equal("EMAIL_DELIVERY_FAILED", ex.ErrorCode);
        Assert.Empty(store.PendingRegistrations);
        Assert.Empty(store.Accounts);
    }

    [Fact]
    public async Task VerifyOtp_FiveWrongAttempts_InvalidatesOtp_AndResendResetsAttempts()
    {
        var clock = new FakeDateTimeProvider(new DateTime(2026, 12, 16, 1, 0, 0, DateTimeKind.Utc));
        var store = new InMemoryAuthStore();
        var otpService = new FakeOtpService(DefaultOtpPolicy, "111111", "222222");
        var emailService = new FakeEmailService();

        var requestHandler = new RequestRegisterOtpCommandHandler(store, store, new FakePasswordHasher(), otpService, emailService, clock);
        var verifyHandler = new VerifyRegisterOtpCommandHandler(store, store, store, otpService, store, clock);
        var resendHandler = new ResendRegisterOtpCommandHandler(store, otpService, emailService, clock);

        await requestHandler.HandleAsync(new RequestRegisterOtpCommand("wrongotp01", "wrongotp@dpv.vn", "Password123"));

        for (var i = 1; i <= 4; i++)
        {
            var err = await Assert.ThrowsAsync<BadRequestAppException>(() =>
                verifyHandler.HandleAsync(new VerifyRegisterOtpCommand("wrongotp@dpv.vn", "000000")));
            Assert.Equal("INVALID_OTP", err.ErrorCode);
            Assert.Equal(i, store.PendingRegistrations[0].FailedAttempts);
        }

        var maxEx = await Assert.ThrowsAsync<TooManyRequestsAppException>(() =>
            verifyHandler.HandleAsync(new VerifyRegisterOtpCommand("wrongotp@dpv.vn", "000000")));
        Assert.Equal("OTP_MAX_ATTEMPTS_EXCEEDED", maxEx.ErrorCode);

        var blockedEx = await Assert.ThrowsAsync<TooManyRequestsAppException>(() =>
            verifyHandler.HandleAsync(new VerifyRegisterOtpCommand("wrongotp@dpv.vn", "111111")));
        Assert.Equal("OTP_MAX_ATTEMPTS_EXCEEDED", blockedEx.ErrorCode);

        clock.Advance(TimeSpan.FromSeconds(61));
        var resendRes = await resendHandler.HandleAsync(new ResendRegisterOtpCommand("wrongotp@dpv.vn"));
        Assert.Equal(3, resendRes.RemainingResends);
        Assert.Equal(0, store.PendingRegistrations[0].FailedAttempts);

        await Assert.ThrowsAsync<BadRequestAppException>(() =>
            verifyHandler.HandleAsync(new VerifyRegisterOtpCommand("wrongotp@dpv.vn", "111111")));

        var verified = await verifyHandler.HandleAsync(new VerifyRegisterOtpCommand("wrongotp@dpv.vn", "222222"));
        Assert.True(verified.EmailVerified);
    }

    [Fact]
    public async Task VerifyOtp_ExpiredOtpOrExpiredRegistration_IsRejectedRegardlessOfTtlDelay()
    {
        var clock = new FakeDateTimeProvider(new DateTime(2026, 12, 16, 1, 0, 0, DateTimeKind.Utc));
        var store = new InMemoryAuthStore();
        var otpService = new FakeOtpService(DefaultOtpPolicy, "555555");
        var emailService = new FakeEmailService();

        var requestHandler = new RequestRegisterOtpCommandHandler(store, store, new FakePasswordHasher(), otpService, emailService, clock);
        var verifyHandler = new VerifyRegisterOtpCommandHandler(store, store, store, otpService, store, clock);

        await requestHandler.HandleAsync(new RequestRegisterOtpCommand("expuser", "exp@dpv.vn", "Password123"));

        clock.Advance(TimeSpan.FromMinutes(6));
        var otpExp = await Assert.ThrowsAsync<BadRequestAppException>(() =>
            verifyHandler.HandleAsync(new VerifyRegisterOtpCommand("exp@dpv.vn", "555555")));
        Assert.Equal("OTP_EXPIRED", otpExp.ErrorCode);
        Assert.Single(store.PendingRegistrations);

        clock.Advance(TimeSpan.FromMinutes(25));
        var regExp = await Assert.ThrowsAsync<BadRequestAppException>(() =>
            verifyHandler.HandleAsync(new VerifyRegisterOtpCommand("exp@dpv.vn", "555555")));
        Assert.Equal("REGISTRATION_EXPIRED", regExp.ErrorCode);
        Assert.Empty(store.PendingRegistrations);
    }

    [Fact]
    public async Task ResendOtp_Option6A_WhenSmtpFails_RestoresValidOldOtpAndPreservesFailedCountWithoutCooldownPenalty()
    {
        var clock = new FakeDateTimeProvider(new DateTime(2026, 12, 16, 1, 0, 0, DateTimeKind.Utc));
        var store = new InMemoryAuthStore();
        var otpService = new FakeOtpService(DefaultOtpPolicy, "111111", "222222");
        var emailService = new FakeEmailService();

        var requestHandler = new RequestRegisterOtpCommandHandler(store, store, new FakePasswordHasher(), otpService, emailService, clock);
        var verifyHandler = new VerifyRegisterOtpCommandHandler(store, store, store, otpService, store, clock);
        var resendHandler = new ResendRegisterOtpCommandHandler(store, otpService, emailService, clock);

        await requestHandler.HandleAsync(new RequestRegisterOtpCommand("opt6a_user", "opt6a@dpv.vn", "Password123"));

        await Assert.ThrowsAsync<BadRequestAppException>(() =>
            verifyHandler.HandleAsync(new VerifyRegisterOtpCommand("opt6a@dpv.vn", "000000")));
        await Assert.ThrowsAsync<BadRequestAppException>(() =>
            verifyHandler.HandleAsync(new VerifyRegisterOtpCommand("opt6a@dpv.vn", "000000")));
        Assert.Equal(2, store.PendingRegistrations[0].FailedAttempts);

        clock.Advance(TimeSpan.FromSeconds(61));
        emailService.FailNextSend = true;
        var smtpEx = await Assert.ThrowsAsync<ServiceUnavailableAppException>(() =>
            resendHandler.HandleAsync(new ResendRegisterOtpCommand("opt6a@dpv.vn")));
        Assert.Equal("EMAIL_DELIVERY_FAILED", smtpEx.ErrorCode);

        var restored = store.PendingRegistrations[0];
        Assert.Equal(PendingRegistration.DeliveryStatusFailed, restored.DeliveryStatus);
        Assert.Equal(1, restored.SendCount);
        Assert.Equal(2, restored.FailedAttempts);
        Assert.Null(restored.PreviousOtpHash);

        // Undelivered new OTP 222222 MUST NOT work, while restored valid old OTP 111111 STILL works.
        await Assert.ThrowsAsync<BadRequestAppException>(() =>
            verifyHandler.HandleAsync(new VerifyRegisterOtpCommand("opt6a@dpv.vn", "222222")));

        var verified = await verifyHandler.HandleAsync(new VerifyRegisterOtpCommand("opt6a@dpv.vn", "111111"));
        Assert.Equal("opt6a_user", verified.Username);
    }

    [Fact]
    public async Task ResendOtp_Option6A_WhenConcurrentResendInProgress_IsRejected()
    {
        var clock = new FakeDateTimeProvider(new DateTime(2026, 12, 16, 1, 0, 0, DateTimeKind.Utc));
        var store = new InMemoryAuthStore();
        var otpService = new FakeOtpService(DefaultOtpPolicy, "111111", "222222", "333333");
        var emailService = new FakeEmailService();

        var requestHandler = new RequestRegisterOtpCommandHandler(store, store, new FakePasswordHasher(), otpService, emailService, clock);
        var resendHandler = new ResendRegisterOtpCommandHandler(store, otpService, emailService, clock);

        await requestHandler.HandleAsync(new RequestRegisterOtpCommand("conc_user", "conc@dpv.vn", "Password123"));
        clock.Advance(TimeSpan.FromSeconds(61));

        // Simulate in-flight DANG_GUI lock acquired by another request 2 seconds ago
        var p = store.PendingRegistrations[0];
        store.PendingRegistrations[0] = new PendingRegistration(
            p.Id, p.Username, p.Email, p.PasswordHash, p.OtpHash, p.OtpExpiresAtUtc,
            p.FailedAttempts, p.SendCount, p.ResendAvailableAtUtc, PendingRegistration.DeliveryStatusSending,
            null, null, null, p.CreatedAtUtc, clock.UtcNow.AddSeconds(-2), p.ExpiresAtUtc);

        var ex = await Assert.ThrowsAsync<TooManyRequestsAppException>(() =>
            resendHandler.HandleAsync(new ResendRegisterOtpCommand("conc@dpv.vn")));
        Assert.Equal("OTP_RESEND_IN_PROGRESS", ex.ErrorCode);
    }

    [Fact]
    public async Task ResendOtp_CooldownAndMax5PerHour_AreStrictlyEnforced()
    {
        var clock = new FakeDateTimeProvider(new DateTime(2026, 12, 16, 1, 0, 0, DateTimeKind.Utc));
        var store = new InMemoryAuthStore();
        var otpService = new FakeOtpService(DefaultOtpPolicy, "100001", "100002", "100003", "100004", "100005", "100006");
        var emailService = new FakeEmailService();

        var requestHandler = new RequestRegisterOtpCommandHandler(store, store, new FakePasswordHasher(), otpService, emailService, clock);
        var resendHandler = new ResendRegisterOtpCommandHandler(store, otpService, emailService, clock);

        await requestHandler.HandleAsync(new RequestRegisterOtpCommand("ratelimit01", "rl@dpv.vn", "Password123"));

        clock.Advance(TimeSpan.FromSeconds(20));
        var cooldownEx = await Assert.ThrowsAsync<TooManyRequestsAppException>(() =>
            resendHandler.HandleAsync(new ResendRegisterOtpCommand("rl@dpv.vn")));
        Assert.Equal("OTP_COOLDOWN_ACTIVE", cooldownEx.ErrorCode);
        Assert.Equal(40, cooldownEx.RetryAfterSeconds);

        for (var send = 2; send <= 5; send++)
        {
            clock.Advance(TimeSpan.FromSeconds(61));
            await resendHandler.HandleAsync(new ResendRegisterOtpCommand("rl@dpv.vn"));
        }

        clock.Advance(TimeSpan.FromSeconds(61));
        var limitEx = await Assert.ThrowsAsync<TooManyRequestsAppException>(() =>
            resendHandler.HandleAsync(new ResendRegisterOtpCommand("rl@dpv.vn")));
        Assert.Equal("OTP_RATE_LIMIT_EXCEEDED", limitEx.ErrorCode);
    }

    [Fact]
    public async Task VerifyOtp_WhenRoleAssignmentFails_RollsBackAccountAndRestoresPending()
    {
        var clock = new FakeDateTimeProvider(new DateTime(2026, 12, 16, 1, 0, 0, DateTimeKind.Utc));
        var store = new InMemoryAuthStore();
        var otpService = new FakeOtpService(DefaultOtpPolicy, "777777");
        var emailService = new FakeEmailService();

        var requestHandler = new RequestRegisterOtpCommandHandler(store, store, new FakePasswordHasher(), otpService, emailService, clock);
        var verifyHandler = new VerifyRegisterOtpCommandHandler(store, store, store, otpService, store, clock);

        await requestHandler.HandleAsync(new RequestRegisterOtpCommand("rollbackuser", "rollback@dpv.vn", "Password123"));

        store.FailNextRoleAssignment = true;
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            verifyHandler.HandleAsync(new VerifyRegisterOtpCommand("rollback@dpv.vn", "777777")));

        Assert.Empty(store.Accounts);
        Assert.Empty(store.Assignments);
        Assert.Single(store.PendingRegistrations);
        Assert.Equal(1, store.AbortedTransactions);
        Assert.Equal(0, store.CommittedTransactions);
    }

    [Fact]
    public async Task VerifyOtp_ConcurrentDoubleVerify_OnlyCreatesSingleAccount()
    {
        var clock = new FakeDateTimeProvider(new DateTime(2026, 12, 16, 1, 0, 0, DateTimeKind.Utc));
        var store = new InMemoryAuthStore();
        var otpService = new FakeOtpService(DefaultOtpPolicy, "888888");
        var emailService = new FakeEmailService();

        var requestHandler = new RequestRegisterOtpCommandHandler(store, store, new FakePasswordHasher(), otpService, emailService, clock);
        var verifyHandler = new VerifyRegisterOtpCommandHandler(store, store, store, otpService, store, clock);

        await requestHandler.HandleAsync(new RequestRegisterOtpCommand("raceuser", "race@dpv.vn", "Password123"));

        var first = await verifyHandler.HandleAsync(new VerifyRegisterOtpCommand("race@dpv.vn", "888888"));
        Assert.Equal("raceuser", first.Username);

        var secondEx = await Assert.ThrowsAsync<BadRequestAppException>(() =>
            verifyHandler.HandleAsync(new VerifyRegisterOtpCommand("race@dpv.vn", "888888")));
        Assert.Equal("INVALID_OTP", secondEx.ErrorCode);
        Assert.Single(store.Accounts);
    }

    [Fact]
    public async Task VerifyOtp_WhenUsernameTakenDuringPendingWindow_ThrowsConflictAndAbortsTransaction()
    {
        var clock = new FakeDateTimeProvider(new DateTime(2026, 12, 16, 1, 0, 0, DateTimeKind.Utc));
        var store = new InMemoryAuthStore();
        var hasher = new FakePasswordHasher();
        var otpService = new FakeOtpService(DefaultOtpPolicy, "121212", "343434");
        var emailService = new FakeEmailService();

        var requestHandler = new RequestRegisterOtpCommandHandler(store, store, hasher, otpService, emailService, clock);
        var verifyHandler = new VerifyRegisterOtpCommandHandler(store, store, store, otpService, store, clock);

        await requestHandler.HandleAsync(new RequestRegisterOtpCommand("shared_name", "first@dpv.vn", "Password123"));
        await requestHandler.HandleAsync(new RequestRegisterOtpCommand("shared_name", "second@dpv.vn", "Password123"));

        await verifyHandler.HandleAsync(new VerifyRegisterOtpCommand("first@dpv.vn", "121212"));

        var ex = await Assert.ThrowsAsync<ConflictAppException>(() =>
            verifyHandler.HandleAsync(new VerifyRegisterOtpCommand("second@dpv.vn", "343434")));
        Assert.Equal("USERNAME_ALREADY_EXISTS", ex.ErrorCode);
        Assert.Single(store.Accounts);
    }

    [Fact]
    public async Task Login_FiveFailedAttempts_LocksFor15Minutes_AndUnlocksAutomaticallyAfterExpiry()
    {
        var start = new DateTime(2026, 12, 16, 1, 0, 0, DateTimeKind.Utc);
        var clock = new FakeDateTimeProvider(start);
        var store = new InMemoryAuthStore();
        var hasher = new FakePasswordHasher();
        var otpService = new FakeOtpService(DefaultOtpPolicy, "909090");
        var emailService = new FakeEmailService();

        var requestHandler = new RequestRegisterOtpCommandHandler(store, store, hasher, otpService, emailService, clock);
        var verifyHandler = new VerifyRegisterOtpCommandHandler(store, store, store, otpService, store, clock);
        var login = new LoginCommandHandler(store, store, hasher, new FakeTokenService(), clock);

        await requestHandler.HandleAsync(new RequestRegisterOtpCommand("lockuser", "lock@example.com", "Password123"));
        await verifyHandler.HandleAsync(new VerifyRegisterOtpCommand("lock@example.com", "909090"));

        for (var i = 1; i <= 4; i++)
        {
            var err = await Assert.ThrowsAsync<UnauthorizedAppException>(() =>
                login.HandleAsync(new LoginCommand("lockuser", "WrongPass1")));
            Assert.Equal("INVALID_CREDENTIALS", err.ErrorCode);
            Assert.Equal(i, store.Accounts[0].FailedLoginCount);
            Assert.Null(store.Accounts[0].LockedUntilUtc);
        }

        var lockEx = await Assert.ThrowsAsync<LockedAppException>(() =>
            login.HandleAsync(new LoginCommand("lockuser", "WrongPass1")));
        Assert.Equal("ACCOUNT_LOCKED", lockEx.ErrorCode);
        Assert.Equal(start.AddMinutes(15), store.Accounts[0].LockedUntilUtc);
        Assert.Equal(Account.ActiveStatus, store.Accounts[0].Status);

        clock.Advance(TimeSpan.FromMinutes(10));
        await Assert.ThrowsAsync<LockedAppException>(() =>
            login.HandleAsync(new LoginCommand("lockuser", "Password123")));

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
            isEmailVerified: true,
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
        var otpService = new FakeOtpService(DefaultOtpPolicy, "454545");
        var emailService = new FakeEmailService();

        var requestHandler = new RequestRegisterOtpCommandHandler(store, store, hasher, otpService, emailService, clock);
        var verifyHandler = new VerifyRegisterOtpCommandHandler(store, store, store, otpService, store, clock);
        var login = new LoginCommandHandler(store, store, hasher, new FakeTokenService(), clock);

        await requestHandler.HandleAsync(new RequestRegisterOtpCommand("onlyusername", "onlyemail@example.com", "Password123"));
        await verifyHandler.HandleAsync(new VerifyRegisterOtpCommand("onlyemail@example.com", "454545"));

        var ex = await Assert.ThrowsAsync<UnauthorizedAppException>(() =>
            login.HandleAsync(new LoginCommand("onlyemail@example.com", "Password123")));

        Assert.Equal("INVALID_CREDENTIALS", ex.ErrorCode);
    }

    [Fact]
    public async Task GetCurrentUser_ReturnsVerifiedAuthenticatedAccountWithoutPasswordHash()
    {
        var clock = new FakeDateTimeProvider(DateTime.UtcNow);
        var store = new InMemoryAuthStore();
        var hasher = new FakePasswordHasher();
        var otpService = new FakeOtpService(DefaultOtpPolicy, "676767");
        var emailService = new FakeEmailService();

        var requestHandler = new RequestRegisterOtpCommandHandler(store, store, hasher, otpService, emailService, clock);
        var verifyHandler = new VerifyRegisterOtpCommandHandler(store, store, store, otpService, store, clock);

        await requestHandler.HandleAsync(new RequestRegisterOtpCommand("meuser", "me@example.com", "Password123"));
        var created = await verifyHandler.HandleAsync(new VerifyRegisterOtpCommand("me@example.com", "676767"));

        var currentUser = new FakeCurrentUserService(true, created.AccountId, created.Email, [Role.CustomerRoleCode]);
        var query = new GetCurrentUserQueryHandler(currentUser, store, store, clock);

        var me = await query.HandleAsync(new GetCurrentUserQuery());

        Assert.Equal(created.AccountId, me.AccountId);
        Assert.Equal("meuser", me.Username);
        Assert.Equal("me@example.com", me.Email);
        Assert.Equal([Role.CustomerRoleCode], me.Roles);
        Assert.True(me.EmailVerified);
    }

    [Fact]
    public async Task SeedAccount_CreatesAdminInTransaction_AndIsIdempotentOnRepeat()
    {
        var clock = new FakeDateTimeProvider(new DateTime(2026, 12, 16, 11, 0, 0, DateTimeKind.Utc));
        var store = new InMemoryAuthStore();
        var hasher = new FakePasswordHasher();
        var seeder = new SeedAccountCommandHandler(store, store, hasher, store, clock);

        var first = await seeder.HandleAsync(new SeedAccountCommand(
            Username: "admin_dpv",
            Email: "Admin@DPV-Tour.Local",
            PlainPassword: "AdminStrong123",
            RoleCodes: [Role.AdminRoleCode],
            Reason: "Bootstrap ADMIN"));

        Assert.True(first.Created);
        Assert.Equal("admin_dpv", first.Username);
        Assert.Equal("admin@dpv-tour.local", first.Email);
        Assert.Equal([Role.AdminRoleCode], first.Roles);
        Assert.Single(store.Accounts);
        Assert.Single(store.Assignments);
        Assert.True(store.Accounts[0].IsEmailVerified);
        Assert.NotEqual("AdminStrong123", store.Accounts[0].PasswordHash);
        Assert.Equal(1, store.CommittedTransactions);

        // Repeat with same username or same email must skip without overwriting password or duplicating
        var repeatByUsername = await seeder.HandleAsync(new SeedAccountCommand(
            Username: "admin_dpv",
            Email: "other@dpv-tour.local",
            PlainPassword: "DifferentPass999",
            RoleCodes: [Role.AdminRoleCode],
            Reason: "Repeat"));
        Assert.False(repeatByUsername.Created);
        Assert.Equal(first.AccountId, repeatByUsername.AccountId);
        Assert.Single(store.Accounts);
        Assert.True(hasher.Verify("AdminStrong123", store.Accounts[0].PasswordHash));

        var repeatByEmail = await seeder.HandleAsync(new SeedAccountCommand(
            Username: "other_admin",
            Email: "admin@dpv-tour.local",
            PlainPassword: "DifferentPass999",
            RoleCodes: [Role.AdminRoleCode],
            Reason: "Repeat"));
        Assert.False(repeatByEmail.Created);
        Assert.Single(store.Accounts);
    }

    [Fact]
    public async Task SeedAccount_RejectsNonOfficialLegacyRole_AndRollsBackOnAssignmentFailure()
    {
        var clock = new FakeDateTimeProvider(DateTime.UtcNow);
        var store = new InMemoryAuthStore();
        var seeder = new SeedAccountCommandHandler(store, store, new FakePasswordHasher(), store, clock);

        var legacyEx = await Assert.ThrowsAsync<BadRequestAppException>(() =>
            seeder.HandleAsync(new SeedAccountCommand(
                "legacy_staff", "legacy@dpv.local", "StrongPass1", ["NHAN_VIEN"], "Invalid legacy role")));
        Assert.Equal("INVALID_ROLE_CODE", legacyEx.ErrorCode);

        store.FailNextRoleAssignment = true;
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            seeder.HandleAsync(new SeedAccountCommand(
                "rollback_admin", "rollback.admin@dpv.local", "StrongPass1", [Role.AdminRoleCode], "Rollback test")));

        Assert.Empty(store.Accounts);
        Assert.Empty(store.Assignments);
        Assert.Equal(1, store.AbortedTransactions);
    }

    [Fact]
    public async Task SeedAccount_AllFiveOfficialDemoRoles_CanBeSeededAndLoggedIn()
    {
        var clock = new FakeDateTimeProvider(DateTime.UtcNow);
        var store = new InMemoryAuthStore();
        var hasher = new FakePasswordHasher();
        var seeder = new SeedAccountCommandHandler(store, store, hasher, store, clock);
        var login = new LoginCommandHandler(store, store, hasher, new FakeTokenService(), clock);

        var demoSpecs = new (string Username, string Email, string RoleCode)[]
        {
            ("demo_admin", "demo.admin@dpv-tour.local", Role.AdminRoleCode),
            ("demo_quanly", "demo.quanly@dpv-tour.local", Role.ManagerRoleCode),
            ("demo_truongban", "demo.truongban@dpv-tour.local", Role.DepartmentHeadRoleCode),
            ("demo_hdv", "demo.hdv@dpv-tour.local", Role.GuideRoleCode),
            ("demo_khachhang", "demo.khachhang@dpv-tour.local", Role.CustomerRoleCode)
        };

        foreach (var (username, email, roleCode) in demoSpecs)
        {
            var seeded = await seeder.HandleAsync(new SeedAccountCommand(
                username, email, "DemoPass123", [roleCode], "Demo role seed"));
            Assert.True(seeded.Created);
            Assert.Equal([roleCode], seeded.Roles);

            var loggedIn = await login.HandleAsync(new LoginCommand(username, "DemoPass123"));
            Assert.Equal([roleCode], loggedIn.User.Roles);
        }

        Assert.Equal(5, store.Accounts.Count);
        Assert.Equal(5, store.Assignments.Count);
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

    private sealed class FakeOtpService : IOtpService
    {
        private readonly Queue<string> _codes;

        public OtpPolicySettings Policy { get; }

        public FakeOtpService(OtpPolicySettings policy, params string[] codes)
        {
            Policy = policy;
            _codes = new Queue<string>(codes);
        }

        public string GenerateCode() => _codes.Count > 0 ? _codes.Dequeue() : "123456";
        public string ComputeHash(string normalizedEmail, string otpCode) => $"OTP_HASH::{normalizedEmail}|{otpCode}";
        public bool VerifyHash(string normalizedEmail, string otpCode, string expectedHash) =>
            string.Equals(ComputeHash(normalizedEmail, otpCode), expectedHash, StringComparison.Ordinal);
    }

    private sealed class FakeEmailService : IEmailService
    {
        public List<(string Email, string Username, string OtpCode)> SentEmails { get; } = [];
        public bool FailNextSend { get; set; }

        public Task SendRegistrationOtpEmailAsync(
            string recipientEmail,
            string username,
            string otpCode,
            int otpExpiryMinutes,
            CancellationToken cancellationToken = default)
        {
            if (FailNextSend)
            {
                FailNextSend = false;
                throw new InvalidOperationException("Simulated SMTP outage.");
            }

            SentEmails.Add((recipientEmail, username, otpCode));
            return Task.CompletedTask;
        }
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

    private sealed class InMemoryAuthStore :
        IAccountRepository,
        IRoleRepository,
        IPendingRegistrationRepository,
        ITransactionUnitOfWork
    {
        private int _seq = 1;
        public Dictionary<string, Role> RolesByCode { get; } = new(StringComparer.Ordinal)
        {
            [Role.AdminRoleCode] = new("676000000000000000000001", Role.AdminRoleCode, "Quản trị viên"),
            [Role.ManagerRoleCode] = new("676000000000000000000002", Role.ManagerRoleCode, "Quản lý tổng"),
            [Role.DepartmentHeadRoleCode] = new("676000000000000000000003", Role.DepartmentHeadRoleCode, "Trưởng ban"),
            [Role.GuideRoleCode] = new("676000000000000000000004", Role.GuideRoleCode, "Hướng dẫn viên"),
            [Role.CustomerRoleCode] = new("676000000000000000000005", Role.CustomerRoleCode, "Khách hàng")
        };
        public List<Account> Accounts { get; } = [];
        public List<AccountRoleAssignment> Assignments { get; } = [];
        public List<PendingRegistration> PendingRegistrations { get; } = [];
        public bool FailNextRoleAssignment { get; set; }
        public int CommittedTransactions { get; private set; }
        public int AbortedTransactions { get; private set; }

        public string GenerateId() => $"67600000000000000001{_seq++:D4}";
        public string GenerateAssignmentId() => $"67600000000000000002{_seq++:D4}";
        string IPendingRegistrationRepository.GenerateId() => $"67600000000000000003{_seq++:D4}";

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
            Task.FromResult(RolesByCode.TryGetValue(roleCode, out var role) ? role : null);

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
            var roleIds = Assignments
                .Where(a => a.AccountId == accountId && a.IsEffective(utcNow))
                .Select(a => a.RoleId)
                .ToHashSet(StringComparer.Ordinal);

            var codes = RolesByCode.Values
                .Where(r => roleIds.Contains(r.Id))
                .Select(r => r.Code)
                .OrderBy(c => c, StringComparer.Ordinal)
                .ToList();
            return Task.FromResult<IReadOnlyList<string>>(codes);
        }

        Task<PendingRegistration?> IPendingRegistrationRepository.GetByEmailAsync(string normalizedEmail, CancellationToken ct) =>
            Task.FromResult(PendingRegistrations.FirstOrDefault(p => p.Email == normalizedEmail));

        public Task<bool> TryCreateAsync(PendingRegistration pendingRegistration, CancellationToken ct = default)
        {
            if (PendingRegistrations.Any(p => p.Email == pendingRegistration.Email))
            {
                return Task.FromResult(false);
            }

            PendingRegistrations.Add(pendingRegistration);
            return Task.FromResult(true);
        }

        public Task MarkInitialSendSucceededAsync(
            string pendingId,
            DateTime resendAvailableAtUtc,
            DateTime updatedAtUtc,
            CancellationToken ct = default)
        {
            var idx = PendingRegistrations.FindIndex(p => p.Id == pendingId && p.DeliveryStatus == PendingRegistration.DeliveryStatusSending);
            if (idx >= 0)
            {
                var p = PendingRegistrations[idx];
                PendingRegistrations[idx] = new PendingRegistration(
                    p.Id, p.Username, p.Email, p.PasswordHash, p.OtpHash, p.OtpExpiresAtUtc,
                    p.FailedAttempts, 1, resendAvailableAtUtc, PendingRegistration.DeliveryStatusSent,
                    null, null, null, p.CreatedAtUtc, updatedAtUtc, p.ExpiresAtUtc);
            }

            return Task.CompletedTask;
        }

        public Task DeleteByIdAsync(string pendingId, CancellationToken ct = default)
        {
            PendingRegistrations.RemoveAll(p => p.Id == pendingId);
            return Task.CompletedTask;
        }

        public Task<bool> DeleteIfExpiredByEmailAsync(string normalizedEmail, DateTime utcNow, CancellationToken ct = default)
        {
            var removed = PendingRegistrations.RemoveAll(p => p.Email == normalizedEmail && p.ExpiresAtUtc <= utcNow);
            return Task.FromResult(removed > 0);
        }

        public Task<PendingRegistration?> TryBeginResendAsync(
            string pendingId,
            string expectedOtpHash,
            DateTime expectedUpdatedAtUtc,
            string newOtpHash,
            DateTime newOtpExpiresAtUtc,
            string? backupOtpHash,
            DateTime? backupOtpExpiresAtUtc,
            int? backupFailedAttempts,
            int maxSendsPerHour,
            DateTime utcNow,
            DateTime staleLockCutoffUtc,
            CancellationToken ct = default)
        {
            var idx = PendingRegistrations.FindIndex(p =>
                p.Id == pendingId &&
                p.OtpHash == expectedOtpHash &&
                p.ExpiresAtUtc > utcNow &&
                p.ResendAvailableAtUtc <= utcNow &&
                p.SendCount < maxSendsPerHour &&
                (p.DeliveryStatus != PendingRegistration.DeliveryStatusSending || p.UpdatedAtUtc <= staleLockCutoffUtc));

            if (idx < 0)
            {
                return Task.FromResult<PendingRegistration?>(null);
            }

            var p = PendingRegistrations[idx];
            var updated = new PendingRegistration(
                p.Id, p.Username, p.Email, p.PasswordHash, newOtpHash, newOtpExpiresAtUtc,
                0, p.SendCount, p.ResendAvailableAtUtc, PendingRegistration.DeliveryStatusSending,
                backupOtpHash, backupOtpExpiresAtUtc, backupFailedAttempts,
                p.CreatedAtUtc, utcNow, p.ExpiresAtUtc);
            PendingRegistrations[idx] = updated;
            return Task.FromResult<PendingRegistration?>(updated);
        }

        public Task CompleteResendSuccessAsync(
            string pendingId,
            string expectedNewOtpHash,
            DateTime resendAvailableAtUtc,
            DateTime updatedAtUtc,
            CancellationToken ct = default)
        {
            var idx = PendingRegistrations.FindIndex(p =>
                p.Id == pendingId &&
                p.OtpHash == expectedNewOtpHash &&
                p.DeliveryStatus == PendingRegistration.DeliveryStatusSending);

            if (idx >= 0)
            {
                var p = PendingRegistrations[idx];
                PendingRegistrations[idx] = new PendingRegistration(
                    p.Id, p.Username, p.Email, p.PasswordHash, p.OtpHash, p.OtpExpiresAtUtc,
                    p.FailedAttempts, p.SendCount + 1, resendAvailableAtUtc, PendingRegistration.DeliveryStatusSent,
                    null, null, null, p.CreatedAtUtc, updatedAtUtc, p.ExpiresAtUtc);
            }

            return Task.CompletedTask;
        }

        public Task RollbackResendFailureAsync(
            string pendingId,
            string expectedNewOtpHash,
            string? restoredOtpHash,
            DateTime? restoredOtpExpiresAtUtc,
            int? restoredFailedAttempts,
            DateTime updatedAtUtc,
            CancellationToken ct = default)
        {
            var idx = PendingRegistrations.FindIndex(p =>
                p.Id == pendingId &&
                p.OtpHash == expectedNewOtpHash &&
                p.DeliveryStatus == PendingRegistration.DeliveryStatusSending);

            if (idx >= 0)
            {
                var p = PendingRegistrations[idx];
                var hasRestore = !string.IsNullOrWhiteSpace(restoredOtpHash) && restoredOtpExpiresAtUtc.HasValue;
                PendingRegistrations[idx] = new PendingRegistration(
                    p.Id, p.Username, p.Email, p.PasswordHash,
                    hasRestore ? restoredOtpHash! : p.OtpHash,
                    hasRestore ? restoredOtpExpiresAtUtc!.Value : updatedAtUtc.AddSeconds(-1),
                    hasRestore ? (restoredFailedAttempts ?? 0) : p.FailedAttempts,
                    p.SendCount,
                    p.ResendAvailableAtUtc,
                    PendingRegistration.DeliveryStatusFailed,
                    null, null, null,
                    p.CreatedAtUtc, updatedAtUtc, p.ExpiresAtUtc);
            }

            return Task.CompletedTask;
        }

        public Task<int> IncrementFailedAttemptsAsync(
            string pendingId,
            string expectedOtpHash,
            DateTime updatedAtUtc,
            CancellationToken ct = default)
        {
            var idx = PendingRegistrations.FindIndex(p => p.Id == pendingId && p.OtpHash == expectedOtpHash);
            if (idx < 0)
            {
                return Task.FromResult(0);
            }

            var p = PendingRegistrations[idx];
            var nextAttempts = p.FailedAttempts + 1;
            PendingRegistrations[idx] = new PendingRegistration(
                p.Id, p.Username, p.Email, p.PasswordHash, p.OtpHash, p.OtpExpiresAtUtc,
                nextAttempts, p.SendCount, p.ResendAvailableAtUtc, p.DeliveryStatus,
                p.PreviousOtpHash, p.PreviousOtpExpiresAtUtc, p.PreviousFailedAttempts,
                p.CreatedAtUtc, updatedAtUtc, p.ExpiresAtUtc);
            return Task.FromResult(nextAttempts);
        }

        public Task<PendingRegistration?> FindOneAndDeleteForVerificationAsync(
            string pendingId,
            string expectedOtpHash,
            DateTime utcNow,
            int maxFailedAttempts,
            CancellationToken ct = default)
        {
            var idx = PendingRegistrations.FindIndex(p =>
                p.Id == pendingId &&
                p.OtpHash == expectedOtpHash &&
                p.ExpiresAtUtc > utcNow &&
                p.OtpExpiresAtUtc > utcNow &&
                p.FailedAttempts < maxFailedAttempts);

            if (idx < 0)
            {
                return Task.FromResult<PendingRegistration?>(null);
            }

            var found = PendingRegistrations[idx];
            PendingRegistrations.RemoveAt(idx);
            return Task.FromResult<PendingRegistration?>(found);
        }

        public async Task<TResult> ExecuteInTransactionAsync<TResult>(
            Func<CancellationToken, Task<TResult>> operation,
            CancellationToken ct = default)
        {
            var accountsSnapshot = Accounts.ToList();
            var assignmentsSnapshot = Assignments.ToList();
            var pendingSnapshot = PendingRegistrations.ToList();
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
                PendingRegistrations.Clear();
                PendingRegistrations.AddRange(pendingSnapshot);
                AbortedTransactions++;
                throw;
            }
        }
    }
}
