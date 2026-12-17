using DPV.Application.Features.Departures.DTOs;
using DPV.Application.Features.Tours.DTOs;
using DPV.Domain.Common;
using DPV.Domain.Entities;
using DPV.Infrastructure.Persistence.MongoDB.Configuration;
using DPV.Infrastructure.Persistence.MongoDB.Repositories;
using MongoDB.Bson;
using MongoDB.Driver;

namespace DPV.IntegrationTests.Persistence;

/// <summary>
/// Conditional live MongoDB Schema V2 verification for TRUONG_BAN repositories
/// (DepartmentHeadScopeRepository, TourReviewRepository, DepartmentDepartureReadRepository, SystemAuditLogRepository).
/// Runs only when DPV_TEST_MONGODB_URI is set, targeting the isolated test database 'dpv_tour_dulich_test_tb'
/// and never touching 'dpv_tour_dulich'.
/// </summary>
public sealed class TourReviewMongoRepositoryTests
{
    private const string IsolatedTestDatabase = "dpv_tour_dulich_test_tb";

    [Fact]
    public async Task LiveMongoDb_TruongBanScopeReviewAndAudit_SatisfiesSchemaV2Validators()
    {
        var connectionString = Environment.GetEnvironmentVariable("DPV_TEST_MONGODB_URI");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            return;
        }

        var client = new MongoClient(connectionString);
        var context = new MongoDbContext(client, new MongoDbOptions
        {
            ConnectionString = connectionString,
            DatabaseName = IsolatedTestDatabase
        });

        await EnsureSchemaV2ValidatorsAsync(context.Database);

        var scopeRepo = new DepartmentHeadScopeRepository(context);
        var tourRepo = new TourReviewRepository(context);
        var departureRepo = new DepartmentDepartureReadRepository(context);
        var auditRepo = new SystemAuditLogRepository(context);
        var unitOfWork = new MongoTransactionUnitOfWork(context);

        var suffix = Guid.NewGuid().ToString("N")[..8];
        var utcNow = DateTime.UtcNow;

        var tbAccountOid = ObjectId.GenerateNewId();
        var tbStaffOid = ObjectId.GenerateNewId();
        var creatorStaffOid = ObjectId.GenerateNewId();
        var banAOid = ObjectId.GenerateNewId();
        var banBOid = ObjectId.GenerateNewId();
        var assignmentOid = ObjectId.GenerateNewId();
        var loaiTourOid = ObjectId.GenerateNewId();
        var tour1Oid = ObjectId.GenerateNewId();
        var tour2Oid = ObjectId.GenerateNewId();
        var tourOtherBanOid = ObjectId.GenerateNewId();
        var departure1Oid = ObjectId.GenerateNewId();
        var booking1Oid = ObjectId.GenerateNewId();
        var customerOid = ObjectId.GenerateNewId();
        var createdAuditIds = new List<ObjectId>();

        var staffCol = context.Database.GetCollection<BsonDocument>(MongoCollectionNames.HoSoNhanSu);
        var banCol = context.Database.GetCollection<BsonDocument>(MongoCollectionNames.Ban);
        var assignCol = context.Database.GetCollection<BsonDocument>(MongoCollectionNames.PhanCongBan);
        var loaiTourCol = context.Database.GetCollection<BsonDocument>(MongoCollectionNames.LoaiTour);
        var tourCol = context.Database.GetCollection<BsonDocument>(MongoCollectionNames.Tour);
        var depCol = context.Database.GetCollection<BsonDocument>(MongoCollectionNames.DotKhoiHanh);
        var bookingCol = context.Database.GetCollection<BsonDocument>(MongoCollectionNames.Booking);
        var auditCol = context.Database.GetCollection<BsonDocument>(MongoCollectionNames.NhatKyHeThong);

