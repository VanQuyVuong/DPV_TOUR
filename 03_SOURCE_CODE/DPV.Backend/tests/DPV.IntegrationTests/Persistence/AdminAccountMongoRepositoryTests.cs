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
        var departmentHeadRole = await roleRepo.GetByCodeAsync(Role.DepartmentHeadRoleCode);
        Assert.NotNull(departmentHeadRole);

        var suffix = Guid.NewGuid().ToString("N")[..10];
        var username = $"dpv_adm01_{suffix}";
        var email = $"dpv_adm01_{suffix}@dpv.local";
        var utcNow = DateTime.UtcNow;

        var accountId = accountRepo.GenerateId();
        var accountOid = ObjectId.Parse(accountId);
        var customerProfileOid = ObjectId.GenerateNewId();
        var staffAccountId = accountRepo.GenerateId();
        var staffAccountOid = ObjectId.Parse(staffAccountId);
        var staffProfileOid = ObjectId.GenerateNewId();
        var departmentOid = ObjectId.GenerateNewId();
        var departmentAssignmentOid = ObjectId.GenerateNewId();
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

            var staffAccount = Account.CreateSeededAccount(
                id: staffAccountId,
                username: $"dpv_adm01_staff_{suffix}",
                normalizedEmail: $"dpv_adm01_staff_{suffix}@dpv.local",
                passwordHash: "TEST_HASH_ONLY",
                utcNow: utcNow);
            await accountRepo.CreateAsync(staffAccount);
            await roleRepo.AssignRoleAsync(new AccountRoleAssignment(
                roleRepo.GenerateAssignmentId(),
                staffAccountId,
                departmentHeadRole!.Id,
                utcNow));

            await context.HoSoNhanSu.InsertOneAsync(new HoSoNhanSuDocument
            {
                Id = staffProfileOid,
                TaiKhoanId = staffAccountOid,
                MaNhanSu = $"NS_TEST_{suffix}",
                HoTen = "Truong Ban Schema V2 Test",
                TrangThai = "HOAT_DONG"
            });

            await context.Database.GetCollection<AdminAccountDepartmentReadDocument>(MongoCollectionNames.Ban)
                .InsertOneAsync(new AdminAccountDepartmentReadDocument
                {
                    Id = departmentOid,
                    MaBan = $"BAN_TEST_{suffix}",
                    TenBan = "Ban Schema V2 Test",
                    TrangThai = "HOAT_DONG"
                });

            await context.Database.GetCollection<AdminAccountDepartmentAssignmentReadDocument>(MongoCollectionNames.PhanCongBan)
                .InsertOneAsync(new AdminAccountDepartmentAssignmentReadDocument
                {
                    Id = departmentAssignmentOid,
                    NhanSuId = staffProfileOid,
                    BanId = departmentOid,
                    ViTriTrongBan = "TRUONG_BAN",
                    NgayBatDau = utcNow.AddDays(-10),
                    TrangThai = "DANG_THAM_GIA"
                });

            // 1. Account list returns current staff and department as separate linked records.
            var staffPage = await adminRepo.GetPagedAccountsAsync(new AdminAccountQueryCriteria(
                Search: $"dpv_adm01_staff_{suffix}",
                RoleCode: Role.DepartmentHeadRoleCode,
                Status: Account.ActiveStatus,
                Page: 1,
                PageSize: 10,
                UtcNow: utcNow.AddSeconds(5)));

            Assert.Single(staffPage.Items);
            Assert.Equal("Truong Ban Schema V2 Test", staffPage.Items[0].StaffName);
            var departmentAssignment = Assert.Single(staffPage.Items[0].DepartmentAssignments!);
            Assert.Equal(departmentOid.ToString(), departmentAssignment.DepartmentId);
            Assert.Equal($"BAN_TEST_{suffix}", departmentAssignment.DepartmentCode);
            Assert.Equal("Ban Schema V2 Test", departmentAssignment.DepartmentName);
            Assert.Equal("TRUONG_BAN", departmentAssignment.Position);

            var staffDetail = await adminRepo.GetAccountDetailByIdAsync(staffAccountId, utcNow.AddSeconds(5));
            Assert.NotNull(staffDetail?.StaffProfile);
            Assert.Equal("Ban Schema V2 Test", Assert.Single(staffDetail.StaffProfile!.DepartmentAssignments!).DepartmentName);

            // 2. Paged list filter by search + role + status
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

            // 3. Detail includes linked KHACH_HANG profile and active roles
            var detail = await adminRepo.GetAccountDetailByIdAsync(accountId, utcNow.AddSeconds(5));
            Assert.NotNull(detail);
            Assert.NotNull(detail.CustomerProfile);
            Assert.Equal($"KH_TEST_{suffix}", detail.CustomerProfile.CustomerCode);
            Assert.Single(detail.ActiveRoles);

            // 4. Transactional status update + NHAT_KY_HE_THONG insert (validates Schema V2 validator!)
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
            await context.Database.GetCollection<AdminAccountDepartmentAssignmentReadDocument>(MongoCollectionNames.PhanCongBan)
                .DeleteOneAsync(Builders<AdminAccountDepartmentAssignmentReadDocument>.Filter.Eq(x => x.Id, departmentAssignmentOid));
            await context.Database.GetCollection<AdminAccountDepartmentReadDocument>(MongoCollectionNames.Ban)
                .DeleteOneAsync(Builders<AdminAccountDepartmentReadDocument>.Filter.Eq(x => x.Id, departmentOid));
            await context.HoSoNhanSu.DeleteOneAsync(Builders<HoSoNhanSuDocument>.Filter.Eq(x => x.Id, staffProfileOid));
            await context.TaiKhoanVaiTro.DeleteManyAsync(Builders<TaiKhoanVaiTroDocument>.Filter.Eq(x => x.TaiKhoanId, staffAccountOid));
            await context.TaiKhoan.DeleteOneAsync(Builders<TaiKhoanDocument>.Filter.Eq(x => x.Id, staffAccountOid));
        }
    }
}
