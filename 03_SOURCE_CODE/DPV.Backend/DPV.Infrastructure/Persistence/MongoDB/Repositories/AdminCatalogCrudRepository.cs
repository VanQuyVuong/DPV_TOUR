using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Infrastructure.Persistence.MongoDB.Configuration;
using MongoDB.Bson;
using MongoDB.Driver;

namespace DPV.Infrastructure.Persistence.MongoDB.Repositories;

public sealed class AdminCatalogCrudRepository(MongoDbContext context) : IAdminCatalogCrudRepository
{
    private IMongoCollection<BsonDocument> Countries => context.Database.GetCollection<BsonDocument>(MongoCollectionNames.QuocGia);
    private IMongoCollection<BsonDocument> Provinces => context.Database.GetCollection<BsonDocument>(MongoCollectionNames.TinhThanh);
    private IMongoCollection<BsonDocument> Places => context.Database.GetCollection<BsonDocument>(MongoCollectionNames.DiaDiem);
    private IMongoCollection<BsonDocument> TourTypes => context.Database.GetCollection<BsonDocument>(MongoCollectionNames.LoaiTour);
    private IMongoCollection<BsonDocument> Departments => context.Database.GetCollection<BsonDocument>(MongoCollectionNames.Ban);
    private IMongoCollection<BsonDocument> Languages => context.Database.GetCollection<BsonDocument>(MongoCollectionNames.NgonNgu);
    private IMongoCollection<BsonDocument> Tours => context.Database.GetCollection<BsonDocument>(MongoCollectionNames.Tour);
    private IMongoCollection<BsonDocument> Departures => context.Database.GetCollection<BsonDocument>(MongoCollectionNames.DotKhoiHanh);

    private static string? GetStr(BsonDocument doc, string field) =>
        doc.TryGetValue(field, out var val) && val.IsString ? val.AsString : null;

    // ===== QUOC_GIA =====
    public async Task<PublicCountryDestinationDto> CreateCountryAsync(AdminCountryWriteRecord record, CancellationToken cancellationToken = default)
    {
        var code = record.Code.Trim().ToUpperInvariant();
        var name = record.Name.Trim();
        if (code.Length is < 2 or > 20) throw new ValidationAppException(new Dictionary<string, string[]> { ["code"] = ["Mã quốc gia từ 2–20 ký tự."] });
        if (name.Length is < 2 or > 150) throw new ValidationAppException(new Dictionary<string, string[]> { ["name"] = ["Tên quốc gia từ 2–150 ký tự."] });

        var exists = await Countries.Find(Builders<BsonDocument>.Filter.Eq("ma_quoc_gia", code)).AnyAsync(cancellationToken);
        if (exists) throw new ConflictAppException("COUNTRY_CODE_EXISTS", $"Mã quốc gia '{code}' đã tồn tại.");

        var id = ObjectId.GenerateNewId();
        var doc = new BsonDocument
        {
            ["_id"] = id,
            ["ma_quoc_gia"] = code,
            ["ten_quoc_gia"] = name,
            ["mo_ta"] = string.IsNullOrWhiteSpace(record.Description) ? BsonNull.Value : record.Description.Trim(),
            ["anh_nen_url"] = string.IsNullOrWhiteSpace(record.BannerImageUrl) ? BsonNull.Value : record.BannerImageUrl.Trim(),
            ["trang_thai"] = "HOAT_DONG"
        };

        await Countries.InsertOneAsync(doc, cancellationToken: cancellationToken);
        return new PublicCountryDestinationDto(id.ToString(), code, name, record.Description?.Trim(), record.BannerImageUrl?.Trim());
    }

    public async Task<PublicCountryDestinationDto?> UpdateCountryAsync(string id, AdminCountryWriteRecord record, CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(id, out var oid)) return null;
        var existing = await Countries.Find(Builders<BsonDocument>.Filter.Eq("_id", oid)).FirstOrDefaultAsync(cancellationToken);
        if (existing is null) return null;

        var name = record.Name.Trim();
        if (name.Length is < 2 or > 150) throw new ValidationAppException(new Dictionary<string, string[]> { ["name"] = ["Tên quốc gia từ 2–150 ký tự."] });

        var update = Builders<BsonDocument>.Update
            .Set("ten_quoc_gia", name)
            .Set("mo_ta", string.IsNullOrWhiteSpace(record.Description) ? (BsonValue)BsonNull.Value : record.Description.Trim())
            .Set("anh_nen_url", string.IsNullOrWhiteSpace(record.BannerImageUrl) ? (BsonValue)BsonNull.Value : record.BannerImageUrl.Trim());

