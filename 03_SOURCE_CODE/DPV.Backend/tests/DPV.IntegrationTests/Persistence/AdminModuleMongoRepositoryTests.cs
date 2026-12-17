using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Reports.DTOs;
using DPV.Application.Features.RolesAndPermissions.Commands;
using DPV.Application.Features.Users.Commands;
using DPV.Domain.Entities;
using DPV.Infrastructure.Persistence.MongoDB.Configuration;
using DPV.Infrastructure.Persistence.MongoDB.Documents;
using DPV.Infrastructure.Persistence.MongoDB.Repositories;
using MongoDB.Bson;
using MongoDB.Driver;

namespace DPV.IntegrationTests.Persistence;

/// <summary>
/// Live MongoDB Schema V2 persistence verification for ADM-02..ADM-05 repositories.
/// Runs strictly opt-in when DPV_TEST_MONGODB_URI is provided and targets ONLY the isolated
/// test database (default: dpv_tour_dulich_test_admin; refuses to run against dpv_tour_dulich).
/// Cleans up all test documents after execution.
/// </summary>
public sealed class AdminModuleMongoRepositoryTests
{
    [Fact]
    public async Task LiveMongoDb_Adm02ToAdm05_SatisfiesSchemaV2ValidatorsUniqueIndexesAndTransactions()
    {
        var connectionString = Environment.GetEnvironmentVariable("DPV_TEST_MONGODB_URI");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            return;
        }

        var databaseName = Environment.GetEnvironmentVariable("DPV_TEST_MONGODB_DATABASE") ?? "dpv_tour_dulich_test_admin";
        if (string.Equals(databaseName, "dpv_tour_dulich", StringComparison.OrdinalIgnoreCase))
        {
            // Safety guard: this suite must run only on an isolated test DB, never the main runtime DB.
            return;
        }

        var client = new MongoClient(connectionString);
        var context = new MongoDbContext(client, new MongoDbOptions
        {
            ConnectionString = connectionString,
            DatabaseName = databaseName
        });

        var accountRepo = new AccountRepository(context);
        var roleRepo = new RoleRepository(context);
        var adminAccountRepo = new AdminAccountRepository(context);
        var roleMgmtRepo = new AdminRoleManagementRepository(context);
        var auditWriteRepo = new SystemAuditLogRepository(context);
        var auditQueryRepo = new AdminAuditLogQueryRepository(context);
        var profileRepo = new AdminProfileRepository(context);
        var dashboardRepo = new AdminDashboardRepository(context);
        var unitOfWork = new MongoTransactionUnitOfWork(context);
        var clock = new LiveClock();

        var adminRole = await roleRepo.GetByCodeAsync(Role.AdminRoleCode);
        var guideRole = await roleRepo.GetByCodeAsync(Role.GuideRoleCode);
        var deptHeadRole = await roleRepo.GetByCodeAsync(Role.DepartmentHeadRoleCode);
        Assert.NotNull(adminRole);
        Assert.NotNull(guideRole);
        Assert.NotNull(deptHeadRole);

        var suffix = Guid.NewGuid().ToString("N")[..10];
        var utcNow = DateTime.UtcNow;

        var adminId = accountRepo.GenerateId();
        var staffId = accountRepo.GenerateId();
        var adminOid = ObjectId.Parse(adminId);
        var staffOid = ObjectId.Parse(staffId);
        var createdAuditIds = new List<ObjectId>();
        var createdHistoryIds = new List<ObjectId>();

