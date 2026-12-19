using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Tours.DTOs;
using DPV.Domain.Common;
using DPV.Infrastructure.Persistence.MongoDB.Configuration;
using DPV.Infrastructure.Persistence.MongoDB.Documents;
using MongoDB.Bson;
using MongoDB.Driver;

namespace DPV.Infrastructure.Persistence.MongoDB.Repositories;

public sealed class AdminTourManagementRepository(MongoDbContext context) : IAdminTourManagementRepository
{
    private IMongoCollection<DepartmentHeadTourDocument> Tours => context.Database.GetCollection<DepartmentHeadTourDocument>(MongoCollectionNames.Tour);
    private IMongoCollection<DepartmentHeadBanDocument> Departments => context.Database.GetCollection<DepartmentHeadBanDocument>(MongoCollectionNames.Ban);
    private IMongoCollection<DepartmentHeadLoaiTourDocument> TourTypes => context.Database.GetCollection<DepartmentHeadLoaiTourDocument>(MongoCollectionNames.LoaiTour);
    private IMongoCollection<CustomerDiaDiemV2Document> Places => context.Database.GetCollection<CustomerDiaDiemV2Document>(MongoCollectionNames.DiaDiem);
    private IMongoCollection<CustomerTourDiaDiemV2Document> TourPlaces => context.Database.GetCollection<CustomerTourDiaDiemV2Document>(MongoCollectionNames.TourDiaDiem);
    private IMongoCollection<DepartmentHeadDotKhoiHanhDocument> Departures => context.Database.GetCollection<DepartmentHeadDotKhoiHanhDocument>(MongoCollectionNames.DotKhoiHanh);
    private IMongoCollection<NhatKyHeThongDocument> AuditLogs => context.Database.GetCollection<NhatKyHeThongDocument>(MongoCollectionNames.NhatKyHeThong);

    public async Task<string> CreateAsync(AdminTourWriteDto request, string actorAccountId, DateTime utcNow, CancellationToken cancellationToken = default)
    {
        var creatorStaffId = await EnsureAdminStaffProfileAsync(actorAccountId, utcNow, cancellationToken);
        await ValidateReferencesAsync(request, cancellationToken);
        var resolvedCode = string.IsNullOrWhiteSpace(request.Code)
            ? await GenerateNextTourCodeAsync(cancellationToken)
            : request.Code.Trim().ToUpperInvariant();
        if (await Tours.Find(x => x.MaTour == resolvedCode).AnyAsync(cancellationToken))
            throw new ConflictAppException("TOUR_CODE_EXISTS", "Mã tour đã tồn tại.");

        var id = ObjectId.GenerateNewId();
        var staffId = ObjectId.Parse(creatorStaffId);
        var doc = MapTour(id, request with { Code = resolvedCode }, staffId, utcNow, TourReviewRules.TourApprovedStatus);
        doc.NguoiDuyetId = staffId;
        doc.NgayDuyet = utcNow;
        var session = MongoTransactionContext.CurrentSession;
        if (session is null) await Tours.InsertOneAsync(doc, cancellationToken: cancellationToken);
        else await Tours.InsertOneAsync(session, doc, cancellationToken: cancellationToken);
        await ReplacePlacesAsync(id, request.PlaceIds, cancellationToken);
        return id.ToString();
    }

    private async Task<string> GenerateNextTourCodeAsync(CancellationToken cancellationToken)
    {
        var counters = context.Database.GetCollection<BsonDocument>("COUNTERS");
        var filter = Builders<BsonDocument>.Filter.Eq("_id", "TOUR_CODE");
        var update = Builders<BsonDocument>.Update.Inc("seq", 1L);
        var options = new FindOneAndUpdateOptions<BsonDocument> { IsUpsert = true, ReturnDocument = ReturnDocument.After };
        var session = MongoTransactionContext.CurrentSession;

        for (var attempt = 0; attempt < 10; attempt++)
        {
            var counter = session is null
                ? await counters.FindOneAndUpdateAsync(filter, update, options, cancellationToken)
                : await counters.FindOneAndUpdateAsync(session, filter, update, options, cancellationToken);
            var seq = counter.GetValue("seq", 1L).ToInt64();
            var candidate = $"DPV-TOUR-{seq:D5}";
            var exists = await Tours.Find(x => x.MaTour == candidate).AnyAsync(cancellationToken);
            if (!exists) return candidate;
        }

        return $"DPV-TOUR-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";
    }

