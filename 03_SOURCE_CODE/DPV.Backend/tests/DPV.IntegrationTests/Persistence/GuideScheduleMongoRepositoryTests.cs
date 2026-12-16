using DPV.Application.Features.Guides.DTOs;
using DPV.Domain.Common;
using DPV.Domain.Entities;
using DPV.Infrastructure.Persistence.MongoDB.Configuration;
using DPV.Infrastructure.Persistence.MongoDB.Documents;
using DPV.Infrastructure.Persistence.MongoDB.Repositories;
using MongoDB.Bson;
using MongoDB.Driver;

namespace DPV.IntegrationTests.Persistence;

/// <summary>
/// Live MongoDB Schema V2 verification test for HDV repository (GuideScheduleRepository).
/// Runs only when DPV_TEST_MONGODB_URI is explicitly provided, targeting an isolated test database
/// (default: dpv_tour_dulich_test_hdv) and cleaning up all its own documents in finally.
/// Never touches dpv_tour_dulich.
/// </summary>
public sealed class GuideScheduleMongoRepositoryTests
{
    [Fact]
    public async Task LiveMongoDb_Hdv01ToHdv03ScopingAndPrivacyFiltering_WorksAgainstSchemaV2Documents()
    {
        var connectionString = Environment.GetEnvironmentVariable("DPV_TEST_MONGODB_URI");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            return;
        }