        try
        {
            await accountRepo.CreateAsync(Account.CreateSeededAccount(adminId, $"t_adm_{suffix}", $"t_adm_{suffix}@dpv.local", "TEST_HASH", utcNow));
            await roleRepo.AssignRoleAsync(new AccountRoleAssignment(roleRepo.GenerateAssignmentId(), adminId, adminRole!.Id, utcNow));

            await accountRepo.CreateAsync(Account.CreateSeededAccount(staffId, $"t_stf_{suffix}", $"t_stf_{suffix}@dpv.local", "TEST_HASH", utcNow));
            await roleRepo.AssignRoleAsync(new AccountRoleAssignment(roleRepo.GenerateAssignmentId(), staffId, guideRole!.Id, utcNow));

            var actor = new StaticCurrentUser(adminId, $"t_adm_{suffix}@dpv.local", [Role.AdminRoleCode]);
            var assignHandler = new AssignAccountRoleCommandHandler(actor, accountRepo, roleRepo, roleMgmtRepo, auditWriteRepo, unitOfWork, clock);
            var revokeHandler = new RevokeAccountRoleCommandHandler(actor, accountRepo, roleRepo, adminAccountRepo, roleMgmtRepo, auditWriteRepo, unitOfWork, clock);

            // ADM-02: Assign -> Revoke -> Re-assign (tests uq_tai_khoan_vai_tro reactivation!)
            var assigned = await assignHandler.HandleAsync(new AssignAccountRoleCommand(staffId, Role.DepartmentHeadRoleCode, "Assign test"));
            Assert.False(assigned.Reactivated);
            createdAuditIds.Add(ObjectId.Parse(assigned.AuditLogId));
            createdHistoryIds.Add(ObjectId.Parse(assigned.RoleHistoryId));

            var revoked = await revokeHandler.HandleAsync(new RevokeAccountRoleCommand(staffId, Role.DepartmentHeadRoleCode, "Revoke test"));
            createdAuditIds.Add(ObjectId.Parse(revoked.AuditLogId));
            createdHistoryIds.Add(ObjectId.Parse(revoked.RoleHistoryId));

            var reassigned = await assignHandler.HandleAsync(new AssignAccountRoleCommand(staffId, Role.DepartmentHeadRoleCode, "Reactivate test"));
            Assert.True(reassigned.Reactivated);
            Assert.Equal(assigned.AssignmentId, reassigned.AssignmentId);
            createdAuditIds.Add(ObjectId.Parse(reassigned.AuditLogId));
            createdHistoryIds.Add(ObjectId.Parse(reassigned.RoleHistoryId));

            var catalog = await roleMgmtRepo.GetRoleCatalogAsync(DateTime.UtcNow, includePermissions: true);
            Assert.True(catalog.Count >= 5);

            // ADM-03: Query & detail on NHAT_KY_HE_THONG
            var auditPage = await auditQueryRepo.GetPagedAuditLogsAsync(new AdminAuditLogQueryCriteria(
                Action: AdminAuditActions.AssignRole,
                ResourceType: "TAI_KHOAN",
                TableName: null,
                ActorAccountId: adminId,
                ResourceId: staffId,
                Result: SystemAuditLog.ResultSuccess,
                FromUtc: null,
                ToUtc: null,
                Search: null,
                Page: 1,
                PageSize: 10));
            Assert.True(auditPage.TotalCount >= 2);

            var auditDetail = await auditQueryRepo.GetAuditLogDetailByIdAsync(reassigned.AuditLogId);
            Assert.NotNull(auditDetail);
            Assert.Equal(AdminAuditActions.AssignRole, auditDetail.Action);
            Assert.Equal("true", auditDetail.NewData?["kich_hoat_lai"]);

            // ADM-04: Self profile GET + PATCH phone without HO_SO_NHAN_SU
            var updateProfileHandler = new UpdateAdminSelfProfileCommandHandler(actor, profileRepo, auditWriteRepo, unitOfWork, clock);
            var updatedProf = await updateProfileHandler.HandleAsync(new UpdateAdminSelfProfileCommand(
                PhoneNumber: "0909111222",
                PhoneNumberProvided: true));
            Assert.Equal("0909111222", updatedProf.Profile.Account.PhoneNumber);
            Assert.Null(updatedProf.Profile.StaffProfile);
            createdAuditIds.Add(ObjectId.Parse(updatedProf.AuditLogId));

            // ADM-05: Real-data dashboard & catalog read
            var dashboard = await dashboardRepo.GetDashboardSummaryAsync(DateTime.UtcNow, 5);
            Assert.True(dashboard.Accounts.Total >= 2);
            Assert.True(dashboard.OrganizationAndCatalogs.TourTypesTotal >= 6);

            var tourTypes = await dashboardRepo.GetCatalogAsync(new AdminCatalogQueryCriteria(
                CatalogType: "tour-types",
                CollectionName: MongoCollectionNames.LoaiTour,
                Search: null,
                Status: "HOAT_DONG",
                Page: 1,
                PageSize: 20));
            Assert.True(tourTypes.TotalCount >= 6);
        }
        finally
        {
            await context.TaiKhoanVaiTro.DeleteManyAsync(Builders<TaiKhoanVaiTroDocument>.Filter.In(x => x.TaiKhoanId, [adminOid, staffOid]));
            if (createdHistoryIds.Count > 0)
            {
                await context.LichSuVaiTro.DeleteManyAsync(Builders<LichSuVaiTroDocument>.Filter.In(x => x.Id, createdHistoryIds));
            }
            if (createdAuditIds.Count > 0)
            {
                await context.NhatKyHeThong.DeleteManyAsync(Builders<NhatKyHeThongDocument>.Filter.In(x => x.Id, createdAuditIds));
            }
            await context.TaiKhoan.DeleteManyAsync(Builders<TaiKhoanDocument>.Filter.In(x => x.Id, [adminOid, staffOid]));
        }
    }

    private sealed class LiveClock : IDateTimeProvider
    {
        public DateTime UtcNow => DateTime.UtcNow;
    }

    private sealed class StaticCurrentUser(string accountId, string email, IReadOnlyList<string> roles) : ICurrentUserService
    {
        public bool IsAuthenticated => true;
        public string? AccountId { get; } = accountId;
        public string? Email { get; } = email;
        public IReadOnlyList<string> Roles { get; } = roles;
    }
}