    public async Task UpdateAsync(string tourId, AdminTourWriteDto request, string actorAccountId, DateTime utcNow, CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(tourId, out var id)) throw new ValidationAppException(new Dictionary<string, string[]> { ["tourId"] = ["Mã tour không hợp lệ."] });
        var existing = await Tours.Find(x => x.Id == id).FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundAppException("TOUR_NOT_FOUND", "Không tìm thấy tour.");
        var staffId = ObjectId.Parse(await EnsureAdminStaffProfileAsync(actorAccountId, utcNow, cancellationToken));
        await ValidateReferencesAsync(request, cancellationToken);
        var resolvedCode = string.IsNullOrWhiteSpace(request.Code) ? existing.MaTour : request.Code.Trim().ToUpperInvariant();
        if (!string.Equals(existing.MaTour, resolvedCode, StringComparison.Ordinal) &&
            await Tours.Find(x => x.MaTour == resolvedCode).AnyAsync(cancellationToken))
            throw new ConflictAppException("TOUR_CODE_EXISTS", "Mã tour đã tồn tại.");

        var updated = MapTour(id, request with { Code = resolvedCode }, existing.NguoiTaoId, existing.NgayTao, existing.TrangThai);
        var nextStatus = existing.TrangThai;
        var reviewerId = existing.NguoiDuyetId;
        var reviewedAt = existing.NgayDuyet;
        var rejectionReason = existing.LyDoTuChoi;
        if (existing.TrangThai is TourReviewRules.TourDraftStatus or TourReviewRules.TourRejectedStatus)
        {
            nextStatus = TourReviewRules.TourApprovedStatus;
            reviewerId = staffId;
            reviewedAt = utcNow;
            rejectionReason = null;
        }