        var databaseName = Environment.GetEnvironmentVariable("DPV_TEST_MONGODB_DATABASE") ?? "dpv_tour_dulich_test_hdv";
        if (string.Equals(databaseName, "dpv_tour_dulich", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Safety guard: isolated HDV test must not target 'dpv_tour_dulich'.");
        }

        var client = new MongoClient(connectionString);
        var context = new MongoDbContext(client, new MongoDbOptions
        {
            ConnectionString = connectionString,
            DatabaseName = databaseName
        });

        var repo = new GuideScheduleRepository(context);
        var db = context.Database;

        var suffix = Guid.NewGuid().ToString("N")[..10];
        var utcNow = DateTime.UtcNow;

        var accAOid = ObjectId.GenerateNewId();
        var accBOid = ObjectId.GenerateNewId();
        var accLeaderOid = ObjectId.GenerateNewId();
        var staffAOid = ObjectId.GenerateNewId();
        var staffBOid = ObjectId.GenerateNewId();
        var staffLeaderOid = ObjectId.GenerateNewId();
        var banOid = ObjectId.GenerateNewId();
        var phanCongBanOid = ObjectId.GenerateNewId();
        var loaiTourOid = ObjectId.GenerateNewId();
        var tourOid = ObjectId.GenerateNewId();
        var quocGiaOid = ObjectId.GenerateNewId();
        var tinhThanhOid = ObjectId.GenerateNewId();
        var diaDiemOid = ObjectId.GenerateNewId();
        var tourDiaDiemOid = ObjectId.GenerateNewId();
        var depAOid = ObjectId.GenerateNewId();
        var depBOid = ObjectId.GenerateNewId();
        var depCancelledOid = ObjectId.GenerateNewId();
        var lichTrinhOid = ObjectId.GenerateNewId();
        var assignAOid = ObjectId.GenerateNewId();
        var assignCoGuideOid = ObjectId.GenerateNewId();
        var assignBOid = ObjectId.GenerateNewId();
        var assignRevokedOid = ObjectId.GenerateNewId();
        var customerOid = ObjectId.GenerateNewId();
        var bookingConfirmedOid = ObjectId.GenerateNewId();
        var bookingCancelledOid = ObjectId.GenerateNewId();
        var paxContactOid = ObjectId.GenerateNewId();
        var paxCompanionOid = ObjectId.GenerateNewId();
        var paxCancelledOid = ObjectId.GenerateNewId();
        var noteOid = ObjectId.GenerateNewId();

        try
        {
            await context.HoSoNhanSu.InsertManyAsync(
            [
                new HoSoNhanSuDocument
                {
                    Id = staffAOid, TaiKhoanId = accAOid, MaNhanSu = $"NS-A-{suffix}",
                    HoTen = "Nguyen Tuan Anh", SoDienThoai = "0912000111", TrangThai = "DANG_LAM_VIEC"
                },
                new HoSoNhanSuDocument
                {
                    Id = staffBOid, TaiKhoanId = accBOid, MaNhanSu = $"NS-B-{suffix}",
                    HoTen = "Le Thu Thao", SoDienThoai = "0912000222", TrangThai = "DANG_LAM_VIEC"
                },
                new HoSoNhanSuDocument
                {
                    Id = staffLeaderOid, TaiKhoanId = accLeaderOid, MaNhanSu = $"NS-TB-{suffix}",
                    HoTen = "Tran Minh Quan", SoDienThoai = "0904000333", TrangThai = "DANG_LAM_VIEC"
                }
            ]);

            await db.GetCollection<BsonDocument>(MongoCollectionNames.Ban).InsertOneAsync(new BsonDocument
            {
                ["_id"] = banOid,
                ["ma_ban"] = $"BAN_{suffix}",
                ["ten_ban"] = "Ban Noi Dia Test",
                ["trang_thai"] = "HOAT_DONG",
                ["ngay_tao"] = utcNow
            });

            await db.GetCollection<BsonDocument>(MongoCollectionNames.PhanCongBan).InsertOneAsync(new BsonDocument
            {
                ["_id"] = phanCongBanOid,
                ["nhan_su_id"] = staffLeaderOid,
                ["ban_id"] = banOid,
                ["vi_tri_trong_ban"] = "TRUONG_BAN",
                ["ngay_bat_dau"] = utcNow.AddMonths(-1),
                ["ngay_ket_thuc"] = BsonNull.Value,
                ["trang_thai"] = "DANG_THAM_GIA"
            });

            await db.GetCollection<BsonDocument>(MongoCollectionNames.LoaiTour).InsertOneAsync(new BsonDocument
            {
                ["_id"] = loaiTourOid,
                ["ma_loai_tour"] = $"LT_{suffix}",
                ["ten_loai_tour"] = "Tham quan Test",
                ["trang_thai"] = "HOAT_DONG",
                ["ngay_tao"] = utcNow,
                ["ngay_cap_nhat"] = utcNow
            });

            await db.GetCollection<BsonDocument>(MongoCollectionNames.Tour).InsertOneAsync(new BsonDocument
            {
                ["_id"] = tourOid,
                ["ma_tour"] = $"TOUR_{suffix}",
                ["ten_tour"] = "Vinh Ha Long 3N2D Test",
                ["mo_ta_ngan"] = "Mo ta ngan",
                ["mo_ta"] = "Mo ta day du",
                ["so_ngay"] = 3,
                ["so_dem"] = 2,
                ["gia_nguoi_lon"] = Decimal128.Parse("5500000"),
                ["so_nguoi_toi_thieu"] = 2,
                ["loai_tour_id"] = loaiTourOid,
                ["ban_id"] = banOid,
                ["trang_thai"] = "CONG_KHAI",
                ["nguoi_tao_id"] = staffLeaderOid,
                ["ngay_tao"] = utcNow
            });

            await db.GetCollection<BsonDocument>("QUOC_GIA").InsertOneAsync(new BsonDocument
            {
                ["_id"] = quocGiaOid,
                ["ma_quoc_gia"] = $"QG_{suffix}",
                ["ten_quoc_gia"] = $"Viet Nam {suffix}",
                ["trang_thai"] = "HOAT_DONG"
            });

            await db.GetCollection<BsonDocument>(MongoCollectionNames.TinhThanh).InsertOneAsync(new BsonDocument
            {
                ["_id"] = tinhThanhOid,
                ["quoc_gia_id"] = quocGiaOid,
                ["ten_tinh_thanh"] = $"Quang Ninh {suffix}",
                ["trang_thai"] = "HOAT_DONG"
            });

            await db.GetCollection<BsonDocument>(MongoCollectionNames.DiaDiem).InsertOneAsync(new BsonDocument
            {
                ["_id"] = diaDiemOid,
                ["tinh_thanh_id"] = tinhThanhOid,
                ["ten_dia_diem"] = $"Vinh Ha Long {suffix}",
                ["dia_chi"] = "TP Ha Long",
                ["trang_thai"] = "HOAT_DONG"
            });

            await db.GetCollection<BsonDocument>(MongoCollectionNames.TourDiaDiem).InsertOneAsync(new BsonDocument
            {
                ["_id"] = tourDiaDiemOid,
                ["tour_id"] = tourOid,
                ["dia_diem_id"] = diaDiemOid,
                ["thu_tu"] = 1,
                ["ghi_chu"] = "Diem chinh"
            });

            await db.GetCollection<BsonDocument>(MongoCollectionNames.DotKhoiHanh).InsertManyAsync(
            [
                new BsonDocument
                {
                    ["_id"] = depAOid,
                    ["tour_id"] = tourOid,
                    ["ma_dot"] = $"DOT_A_{suffix}",
                    ["ngay_khoi_hanh"] = utcNow.AddDays(1),
                    ["ngay_ket_thuc"] = utcNow.AddDays(3),
                    ["so_cho_toi_da"] = 20,
                    ["so_cho_da_dat"] = 2,
                    ["gia_nguoi_lon"] = Decimal128.Parse("5500000"),
                    ["trang_thai"] = "DANG_DI",
                    ["ngay_tao"] = utcNow
                },
                new BsonDocument
                {
                    ["_id"] = depBOid,
                    ["tour_id"] = tourOid,
                    ["ma_dot"] = $"DOT_B_{suffix}",
                    ["ngay_khoi_hanh"] = utcNow.AddDays(5),
                    ["ngay_ket_thuc"] = utcNow.AddDays(7),
                    ["so_cho_toi_da"] = 20,
                    ["so_cho_da_dat"] = 0,
                    ["gia_nguoi_lon"] = Decimal128.Parse("5500000"),
                    ["trang_thai"] = "MO_DANG_KY",
                    ["ngay_tao"] = utcNow
                },
                new BsonDocument
                {
                    ["_id"] = depCancelledOid,
                    ["tour_id"] = tourOid,
                    ["ma_dot"] = $"DOT_CAN_{suffix}",
                    ["ngay_khoi_hanh"] = utcNow.AddDays(9),
                    ["ngay_ket_thuc"] = utcNow.AddDays(11),
                    ["so_cho_toi_da"] = 20,
                    ["so_cho_da_dat"] = 0,
                    ["gia_nguoi_lon"] = Decimal128.Parse("5500000"),
                    ["trang_thai"] = "DA_HUY",
                    ["ngay_tao"] = utcNow
                }
            ]);

            await db.GetCollection<BsonDocument>(MongoCollectionNames.LichTrinh).InsertOneAsync(new BsonDocument
            {
                ["_id"] = lichTrinhOid,
                ["dot_khoi_hanh_id"] = depAOid,
                ["ngay_thu"] = 1,
                ["tieu_de"] = "Don doan tai Ha Noi",
                ["noi_dung"] = "Tap trung 07:30",
                ["dia_diem_id"] = diaDiemOid,
                ["gio_bat_dau"] = "07:30",
                ["gio_ket_thuc"] = "11:30",
                ["thu_tu"] = 1
            });

            await db.GetCollection<BsonDocument>(MongoCollectionNames.PhanCongHdv).InsertManyAsync(
            [
                new BsonDocument
                {
                    ["_id"] = assignAOid,
                    ["dot_khoi_hanh_id"] = depAOid,
                    ["nhan_su_id"] = staffAOid,
                    ["vai_tro"] = "HDV_CHINH",
                    ["ngay_phan_cong"] = utcNow.AddDays(-2),
                    ["trang_thai"] = "DA_XAC_NHAN",
                    ["ghi_chu"] = "Cam co doan"
                },
                new BsonDocument
                {
                    ["_id"] = assignCoGuideOid,
                    ["dot_khoi_hanh_id"] = depAOid,
                    ["nhan_su_id"] = staffBOid,
                    ["vai_tro"] = "HDV_PHU",
                    ["ngay_phan_cong"] = utcNow.AddDays(-2),
                    ["trang_thai"] = "DA_PHAN_CONG",
                    ["ghi_chu"] = BsonNull.Value
                },
                new BsonDocument
                {
                    ["_id"] = assignBOid,
                    ["dot_khoi_hanh_id"] = depBOid,
                    ["nhan_su_id"] = staffBOid,
                    ["vai_tro"] = "HDV_CHINH",
                    ["ngay_phan_cong"] = utcNow.AddDays(-1),
                    ["trang_thai"] = "DA_PHAN_CONG",
                    ["ghi_chu"] = BsonNull.Value
                },
                new BsonDocument
                {
                    ["_id"] = assignRevokedOid,
                    ["dot_khoi_hanh_id"] = depCancelledOid,
                    ["nhan_su_id"] = staffAOid,
                    ["vai_tro"] = "HDV",
                    ["ngay_phan_cong"] = utcNow.AddDays(-1),
                    ["trang_thai"] = "DA_HUY",
                    ["ghi_chu"] = BsonNull.Value
                }
            ]);

            await db.GetCollection<BsonDocument>(MongoCollectionNames.TienTrinhTour).InsertOneAsync(new BsonDocument
            {
                ["_id"] = noteOid,
                ["dot_khoi_hanh_id"] = depAOid,
                ["nhan_su_id"] = staffAOid,
                ["lich_trinh_id"] = lichTrinhOid,
                ["noi_dung"] = "Da kiem tra du 20 ao phao.",
                ["thoi_gian_cap_nhat"] = utcNow
            });

            await db.GetCollection<BsonDocument>(MongoCollectionNames.Booking).InsertManyAsync(
            [
                new BsonDocument
                {
                    ["_id"] = bookingConfirmedOid,
                    ["ma_booking"] = $"BK_OK_{suffix}",
                    ["khach_hang_id"] = customerOid,
                    ["dot_khoi_hanh_id"] = depAOid,
                    ["tong_so_nguoi"] = 2,
                    ["gia_nguoi_lon"] = Decimal128.Parse("5500000"),
                    ["tong_tien"] = Decimal128.Parse("11000000"),
                    ["trang_thai"] = "DA_XAC_NHAN",
                    ["payment_status"] = "THANH_CONG",
                    ["currency"] = "VND",
                    ["capacity_seats"] = 2,
                    ["price_snapshot_at"] = utcNow
                },
                new BsonDocument
                {
                    ["_id"] = bookingCancelledOid,
                    ["ma_booking"] = $"BK_CAN_{suffix}",
                    ["khach_hang_id"] = customerOid,
                    ["dot_khoi_hanh_id"] = depAOid,
                    ["tong_so_nguoi"] = 1,
                    ["gia_nguoi_lon"] = Decimal128.Parse("5500000"),
                    ["tong_tien"] = Decimal128.Parse("5500000"),
                    ["trang_thai"] = "DA_HUY",
                    ["payment_status"] = "THAT_BAI",
                    ["currency"] = "VND",
                    ["capacity_seats"] = 1,
                    ["price_snapshot_at"] = utcNow
                }
            ]);

            await db.GetCollection<BsonDocument>(MongoCollectionNames.HanhKhach).InsertManyAsync(
            [
                new BsonDocument
                {
                    ["_id"] = paxContactOid,
                    ["booking_id"] = bookingConfirmedOid,
                    ["ho_ten"] = "Tran Anh Tuan",
                    ["ngay_sinh"] = new DateTime(1990, 5, 10, 0, 0, 0, DateTimeKind.Utc),
                    ["loai_hanh_khach"] = "NGUOI_LON",
                    ["so_giay_to"] = "079090001234",
                    ["so_dien_thoai"] = "0912999888",
                    ["email"] = "tuan@example.com",
                    ["la_nguoi_lien_he"] = true,
                    ["ghi_chu"] = "An chay"
                },
                new BsonDocument
                {
                    ["_id"] = paxCompanionOid,
                    ["booking_id"] = bookingConfirmedOid,
                    ["ho_ten"] = "Pham Thu Trang",
                    ["ngay_sinh"] = new DateTime(1992, 8, 20, 0, 0, 0, DateTimeKind.Utc),
                    ["loai_hanh_khach"] = "NGUOI_LON",
                    ["so_giay_to"] = "079092004567",
                    ["so_dien_thoai"] = "0988111222",
                    ["email"] = "trang@example.com",
                    ["la_nguoi_lien_he"] = false,
                    ["ghi_chu"] = BsonNull.Value
                },
                new BsonDocument
                {
                    ["_id"] = paxCancelledOid,
                    ["booking_id"] = bookingCancelledOid,
                    ["ho_ten"] = "Khach Da Huy",
                    ["loai_hanh_khach"] = "NGUOI_LON",
                    ["la_nguoi_lien_he"] = true
                }
            ]);

            // 1. Profile resolution
            var profileA = await repo.GetGuideProfileByAccountIdAsync(accAOid.ToString());
            Assert.NotNull(profileA);
            Assert.Equal(staffAOid.ToString(), profileA.StaffProfileId);

            // 2. HDV-01 scoped schedule
            var scheduleA = await repo.GetAssignedDeparturesAsync(new GuideScheduleQueryCriteria(
                StaffProfileId: staffAOid.ToString(),
                AllowedDepartureStatuses: GuideScheduleRules.VisibleAllDepartureStatuses,
                GuideRole: null,
                Search: null,
                FromDateUtc: null,
                ToDateUtc: null,
                Page: 1,
                PageSize: 20));
            Assert.Equal(1, scheduleA.TotalCount);
            Assert.Equal(depAOid.ToString(), scheduleA.Items[0].DepartureId);
            Assert.Equal("Ban Noi Dia Test", scheduleA.Items[0].DepartmentName);

            // 3. HDV-02 detail & cross-guide denial
            var crossDetail = await repo.GetAssignedDepartureDetailAsync(depBOid.ToString(), staffAOid.ToString());
            Assert.True(crossDetail.DepartureExists);
            Assert.False(crossDetail.IsAssigned);

            var okDetail = await repo.GetAssignedDepartureDetailAsync(depAOid.ToString(), staffAOid.ToString());
            Assert.True(okDetail.DepartureExists);
            Assert.True(okDetail.IsAssigned);
            Assert.NotNull(okDetail.Detail);
            Assert.Single(okDetail.Detail.CoGuides);
            Assert.Single(okDetail.Detail.DepartmentContacts);
            Assert.Single(okDetail.Detail.Itinerary);
            Assert.Single(okDetail.Detail.TourPlaces);
            Assert.Single(okDetail.Detail.OperationalNotes);

            // 4. HDV-03 manifest filtering (excludes DA_HUY booking, strips companion phone, masks so_giay_to)
            var paxRes = await repo.GetAssignedDeparturePassengersAsync(new GuidePassengerQueryCriteria(
                DepartureId: depAOid.ToString(),
                StaffProfileId: staffAOid.ToString(),
                Search: null,
                PassengerType: null,
                Page: 1,
                PageSize: 50));
            Assert.True(paxRes.DepartureExists);
            Assert.True(paxRes.IsAssigned);
            Assert.NotNull(paxRes.Result);
            Assert.Equal(1, paxRes.Result.Departure.TotalConfirmedBookings);
            Assert.Equal(2, paxRes.Result.Departure.TotalPassengers);

            var contact = Assert.Single(paxRes.Result.Passengers.Items, p => p.IsContactPerson);
            Assert.Equal("0912999888", contact.ContactPhone);
            Assert.Equal("****1234", contact.MaskedDocumentNumber);

            var companion = Assert.Single(paxRes.Result.Passengers.Items, p => !p.IsContactPerson);
            Assert.Null(companion.ContactPhone);
            Assert.Equal("****4567", companion.MaskedDocumentNumber);
        }
        finally
        {
            await db.GetCollection<BsonDocument>(MongoCollectionNames.HanhKhach).DeleteManyAsync(Builders<BsonDocument>.Filter.In("_id", [paxContactOid, paxCompanionOid, paxCancelledOid]));
            await db.GetCollection<BsonDocument>(MongoCollectionNames.Booking).DeleteManyAsync(Builders<BsonDocument>.Filter.In("_id", [bookingConfirmedOid, bookingCancelledOid]));
            await db.GetCollection<BsonDocument>(MongoCollectionNames.TienTrinhTour).DeleteOneAsync(Builders<BsonDocument>.Filter.Eq("_id", noteOid));
            await db.GetCollection<BsonDocument>(MongoCollectionNames.PhanCongHdv).DeleteManyAsync(Builders<BsonDocument>.Filter.In("_id", [assignAOid, assignCoGuideOid, assignBOid, assignRevokedOid]));
            await db.GetCollection<BsonDocument>(MongoCollectionNames.LichTrinh).DeleteOneAsync(Builders<BsonDocument>.Filter.Eq("_id", lichTrinhOid));
            await db.GetCollection<BsonDocument>(MongoCollectionNames.DotKhoiHanh).DeleteManyAsync(Builders<BsonDocument>.Filter.In("_id", [depAOid, depBOid, depCancelledOid]));
            await db.GetCollection<BsonDocument>(MongoCollectionNames.TourDiaDiem).DeleteOneAsync(Builders<BsonDocument>.Filter.Eq("_id", tourDiaDiemOid));
            await db.GetCollection<BsonDocument>(MongoCollectionNames.DiaDiem).DeleteOneAsync(Builders<BsonDocument>.Filter.Eq("_id", diaDiemOid));
            await db.GetCollection<BsonDocument>(MongoCollectionNames.TinhThanh).DeleteOneAsync(Builders<BsonDocument>.Filter.Eq("_id", tinhThanhOid));
            await db.GetCollection<BsonDocument>("QUOC_GIA").DeleteOneAsync(Builders<BsonDocument>.Filter.Eq("_id", quocGiaOid));
            await db.GetCollection<BsonDocument>(MongoCollectionNames.Tour).DeleteOneAsync(Builders<BsonDocument>.Filter.Eq("_id", tourOid));
            await db.GetCollection<BsonDocument>(MongoCollectionNames.LoaiTour).DeleteOneAsync(Builders<BsonDocument>.Filter.Eq("_id", loaiTourOid));
            await db.GetCollection<BsonDocument>(MongoCollectionNames.PhanCongBan).DeleteOneAsync(Builders<BsonDocument>.Filter.Eq("_id", phanCongBanOid));
            await db.GetCollection<BsonDocument>(MongoCollectionNames.Ban).DeleteOneAsync(Builders<BsonDocument>.Filter.Eq("_id", banOid));
            await context.HoSoNhanSu.DeleteManyAsync(Builders<HoSoNhanSuDocument>.Filter.In(x => x.Id, [staffAOid, staffBOid, staffLeaderOid]));
        }
    }
}