        try
        {
            await staffCol.InsertManyAsync(
            [
                new BsonDocument
                {
                    ["_id"] = tbStaffOid,
                    ["tai_khoan_id"] = tbAccountOid,
                    ["ma_nhan_su"] = $"NS_TB_{suffix}",
                    ["ho_ten"] = "Truong Ban Test",
                    ["trang_thai"] = TourReviewRules.StaffActiveStatus
                },
                new BsonDocument
                {
                    ["_id"] = creatorStaffOid,
                    ["tai_khoan_id"] = ObjectId.GenerateNewId(),
                    ["ma_nhan_su"] = $"NS_MGR_{suffix}",
                    ["ho_ten"] = "Quan Ly Tong Test",
                    ["trang_thai"] = TourReviewRules.StaffActiveStatus
                }
            ]);

            await banCol.InsertManyAsync(
            [
                new BsonDocument
                {
                    ["_id"] = banAOid,
                    ["ma_ban"] = $"BAN_A_{suffix}",
                    ["ten_ban"] = "Ban Noi Dia Test",
                    ["trang_thai"] = TourReviewRules.DepartmentActiveStatus,
                    ["ngay_tao"] = utcNow
                },
                new BsonDocument
                {
                    ["_id"] = banBOid,
                    ["ma_ban"] = $"BAN_B_{suffix}",
                    ["ten_ban"] = "Ban Quoc Te Test",
                    ["trang_thai"] = TourReviewRules.DepartmentActiveStatus,
                    ["ngay_tao"] = utcNow
                }
            ]);

            await assignCol.InsertOneAsync(new BsonDocument
            {
                ["_id"] = assignmentOid,
                ["nhan_su_id"] = tbStaffOid,
                ["ban_id"] = banAOid,
                ["vi_tri_trong_ban"] = TourReviewRules.DepartmentLeaderPosition,
                ["ngay_bat_dau"] = utcNow.AddDays(-1),
                ["ngay_ket_thuc"] = BsonNull.Value,
                ["trang_thai"] = TourReviewRules.AssignmentActiveStatus
            });

            await loaiTourCol.InsertOneAsync(new BsonDocument
            {
                ["_id"] = loaiTourOid,
                ["ma_loai_tour"] = $"LT_{suffix}",
                ["ten_loai_tour"] = "Tham quan Test",
                ["trang_thai"] = "HOAT_DONG",
                ["ngay_tao"] = utcNow,
                ["ngay_cap_nhat"] = utcNow
            });

            await tourCol.InsertManyAsync(
            [
                BuildTourDoc(tour1Oid, $"T1_{suffix}", "Tour Cho Duyet 1", banAOid, loaiTourOid, creatorStaffOid, TourReviewRules.TourPendingReviewStatus, 2500000m, utcNow),
                BuildTourDoc(tour2Oid, $"T2_{suffix}", "Tour Cho Duyet 2", banAOid, loaiTourOid, creatorStaffOid, TourReviewRules.TourPendingReviewStatus, 3500000m, utcNow),
                BuildTourDoc(tourOtherBanOid, $"TB_{suffix}", "Tour Ban Khac", banBOid, loaiTourOid, creatorStaffOid, TourReviewRules.TourPendingReviewStatus, 9900000m, utcNow)
            ]);

            await depCol.InsertOneAsync(new BsonDocument
            {
                ["_id"] = departure1Oid,
                ["tour_id"] = tour1Oid,
                ["ma_dot"] = $"DOT_{suffix}",
                ["ngay_khoi_hanh"] = utcNow.AddDays(10),
                ["ngay_ket_thuc"] = utcNow.AddDays(13),
                ["so_cho_toi_da"] = 25,
                ["so_cho_da_dat"] = 4,
                ["gia_nguoi_lon"] = new BsonDecimal128(2500000m),
                ["trang_thai"] = "MO_DANG_KY",
                ["ngay_tao"] = utcNow
            });

            await bookingCol.InsertOneAsync(new BsonDocument
            {
                ["_id"] = booking1Oid,
                ["ma_booking"] = $"BK_{suffix}",
                ["khach_hang_id"] = customerOid,
                ["dot_khoi_hanh_id"] = departure1Oid,
                ["so_nguoi_lon"] = 3,
                ["so_tre_em"] = 1,
                ["so_em_be"] = 0,
                ["tong_so_nguoi"] = 4,
                ["gia_nguoi_lon"] = new BsonDecimal128(2500000m),
                ["tong_tien"] = new BsonDecimal128(9000000m),
                ["trang_thai"] = "DA_XAC_NHAN",
                ["payment_status"] = "THANH_CONG",
                ["currency"] = "VND",
                ["capacity_seats"] = 4,
                ["price_snapshot_at"] = utcNow
            });

            // 1. Scope resolution -> only Ban A
            var scope = await scopeRepo.GetActiveScopeByAccountIdAsync(tbAccountOid.ToString(), utcNow);
            Assert.NotNull(scope);
            Assert.Equal(tbStaffOid.ToString(), scope.StaffProfileId);
            var dept = Assert.Single(scope.Departments);
            Assert.Equal(banAOid.ToString(), dept.DepartmentId);

            // 2. Cross-department detail denied (returns null)
            Assert.Null(await tourRepo.GetTourDetailInScopeAsync(tourOtherBanOid.ToString(), scope.DepartmentIds));

            // 3. Departure & booking aggregate read
            var deps = await departureRepo.GetPagedDeparturesAsync(new DepartmentDepartureQueryCriteria(
                scope.DepartmentIds, null, null, null, tour1Oid.ToString(), 1, 10));
            var depItem = Assert.Single(deps.Items);
            Assert.Equal(1, depItem.BookingCount);
            Assert.Equal(4, depItem.GuestCount);

            // 4. Transactional Approve (Decimal128 + ObjectId preserved, Schema V2 validator satisfied)
            var approveAuditId = await unitOfWork.ExecuteInTransactionAsync(async ct =>
            {
                var updated = await tourRepo.TryUpdateTourReviewStatusAsync(
                    tour1Oid.ToString(),
                    scope.DepartmentIds,
                    TourReviewRules.TourPendingReviewStatus,
                    TourReviewRules.TourApprovedStatus,
                    scope.StaffProfileId,
                    utcNow.AddSeconds(5),
                    null,
                    ct);
                Assert.True(updated);

                var logId = auditRepo.GenerateId();
                await auditRepo.CreateAsync(new SystemAuditLog(
                    logId, tbAccountOid.ToString(), TourReviewRules.ActionApproveTour,
                    TourReviewRules.TourTableName, tour1Oid.ToString(),
                    new Dictionary<string, string?> { ["trang_thai"] = TourReviewRules.TourPendingReviewStatus },
                    new Dictionary<string, string?> { ["trang_thai"] = TourReviewRules.TourApprovedStatus },
                    "127.0.0.1", utcNow.AddSeconds(5),
                    TourReviewRules.TourResourceType, tour1Oid.ToString(),
                    SystemAuditLog.ResultSuccess, "tb-test-approve"), ct);
                return logId;
            });
            createdAuditIds.Add(ObjectId.Parse(approveAuditId));

            // 5. Transactional Request Changes with reason
            var rejectAuditId = await unitOfWork.ExecuteInTransactionAsync(async ct =>
            {
                var updated = await tourRepo.TryUpdateTourReviewStatusAsync(
                    tour2Oid.ToString(),
                    scope.DepartmentIds,
                    TourReviewRules.TourPendingReviewStatus,
                    TourReviewRules.TourRejectedStatus,
                    scope.StaffProfileId,
                    utcNow.AddSeconds(10),
                    "Can bo sung chi tiet diem don",
                    ct);
                Assert.True(updated);

                var logId = auditRepo.GenerateId();
                await auditRepo.CreateAsync(new SystemAuditLog(
                    logId, tbAccountOid.ToString(), TourReviewRules.ActionRequestTourChanges,
                    TourReviewRules.TourTableName, tour2Oid.ToString(),
                    new Dictionary<string, string?> { ["trang_thai"] = TourReviewRules.TourPendingReviewStatus },
                    new Dictionary<string, string?>
                    {
                        ["trang_thai"] = TourReviewRules.TourRejectedStatus,
                        ["ly_do_tu_choi"] = "Can bo sung chi tiet diem don"
                    },
                    "127.0.0.1", utcNow.AddSeconds(10),
                    TourReviewRules.TourResourceType, tour2Oid.ToString(),
                    SystemAuditLog.ResultSuccess, "tb-test-reject"), ct);
                return logId;
            });
            createdAuditIds.Add(ObjectId.Parse(rejectAuditId));

            var detail2 = await tourRepo.GetTourDetailInScopeAsync(tour2Oid.ToString(), scope.DepartmentIds);
            Assert.NotNull(detail2);
            Assert.Equal(TourReviewRules.TourRejectedStatus, detail2.Status);
            Assert.Equal(3500000m, detail2.AdultPrice);
            Assert.Equal("Can bo sung chi tiet diem don", detail2.LastReview.RejectionReason);
            Assert.Single(detail2.ReviewHistory);
        }
        finally
        {
            if (createdAuditIds.Count > 0)
            {
                await auditCol.DeleteManyAsync(Builders<BsonDocument>.Filter.In("_id", createdAuditIds));
            }
            await bookingCol.DeleteOneAsync(Builders<BsonDocument>.Filter.Eq("_id", booking1Oid));
            await depCol.DeleteOneAsync(Builders<BsonDocument>.Filter.Eq("_id", departure1Oid));
            await tourCol.DeleteManyAsync(Builders<BsonDocument>.Filter.In("_id", new[] { tour1Oid, tour2Oid, tourOtherBanOid }));
            await loaiTourCol.DeleteOneAsync(Builders<BsonDocument>.Filter.Eq("_id", loaiTourOid));
            await assignCol.DeleteOneAsync(Builders<BsonDocument>.Filter.Eq("_id", assignmentOid));
            await banCol.DeleteManyAsync(Builders<BsonDocument>.Filter.In("_id", new[] { banAOid, banBOid }));
            await staffCol.DeleteManyAsync(Builders<BsonDocument>.Filter.In("_id", new[] { tbStaffOid, creatorStaffOid }));
        }
    }

    private static BsonDocument BuildTourDoc(
        ObjectId id, string code, string name, ObjectId banId, ObjectId loaiTourId,
        ObjectId creatorId, string status, decimal adultPrice, DateTime createdAt) =>
        new()
        {
            ["_id"] = id,
            ["ma_tour"] = code,
            ["ten_tour"] = name,
            ["so_ngay"] = 3,
            ["so_dem"] = 2,
            ["gia_nguoi_lon"] = new BsonDecimal128(adultPrice),
            ["so_nguoi_toi_thieu"] = 2,
            ["loai_tour_id"] = loaiTourId,
            ["ban_id"] = banId,
            ["trang_thai"] = status,
            ["nguoi_tao_id"] = creatorId,
            ["nguoi_duyet_id"] = BsonNull.Value,
            ["ngay_tao"] = createdAt,
            ["ngay_duyet"] = BsonNull.Value,
            ["ly_do_tu_choi"] = BsonNull.Value
        };

    private static async Task EnsureSchemaV2ValidatorsAsync(IMongoDatabase db)
    {
        var existing = await (await db.ListCollectionNamesAsync()).ToListAsync();

        var specs = new Dictionary<string, BsonDocument>
        {
            [MongoCollectionNames.HoSoNhanSu] = Schema(["tai_khoan_id", "ma_nhan_su", "ho_ten", "trang_thai"], new BsonDocument
            {
                ["tai_khoan_id"] = Oid(), ["ma_nhan_su"] = Str(), ["ho_ten"] = Str(), ["trang_thai"] = Str()
            }),
            [MongoCollectionNames.Ban] = Schema(["ma_ban", "ten_ban", "trang_thai"], new BsonDocument
            {
                ["ma_ban"] = Str(), ["ten_ban"] = Str(), ["trang_thai"] = Str(), ["ngay_tao"] = Date()
            }),
            [MongoCollectionNames.PhanCongBan] = Schema(["nhan_su_id", "ban_id", "vi_tri_trong_ban", "ngay_bat_dau", "trang_thai"], new BsonDocument
            {
                ["nhan_su_id"] = Oid(), ["ban_id"] = Oid(),
                ["vi_tri_trong_ban"] = new BsonDocument { ["bsonType"] = "string", ["enum"] = new BsonArray { "TRUONG_BAN", "HDV" } },
                ["ngay_bat_dau"] = Date(), ["ngay_ket_thuc"] = DateOrNull(), ["trang_thai"] = Str()
            }),
            [MongoCollectionNames.LoaiTour] = Schema(["ma_loai_tour", "ten_loai_tour", "trang_thai"], new BsonDocument
            {
                ["ma_loai_tour"] = Str(), ["ten_loai_tour"] = Str(), ["trang_thai"] = Str(),
                ["ngay_tao"] = Date(), ["ngay_cap_nhat"] = Date()
            }),
            [MongoCollectionNames.Tour] = Schema(
                ["ma_tour", "ten_tour", "so_ngay", "so_dem", "gia_nguoi_lon", "so_nguoi_toi_thieu", "loai_tour_id", "ban_id", "trang_thai", "nguoi_tao_id"],
                new BsonDocument
                {
                    ["ma_tour"] = Str(), ["ten_tour"] = Str(), ["so_ngay"] = Int(), ["so_dem"] = Int(),
                    ["gia_nguoi_lon"] = Dec(), ["so_nguoi_toi_thieu"] = Int(),
                    ["loai_tour_id"] = Oid(), ["ban_id"] = Oid(),
                    ["trang_thai"] = new BsonDocument
                    {
                        ["bsonType"] = "string",
                        ["enum"] = new BsonArray { "NHAP", "CHO_DUYET", "DA_DUYET", "TU_CHOI", "CONG_KHAI", "NGUNG_BAN" }
                    },
                    ["nguoi_tao_id"] = Oid(), ["nguoi_duyet_id"] = OidOrNull(),
                    ["ngay_tao"] = Date(), ["ngay_duyet"] = DateOrNull(), ["ly_do_tu_choi"] = StrOrNull()
                }),
            [MongoCollectionNames.DotKhoiHanh] = Schema(
                ["tour_id", "ma_dot", "ngay_khoi_hanh", "ngay_ket_thuc", "so_cho_toi_da", "so_cho_da_dat", "gia_nguoi_lon", "trang_thai"],
                new BsonDocument
                {
                    ["tour_id"] = Oid(), ["ma_dot"] = Str(), ["ngay_khoi_hanh"] = Date(), ["ngay_ket_thuc"] = Date(),
                    ["so_cho_toi_da"] = Int(), ["so_cho_da_dat"] = Int(), ["gia_nguoi_lon"] = Dec(),
                    ["trang_thai"] = Str(), ["ngay_tao"] = Date()
                }),
            [MongoCollectionNames.Booking] = Schema(
                ["ma_booking", "khach_hang_id", "dot_khoi_hanh_id", "tong_so_nguoi", "tong_tien", "trang_thai", "payment_status"],
                new BsonDocument
                {
                    ["ma_booking"] = Str(), ["khach_hang_id"] = Oid(), ["dot_khoi_hanh_id"] = Oid(),
                    ["tong_so_nguoi"] = Int(), ["tong_tien"] = Dec(), ["gia_nguoi_lon"] = Dec(),
                    ["trang_thai"] = Str(), ["payment_status"] = Str()
                }),
            [MongoCollectionNames.NhatKyHeThong] = Schema(["hanh_dong", "ngay_tao"], new BsonDocument
            {
                ["tai_khoan_id"] = OidOrNull(), ["hanh_dong"] = Str(), ["ten_bang"] = StrOrNull(),
                ["id_ban_ghi"] = OidOrNull(), ["ngay_tao"] = Date(),
                ["resource_type"] = StrOrNull(), ["resource_id"] = OidOrNull(),
                ["ket_qua"] = StrOrNull(), ["correlation_id"] = StrOrNull()
            })
        };

        foreach (var (name, validator) in specs)
        {
            if (!existing.Contains(name))
            {
                await db.CreateCollectionAsync(name, new CreateCollectionOptions<BsonDocument>
                {
                    Validator = new BsonDocumentFilterDefinition<BsonDocument>(validator),
                    ValidationLevel = DocumentValidationLevel.Strict,
                    ValidationAction = DocumentValidationAction.Error
                });
            }
        }
    }

    private static BsonDocument Schema(string[] required, BsonDocument props)
    {
        props["_id"] = Oid();
        return new BsonDocument
        {
            ["$jsonSchema"] = new BsonDocument
            {
                ["bsonType"] = "object",
                ["required"] = new BsonArray(required),
                ["properties"] = props,
                ["additionalProperties"] = true
            }
        };
    }

    private static BsonDocument Str() => new("bsonType", "string");
    private static BsonDocument StrOrNull() => new("bsonType", new BsonArray { "string", "null" });
    private static BsonDocument Int() => new("bsonType", new BsonArray { "int", "long" });
    private static BsonDocument Date() => new("bsonType", "date");
    private static BsonDocument DateOrNull() => new("bsonType", new BsonArray { "date", "null" });
    private static BsonDocument Oid() => new("bsonType", "objectId");
    private static BsonDocument OidOrNull() => new("bsonType", new BsonArray { "objectId", "null" });
    private static BsonDocument Dec() => new("bsonType", "decimal");
}
