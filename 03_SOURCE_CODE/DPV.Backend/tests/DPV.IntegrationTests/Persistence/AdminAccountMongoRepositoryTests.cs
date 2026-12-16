using DPV.Application.Features.Users.DTOs;
using DPV.Domain.Entities;
using DPV.Infrastructure.Persistence.MongoDB.Configuration;
using DPV.Infrastructure.Persistence.MongoDB.Documents;
using DPV.Infrastructure.Persistence.MongoDB.Repositories;
using MongoDB.Bson;
using MongoDB.Driver;

namespace DPV.IntegrationTests.Persistence;

/// <summary>
/// Live MongoDB Schema V2 verification test for ADM-01 repositories (AdminAccountRepository & SystemAuditLogRepository).
/// Runs only when DPV_TEST_MONGODB_URI is explicitly provided (e.g. mongodb://127.0.0.1:27017/?replicaSet=rs0).
/// Cleans up only its own unique test documents and never touches existing data.
/// </summary>
public sealed class AdminAccountMongoRepositoryTests
{
    [Fact]
    public async Task LiveMongoDb_Adm01ListDetailAndTransactionalStatusAudit_SatisfiesSchemaV2Validators()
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

        var accountRepo = new AccountRepository(context);
        var roleRepo = new RoleRepository(context);
        var adminRepo = new AdminAccountRepository(context);
        var auditRepo = new SystemAuditLogRepository(context);
        var unitOfWork = new MongoTransactionUnitOfWork(context);

        var customerRole = await roleRepo.GetByCodeAsync(Role.CustomerRoleCode);
        Assert.NotNull(customerRole);

        var suffix = Guid.NewGuid().ToString("N")[..10];
        var username = $"dpv_adm01_{suffix}";
        var email = $"dpv_adm01_{suffix}@dpv.local";
        var utcNow = DateTime.UtcNow;

        var accountId = accountRepo.GenerateId();
        var accountOid = ObjectId.Parse(accountId);
        var customerProfileOid = ObjectId.GenerateNewId();
        string? auditLogId = null;

        try
        {
            var account = Account.CreateVerifiedCustomerRegistration(
                id: accountId,
                username: username,
                normalizedEmail: email,
                passwordHash: "TEST_HASH_ONLY",
                utcNow: utcNow);

            await accountRepo.CreateAsync(account);
            await roleRepo.AssignRoleAsync(new AccountRoleAssignment(
                roleRepo.GenerateAssignmentId(),
                accountId,
                customerRole!.Id,
                utcNow));

            await context.KhachHang.InsertOneAsync(new KhachHangDocument
            {
                Id = customerProfileOid,
                TaiKhoanId = accountOid,
                MaKhachHang = $"KH_TEST_{suffix}",
                HoTen = "Khach Hang Schema V2 Test",
                SoDienThoai = "0900111222",
                QuocTich = "VN",
                NgayTao = utcNow
            });

            // 1. Paged list filter by search + role + status
            var paged = await adminRepo.GetPagedAccountsAsync(new AdminAccountQueryCriteria(
                Search: username,
                RoleCode: Role.CustomerRoleCode,
                Status: Account.ActiveStatus,
                Page: 1,
                PageSize: 10,
                UtcNow: utcNow.AddSeconds(5)));

            Assert.Equal(1, paged.TotalCount);
            Assert.Single(paged.Items);
            Assert.Equal(username, paged.Items[0].Username);
            Assert.Equal([Role.CustomerRoleCode], paged.Items[0].Roles);

            // 2. Detail includes linked KHACH_HANG profile and active roles
            var detail = await adminRepo.GetAccountDetailByIdAsync(accountId, utcNow.AddSeconds(5));
            Assert.NotNull(detail);
            Assert.NotNull(detail.CustomerProfile);
            Assert.Equal($"KH_TEST_{suffix}", detail.CustomerProfile.CustomerCode);
            Assert.Single(detail.ActiveRoles);

            // 3. Transactional status update + NHAT_KY_HE_THONG insert (validates Schema V2 validator!)
            auditLogId = await unitOfWork.ExecuteInTransactionAsync(async ct =>
            {
                account.ApplyAdministrativeStatus(Account.LockedStatus, utcNow.AddSeconds(10));
                await adminRepo.UpdateAdministrativeStatusAsync(account, ct);

                var logId = auditRepo.GenerateId();
                var auditLog = new SystemAuditLog(
                    id: logId,
                    actorAccountId: accountId,
                    action: SystemAuditLog.ActionLockAccount,
                    tableName: MongoCollectionNames.TaiKhoan,
                    recordId: accountId,
                    oldData: new Dictionary<string, string?> { ["trang_thai"] = Account.ActiveStatus },
                    newData: new Dictionary<string, string?>
                    {
                        ["trang_thai"] = Account.LockedStatus,
                        ["ly_do"] = "Schema V2 live test"
                    },
                    ipAddress: "127.0.0.1",
                    createdAtUtc: utcNow.AddSeconds(10),
                    resourceType: MongoCollectionNames.TaiKhoan,
                    resourceId: accountId,
                    result: SystemAuditLog.ResultSuccess,
                    correlationId: $"adm01-{suffix}");

                await auditRepo.CreateAsync(auditLog, ct);
                return logId;
            });

            var storedAudit = await context.NhatKyHeThong
                .Find(Builders<NhatKyHeThongDocument>.Filter.Eq(x => x.Id, ObjectId.Parse(auditLogId)))
                .FirstOrDefaultAsync();

            Assert.NotNull(storedAudit);
            Assert.Equal(SystemAuditLog.ActionLockAccount, storedAudit.HanhDong);
            Assert.Equal("TAI_KHOAN", storedAudit.TenBang);
            Assert.Equal(Account.LockedStatus, storedAudit.DuLieuMoi?["trang_thai"].AsString);
            Assert.Equal("Schema V2 live test", storedAudit.DuLieuMoi?["ly_do"].AsString);
        }
        finally
        {
            if (!string.IsNullOrWhiteSpace(auditLogId) && ObjectId.TryParse(auditLogId, out var auditOid))
            {
                await context.NhatKyHeThong.DeleteOneAsync(Builders<NhatKyHeThongDocument>.Filter.Eq(x => x.Id, auditOid));
            }

            await context.KhachHang.DeleteOneAsync(Builders<KhachHangDocument>.Filter.Eq(x => x.Id, customerProfileOid));
            await context.TaiKhoanVaiTro.DeleteManyAsync(Builders<TaiKhoanVaiTroDocument>.Filter.Eq(x => x.TaiKhoanId, accountOid));
            await context.TaiKhoan.DeleteOneAsync(Builders<TaiKhoanDocument>.Filter.Eq(x => x.Id, accountOid));
        }
    }
}