        await Countries.UpdateOneAsync(Builders<BsonDocument>.Filter.Eq("_id", oid), update, cancellationToken: cancellationToken);
        var code = GetStr(existing, "ma_quoc_gia") ?? "";
        return new PublicCountryDestinationDto(oid.ToString(), code, name, record.Description?.Trim(), record.BannerImageUrl?.Trim());
    }

    public async Task<bool> DeleteCountryAsync(string id, CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(id, out var oid)) return false;
        var hasProvince = await Provinces.Find(Builders<BsonDocument>.Filter.Eq("quoc_gia_id", oid)).AnyAsync(cancellationToken);
        if (hasProvince) throw new ConflictAppException("COUNTRY_IN_USE", "Quốc gia đang có tỉnh/thành liên kết, không thể xóa.");
        var result = await Countries.DeleteOneAsync(Builders<BsonDocument>.Filter.Eq("_id", oid), cancellationToken);
        return result.DeletedCount == 1;
    }

    // ===== TINH_THANH =====
    public async Task<PublicProvinceDestinationDto> CreateProvinceAsync(AdminProvinceWriteRecord record, CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(record.CountryId, out var countryOid))
            throw new ValidationAppException(new Dictionary<string, string[]> { ["countryId"] = ["Vui lòng chọn Quốc gia hợp lệ."] });

        var country = await Countries.Find(Builders<BsonDocument>.Filter.Eq("_id", countryOid)).FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundAppException("COUNTRY_NOT_FOUND", "Không tìm thấy Quốc gia đã chọn.");

        var name = record.Name.Trim();
        if (name.Length is < 2 or > 150) throw new ValidationAppException(new Dictionary<string, string[]> { ["name"] = ["Tên tỉnh/thành từ 2–150 ký tự."] });
        var code = string.IsNullOrWhiteSpace(record.Code) ? null : record.Code.Trim().ToUpperInvariant();

        var id = ObjectId.GenerateNewId();
        var doc = new BsonDocument
        {
            ["_id"] = id,
            ["quoc_gia_id"] = countryOid,
            ["ma_tinh_thanh"] = code is null ? BsonNull.Value : code,
            ["ten_tinh_thanh"] = name,
            ["mo_ta"] = string.IsNullOrWhiteSpace(record.Description) ? BsonNull.Value : record.Description.Trim(),
            ["anh_nen_url"] = string.IsNullOrWhiteSpace(record.BannerImageUrl) ? BsonNull.Value : record.BannerImageUrl.Trim(),
            ["trang_thai"] = "HOAT_DONG"
        };

        await Provinces.InsertOneAsync(doc, cancellationToken: cancellationToken);
        return new PublicProvinceDestinationDto(
            id.ToString(), countryOid.ToString(), GetStr(country, "ten_quoc_gia"), code, name,
            record.Description?.Trim(), record.BannerImageUrl?.Trim());
    }

    public async Task<PublicProvinceDestinationDto?> UpdateProvinceAsync(string id, AdminProvinceWriteRecord record, CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(id, out var oid)) return null;
        var existing = await Provinces.Find(Builders<BsonDocument>.Filter.Eq("_id", oid)).FirstOrDefaultAsync(cancellationToken);
        if (existing is null) return null;

        var name = record.Name.Trim();
        if (name.Length is < 2 or > 150) throw new ValidationAppException(new Dictionary<string, string[]> { ["name"] = ["Tên tỉnh/thành từ 2–150 ký tự."] });

        var countryOid = ObjectId.TryParse(record.CountryId, out var parsedCountry)
            ? parsedCountry
            : existing["quoc_gia_id"].AsObjectId;

        var code = string.IsNullOrWhiteSpace(record.Code) ? null : record.Code.Trim().ToUpperInvariant();
        var update = Builders<BsonDocument>.Update
            .Set("quoc_gia_id", countryOid)
            .Set("ma_tinh_thanh", code is null ? (BsonValue)BsonNull.Value : code)
            .Set("ten_tinh_thanh", name)
            .Set("mo_ta", string.IsNullOrWhiteSpace(record.Description) ? (BsonValue)BsonNull.Value : record.Description.Trim())
            .Set("anh_nen_url", string.IsNullOrWhiteSpace(record.BannerImageUrl) ? (BsonValue)BsonNull.Value : record.BannerImageUrl.Trim());

        await Provinces.UpdateOneAsync(Builders<BsonDocument>.Filter.Eq("_id", oid), update, cancellationToken: cancellationToken);
        var country = await Countries.Find(Builders<BsonDocument>.Filter.Eq("_id", countryOid)).FirstOrDefaultAsync(cancellationToken);
        return new PublicProvinceDestinationDto(
            oid.ToString(), countryOid.ToString(), country is null ? null : GetStr(country, "ten_quoc_gia"),
            code, name, record.Description?.Trim(), record.BannerImageUrl?.Trim());
    }

    public async Task<bool> DeleteProvinceAsync(string id, CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(id, out var oid)) return false;
        var hasPlace = await Places.Find(Builders<BsonDocument>.Filter.Eq("tinh_thanh_id", oid)).AnyAsync(cancellationToken);
        if (hasPlace) throw new ConflictAppException("PROVINCE_IN_USE", "Tỉnh/thành đang có địa điểm du lịch liên kết, không thể xóa.");
        var result = await Provinces.DeleteOneAsync(Builders<BsonDocument>.Filter.Eq("_id", oid), cancellationToken);
        return result.DeletedCount == 1;
    }

    // ===== DIA_DIEM =====
    public async Task<PublicPlaceDestinationDto> CreatePlaceAsync(AdminPlaceWriteRecord record, CancellationToken cancellationToken = default)
    {
        var name = record.Name.Trim();
        if (name.Length is < 2 or > 200) throw new ValidationAppException(new Dictionary<string, string[]> { ["name"] = ["Tên địa điểm từ 2–200 ký tự."] });

        ObjectId provinceOid;
        if (!string.IsNullOrWhiteSpace(record.ProvinceId) && ObjectId.TryParse(record.ProvinceId, out var parsedProv))
        {
            provinceOid = parsedProv;
        }
        else
        {
            var firstProv = await Provinces.Find(FilterDefinition<BsonDocument>.Empty).FirstOrDefaultAsync(cancellationToken)
                ?? throw new ValidationAppException(new Dictionary<string, string[]> { ["provinceId"] = ["Vui lòng tạo hoặc chọn Tỉnh/Thành phố trước."] });
            provinceOid = firstProv["_id"].AsObjectId;
        }

        var id = ObjectId.GenerateNewId();
        var doc = new BsonDocument
        {
            ["_id"] = id,
            ["tinh_thanh_id"] = provinceOid,
            ["ten_dia_diem"] = name,
            ["dia_chi"] = string.IsNullOrWhiteSpace(record.Address) ? BsonNull.Value : record.Address.Trim(),
            ["mo_ta"] = string.IsNullOrWhiteSpace(record.Description) ? BsonNull.Value : record.Description.Trim(),
            ["anh_nen_url"] = string.IsNullOrWhiteSpace(record.BannerImageUrl) ? BsonNull.Value : record.BannerImageUrl.Trim(),
            ["trang_thai"] = "HOAT_DONG"
        };

        await Places.InsertOneAsync(doc, cancellationToken: cancellationToken);
        return new PublicPlaceDestinationDto(id.ToString(), name, provinceOid.ToString(), null, null, null, record.Address?.Trim(), record.Description?.Trim(), record.BannerImageUrl?.Trim());
    }

    public async Task<PublicPlaceDestinationDto?> UpdatePlaceAsync(string id, AdminPlaceWriteRecord record, CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(id, out var oid)) return null;
        var existing = await Places.Find(Builders<BsonDocument>.Filter.Eq("_id", oid)).FirstOrDefaultAsync(cancellationToken);
        if (existing is null) return null;

        var name = record.Name.Trim();
        if (name.Length is < 2 or > 200) throw new ValidationAppException(new Dictionary<string, string[]> { ["name"] = ["Tên địa điểm từ 2–200 ký tự."] });

        var update = Builders<BsonDocument>.Update
            .Set("ten_dia_diem", name)
            .Set("dia_chi", string.IsNullOrWhiteSpace(record.Address) ? (BsonValue)BsonNull.Value : record.Address.Trim())
            .Set("mo_ta", string.IsNullOrWhiteSpace(record.Description) ? (BsonValue)BsonNull.Value : record.Description.Trim())
            .Set("anh_nen_url", string.IsNullOrWhiteSpace(record.BannerImageUrl) ? (BsonValue)BsonNull.Value : record.BannerImageUrl.Trim());

        var provId = existing.TryGetValue("tinh_thanh_id", out var pVal) && pVal.IsObjectId ? pVal.AsObjectId.ToString() : null;
        if (!string.IsNullOrWhiteSpace(record.ProvinceId) && ObjectId.TryParse(record.ProvinceId, out var provOid))
        {
            update = update.Set("tinh_thanh_id", provOid);
            provId = provOid.ToString();
        }

        await Places.UpdateOneAsync(Builders<BsonDocument>.Filter.Eq("_id", oid), update, cancellationToken: cancellationToken);
        return new PublicPlaceDestinationDto(oid.ToString(), name, provId, null, null, null, record.Address?.Trim(), record.Description?.Trim(), record.BannerImageUrl?.Trim());
    }

    public async Task<bool> DeletePlaceAsync(string id, CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(id, out var oid)) return false;
        var result = await Places.DeleteOneAsync(Builders<BsonDocument>.Filter.Eq("_id", oid), cancellationToken);
        return result.DeletedCount == 1;
    }

    // ===== LOAI_TOUR =====
    public async Task<SimpleCatalogItemDto> CreateTourTypeAsync(AdminSimpleCatalogWriteRecord record, CancellationToken cancellationToken = default)
    {
        var code = record.Code.Trim().ToUpperInvariant();
        var name = record.Name.Trim();
        if (code.Length is < 2 or > 40) throw new ValidationAppException(new Dictionary<string, string[]> { ["code"] = ["Mã loại tour từ 2–40 ký tự."] });
        if (name.Length is < 2 or > 150) throw new ValidationAppException(new Dictionary<string, string[]> { ["name"] = ["Tên loại tour từ 2–150 ký tự."] });

        var exists = await TourTypes.Find(Builders<BsonDocument>.Filter.Eq("ma_loai_tour", code)).AnyAsync(cancellationToken);
        if (exists) throw new ConflictAppException("TOUR_TYPE_CODE_EXISTS", $"Mã loại tour '{code}' đã tồn tại.");

        var id = ObjectId.GenerateNewId();
        var doc = new BsonDocument
        {
            ["_id"] = id,
            ["ma_loai_tour"] = code,
            ["ten_loai_tour"] = name,
            ["mo_ta"] = string.IsNullOrWhiteSpace(record.Description) ? BsonNull.Value : record.Description.Trim(),
            ["trang_thai"] = "HOAT_DONG",
            ["ngay_tao"] = DateTime.UtcNow
        };
        await TourTypes.InsertOneAsync(doc, cancellationToken: cancellationToken);
        return new SimpleCatalogItemDto(id.ToString(), code, name, record.Description?.Trim(), "HOAT_DONG");
    }

    public async Task<SimpleCatalogItemDto?> UpdateTourTypeAsync(string id, AdminSimpleCatalogWriteRecord record, CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(id, out var oid)) return null;
        var existing = await TourTypes.Find(Builders<BsonDocument>.Filter.Eq("_id", oid)).FirstOrDefaultAsync(cancellationToken);
        if (existing is null) return null;

        var name = record.Name.Trim();
        if (name.Length is < 2 or > 150) throw new ValidationAppException(new Dictionary<string, string[]> { ["name"] = ["Tên loại tour từ 2–150 ký tự."] });

        var update = Builders<BsonDocument>.Update
            .Set("ten_loai_tour", name)
            .Set("mo_ta", string.IsNullOrWhiteSpace(record.Description) ? (BsonValue)BsonNull.Value : record.Description.Trim());
        await TourTypes.UpdateOneAsync(Builders<BsonDocument>.Filter.Eq("_id", oid), update, cancellationToken: cancellationToken);
        return new SimpleCatalogItemDto(oid.ToString(), GetStr(existing, "ma_loai_tour") ?? "", name, record.Description?.Trim(), GetStr(existing, "trang_thai") ?? "HOAT_DONG");
    }

    public async Task<bool> DeleteTourTypeAsync(string id, CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(id, out var oid)) return false;
        var inUse = await Tours.Find(Builders<BsonDocument>.Filter.Eq("loai_tour_id", oid)).AnyAsync(cancellationToken);
        if (inUse) throw new ConflictAppException("TOUR_TYPE_IN_USE", "Loại tour đang được sử dụng bởi tour, không thể xóa.");
        var result = await TourTypes.DeleteOneAsync(Builders<BsonDocument>.Filter.Eq("_id", oid), cancellationToken);
        return result.DeletedCount == 1;
    }

    // ===== BAN (Phòng ban) =====
    public async Task<SimpleCatalogItemDto> CreateDepartmentAsync(AdminSimpleCatalogWriteRecord record, CancellationToken cancellationToken = default)
    {
        var code = record.Code.Trim().ToUpperInvariant();
        var name = record.Name.Trim();
        if (code.Length is < 2 or > 40) throw new ValidationAppException(new Dictionary<string, string[]> { ["code"] = ["Mã phòng ban từ 2–40 ký tự."] });
        if (name.Length is < 2 or > 150) throw new ValidationAppException(new Dictionary<string, string[]> { ["name"] = ["Tên phòng ban từ 2–150 ký tự."] });

        var exists = await Departments.Find(Builders<BsonDocument>.Filter.Eq("ma_ban", code)).AnyAsync(cancellationToken);
        if (exists) throw new ConflictAppException("DEPARTMENT_CODE_EXISTS", $"Mã phòng ban '{code}' đã tồn tại.");

        var id = ObjectId.GenerateNewId();
        var doc = new BsonDocument
        {
            ["_id"] = id,
            ["ma_ban"] = code,
            ["ten_ban"] = name,
            ["mo_ta"] = string.IsNullOrWhiteSpace(record.Description) ? BsonNull.Value : record.Description.Trim(),
            ["trang_thai"] = "HOAT_DONG",
            ["ngay_tao"] = DateTime.UtcNow
        };
        await Departments.InsertOneAsync(doc, cancellationToken: cancellationToken);
        return new SimpleCatalogItemDto(id.ToString(), code, name, record.Description?.Trim(), "HOAT_DONG");
    }

    public async Task<SimpleCatalogItemDto?> UpdateDepartmentAsync(string id, AdminSimpleCatalogWriteRecord record, CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(id, out var oid)) return null;
        var existing = await Departments.Find(Builders<BsonDocument>.Filter.Eq("_id", oid)).FirstOrDefaultAsync(cancellationToken);
        if (existing is null) return null;

        var name = record.Name.Trim();
        if (name.Length is < 2 or > 150) throw new ValidationAppException(new Dictionary<string, string[]> { ["name"] = ["Tên phòng ban từ 2–150 ký tự."] });

        var update = Builders<BsonDocument>.Update
            .Set("ten_ban", name)
            .Set("mo_ta", string.IsNullOrWhiteSpace(record.Description) ? (BsonValue)BsonNull.Value : record.Description.Trim());
        await Departments.UpdateOneAsync(Builders<BsonDocument>.Filter.Eq("_id", oid), update, cancellationToken: cancellationToken);
        return new SimpleCatalogItemDto(oid.ToString(), GetStr(existing, "ma_ban") ?? "", name, record.Description?.Trim(), GetStr(existing, "trang_thai") ?? "HOAT_DONG");
    }

    public async Task<bool> DeleteDepartmentAsync(string id, CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(id, out var oid)) return false;
        var inUse = await Tours.Find(Builders<BsonDocument>.Filter.Eq("ban_id", oid)).AnyAsync(cancellationToken);
        if (inUse) throw new ConflictAppException("DEPARTMENT_IN_USE", "Phòng ban đang phụ trách tour, không thể xóa.");
        var result = await Departments.DeleteOneAsync(Builders<BsonDocument>.Filter.Eq("_id", oid), cancellationToken);
        return result.DeletedCount == 1;
    }

    // ===== NGON_NGU =====
    public async Task<SimpleCatalogItemDto> CreateLanguageAsync(AdminSimpleCatalogWriteRecord record, CancellationToken cancellationToken = default)
    {
        var code = record.Code.Trim().ToUpperInvariant();
        var name = record.Name.Trim();
        if (code.Length is < 2 or > 20) throw new ValidationAppException(new Dictionary<string, string[]> { ["code"] = ["Mã ngôn ngữ từ 2–20 ký tự."] });
        if (name.Length is < 2 or > 100) throw new ValidationAppException(new Dictionary<string, string[]> { ["name"] = ["Tên ngôn ngữ từ 2–100 ký tự."] });

        var exists = await Languages.Find(Builders<BsonDocument>.Filter.Eq("ma_ngon_ngu", code)).AnyAsync(cancellationToken);
        if (exists) throw new ConflictAppException("LANGUAGE_CODE_EXISTS", $"Mã ngôn ngữ '{code}' đã tồn tại.");

        var id = ObjectId.GenerateNewId();
        var doc = new BsonDocument
        {
            ["_id"] = id,
            ["ma_ngon_ngu"] = code,
            ["ten_ngon_ngu"] = name,
            ["trang_thai"] = "HOAT_DONG"
        };
        await Languages.InsertOneAsync(doc, cancellationToken: cancellationToken);
        return new SimpleCatalogItemDto(id.ToString(), code, name, null, "HOAT_DONG");
    }

    public async Task<SimpleCatalogItemDto?> UpdateLanguageAsync(string id, AdminSimpleCatalogWriteRecord record, CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(id, out var oid)) return null;
        var existing = await Languages.Find(Builders<BsonDocument>.Filter.Eq("_id", oid)).FirstOrDefaultAsync(cancellationToken);
        if (existing is null) return null;

        var name = record.Name.Trim();
        if (name.Length is < 2 or > 100) throw new ValidationAppException(new Dictionary<string, string[]> { ["name"] = ["Tên ngôn ngữ từ 2–100 ký tự."] });

        await Languages.UpdateOneAsync(
            Builders<BsonDocument>.Filter.Eq("_id", oid),
            Builders<BsonDocument>.Update.Set("ten_ngon_ngu", name),
            cancellationToken: cancellationToken);
        return new SimpleCatalogItemDto(oid.ToString(), GetStr(existing, "ma_ngon_ngu") ?? "", name, null, GetStr(existing, "trang_thai") ?? "HOAT_DONG");
    }

    public async Task<bool> DeleteLanguageAsync(string id, CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(id, out var oid)) return false;
        var result = await Languages.DeleteOneAsync(Builders<BsonDocument>.Filter.Eq("_id", oid), cancellationToken);
        return result.DeletedCount == 1;
    }

    // ===== Quick Departure Creation for Admin (publish & open sales immediately) =====
    public async Task<AdminQuickDepartureResultDto> CreateQuickDepartureForTourAsync(
        string tourId,
        AdminQuickDepartureWriteRecord record,
        CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(tourId, out var tourOid))
            throw new ValidationAppException(new Dictionary<string, string[]> { ["tourId"] = ["Mã tour không hợp lệ."] });

        var tourDoc = await Tours.Find(Builders<BsonDocument>.Filter.Eq("_id", tourOid)).FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundAppException("TOUR_NOT_FOUND", "Không tìm thấy tour.");

        if (record.MaxSeats is < 1 or > 500)
            throw new ValidationAppException(new Dictionary<string, string[]> { ["maxSeats"] = ["Số chỗ tối đa từ 1 đến 500."] });

        var days = tourDoc.TryGetValue("so_ngay", out var daysVal) && daysVal.IsNumeric ? Math.Max(1, daysVal.ToInt32()) : 1;
        var tourCode = GetStr(tourDoc, "ma_tour") ?? "TOUR";
        var defaultAdult = tourDoc.TryGetValue("gia_nguoi_lon", out var apVal) && apVal.IsNumeric ? apVal.ToDecimal() : 0m;
        var defaultChild = tourDoc.TryGetValue("gia_tre_em", out var cpVal) && cpVal.IsNumeric ? cpVal.ToDecimal() : (decimal?)null;
        var defaultInfant = tourDoc.TryGetValue("gia_em_be", out var ipVal) && ipVal.IsNumeric ? ipVal.ToDecimal() : (decimal?)null;

        var startUtc = DateTime.SpecifyKind(record.StartDateUtc, DateTimeKind.Utc);
        var endUtc = startUtc.AddDays(Math.Max(0, days - 1));
        var adultPrice = record.AdultPrice ?? defaultAdult;
        var childPrice = record.ChildPrice ?? defaultChild;
        var infantPrice = record.InfantPrice ?? defaultInfant;

        var depCode = $"{tourCode}-{startUtc:yyyyMMdd}-{Random.Shared.Next(10, 99)}";
        var depId = ObjectId.GenerateNewId();

        var doc = new BsonDocument
        {
            ["_id"] = depId,
            ["tour_id"] = tourOid,
            ["ma_dot"] = depCode,
            ["ngay_khoi_hanh"] = startUtc,
            ["ngay_ket_thuc"] = endUtc,
            ["so_cho_toi_da"] = record.MaxSeats,
            ["so_cho_da_dat"] = 0,
            ["gia_nguoi_lon"] = new BsonDecimal128(adultPrice),
            ["gia_tre_em"] = childPrice.HasValue ? new BsonDecimal128(childPrice.Value) : BsonNull.Value,
            ["gia_em_be"] = infantPrice.HasValue ? new BsonDecimal128(infantPrice.Value) : BsonNull.Value,
            ["trang_thai"] = "MO_DANG_KY",
            ["ngay_tao"] = DateTime.UtcNow
        };

        await Departures.InsertOneAsync(doc, cancellationToken: cancellationToken);

        // Auto-publish the tour if it was DA_DUYET so it immediately appears on Customer Web!
        var currentTourStatus = GetStr(tourDoc, "trang_thai");
        if (string.Equals(currentTourStatus, "DA_DUYET", StringComparison.OrdinalIgnoreCase))
        {
            await Tours.UpdateOneAsync(
                Builders<BsonDocument>.Filter.Eq("_id", tourOid),
                Builders<BsonDocument>.Update.Set("trang_thai", "CONG_KHAI"),
                cancellationToken: cancellationToken);
        }

        return new AdminQuickDepartureResultDto(
            depId.ToString(), depCode, startUtc, endUtc, record.MaxSeats, adultPrice, "MO_DANG_KY");
    }

    public async Task<bool> DeleteDepartureAsync(string departureId, CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(departureId, out var depOid)) return false;
        var bookings = context.Database.GetCollection<BsonDocument>(MongoCollectionNames.Booking);
        var hasBookings = await bookings.Find(Builders<BsonDocument>.Filter.Eq("dot_khoi_hanh_id", depOid)).AnyAsync(cancellationToken);
        if (hasBookings)
            throw new ConflictAppException("DEPARTURE_HAS_BOOKINGS", "Đợt khởi hành đã có khách đặt tour, không thể xóa.");

        var result = await Departures.DeleteOneAsync(Builders<BsonDocument>.Filter.Eq("_id", depOid), cancellationToken);
        return result.DeletedCount == 1;
    }

    public async Task AssignStaffDepartmentAsync(
        string accountId,
        string departmentId,
        string position,
        string? fullName,
        string? actorAccountId,
        CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(accountId, out var accOid))
            throw new ValidationAppException(new Dictionary<string, string[]> { ["accountId"] = ["Mã tài khoản không hợp lệ."] });
        if (!ObjectId.TryParse(departmentId, out var banOid))
            throw new ValidationAppException(new Dictionary<string, string[]> { ["departmentId"] = ["Vui lòng chọn Phòng ban hợp lệ."] });

        var normalizedPos = (position ?? string.Empty).Trim().ToUpperInvariant();
        if (normalizedPos is not ("TRUONG_BAN" or "HDV"))
            throw new ValidationAppException(new Dictionary<string, string[]> { ["position"] = ["Vị trí phân công phải là TRUONG_BAN hoặc HDV."] });

        var banExists = await Departments.Find(Builders<BsonDocument>.Filter.Eq("_id", banOid)).AnyAsync(cancellationToken);
        if (!banExists)
            throw new NotFoundAppException("DEPARTMENT_NOT_FOUND", "Không tìm thấy phòng ban đã chọn.");

        var accounts = context.Database.GetCollection<BsonDocument>(MongoCollectionNames.TaiKhoan);
        var staffCol = context.Database.GetCollection<BsonDocument>(MongoCollectionNames.HoSoNhanSu);
        var assignCol = context.Database.GetCollection<BsonDocument>(MongoCollectionNames.PhanCongBan);

        var accDoc = await accounts.Find(Builders<BsonDocument>.Filter.Eq("_id", accOid)).FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundAppException("ACCOUNT_NOT_FOUND", "Không tìm thấy tài khoản.");

        var utcNow = DateTime.UtcNow;
        var staffDoc = await staffCol.Find(Builders<BsonDocument>.Filter.Eq("tai_khoan_id", accOid)).FirstOrDefaultAsync(cancellationToken);
        ObjectId staffOid;

        if (staffDoc is null)
        {
            staffOid = ObjectId.GenerateNewId();
            var username = GetStr(accDoc, "ten_dang_nhap") ?? "nhan_su";
            var displayName = !string.IsNullOrWhiteSpace(fullName) ? fullName.Trim() : username;
            var staffCode = $"NS-{utcNow:yyMMdd}-{Random.Shared.Next(1000, 9999)}";

            await staffCol.InsertOneAsync(new BsonDocument
            {
                ["_id"] = staffOid,
                ["tai_khoan_id"] = accOid,
                ["ma_nhan_su"] = staffCode,
                ["ho_ten"] = displayName,
                ["ngay_sinh"] = BsonNull.Value,
                ["gioi_tinh"] = BsonNull.Value,
                ["so_dien_thoai"] = BsonNull.Value,
                ["dia_chi"] = BsonNull.Value,
                ["ngay_vao_lam"] = utcNow,
                ["trang_thai"] = "HOAT_DONG",
                ["ghi_chu"] = BsonNull.Value
            }, cancellationToken: cancellationToken);
        }
        else
        {
            staffOid = staffDoc["_id"].AsObjectId;
        }

        // Check if active assignment already exists for this staff + ban + position
        var existingFilter = Builders<BsonDocument>.Filter.And(
            Builders<BsonDocument>.Filter.Eq("nhan_su_id", staffOid),
            Builders<BsonDocument>.Filter.Eq("ban_id", banOid),
            Builders<BsonDocument>.Filter.Eq("vi_tri_trong_ban", normalizedPos),
            Builders<BsonDocument>.Filter.Eq("trang_thai", "DANG_THAM_GIA"));

        var alreadyAssigned = await assignCol.Find(existingFilter).AnyAsync(cancellationToken);
        if (!alreadyAssigned)
        {
            var actorOid = ObjectId.TryParse(actorAccountId, out var parsedActor) ? (BsonValue)parsedActor : BsonNull.Value;
            await assignCol.InsertOneAsync(new BsonDocument
            {
                ["_id"] = ObjectId.GenerateNewId(),
                ["nhan_su_id"] = staffOid,
                ["ban_id"] = banOid,
                ["vi_tri_trong_ban"] = normalizedPos,
                ["ngay_bat_dau"] = utcNow,
                ["ngay_ket_thuc"] = BsonNull.Value,
                ["trang_thai"] = "DANG_THAM_GIA",
                ["nguoi_phan_cong_id"] = actorOid,
                ["ghi_chu"] = "Phân công phòng ban khi tạo/tăng quyền tài khoản"
            }, cancellationToken: cancellationToken);
        }
    }

    // ===== Public 3-Level Hierarchy: Countries -> Provinces -> Places =====
    public async Task<PublicDestinationsCatalogDto> GetPublicDestinationsAsync(CancellationToken cancellationToken = default)
    {
        var activeFilter = Builders<BsonDocument>.Filter.Eq("trang_thai", "HOAT_DONG");
        var countryDocs = await Countries.Find(activeFilter).SortBy(d => d["ten_quoc_gia"]).ToListAsync(cancellationToken);
        var provinceDocs = await Provinces.Find(activeFilter).SortBy(d => d["ten_tinh_thanh"]).ToListAsync(cancellationToken);
        var placeDocs = await Places.Find(activeFilter).SortBy(d => d["ten_dia_diem"]).ToListAsync(cancellationToken);

        var countryById = countryDocs.ToDictionary(
            d => d["_id"].AsObjectId.ToString(),
            d => GetStr(d, "ten_quoc_gia") ?? "");

        var provinceMap = provinceDocs.ToDictionary(
            d => d["_id"].AsObjectId.ToString(),
            d => (
                Name: GetStr(d, "ten_tinh_thanh") ?? "",
                CountryId: d.TryGetValue("quoc_gia_id", out var cid) && cid.IsObjectId ? cid.AsObjectId.ToString() : ""
            ));

        var countries = countryDocs.Select(d => new PublicCountryDestinationDto(
            d["_id"].AsObjectId.ToString(),
            GetStr(d, "ma_quoc_gia") ?? "",
            GetStr(d, "ten_quoc_gia") ?? "",
            GetStr(d, "mo_ta"),
            GetStr(d, "anh_nen_url")
        )).ToArray();

        var provinces = provinceDocs.Select(d =>
        {
            var cid = d.TryGetValue("quoc_gia_id", out var v) && v.IsObjectId ? v.AsObjectId.ToString() : "";
            countryById.TryGetValue(cid, out var cName);
            return new PublicProvinceDestinationDto(
                d["_id"].AsObjectId.ToString(),
                cid,
                cName,
                GetStr(d, "ma_tinh_thanh"),
                GetStr(d, "ten_tinh_thanh") ?? "",
                GetStr(d, "mo_ta"),
                GetStr(d, "anh_nen_url")
            );
        }).ToArray();

        var places = placeDocs.Select(d =>
        {
            var pid = d.TryGetValue("tinh_thanh_id", out var v) && v.IsObjectId ? v.AsObjectId.ToString() : null;
            string? pName = null;
            string? cid = null;
            string? cName = null;
            if (pid is not null && provinceMap.TryGetValue(pid, out var pInfo))
            {
                pName = pInfo.Name;
                cid = pInfo.CountryId;
                if (!string.IsNullOrEmpty(cid)) countryById.TryGetValue(cid, out cName);
            }

            return new PublicPlaceDestinationDto(
                d["_id"].AsObjectId.ToString(),
                GetStr(d, "ten_dia_diem") ?? "",
                pid,
                pName,
                cid,
                cName,
                GetStr(d, "dia_chi"),
                GetStr(d, "mo_ta"),
                GetStr(d, "anh_nen_url")
            );
        }).ToArray();

        return new PublicDestinationsCatalogDto(countries, provinces, places);
    }
}
