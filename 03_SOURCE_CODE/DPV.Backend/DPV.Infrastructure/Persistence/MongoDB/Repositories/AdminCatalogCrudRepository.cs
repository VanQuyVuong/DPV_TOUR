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
        var code = existing.GetValue("ma_quoc_gia", "").AsString;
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
            var firstProv = await Provinces.Find(FilterDefinition<BsonDocument>.Empty).FirstOrDefaultAsync(cancellationToken);
            provinceOid = firstProv is not null ? firstProv["_id"].AsObjectId : ObjectId.GenerateNewId();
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
        return new PublicPlaceDestinationDto(id.ToString(), name, null, null, record.Description?.Trim(), record.BannerImageUrl?.Trim());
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

        if (!string.IsNullOrWhiteSpace(record.ProvinceId) && ObjectId.TryParse(record.ProvinceId, out var provOid))
        {
            update = update.Set("tinh_thanh_id", provOid);
        }

        await Places.UpdateOneAsync(Builders<BsonDocument>.Filter.Eq("_id", oid), update, cancellationToken: cancellationToken);
        return new PublicPlaceDestinationDto(oid.ToString(), name, null, null, record.Description?.Trim(), record.BannerImageUrl?.Trim());
    }

    public async Task<bool> DeletePlaceAsync(string id, CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(id, out var oid)) return false;
        var tourPlaces = context.Database.GetCollection<BsonDocument>(MongoCollectionNames.TourDiaDiem);
        var inUse = await tourPlaces.Find(Builders<BsonDocument>.Filter.Eq("dia_diem_id", oid)).AnyAsync(cancellationToken);
        if (inUse) throw new ConflictAppException("PLACE_IN_USE", "Địa điểm đang được gắn trong tour, không thể xóa.");
        var result = await Places.DeleteOneAsync(Builders<BsonDocument>.Filter.Eq("_id", oid), cancellationToken);
        return result.DeletedCount == 1;
    }

    public async Task<PublicDestinationsCatalogDto> GetPublicDestinationsAsync(CancellationToken cancellationToken = default)
    {
        var countryDocs = await Countries
            .Find(Builders<BsonDocument>.Filter.Ne("trang_thai", "NGUNG_HOAT_DONG"))
            .Sort(Builders<BsonDocument>.Sort.Ascending("ten_quoc_gia"))
            .ToListAsync(cancellationToken);

        var provinceDocs = await Provinces
            .Find(FilterDefinition<BsonDocument>.Empty)
            .ToListAsync(cancellationToken);

        var placeDocs = await Places
            .Find(Builders<BsonDocument>.Filter.Ne("trang_thai", "NGUNG_HOAT_DONG"))
            .Sort(Builders<BsonDocument>.Sort.Ascending("ten_dia_diem"))
            .ToListAsync(cancellationToken);

        var countryMap = countryDocs.ToDictionary(
            d => d["_id"].AsObjectId,
            d => ReadStr(d, "ten_quoc_gia") ?? "");

        var provinceMap = provinceDocs.ToDictionary(
            d => d["_id"].AsObjectId,
            d => (
                Name: ReadStr(d, "ten_tinh_thanh"),
                CountryName: d.TryGetValue("quoc_gia_id", out var qv) && qv.IsObjectId
                    ? countryMap.GetValueOrDefault(qv.AsObjectId)
                    : null
            ));

        var countries = countryDocs.Select(d => new PublicCountryDestinationDto(
            Id: d["_id"].AsObjectId.ToString(),
            Code: ReadStr(d, "ma_quoc_gia") ?? "",
            Name: ReadStr(d, "ten_quoc_gia") ?? "",
            Description: ReadStr(d, "mo_ta"),
            BannerImageUrl: ReadStr(d, "anh_nen_url"))).ToList();

        var places = placeDocs.Select(d =>
        {
            var provOid = d.TryGetValue("tinh_thanh_id", out var pv) && pv.IsObjectId ? pv.AsObjectId : ObjectId.Empty;
            provinceMap.TryGetValue(provOid, out var prov);
            return new PublicPlaceDestinationDto(
                Id: d["_id"].AsObjectId.ToString(),
                Name: ReadStr(d, "ten_dia_diem") ?? "",
                ProvinceName: prov.Name,
                CountryName: prov.CountryName,
                Description: ReadStr(d, "mo_ta"),
                BannerImageUrl: ReadStr(d, "anh_nen_url"));
        }).ToList();

        return new PublicDestinationsCatalogDto(countries, places);
    }

    private static string? ReadStr(BsonDocument doc, string field) =>
        doc.TryGetValue(field, out var val) && val.IsString && !string.IsNullOrWhiteSpace(val.AsString)
            ? val.AsString
            : null;
}