        // Update only fields controlled by this editor so schema fields added by another
        // workflow remain intact; ReplaceOne would drop fields unknown to this document.
        var update = Builders<DepartmentHeadTourDocument>.Update
            .Set(x => x.MaTour, updated.MaTour)
            .Set(x => x.TenTour, updated.TenTour)
            .Set(x => x.MoTaNgan, updated.MoTaNgan)
            .Set(x => x.MoTa, updated.MoTa)
            .Set(x => x.SoNgay, updated.SoNgay)
            .Set(x => x.SoDem, updated.SoDem)
            .Set(x => x.GiaNguoiLon, updated.GiaNguoiLon)
            .Set(x => x.GiaTreEm, updated.GiaTreEm)
            .Set(x => x.GiaEmBe, updated.GiaEmBe)
            .Set(x => x.SoNguoiToiThieu, updated.SoNguoiToiThieu)
            .Set(x => x.SoNguoiToiDa, updated.SoNguoiToiDa)
            .Set(x => x.LoaiTourId, updated.LoaiTourId)
            .Set(x => x.BanId, updated.BanId)
            .Set(x => x.TrangThai, nextStatus)
            .Set(x => x.NguoiDuyetId, reviewerId)
            .Set(x => x.NgayDuyet, reviewedAt)
            .Set(x => x.LyDoTuChoi, rejectionReason)
            .Set(x => x.AnhBia, updated.AnhBia)
            .Set(x => x.HinhAnh, updated.HinhAnh);
        var session = MongoTransactionContext.CurrentSession;
        var filter = Builders<DepartmentHeadTourDocument>.Filter.And(
            Builders<DepartmentHeadTourDocument>.Filter.Eq(x => x.Id, id),
            Builders<DepartmentHeadTourDocument>.Filter.Eq(x => x.TrangThai, existing.TrangThai));
        var result = session is null
            ? await Tours.UpdateOneAsync(filter, update, cancellationToken: cancellationToken)
            : await Tours.UpdateOneAsync(session, filter, update, cancellationToken: cancellationToken);
        if (result.ModifiedCount == 0 && existing.TrangThai != nextStatus)
            throw new ConflictAppException("TOUR_UPDATE_CONFLICT", "Trạng thái tour vừa thay đổi. Hãy tải lại rồi thử lại.");
        await ReplacePlacesAsync(id, request.PlaceIds, cancellationToken);
    }

    public async Task<AdminTourDeleteResultDto> DeleteOrRetireAsync(string tourId, CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(tourId, out var id)) throw new ValidationAppException(new Dictionary<string, string[]> { ["tourId"] = ["Mã tour không hợp lệ."] });
        var tour = await Tours.Find(x => x.Id == id).FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundAppException("TOUR_NOT_FOUND", "Không tìm thấy tour.");
        var session = MongoTransactionContext.CurrentSession;
        var departureFilter = Builders<DepartmentHeadDotKhoiHanhDocument>.Filter.Eq(x => x.TourId, id);
        var hasDeparture = session is null
            ? await Departures.Find(departureFilter).AnyAsync(cancellationToken)
            : await Departures.Find(session, departureFilter).AnyAsync(cancellationToken);
        var wishlist = context.Database.GetCollection<BsonDocument>(MongoCollectionNames.TourYeuThich);
        var wishlistFilter = new BsonDocument("tour_id", id);
        var hasWishlist = session is null
            ? await wishlist.Find(wishlistFilter).AnyAsync(cancellationToken)
            : await wishlist.Find(session, wishlistFilter).AnyAsync(cancellationToken);
        var customTourRequests = context.Database.GetCollection<BsonDocument>("TOUR_TU_YEU_CAU");
        var hasCustomTourRequest = session is null
            ? await customTourRequests.Find(wishlistFilter).AnyAsync(cancellationToken)
            : await customTourRequests.Find(session, wishlistFilter).AnyAsync(cancellationToken);
        var auditFilter = Builders<NhatKyHeThongDocument>.Filter.Or(
            Builders<NhatKyHeThongDocument>.Filter.And(
                Builders<NhatKyHeThongDocument>.Filter.Eq(x => x.ResourceType, TourReviewRules.TourResourceType),
                Builders<NhatKyHeThongDocument>.Filter.Eq(x => x.ResourceId, id)),
            Builders<NhatKyHeThongDocument>.Filter.And(
                Builders<NhatKyHeThongDocument>.Filter.Eq(x => x.TenBang, TourReviewRules.TourTableName),
                Builders<NhatKyHeThongDocument>.Filter.Eq(x => x.IdBanGhi, id)));
        var hasAuditHistory = session is null
            ? await AuditLogs.Find(auditFilter).AnyAsync(cancellationToken)
            : await AuditLogs.Find(session, auditFilter).AnyAsync(cancellationToken);
        if (hasDeparture || hasWishlist || hasCustomTourRequest || hasAuditHistory)
        {
            var filter = Builders<DepartmentHeadTourDocument>.Filter.And(
                Builders<DepartmentHeadTourDocument>.Filter.Eq(x => x.Id, id),
                Builders<DepartmentHeadTourDocument>.Filter.Ne(x => x.TrangThai, TourReviewRules.TourDiscontinuedStatus));
            var update = Builders<DepartmentHeadTourDocument>.Update.Set(x => x.TrangThai, TourReviewRules.TourDiscontinuedStatus);
            var result = session is null
                ? await Tours.UpdateOneAsync(filter, update, cancellationToken: cancellationToken)
                : await Tours.UpdateOneAsync(session, filter, update, cancellationToken: cancellationToken);
            if (result.ModifiedCount == 0 && tour.TrangThai != TourReviewRules.TourDiscontinuedStatus)
                throw new ConflictAppException("TOUR_DELETE_CONFLICT", "Không thể ngừng bán tour do dữ liệu vừa thay đổi.");
            return new AdminTourDeleteResultDto(tourId, true, TourReviewRules.TourDiscontinuedStatus,
                "Tour đã có đợt khởi hành, liên kết yêu cầu riêng, lượt yêu thích hoặc lịch sử kiểm toán nên được chuyển sang ngừng bán để giữ dữ liệu liên quan.");
        }

        var links = TourPlaces;
        if (session is null)
        {
            await links.DeleteManyAsync(x => x.TourId == id, cancellationToken);
            await Tours.DeleteOneAsync(x => x.Id == id, cancellationToken);
        }
        else
        {
            await links.DeleteManyAsync(session, Builders<CustomerTourDiaDiemV2Document>.Filter.Eq(x => x.TourId, id), cancellationToken: cancellationToken);
            await Tours.DeleteOneAsync(session, Builders<DepartmentHeadTourDocument>.Filter.Eq(x => x.Id, id), cancellationToken: cancellationToken);
        }
        return new AdminTourDeleteResultDto(tourId, false, "DA_XOA", "Đã xóa tour chưa phát sinh đợt khởi hành hoặc lượt lưu yêu thích.");
    }

    private async Task<string> EnsureAdminStaffProfileAsync(string accountId, DateTime utcNow, CancellationToken cancellationToken)
    {
        if (!ObjectId.TryParse(accountId, out var accountObjectId)) throw new UnauthorizedAppException("UNAUTHORIZED", "Phiên ADMIN không hợp lệ.");
        var staff = context.Database.GetCollection<HoSoNhanSuDocument>(MongoCollectionNames.HoSoNhanSu);
        var existing = await staff.Find(x => x.TaiKhoanId == accountObjectId).FirstOrDefaultAsync(cancellationToken);
        if (existing is not null) return existing.Id.ToString();

        var account = await context.TaiKhoan.Find(x => x.Id == accountObjectId).FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundAppException("ACCOUNT_NOT_FOUND", "Không tìm thấy tài khoản ADMIN.");
        var profile = new HoSoNhanSuDocument
        {
            Id = ObjectId.GenerateNewId(),
            TaiKhoanId = accountObjectId,
            MaNhanSu = $"ADM-{accountObjectId.ToString()[^8..].ToUpperInvariant()}",
            HoTen = account.TenDangNhap,
            NgayVaoLam = utcNow,
            TrangThai = TourReviewRules.StaffActiveStatus,
            GhiChu = "Hồ sơ nhân sự vận hành được tạo khi ADMIN thực hiện nghiệp vụ tour."
        };
        var session = MongoTransactionContext.CurrentSession;
        if (session is null) await staff.InsertOneAsync(profile, cancellationToken: cancellationToken);
        else await staff.InsertOneAsync(session, profile, cancellationToken: cancellationToken);
        return profile.Id.ToString();
    }

    private async Task ValidateReferencesAsync(AdminTourWriteDto request, CancellationToken cancellationToken)
    {
        if (!ObjectId.TryParse(request.TourTypeId, out var typeId) || !await TourTypes.Find(x => x.Id == typeId).AnyAsync(cancellationToken))
            throw new ValidationAppException(new Dictionary<string, string[]> { ["tourTypeId"] = ["Loại tour không tồn tại."] });
        if (!ObjectId.TryParse(request.DepartmentId, out var departmentId) ||
            !await Departments.Find(x => x.Id == departmentId && x.TrangThai == TourReviewRules.DepartmentActiveStatus).AnyAsync(cancellationToken))
            throw new ValidationAppException(new Dictionary<string, string[]> { ["departmentId"] = ["Phòng ban không tồn tại hoặc đã ngừng hoạt động."] });

        var ids = new List<ObjectId>();
        foreach (var value in request.PlaceIds.Distinct(StringComparer.Ordinal))
        {
            if (!ObjectId.TryParse(value, out var id)) throw new ValidationAppException(new Dictionary<string, string[]> { ["placeIds"] = ["Một hoặc nhiều mã địa điểm không hợp lệ."] });
            ids.Add(id);
        }
        if (ids.Count > 0)
        {
            var found = await Places.CountDocumentsAsync(x => ids.Contains(x.Id), cancellationToken: cancellationToken);
            if (found != ids.Count) throw new ValidationAppException(new Dictionary<string, string[]> { ["placeIds"] = ["Một hoặc nhiều địa điểm không tồn tại."] });
        }
    }

    private async Task ReplacePlacesAsync(ObjectId tourId, IReadOnlyList<string> placeIds, CancellationToken cancellationToken)
    {
        var requestedIds = placeIds.Distinct(StringComparer.Ordinal).Select(ObjectId.Parse).ToArray();
        var existingLinks = await TourPlaces.Find(x => x.TourId == tourId).ToListAsync(cancellationToken);
        var existingNotes = existingLinks
            .Where(link => requestedIds.Contains(link.DiaDiemId))
            .ToDictionary(link => link.DiaDiemId, link => link.GhiChu);
        var session = MongoTransactionContext.CurrentSession;
        if (session is null) await TourPlaces.DeleteManyAsync(x => x.TourId == tourId, cancellationToken);
        else await TourPlaces.DeleteManyAsync(session, Builders<CustomerTourDiaDiemV2Document>.Filter.Eq(x => x.TourId, tourId), cancellationToken: cancellationToken);
        var links = requestedIds.Select((placeId, order) => new CustomerTourDiaDiemV2Document
        {
            Id = ObjectId.GenerateNewId(), TourId = tourId, DiaDiemId = placeId, ThuTu = order + 1,
            GhiChu = existingNotes.GetValueOrDefault(placeId)
        }).ToList();
        if (links.Count == 0) return;
        if (session is null) await TourPlaces.InsertManyAsync(links, cancellationToken: cancellationToken);
        else await TourPlaces.InsertManyAsync(session, links, cancellationToken: cancellationToken);
    }

    private static DepartmentHeadTourDocument MapTour(ObjectId id, AdminTourWriteDto request, ObjectId creatorId, DateTime createdAtUtc, string status) => new()
    {
        Id = id,
        MaTour = request.Code.Trim().ToUpperInvariant(),
        TenTour = request.Name.Trim(),
        MoTaNgan = string.IsNullOrWhiteSpace(request.ShortDescription) ? null : request.ShortDescription.Trim(),
        MoTa = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
        SoNgay = request.Days,
        SoDem = request.Nights,
        GiaNguoiLon = request.AdultPrice,
        GiaTreEm = request.ChildPrice,
        GiaEmBe = request.InfantPrice,
        SoNguoiToiThieu = request.MinGuests,
        SoNguoiToiDa = request.MaxGuests,
        LoaiTourId = ObjectId.Parse(request.TourTypeId),
        BanId = ObjectId.Parse(request.DepartmentId),
        TrangThai = status,
        NguoiTaoId = creatorId,
        NgayTao = createdAtUtc,
        AnhBia = string.IsNullOrWhiteSpace(request.CoverImageUrl) ? null : request.CoverImageUrl.Trim(),
        HinhAnh = request.Images.Select(image => new TourImageEmbeddedDocument
        {
            Url = image.Url.Trim(), TieuDe = image.Title, MoTa = image.Caption,
            ViTri = image.Placement, ThuTu = image.Order
        }).ToList()
    };
}
