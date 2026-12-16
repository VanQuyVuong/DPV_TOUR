using DPV.Domain.Entities;
using DPV.Infrastructure.Persistence.MongoDB.Configuration;
using DPV.Infrastructure.Persistence.MongoDB.Documents;
using DPV.Infrastructure.Persistence.MongoDB.Repositories;
using MongoDB.Bson;
using MongoDB.Driver;

namespace DPV.IntegrationTests.Persistence;

/// <summary>
/// Live MongoDB Replica Set (rs0) verification test.
/// Runs only when DPV_TEST_MONGODB_URI is explicitly provided (e.g. mongodb://127.0.0.1:27017/?replicaSet=rs0)
/// and Schema V2 (57 collections) has been initialized on dpv_tour_dulich.
/// Cleans up only its own unique test documents and never drops collections or touches existing data.
/// </summary>
public sealed class MongoReplicaSetTransactionTests
{
    [Fact]
    public async Task LiveReplicaSet_VerifyTransaction_AtomicallyDeletesPendingAndInsertsAccountAndRole()
    {
        var connectionString = Environment.GetEnvironmentVariable("DPV_TEST_MONGODB_URI");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            return;
        }

        var databaseName = Environment.GetEnvironmentVariable("DPV_TEST_MONGODB_DATABASE") ?? "dpv_tour_dulich";
        var client = new MongoClient(connectionString);
        var context = new MongoDbContext(client, new MongoDbOptions
        {
            ConnectionString = connectionString,
            DatabaseName = databaseName
        });

        var hello = await client.GetDatabase("admin").RunCommandAsync<BsonDocument>(new BsonDocument("hello", 1));
        Assert.Equal("rs0", hello.GetValue("setName", BsonNull.Value).AsString);
        Assert.True(hello.GetValue("isWritablePrimary", false).AsBoolean);

        var accountRepo = new AccountRepository(context);
        var roleRepo = new RoleRepository(context);
        var pendingRepo = new PendingRegistrationRepository(context);
        var unitOfWork = new MongoTransactionUnitOfWork(context);

        var customerRole = await roleRepo.GetByCodeAsync(Role.CustomerRoleCode);
        Assert.NotNull(customerRole);

        var suffix = Guid.NewGuid().ToString("N")[..10];
        var username = $"dpv_txtest_{suffix}";
        var email = $"dpv_txtest_{suffix}@dpv.local";
        var utcNow = DateTime.UtcNow;

        var pending = PendingRegistration.CreateInitial(
            id: pendingRepo.GenerateId(),
            username: username,
            normalizedEmail: email,
            passwordHash: "TEST_HASH_ONLY",
            otpHash: "TEST_OTP_HASH_ONLY",
            utcNow: utcNow,
            otpTtl: TimeSpan.FromMinutes(5),
            registrationTtl: TimeSpan.FromMinutes(30));

        string? createdAccountId = null;

        try
        {
            Assert.True(await pendingRepo.TryCreateAsync(pending));

            createdAccountId = await unitOfWork.ExecuteInTransactionAsync(async ct =>
            {
                var consumed = await pendingRepo.FindOneAndDeleteForVerificationAsync(
                    pending.Id,
                    pending.OtpHash,
                    utcNow.AddSeconds(10),
                    maxFailedAttempts: 5,
                    cancellationToken: ct);

                Assert.NotNull(consumed);

                var account = Account.CreateVerifiedCustomerRegistration(
                    accountRepo.GenerateId(),
                    consumed.Username,
                    consumed.Email,
                    consumed.PasswordHash,
                    utcNow.AddSeconds(10));

                var assignment = new AccountRoleAssignment(
                    roleRepo.GenerateAssignmentId(),
                    account.Id,
                    customerRole!.Id,
                    utcNow.AddSeconds(10),
                    reason: "Live rs0 transaction test");

                await accountRepo.CreateAsync(account, ct);
                await roleRepo.AssignRoleAsync(assignment, ct);
                return account.Id;
            });

            Assert.Null(await pendingRepo.GetByEmailAsync(email));
            var savedAccount = await accountRepo.GetByUsernameAsync(username);
            Assert.NotNull(savedAccount);
            Assert.True(savedAccount.IsEmailVerified);

            var activeRoles = await roleRepo.GetActiveRoleCodesByAccountIdAsync(savedAccount.Id, DateTime.UtcNow);
            Assert.Contains(Role.CustomerRoleCode, activeRoles);
        }
        finally
        {
            await pendingRepo.DeleteByIdAsync(pending.Id);
            if (!string.IsNullOrWhiteSpace(createdAccountId) && ObjectId.TryParse(createdAccountId, out var accOid))
            {
                await context.TaiKhoanVaiTro.DeleteManyAsync(
                    Builders<TaiKhoanVaiTroDocument>.Filter.Eq(x => x.TaiKhoanId, accOid));
                await context.TaiKhoan.DeleteOneAsync(
                    Builders<TaiKhoanDocument>.Filter.Eq(x => x.Id, accOid));
            }
        }
    }
}
